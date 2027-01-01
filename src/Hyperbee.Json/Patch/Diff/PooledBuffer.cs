using System.Buffers;
using System.Runtime.CompilerServices;

namespace Hyperbee.Json.Patch.Diff;

/// <summary>
/// A list that keeps its array for the next diff, and that takes a large array from the pool.
/// </summary>
/// <remarks>
/// The differ recurses, and each level adds its items to the end and removes them when it is done. An item that is
/// added can move the others to a larger array, so don't hold a reference or a span across a call that adds.
/// </remarks>
internal struct PooledBuffer<T>
{
    private const int SmallLength = 64;

    private T[] _small;
    private T[] _items;
    private int _used; // the most items that were in use, which are the ones to clear

    public int Count { get; private set; }

    public readonly ref T this[int index]
    {
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        get => ref _items[index];
    }

    public readonly T[] Array => _items;

    public readonly Span<T> AsSpan( int start, int count ) => _items.AsSpan( start, count );

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public void Add( T item )
    {
        if ( _items == null || Count == _items.Length )
            Grow( 1 );

        _items[Count++] = item;
    }

    /// <summary>
    /// Adds items that the caller must write, because they can hold old values.
    /// </summary>
    public Span<T> AddSpan( int count )
    {
        if ( _items == null || Count + count > _items.Length )
            Grow( count );

        var span = _items.AsSpan( Count, count );
        Count += count;

        return span;
    }

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public void Truncate( int count )
    {
        if ( Count > _used )
            _used = Count;

        Count = count;
    }

    private void Grow( int count )
    {
        var length = Math.Max( Count * 2, Count + count );
        var items = length <= SmallLength ? _small ??= new T[SmallLength] : ArrayPool<T>.Shared.Rent( length );

        if ( _items != null )
        {
            System.Array.Copy( _items, items, Count );
            Release();
            _used = 0;
        }

        _items = items;
    }

    private readonly void Release()
    {
        // only the references have to go, so that they don't keep a document alive

        if ( RuntimeHelpers.IsReferenceOrContainsReferences<T>() )
            System.Array.Clear( _items, 0, Math.Max( _used, Count ) );

        if ( _items != _small )
            ArrayPool<T>.Shared.Return( _items );
    }

    /// <summary>
    /// Removes all items, and lets go of a large array.
    /// </summary>
    public void Reset()
    {
        if ( _items == null )
            return;

        Release();

        _items = _small;
        Count = 0;
        _used = 0;
    }
}
