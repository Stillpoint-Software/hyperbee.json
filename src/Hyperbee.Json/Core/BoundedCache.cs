using System.Collections.Concurrent;

namespace Hyperbee.Json.Core;

/// <summary>
/// A cache of parsed text that keeps the entries in use, and a limited amount of memory.
/// </summary>
/// <remarks>
/// Entries are added to the current generation. When it is full it becomes the previous one, and the generation
/// before that is dropped. An entry that is found in the previous generation moves to the current one, so only
/// entries that were not used for a whole generation are lost. A hit in the current generation takes no lock.
/// The factory returns null for text that should not be cached.
/// </remarks>
internal sealed class BoundedCache<TValue>( Func<string, TValue> factory, int capacity = BoundedCache<TValue>.DefaultCapacity ) where TValue : class
{
    internal const int DefaultCapacity = 2048;
    private const int CharsPerUnit = 256; // long text counts as more than one entry

    private readonly object _gate = new();

    private volatile Generation _current = new();
    private volatile Generation _previous = new();

    internal int Count => _current.Items.Count + _previous.Items.Count;

    public TValue GetOrAdd( string key )
    {
        return _current.Items.TryGetValue( key, out var value ) ? value : Add( key );
    }

    public TValue GetOrAdd( ReadOnlySpan<char> key )
    {
#if NETSTANDARD
        return GetOrAdd( key.ToString() );
#else
        return _current.Lookup.TryGetValue( key, out var value ) ? value : Add( key.ToString() );
#endif
    }

    public void Clear()
    {
        lock ( _gate )
        {
            _previous = new Generation();
            _current = new Generation();
        }
    }

    private TValue Add( string key )
    {
        if ( !_previous.Items.TryGetValue( key, out var value ) )
            value = factory( key ); // not in the lock, because it can be slow, and it can throw

        if ( value == null ) // the text is not valid
            return null;

        lock ( _gate )
        {
            var current = _current;

            if ( current.Items.TryGetValue( key, out var existing ) )
                return existing;

            if ( current.Size >= capacity )
            {
                _previous = current;
                _current = current = new Generation();
            }

            current.Items[key] = value;
            current.Size += 1 + key.Length / CharsPerUnit;
        }

        return value;
    }

    private sealed class Generation
    {
        public readonly ConcurrentDictionary<string, TValue> Items = new();
        public int Size; // guarded by the gate

#if !NETSTANDARD
        public readonly ConcurrentDictionary<string, TValue>.AlternateLookup<ReadOnlySpan<char>> Lookup;

        public Generation() => Lookup = Items.GetAlternateLookup<ReadOnlySpan<char>>();
#endif
    }
}
