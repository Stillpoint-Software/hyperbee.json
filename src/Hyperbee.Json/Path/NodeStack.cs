using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Path;

internal readonly record struct NodeArgs<TNode>( TNode Parent, TNode Value, string Key, JsonSegment Segment );

// The nodes that are still to be processed. The array is pooled, so growing the stack doesn't allocate.
//
// This is a mutable struct. Keep it in a field that is not readonly, and pass it by reference.

[DebuggerDisplay( "Count = {_count}" )]
internal struct NodeStack<TNode>( int capacity )
{
    public const int DefaultCapacity = 32;

    private NodeArgs<TNode>[] _array = capacity == 0 ? [] : ArrayPool<NodeArgs<TNode>>.Shared.Rent( capacity );
    private int _count;
    private int _used; // the highest count, so that only the used entries are cleared

    public readonly int Count
    {
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        get => _count;
    }

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public void Push( in TNode parent, in TNode value, string key, JsonSegment segment )
    {
        if ( _count == _array.Length )
            Grow( _count + 1 );

        _array[_count++] = new NodeArgs<TNode>( parent, value, key, segment );
    }

    // Adds entries at the top of the stack, for the caller to fill

    public Span<NodeArgs<TNode>> PushSpan( int count )
    {
        if ( _array.Length - _count < count )
            Grow( _count + count );

        var span = _array.AsSpan( _count, count );
        _count += count;

        return span;
    }

    public readonly Span<NodeArgs<TNode>> GetSpan( int start ) => _array.AsSpan( start, _count - start );

    public void Truncate( int count )
    {
        _used = Math.Max( _used, _count );
        _count = count;
    }

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public bool TryPop( out NodeArgs<TNode> args )
    {
        if ( _count == 0 )
        {
            args = default;
            return false;
        }

        if ( _count > _used )
            _used = _count;

        args = _array[--_count];
        return true;
    }

    [MethodImpl( MethodImplOptions.NoInlining )]
    private void Grow( int min )
    {
        if ( _array.Length == 0 )
        {
            _array = ArrayPool<NodeArgs<TNode>>.Shared.Rent( Math.Max( DefaultCapacity, min ) );
            return;
        }

        var array = ArrayPool<NodeArgs<TNode>>.Shared.Rent( Math.Max( _array.Length * 2, min ) );
        _array.AsSpan( 0, _count ).CopyTo( array );

        var previous = _array;
        _array = array;

        Return( previous, Math.Max( _used, _count ) );
        _used = _count;
    }

    public void Dispose()
    {
        if ( _array == null )
            return;

        Return( _array, Math.Max( _used, _count ) );
        _array = null;
        _count = 0;
    }

    private static void Return( NodeArgs<TNode>[] array, int used )
    {
        if ( array.Length == 0 )
            return;

        array.AsSpan( 0, used ).Clear(); // don't hold on to documents
        ArrayPool<NodeArgs<TNode>>.Shared.Return( array );
    }
}
