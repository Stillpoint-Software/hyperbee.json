using System.Buffers;

namespace Hyperbee.Json.Patch.Diff;

/// <summary>
/// A pooled hash table that has two numbers for each key. Both are zero for a new key.
/// </summary>
/// <remarks>
/// The caller must set the first number of a key that it adds, because zero means that the slot is free.
/// </remarks>
internal readonly struct KeyMap
{
    internal struct Entry
    {
        public ulong Key;
        public int First;
        public int Second;
    }

    // random, so that a document can't be written to fill slots that are next to each other
    private static readonly ulong Multiplier = BitConverter.ToUInt64( Guid.NewGuid().ToByteArray(), 8 ) | 1;

    private readonly Entry[] _entries;
    private readonly int _shift;

    public KeyMap( int capacity )
    {
        // at most half full, so that the searches stay short

        var bits = 4;

        while ( 1L << bits < capacity * 2L )
            bits++;

        var length = 1 << bits;

        _shift = 64 - bits;
        _entries = ArrayPool<Entry>.Shared.Rent( length );
        _entries.AsSpan( 0, length ).Clear();
    }

    public ref Entry this[int slot] => ref _entries[slot];

    /// <summary>
    /// The slot of a key, or -1.
    /// </summary>
    public int Find( ulong key )
    {
        var slot = Search( key );
        return _entries[slot].First != 0 ? slot : -1;
    }

    public int GetOrAdd( ulong key )
    {
        var slot = Search( key );
        _entries[slot].Key = key;

        return slot;
    }

    private int Search( ulong key )
    {
        var last = (1 << (64 - _shift)) - 1;
        var slot = (int) ((key * Multiplier) >> _shift);

        while ( _entries[slot].First != 0 && _entries[slot].Key != key )
            slot = (slot + 1) & last;

        return slot;
    }

    public void Dispose() => ArrayPool<Entry>.Shared.Return( _entries );
}
