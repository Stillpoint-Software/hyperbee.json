using System.Buffers;
using System.Text.Json;

namespace Hyperbee.Json.Core;

// Finds the path of elements under a root.
//
// Elements are in document order in the metadata of their document, so the child that holds an element is the
// last child that starts at or before it. Only the siblings on the way down are read, and not what is in them.
//
// The position in every container on the way down is kept for the next element. Elements that are asked for in
// document order, which is how a query finds them, take one pass over their containers between them.

internal sealed class JsonElementLocator : IDisposable
{
    private const int MaxRestarts = 2; // `$..*` reads the children of a container, and then goes back once

    private struct Level
    {
        public JsonElement Container;
        public JsonElement.ArrayEnumerator Items;
        public JsonElement.ObjectEnumerator Properties;
        public bool IsArray;

        public JsonElement Child; // the current child, and the one after it
        public JsonElement Next;
        public JsonProperty ChildProperty;
        public JsonProperty NextProperty;
        public int ChildIdx;
        public int NextIdx;
        public int Index;

        public int Restarts;
        public JsonElement[] Table; // every item, when an array is not read in order

        public int PathStart; // the length of the path of the container, and of the current child
        public int PathEnd;
    }

    private readonly JsonElement _root;
    private readonly JsonDocument _document;
    private readonly int _rootIdx;
    private readonly bool _pooled;

    private Level[] _levels;
    private int _count;
    private NormalizedPathWriter _path; // do not make this readonly; it is a mutable struct

    // A pooled locator needs a call to Dispose

    public JsonElementLocator( in JsonElement root, bool pooled )
    {
        _root = root;
        _document = JsonElementAccessor.GetParent( root );
        _rootIdx = JsonElementAccessor.GetIdx( root );
        _pooled = pooled;
        _path = new NormalizedPathWriter( pooled );
    }

    // Returns null when the element is not under the root

    public string GetPath( in JsonElement target )
    {
        if ( _document == null || !ReferenceEquals( JsonElementAccessor.GetParent( target ), _document ) )
            return null;

        var targetIdx = JsonElementAccessor.GetIdx( target );

        if ( targetIdx == _rootIdx )
            return "$";

        if ( targetIdx < _rootIdx )
            return null;

        var container = _root;

        for ( var depth = 0; ; depth++ )
        {
            if ( depth == _count && !TryPush( container ) )
                return null;

            ref var level = ref _levels[depth];

            if ( Seek( ref level, targetIdx ) )
            {
                Release( depth + 1 ); // the levels below are for another child

                if ( level.ChildIdx < 0 )
                    return null;

                _path.Truncate( level.PathStart );

                if ( level.IsArray )
                    _path.AppendIndex( level.Index );
                else
                    _path.AppendName( level.ChildProperty );

                level.PathEnd = _path.Length;
            }

            if ( level.ChildIdx < 0 )
                return null;

            if ( level.ChildIdx == targetIdx )
                return _path.ToString( level.PathEnd );

            container = level.Child;
        }
    }

    private bool TryPush( in JsonElement container )
    {
        var isArray = container.ValueKind == JsonValueKind.Array;

        if ( !isArray && container.ValueKind != JsonValueKind.Object )
            return false;

        if ( _levels == null )
            _levels = _pooled ? ArrayPool<Level>.Shared.Rent( 8 ) : new Level[4];
        else if ( _count == _levels.Length )
            Grow();

        ref var level = ref _levels[_count];

        level = default;
        level.Container = container;
        level.IsArray = isArray;
        level.PathStart = _count == 0 ? 1 : _levels[_count - 1].PathEnd;

        Start( ref level );

        _count++;
        return true;
    }

    private static void Start( ref Level level )
    {
        if ( level.IsArray )
            level.Items = level.Container.EnumerateArray();
        else
            level.Properties = level.Container.EnumerateObject();

        level.Index = -1;
        level.ChildIdx = -1;

        ReadNext( ref level );
    }

    // Moves to the child that holds the target. Returns false when it is the current one.

    private static bool Seek( ref Level level, int targetIdx )
    {
        if ( level.Table != null )
            return SeekTable( ref level, targetIdx );

        if ( targetIdx < level.ChildIdx )
        {
            if ( level.IsArray && level.Restarts == MaxRestarts )
            {
                level.Table = ReadItems( level.Container );
                return SeekTable( ref level, targetIdx );
            }

            level.Restarts++;
            Start( ref level );
        }
        else if ( targetIdx < level.NextIdx )
        {
            return false;
        }

        while ( level.NextIdx <= targetIdx )
        {
            level.Child = level.Next;
            level.ChildProperty = level.NextProperty;
            level.ChildIdx = level.NextIdx;
            level.Index++;

            ReadNext( ref level );
        }

        return true;
    }

    private static void ReadNext( ref Level level )
    {
        if ( level.IsArray ? !level.Items.MoveNext() : !level.Properties.MoveNext() )
        {
            level.NextIdx = int.MaxValue;
            return;
        }

        if ( level.IsArray )
        {
            level.Next = level.Items.Current;
        }
        else
        {
            level.NextProperty = level.Properties.Current;
            level.Next = level.NextProperty.Value;
        }

        level.NextIdx = JsonElementAccessor.GetIdx( level.Next );
    }

    private static JsonElement[] ReadItems( in JsonElement array )
    {
        var items = new JsonElement[array.GetArrayLength()];
        var index = 0;

        foreach ( var item in array.EnumerateArray() )
            items[index++] = item;

        return items;
    }

    private static bool SeekTable( ref Level level, int targetIdx )
    {
        var low = 0;
        var high = level.Table.Length - 1;

        while ( low <= high ) // ends with `high` at the last item that starts at or before the target
        {
            var middle = (low + high) >>> 1;

            if ( JsonElementAccessor.GetIdx( level.Table[middle] ) <= targetIdx )
                low = middle + 1;
            else
                high = middle - 1;
        }

        if ( high == level.Index )
            return false;

        level.Index = high;
        level.Child = high < 0 ? default : level.Table[high];
        level.ChildIdx = high < 0 ? -1 : JsonElementAccessor.GetIdx( level.Child );

        return true;
    }

    private void Grow()
    {
        var levels = _pooled ? ArrayPool<Level>.Shared.Rent( _levels.Length * 2 ) : new Level[_levels.Length * 2];
        _levels.AsSpan( 0, _count ).CopyTo( levels );

        Return( _levels, _count );
        _levels = levels;
    }

    private void Release( int count )
    {
        if ( count >= _count )
            return;

        _levels.AsSpan( count, _count - count ).Clear(); // don't hold on to documents
        _count = count;
    }

    private void Return( Level[] levels, int count )
    {
        if ( !_pooled )
            return;

        levels.AsSpan( 0, count ).Clear();
        ArrayPool<Level>.Shared.Return( levels );
    }

    public void Dispose()
    {
        if ( _levels != null )
            Return( _levels, _count );

        _levels = null;
        _count = 0;
        _path.Dispose();
    }
}
