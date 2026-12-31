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

using System.Buffers;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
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

    // An index can be larger than an int, but an array can't be, so it is out of bounds

    public static int ParseIndex( string index )
    {
        if ( int.TryParse( index, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value ) )
            return value;

        return index[0] == '-' ? int.MinValue : int.MaxValue;
    }
}

public delegate void NodeProcessorDelegate<TNode>( in TNode parent, in TNode value, string key, in JsonSegment segment );

public static class JsonPath<TNode>
{
    private static readonly ITypeDescriptor<TNode> Descriptor = JsonTypeDescriptorRegistry.GetDescriptor<TNode>();
    private static readonly ConcurrentDictionary<string, JsonQuery> Queries = new(); // the filters are bound to the node type

    public static IEnumerable<TNode> Select( in TNode value, string query, NodeProcessorDelegate<TNode> processor = null )
    {
        var compiledQuery = Queries.GetOrAdd( query, static key => Compile( key ) );
        return EnumerateMatches( value, value, compiledQuery, processor );
    }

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

    private static IEnumerable<TNode> EnumerateAllDescendants( TNode node, NodeProcessorDelegate<TNode> processor )
    {
        var kind = Descriptor.ValueAccessor.GetNodeKind( node );

        if ( kind != NodeKind.Object && kind != NodeKind.Array )
            yield break; // a value has no descendants

        var stack = new Stack<TNode>( 8 );
        var current = node;

        do
        {
            // ..
            foreach ( var child in Descriptor.NodeActions.GetChildren( current, ChildEnumerationOptions.Reverse | ChildEnumerationOptions.ComplexTypesOnly ) )
                stack.Push( child );

            // *
            if ( processor == null )
            {
                foreach ( var child in Descriptor.NodeActions.GetChildren( current, ChildEnumerationOptions.None ) )
                    yield return child;
            }
            else
            {
                foreach ( var (child, key) in Descriptor.NodeActions.GetChildrenWithName( current, ChildEnumerationOptions.None ) )
                {
                    processor.Invoke( current, child, key, default );
                    yield return child;
                }
            }

        } while ( stack.TryPop( out current ) );
    }

    private static IEnumerable<TNode> EnumerateMatches( in TNode value, in TNode root, JsonQuery compiledQuery, NodeProcessorDelegate<TNode> processor = null )
    {
        if ( compiledQuery.Query == "$" || compiledQuery.Query == "@" ) // quick out for everything
            return [value];

        if ( compiledQuery.Query == "$..*" ) // Fast path for $..*
            return EnumerateAllDescendants( value, processor );

        var segmentNext = compiledQuery.Segments.Next; // The first segment is always the root; skip it

        if ( compiledQuery.Normalized ) // we can fast path this
        {
            if ( Descriptor.NodeActions.TryGetFromPointer( in value, segmentNext, out var result ) )
                return [result];

            return [];
        }

        return EnumerateMatches( root, new NodeArgs( default, value, default, segmentNext ), processor );
    }

