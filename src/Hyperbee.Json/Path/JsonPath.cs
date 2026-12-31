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
using System.Runtime.CompilerServices;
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
}

public delegate void NodeProcessorDelegate<TNode>( in TNode parent, in TNode value, string key, in JsonSegment segment );

public static class JsonPath<TNode>
{
    private static readonly ITypeDescriptor<TNode> Descriptor = JsonTypeDescriptorRegistry.GetDescriptor<TNode>();
    private static readonly Func<string, Func<FilterRuntimeContext<TNode>, bool>> CompileFilter = FilterRuntime<TNode>.GetCompiled;

    public static IEnumerable<TNode> Select( in TNode value, string query, NodeProcessorDelegate<TNode> processor = null )
    {
        var compiledQuery = JsonQueryParser.Parse( query );
        return EnumerateMatches( value, value, compiledQuery, processor );
    }

    internal static IEnumerable<TNode> SelectInternal( in TNode value, in TNode root, JsonQuery compiledQuery, NodeProcessorDelegate<TNode> processor = null )
    {
        // entry point for filter recursive calls

        // explicitly allow dot whitespace for function arguments. This is annoying
        // because the RFC ABNF does not allow whitespace in the query for dot member
        // notation, but it does allow it in the filter for function arguments.

        return EnumerateMatches( value, root, compiledQuery, processor );
    }

    private static IEnumerable<TNode> EnumerateMatches( in TNode value, in TNode root, JsonQuery compiledQuery, NodeProcessorDelegate<TNode> processor = null )
    {
        if ( string.IsNullOrWhiteSpace( compiledQuery.Query ) ) // invalid per the RFC ABNF
            return []; // Consensus: return empty array for empty query

        if ( compiledQuery.Query == "$" || compiledQuery.Query == "@" ) // quick out for everything
            return [value];

        var segmentNext = compiledQuery.Segments.Next; // The first segment is always the root; skip it

        if ( compiledQuery.Normalized ) // we can fast path this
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
        private FilterRuntimeContext<TNode> _context;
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
        }

        public bool MoveNext()
        {
            NodeArgs<TNode> args;

            switch ( _state )
            {
                case Started:
                    _stack = new NodeStack<TNode>( 32 );
                    args = new NodeArgs<TNode>( default, _value, default, segment, NodeFlags.Default );
                    break;

                case Running when _stack.TryPop( out args ):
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

                var (parent, value, key, segmentNext, flags) = args;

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

                    (parent, value, key, flags) = (value, childValue, selector, NodeFlags.Default);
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
                                PushChildren( actions, value, segmentCurrent, NodeFlags.AfterDescent, complexTypesOnly: true );

                                // Union Processing After Descent: If a union operator immediately follows a
                                // descendant operator, the union should only process simple values. This is
                                // to prevent duplication of complex objects that would result from both the
                                // current node and the union processing the same items.

                                // optimization: avoid immediate push pop
                                //
                                // this is safe because descendant only ever has one selector.
                                // replaces stack.Push( parent, value, null, segmentNext );

                                (key, flags) = (null, NodeFlags.AfterDescent); // process the current value
                                goto ProcessArgs;
                            }

                        // wildcard
                        case SelectorKind.Wildcard:
                            {
                                // push the children themselves, so that they are not looked up again by key.
                                // yielding here would not preserve the order of the results as per the RFC.
                                PushChildren( actions, value, segmentNext, NodeFlags.Default );
                                continue;
                            }

                        // [?exp]
                        case SelectorKind.Filter:
                            {
                                var start = _stack.Count;
                                PushChildren( actions, value, segmentNext, NodeFlags.Default );

                                // keep the children that match, in the same order

                                var children = _stack.GetSpan( start );
                                var matched = 0;

                                if ( children.Length > 0 )
                                {
                                    var filter = segmentCurrent.GetFilter( i, CompileFilter );
                                    _context ??= new FilterRuntimeContext<TNode>( value, _root );

                                    foreach ( ref readonly var child in children )
                                    {
                                        _context.SetCurrent( child.Value );

                                        if ( FilterRuntime<TNode>.Evaluate( filter, _context ) )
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

                                if ( accessor.TryGetIndexAt( value, int.Parse( selector ), out var childValue ) )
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

                        // Array: [name1,name2,...] Names over array
                        case SelectorKind.Name when nodeKind == NodeKind.Array:
                            {
                                // after a descent only the simple values are processed, and they don't have members.
                                // a processor still sees them.

                                if ( flags == NodeFlags.AfterDescent && processor == null )
                                    continue;

                                var start = _stack.Count;
                                PushChildren( actions, value, segmentNext.Prepend( selector, SelectorKind.Name ), NodeFlags.Default );

                                if ( flags != NodeFlags.AfterDescent )
                                    continue;

                                var children = _stack.GetSpan( start );
                                var matched = 0;

                                foreach ( ref readonly var child in children )
                                {
                                    if ( accessor.GetNodeKind( child.Value ) == NodeKind.Value )
                                        children[matched++] = child;
                                }

                                _stack.Truncate( start + matched );
                                continue;
                            }

                        // Object: [name1,name2,...] Names over object
                        case SelectorKind.Name when nodeKind == NodeKind.Object:
                            {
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

            } while ( _stack.TryPop( out args ) );

            Dispose();
            return false;
        }

        // The keys are only read when there is a processor

        private void PushChildren( INodeActions<TNode> actions, in TNode value, JsonSegment segment, NodeFlags flags, bool complexTypesOnly = false )
        {
            if ( actions is IChildReader<TNode> reader )
            {
                reader.PushChildren( ref _stack, value, segment, flags, complexTypesOnly, keys: processor != null );
                return;
            }

            var options = complexTypesOnly
                ? ChildEnumerationOptions.Reverse | ChildEnumerationOptions.ComplexTypesOnly
                : ChildEnumerationOptions.Reverse;

            foreach ( var (child, key) in actions.GetChildrenWithName( value, options ) )
                _stack.Push( value, child, key, segment, flags );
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
                if ( int.TryParse( childSelector, out var index ) && accessor.TryGetIndexAt( value, index, out childValue ) )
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
