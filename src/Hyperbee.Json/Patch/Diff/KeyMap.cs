using System.Buffers;

namespace Hyperbee.Json.Patch.Diff;

/// <summary>
/// A pooled hash table that has two numbers for each key. Both are zero for a new key.
/// </summary>
internal readonly struct KeyMap
{
    // random, so that a document can't be written to fill slots that are next to each other
    private static readonly ulong Multiplier = BitConverter.ToUInt64( Guid.NewGuid().ToByteArray(), 8 ) | 1;

    private readonly ulong[] _keys;
    private readonly bool[] _used;
    private readonly int _shift;

    public int[] First { get; }

    public int[] Second { get; }

    public KeyMap( int capacity )
    {
        // at most half full, so that the searches stay short

        var bits = 4;

        while ( 1L << bits < capacity * 2L )
            bits++;

        var length = 1 << bits;

        _shift = 64 - bits;
        _keys = ArrayPool<ulong>.Shared.Rent( length );
        _used = ArrayPool<bool>.Shared.Rent( length );
        First = ArrayPool<int>.Shared.Rent( length );
        Second = ArrayPool<int>.Shared.Rent( length );

        _used.AsSpan( 0, length ).Clear();
        First.AsSpan( 0, length ).Clear();
        Second.AsSpan( 0, length ).Clear();
    }

    /// <summary>
    /// The slot of a key, or -1.
    /// </summary>
    public int Find( ulong key )
    {
        var slot = Search( key );
        return _used[slot] ? slot : -1;
    }

    public int GetOrAdd( ulong key )
    {
        var slot = Search( key );

        _keys[slot] = key;
        _used[slot] = true;

        return slot;
    }

    private int Search( ulong key )
    {
        var last = (1 << (64 - _shift)) - 1;
        var slot = (int) ((key * Multiplier) >> _shift);

        while ( _used[slot] && _keys[slot] != key )
            slot = (slot + 1) & last;

        return slot;
    }

    public void Dispose()
    {
        ArrayPool<ulong>.Shared.Return( _keys );
        ArrayPool<bool>.Shared.Return( _used );
        ArrayPool<int>.Shared.Return( First );
        ArrayPool<int>.Shared.Return( Second );
    }
}