    private static IEnumerable<TNode> EnumerateMatches( TNode root, NodeArgs args, NodeProcessorDelegate<TNode> processor = null )
    {
        using var stack = new NodeArgsStack( 32 );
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

            // yield match

            if ( segmentNext.IsFinal )
            {
                yield return value;
                continue;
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
                if ( TryGetChild( accessor, value, nodeKind, selector, selectorKind, out var childValue ) )
                {
                    // optimization: quicker return for final
                    if ( segmentNext.IsFinal )
                    {
                        processor?.Invoke( in value, childValue, selector, segmentNext );
                        yield return childValue;
                        continue;
                    }

                    // optimization: avoid immediate push pop
                    //
                    // replaces stack.Push( value, childValue, selector, segmentNext );

                    (parent, value, key, segmentNext) = (value, childValue, selector, segmentNext);
                    goto ProcessArgs;
                }

                continue;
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
                            var children = Descriptor.NodeActions.GetChildrenWithName( value, ChildEnumerationOptions.Reverse | ChildEnumerationOptions.ComplexTypesOnly );
                            stack.PushMany( value, children, segmentCurrent );

                            // optimization: avoid immediate push pop
                            //
                            // this is safe because descendant only ever has one selector.
                            // replaces stack.Push( value, childValue, selector, segmentNext );

                            (parent, value, key, segmentNext) = (parent, value, null, segmentNext); // process the current value
                            goto ProcessArgs;
                        }

                    // wildcard
                    case SelectorKind.Wildcard:
                        {
                            foreach ( var (childValue, childKey) in Descriptor.NodeActions.GetChildrenWithName( value, ChildEnumerationOptions.Reverse ) )
                            {
                                // push the child itself, so that it is not looked up again by its key.
                                // yielding here would not preserve the order of the results as per the RFC.
                                stack.Push( value, childValue, childKey, segmentNext );
                            }

                            continue;
                        }

                    // [?exp]
                    case SelectorKind.Filter:
                        {
                            var filter = (FilterNode<TNode>) selectors[i].Evaluator;

                            foreach ( var (childValue, childKey) in Descriptor.NodeActions.GetChildrenWithName( value, ChildEnumerationOptions.Reverse ) )
                            {
                                if ( !filter.IsMatch( childValue, root ) )
                                    continue;

                                // push the child itself, so that it is not looked up again by its key.
                                // yielding here would not preserve the order of the results as per the RFC.
                                stack.Push( value, childValue, childKey, segmentNext );
                            }

                            continue;
                        }

                    // Array: [#,#,...] 
                    case SelectorKind.Index:
                        {
                            if ( nodeKind != NodeKind.Array )
                                continue;

                            if ( accessor.TryGetIndexAt( value, IndexHelper.ParseIndex( selector ), out var childValue ) )
                            {
                                stack.Push( value, childValue, selector, segmentNext );
                            }

                            continue;
                        }

                    // Array: [start:end:step] Python slice syntax
                    case SelectorKind.Slice:
                        {
                            if ( nodeKind != NodeKind.Array )
                                continue;

                            var (upper, lower, step) = GetSliceRange( accessor, value, selector );

                            for ( var index = lower; step > 0 ? index < upper : index > upper; index += step )
                            {
                                var childValue = accessor.IndexAt( value, index );
                                stack.Push( value, childValue, index, segmentNext );
                            }

                            continue;
                        }

                    // Object: [name1,name2,...] Names over object
                    case SelectorKind.Name:
                        {
                            if ( nodeKind != NodeKind.Object )
                                continue;

                            if ( accessor.TryGetProperty( value, selector, out var childValue ) )
                            {
                                stack.Push( value, childValue, selector, segmentNext );
                            }

                            continue;
                        }

                    default:
                        {
                            throw new NotSupportedException( $"Unsupported {nameof( SelectorKind )}." );
                        }

                } // end switch
            } // end for group selector

        } while ( stack.TryPop( out args ) );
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

    private readonly record struct NodeArgs( in TNode Parent, in TNode Value, string Key, JsonSegment Segment );

    [DebuggerDisplay( "{_array}" )]
    private sealed class NodeArgsStack : IDisposable
    {
        [DebuggerBrowsable( DebuggerBrowsableState.RootHidden )]
        private NodeArgs[] _array;
        private int _count;
        private bool _disposed;

        public NodeArgsStack( int capacity = 16 )
        {
            _array = ArrayPool<NodeArgs>.Shared.Rent( capacity );
            _count = 0;
            _disposed = false;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void Push( in TNode parent, in TNode value, string key, in JsonSegment segment )
        {
            EnsureNotDisposed();

            if ( _count == _array.Length )
                Grow();

            _array[_count++] = new NodeArgs( parent, value, key, segment );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public void Push( in TNode parent, in TNode value, int index, in JsonSegment segment )
        {
            Push( parent, value, IndexHelper.GetIndexString( index ), segment );
        }

        public void PushMany( in TNode parent, in IEnumerable<(TNode Value, string Key)> items, in JsonSegment segment )
        {
            EnsureNotDisposed();

            foreach ( var (value, key) in items )
                Push( parent, value, key, segment );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public bool TryPop( out NodeArgs args )
        {
            EnsureNotDisposed();

            if ( _count == 0 )
            {
                args = default;
                return false;
            }

            var i = --_count;

            args = _array[i];
            //_array[i] = default; // clear entry

            return true;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        private void Grow()
        {
            int newSize = _array.Length * 2;
            var newArray = ArrayPool<NodeArgs>.Shared.Rent( newSize );
            Array.Copy( _array, newArray, _array.Length );
            ArrayPool<NodeArgs>.Shared.Return( _array, clearArray: true );
            _array = newArray;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        private void EnsureCapacity( int min )
        {
            if ( _array.Length >= min )
                return;

            var newSize = Math.Max( _array.Length * 2, min );
            var newArray = ArrayPool<NodeArgs>.Shared.Rent( newSize );
            Array.Copy( _array, newArray, _array.Length );
            ArrayPool<NodeArgs>.Shared.Return( _array, clearArray: true );
            _array = newArray;
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        private void EnsureNotDisposed()
        {
            if ( !_disposed )
                return;

            throw new ObjectDisposedException( nameof( NodeArgsStack ) );
        }

        public void Dispose()
        {
            if ( _disposed )
                return;

            ArrayPool<NodeArgs>.Shared.Return( _array, clearArray: true );
            _array = null;
            _disposed = true;
        }
    }
}


