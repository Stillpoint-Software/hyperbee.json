#region License

// C# Implementation of JSONPath[1]
//
// [1] http://goessner.net/articles/JsonPath/
// [2] https://github.com/atifaziz/JSONPath
//
// The MIT License
//
// Copyright (c) 2019 Brenton Farmer. All rights reserved.
// Portions Copyright (c) 2007 Atif Aziz. All rights reserved.
// Portions Copyright (c) 2007 Stefan Goessner (goessner.net)
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in
// all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// THE SOFTWARE.
//

#endregion

using System.Collections;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Hyperbee.Json.Core;
using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Path.Filters;
using Hyperbee.Json.Query;

// https://www.rfc-editor.org/rfc/rfc9535.html
// https://www.rfc-editor.org/rfc/rfc9535.html#appendix-A

namespace Hyperbee.Json.Path;

#pragma warning disable CS1717

internal static class IndexHelper
{
    private const int LookupLength = 64;
    private static readonly string[] IndexLookup = Enumerable.Range( 0, LookupLength ).Select( i => i.ToString() ).ToArray();

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public static string GetIndexString( int index ) => index < 64 ? IndexLookup[index] : index.ToString();

    // An index can be larger than an int, but an array can't be, so it is out of bounds

    public static int ParseIndex( string index )
    {
        if ( int.TryParse( index, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value ) )
            return value;

        return index[0] == '-' ? int.MinValue : int.MaxValue;
    }
}

/// <summary>Receives each node that a query selects, with its place in the document.</summary>
/// <typeparam name="TNode">The node type, <see cref="System.Text.Json.JsonElement"/> or <see cref="System.Text.Json.Nodes.JsonNode"/>.</typeparam>
/// <param name="parent">The parent of the node.</param>
/// <param name="value">The node.</param>
/// <param name="key">The name or the index of the node in its parent.</param>
/// <param name="segment">The segment of the query that selected the node.</param>
public delegate void NodeProcessorDelegate<TNode>( in TNode parent, in TNode value, string key, in JsonSegment segment );

/// <summary>Runs JSONPath queries, RFC 9535. Parsed queries are cached.</summary>
/// <typeparam name="TNode">The node type, <see cref="System.Text.Json.JsonElement"/> or <see cref="System.Text.Json.Nodes.JsonNode"/>.</typeparam>
public static class JsonPath<TNode>
{
    private static readonly ITypeDescriptor<TNode> Descriptor = JsonTypeDescriptorRegistry.GetDescriptor<TNode>();
    private static readonly BoundedCache<JsonQuery> Queries = new( Compile ); // the filters are bound to the node type

    /// <summary>Selects the nodes that match a query.</summary>
    /// <param name="value">The root of the document.</param>
    /// <param name="query">The JSONPath query.</param>
    /// <param name="processor">Called for each match before it is returned, when given.</param>
    /// <returns>The matches, in document order. They are found as the result is enumerated.</returns>
    public static IEnumerable<TNode> Select( in TNode value, string query, NodeProcessorDelegate<TNode> processor = null )
    {
        return EnumerateMatches( value, value, GetQuery( query ), processor );
    }

    internal static JsonQuery GetQuery( string query ) => Queries.GetOrAdd( query );

    private static JsonQuery Compile( string query )
    {
        var compiledQuery = Rfc9535QueryParser.Parse( query.AsSpan(), Descriptor.Functions );
        FilterBinder<TNode>.Bind( compiledQuery );

        return compiledQuery;
    }

    internal static IEnumerable<TNode> SelectInternal( in TNode value, in TNode root, JsonQuery compiledQuery, NodeProcessorDelegate<TNode> processor = null )
    {
        // entry point for filter recursive calls

        return EnumerateMatches( value, root, compiledQuery, processor );
    }

    private static IEnumerable<TNode> EnumerateMatches( in TNode value, in TNode root, JsonQuery compiledQuery, NodeProcessorDelegate<TNode> processor = null )
    {
        if ( compiledQuery.Query == "$" || compiledQuery.Query == "@" ) // quick out for everything
            return [value];

        var segmentNext = compiledQuery.Segments.Next; // The first segment is always the root; skip it

        if ( compiledQuery.Normalized && processor == null ) // we can fast path this
        {
            if ( Descriptor.NodeActions.TryGetFromPointer( in value, segmentNext, out var result ) )
                return [result];

            return [];
        }

        return new MatchEnumerable( value, root, segmentNext, processor );
    }

    // This is written by hand, because the compiler would keep every local of an iterator method in a field of
    // the iterator, which makes it several times larger, and slower.

    private sealed class MatchEnumerable( in TNode value, in TNode root, JsonSegment segment, NodeProcessorDelegate<TNode> processor ) : IEnumerable<TNode>, IEnumerator<TNode>
    {
        private const int Created = 0;
        private const int Started = 1;
        private const int Running = 2;
        private const int Done = 3;

        private readonly TNode _value = value;
        private readonly TNode _root = root;

