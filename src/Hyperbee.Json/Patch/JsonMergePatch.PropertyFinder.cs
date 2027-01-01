using System.Text.Json;
#if !NETSTANDARD
using System.Buffers;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
#endif

namespace Hyperbee.Json.Patch;

public static partial class JsonMergePatch
{
    // Finds the properties of an object by name, and remembers which ones were found. When a name is repeated, the last
    // property wins.
    //
    // JsonElement searches an object from the end, which is the fastest way in a small object. Finding every property
    // of a large object that way takes quadratic time, so this makes an index when both the object and the number of
    // searches are large.
    //
    // Dispose returns pooled memory. It is skipped when an exception or a failure ends the work early, which only
    // leaves that memory to the garbage collector.
    private struct PropertyFinder
    {
        private const int SearchLimit = 8;

        private readonly JsonElement _element;
        private readonly int _count;
        private readonly bool _hasMarks; // the index existed before the first search, so it knows every property found
        private int _searches;

        // other is the object whose properties are searched for
        public PropertyFinder( JsonElement element, JsonElement other )
        {
            _element = element;
            _count = GetCount( element );

            if ( _count <= SearchLimit || GetCount( other ) <= SearchLimit )
                return;

            CreateIndex();
            _hasMarks = true;
        }

        public bool TryFind( JsonProperty property, out JsonElement value )
        {
            if ( _entries == null && _count > SearchLimit && ++_searches > SearchLimit )
                CreateIndex();

            if ( _entries == null )
                return TryGetProperty( _element, property, out value );

            ref var entry = ref FindEntry( property, out var found );

            if ( !found )
            {
                value = default;
                return false;
            }

            entry.Found = true;
            value = entry.Value;
            return true;
        }

        // False for a property of this object when a later one has the same name
        public bool IsLast( JsonProperty property )
        {
            return !TryFind( property, out var last ) || IsSame( last, property.Value );
        }

        // True for a property of this object that other does not have. Every property of other was searched for before.
        public bool IsMissingFrom( JsonElement other, JsonProperty property )
        {
            if ( !_hasMarks )
                return !TryGetProperty( other, property, out _ ) && IsLast( property );

            ref var entry = ref FindEntry( property, out var found );
            return found && !entry.Found && IsSame( entry.Value, property.Value );
        }

#if NETSTANDARD
        private sealed class Entry
        {
            public JsonElement Value;
            public bool Found;
        }

        private Dictionary<string, int> _index;
        private Entry[] _entries;

        private void CreateIndex()
        {
            _index = new Dictionary<string, int>( _count );
            _entries = new Entry[_count];

            var i = 0;

            foreach ( var property in _element.EnumerateObject() )
            {
                _entries[i] = new Entry { Value = property.Value };
                _index[property.Name] = i++;
            }
        }

        private readonly ref Entry FindEntry( JsonProperty property, out bool found )
        {
            found = _index.TryGetValue( property.Name, out var i );
            return ref _entries[i];
        }

        public readonly void Dispose()
        {
        }

        private static int GetCount( JsonElement element )
        {
            return element.ValueKind == JsonValueKind.Object ? element.EnumerateObject().Count() : 0;
        }

        private static bool TryGetProperty( JsonElement element, JsonProperty property, out JsonElement value )
        {
            return element.TryGetProperty( property.Name, out value );
        }

        // Compares the position in the document
        private static bool IsSame( JsonElement left, JsonElement right ) => left.Equals( right );
#else
        // A hash table of chained entries in pooled arrays. It reads the UTF-8 names in place, without making strings.
        private struct Entry
        {
            public JsonProperty Property;
            public int Hash;
            public int Next;
            public bool Found;

            public readonly JsonElement Value => Property.Value;
        }

        private Entry[] _entries;
        private int[] _buckets; // the last entry of each chain, plus one
        private int _mask;

        private void CreateIndex()
        {
            var size = (int) BitOperations.RoundUpToPowerOf2( (uint) _count );

            _entries = ArrayPool<Entry>.Shared.Rent( _count );
            _buckets = ArrayPool<int>.Shared.Rent( size );
            _mask = size - 1;

            Array.Clear( _buckets, 0, size );

            var i = 0;

            foreach ( var property in _element.EnumerateObject() )
            {
                var hash = GetHash( GetName( property ) );
                ref var bucket = ref _buckets[hash & _mask];

                _entries[i++] = new Entry { Property = property, Hash = hash, Next = bucket - 1 };
                bucket = i;
            }
        }

        private readonly ref Entry FindEntry( JsonProperty property, out bool found )
        {
            var name = GetName( property );
            var hash = GetHash( name );

            for ( var i = _buckets[hash & _mask] - 1; i >= 0; i = _entries[i].Next )
            {
                if ( _entries[i].Hash != hash || !_entries[i].Property.NameEquals( name ) )
                    continue;

                found = true;
                return ref _entries[i];
            }

            found = false;
            return ref _entries[0];
        }

        public void Dispose()
        {
            if ( _entries == null )
                return;

            Array.Clear( _entries, 0, _count );
            ArrayPool<Entry>.Shared.Return( _entries );
            ArrayPool<int>.Shared.Return( _buckets );

            _entries = null;
            _buckets = null;
        }

        private static int GetCount( JsonElement element )
        {
            return element.ValueKind == JsonValueKind.Object ? element.GetPropertyCount() : 0;
        }

        private static bool TryGetProperty( JsonElement element, JsonProperty property, out JsonElement value )
        {
            return element.TryGetProperty( GetName( property ), out value );
        }

        private static ReadOnlySpan<byte> GetName( JsonProperty property )
        {
            var name = JsonMarshal.GetRawUtf8PropertyName( property );

            return name.Contains( (byte) '\\' )
                ? Encoding.UTF8.GetBytes( property.Name )
                : name;
        }

        // HashCode has a random seed, so a document can't be made to fill one chain
        private static int GetHash( ReadOnlySpan<byte> name )
        {
            var hash = new HashCode();
            hash.AddBytes( name );
            return hash.ToHashCode();
        }

        // Compares the position in the document
        private static bool IsSame( JsonElement left, JsonElement right )
        {
            return JsonMarshal.GetRawUtf8Value( left ).Overlaps( JsonMarshal.GetRawUtf8Value( right ) );
        }
#endif
    }
}