        private int _state;
        private int _frameCount;
        private ElementFrame[] _frames;
        private NodeStack<TNode> _stack; // do not make this readonly; it is a mutable struct

        public TNode Current { get; private set; }
        object IEnumerator.Current => Current;

        public IEnumerator<TNode> GetEnumerator()
        {
            // the first enumeration uses this instance, and any other gets its own

            return Interlocked.CompareExchange( ref _state, Started, Created ) == Created
                ? this
                : new MatchEnumerable( _value, _root, segment, processor ) { _state = Started };
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public void Reset() => throw new NotSupportedException();

        public void Dispose()
        {
            _state = Done;
            _stack.Dispose();

            if ( typeof( TNode ) == typeof( JsonElement ) )
                ElementFrame.Return( ref _frames, ref _frameCount );
        }

        public bool MoveNext()
        {
            NodeArgs<TNode> args;

            switch ( _state )
            {
                case Started:
                    // most JsonElement queries only use frames, so the stack rents its array when it is first used
                    _stack = new NodeStack<TNode>( typeof( TNode ) == typeof( JsonElement ) ? 0 : NodeStack<TNode>.DefaultCapacity );
                    args = new NodeArgs<TNode>( default, _value, default, segment );
                    break;

                case Running when TryPop( out args ):
                    break;

                case Running:
                    Dispose();
                    return false;

                default:
                    return false;
            }

            _state = Done; // until there is a match, so that an exception ends the enumeration

            var actions = Descriptor.NodeActions;
            var accessor = Descriptor.ValueAccessor;

            do
            {
                // deconstruct next args

                var (parent, value, key, segmentNext) = args;

ProcessArgs:
// call node processor if it exists and the `key` is not null.
// the key is null when a descent has re-pushed the descent target.
// this should be safe to skip; we will see its values later.

                if ( key != null )
                    processor?.Invoke( parent, value, key, segmentNext );

                // match

                if ( segmentNext.IsFinal )
                {
                    Current = value;
                    _state = Running;
                    return true;
                }

                // get the current segment, and then move the segments
                // reference to the next segment in the list

                var segmentCurrent = segmentNext; // get current segment

                var selectors = segmentCurrent.Selectors;
                var (selector, selectorKind) = selectors[0];

                segmentNext = segmentNext.Next;

                // make sure we have a complex value

                var nodeKind = accessor.GetNodeKind( value );

                if ( nodeKind == NodeKind.Value )
                    continue;

                // singular selector

                if ( segmentCurrent.IsSingular )
                {
                    if ( nodeKind == NodeKind.Object && selectorKind == SelectorKind.Index )
                        continue; // don't allow indexing in to objects

                    // try to access object or array using name or index
                    if ( !TryGetChild( accessor, value, nodeKind, selector, selectorKind, out var childValue ) )
                        continue;

                    // optimization: avoid immediate push pop
                    //
                    // replaces stack.Push( value, childValue, selector, segmentNext );

                    (parent, value, key) = (value, childValue, selector);
                    goto ProcessArgs;
                }

                // group selector

                var selectorCount = selectors.Length;

                for ( var i = 0; i < selectorCount; i++ ) // using 'for' for performance
                {
                    if ( i > 0 ) // we already have the first selector
                        (selector, selectorKind) = selectors[i];

                    switch ( selectorKind )
                    {
                        // descendant
                        case SelectorKind.Descendant:
                            {
                                if ( !TryPushFrame( value, segmentCurrent, null, complexTypesOnly: true ) )
                                    PushChildren( actions, value, segmentCurrent, complexTypesOnly: true );

                                // optimization: avoid immediate push pop
                                //
                                // this is safe because descendant only ever has one selector.
                                // replaces stack.Push( parent, value, null, segmentNext );

                                key = null; // process the current value
                                goto ProcessArgs;
                            }

                        // wildcard
                        case SelectorKind.Wildcard:
                            {
                                // push the children themselves, so that they are not looked up again by key.
                                // yielding here would not preserve the order of the results as per the RFC.
                                if ( selectorCount > 1 || !TryPushFrame( value, segmentNext ) )
                                    PushChildren( actions, value, segmentNext );

                                continue;
                            }

                        // [?exp]
                        case SelectorKind.Filter:
                            {
                                if ( selectorCount == 1 && TryPushFrame( value, segmentNext, selectors[i].Evaluator ) )
                                    continue;

                                var start = _stack.Count;
                                PushChildren( actions, value, segmentNext );

                                // keep the children that match, in the same order

                                var children = _stack.GetSpan( start );
                                var matched = 0;

                                if ( children.Length > 0 )
                                {
                                    var filter = (FilterNode<TNode>) selectors[i].Evaluator;

                                    foreach ( ref readonly var child in children )
                                    {
                                        if ( filter.IsMatch( child.Value, _root ) )
                                            children[matched++] = child;
                                    }
                                }

                                _stack.Truncate( start + matched );
                                continue;
                            }

                        // Array: [#,#,...]
                        case SelectorKind.Index:
                            {
                                if ( nodeKind != NodeKind.Array )
                                    continue;

                                if ( accessor.TryGetIndexAt( value, IndexHelper.ParseIndex( selector ), out var childValue ) )
                                    _stack.Push( value, childValue, selector, segmentNext );

                                continue;
                            }

                        // Array: [start:end:step] Python slice syntax
                        case SelectorKind.Slice:
                            {
                                if ( nodeKind != NodeKind.Array )
                                    continue;

                                var (upper, lower, step) = GetSliceRange( accessor, value, selector );

                                if ( step == 0 )
                                    continue;

                                var distance = step > 0 ? upper - lower : lower - upper;

                                if ( distance > 0 )
                                    PushItems( actions, accessor, value, segmentNext, lower, step, (distance - 1) / Math.Abs( step ) + 1 );

                                continue;
                            }

                        // Object: [name1,name2,...] Names over object
                        case SelectorKind.Name:
                            {
                                if ( nodeKind != NodeKind.Object )
                                    continue;

                                if ( accessor.TryGetProperty( value, selector, out var childValue ) )
                                    _stack.Push( value, childValue, selector, segmentNext );

                                continue;
                            }

                        default:
                            {
                                throw new NotSupportedException( $"Unsupported {nameof( SelectorKind )}." );
                            }

                    } // end switch
                } // end for group selector

            } while ( TryPop( out args ) );

            Dispose();
            return false;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        private bool TryPop( out NodeArgs<TNode> args )
        {
            if ( typeof( TNode ) == typeof( JsonElement ) && _frameCount > 0 && TryReadFrame( out args ) )
                return true;

            return _stack.TryPop( out args );
        }

        [MethodImpl( MethodImplOptions.NoInlining )] // keeps the locals out of MoveNext
        private bool TryReadFrame( out NodeArgs<TNode> args )
        {
            ref var root = ref Unsafe.As<TNode, JsonElement>( ref Unsafe.AsRef( in _root ) );
            var found = ElementFrame.TryRead( _frames, ref _frameCount, _stack.Count, root, out var child, out var next );

            args = new NodeArgs<TNode>( default, Unsafe.As<JsonElement, TNode>( ref child ), null, next );
            return found;
        }

        // Reads the children one at a time, where that is possible. A processor needs their keys, so it isn't then.

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        private bool TryPushFrame( in TNode value, JsonSegment segment, object filter = null, bool complexTypesOnly = false )
        {
            if ( typeof( TNode ) != typeof( JsonElement ) || processor != null )
                return false;

            ref var element = ref Unsafe.As<TNode, JsonElement>( ref Unsafe.AsRef( in value ) );
            ElementFrame.Push( ref _frames, ref _frameCount, element, segment, (FilterNode<JsonElement>) filter, complexTypesOnly, _stack.Count );
            return true;
        }

        // The keys are only read when there is a processor

        private void PushChildren( INodeActions<TNode> actions, in TNode value, JsonSegment segment, bool complexTypesOnly = false )
        {
            if ( actions is IChildReader<TNode> reader )
            {
                reader.PushChildren( ref _stack, value, segment, complexTypesOnly, keys: processor != null );
                return;
            }

            var options = complexTypesOnly
                ? ChildEnumerationOptions.Reverse | ChildEnumerationOptions.ComplexTypesOnly
                : ChildEnumerationOptions.Reverse;

            foreach ( var (child, key) in actions.GetChildrenWithName( value, options ) )
                _stack.Push( value, child, key, segment );
        }

        private void PushItems( INodeActions<TNode> actions, IValueAccessor<TNode> accessor, in TNode value, JsonSegment segment, int start, int step, int count )
        {
            if ( actions is IChildReader<TNode> reader )
            {
                reader.PushItems( ref _stack, value, segment, start, step, count, keys: processor != null );
                return;
            }

            for ( var index = start; count > 0; index += step, count-- )
                _stack.Push( value, accessor.IndexAt( value, index ), IndexHelper.GetIndexString( index ), segment );
        }
    }

    private static bool TryGetChild( IValueAccessor<TNode> accessor, in TNode value, NodeKind nodeKind, string childSelector, SelectorKind selectorKind, out TNode childValue )
    {
        switch ( nodeKind )
        {
            case NodeKind.Object:
                if ( accessor.TryGetProperty( value, childSelector, out childValue ) )
                    return true;
                break;

            case NodeKind.Array when selectorKind == SelectorKind.Index:
                if ( accessor.TryGetIndexAt( value, IndexHelper.ParseIndex( childSelector ), out childValue ) )
                    return true;
                break;
        }

        childValue = default;
        return false;
    }

    private static (int Upper, int Lower, int Step) GetSliceRange( IValueAccessor<TNode> accessor, in TNode value, string sliceExpr )
    {
        var length = accessor.GetArrayLength( value );

        if ( length == 0 )
            return (0, 0, 0);

        var (lower, upper, step) = SliceSyntaxHelper.ParseExpression( sliceExpr, length, reverse: true );

        if ( step < 0 )
            (lower, upper) = (upper, lower);

        return (upper, lower, step);
    }
}
