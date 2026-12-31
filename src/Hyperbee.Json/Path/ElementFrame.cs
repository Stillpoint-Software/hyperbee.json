using System.Buffers;
using System.Text.Json;
using Hyperbee.Json.Path.Filters;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Path;

// A JsonElement whose children are read one at a time, in document order, and not copied to the node stack.
// This is safe because a JsonElement can't change while it is read. A JsonNode can.

internal struct ElementFrame
{
    private JsonElement.ArrayEnumerator _items;
    private JsonElement.ObjectEnumerator _properties;
    private bool _isArray;
    private bool _complexTypesOnly;
    private int _stackCount; // the frame is next when the node stack is back at this count
    private JsonSegment _segment;
    private FilterNode<JsonElement> _filter;

    public static void Push( ref ElementFrame[] frames, ref int count, in JsonElement node, JsonSegment segment, FilterNode<JsonElement> filter, bool complexTypesOnly, int stackCount )
    {
        if ( frames == null )
            frames = ArrayPool<ElementFrame>.Shared.Rent( 16 );
        else if ( count == frames.Length )
            Grow( ref frames );

        ref var frame = ref frames[count++];

        frame._isArray = node.ValueKind == JsonValueKind.Array;

        if ( frame._isArray )
            frame._items = node.EnumerateArray();
        else
            frame._properties = node.EnumerateObject();

        frame._complexTypesOnly = complexTypesOnly;
        frame._stackCount = stackCount;
        frame._segment = segment;
        frame._filter = filter;
    }

    // Gets the next child, if a frame is next

    public static bool TryRead( ElementFrame[] frames, ref int count, int stackCount, in JsonElement root, out JsonElement child, out JsonSegment segment )
    {
        while ( count > 0 )
        {
            ref var frame = ref frames[count - 1];

            if ( frame._stackCount != stackCount )
                break;

            while ( frame.MoveNext( out child ) )
            {
                if ( frame._filter != null && !frame._filter.IsMatch( child, root ) )
                    continue;

                segment = frame._segment;
                return true;
            }

            frame = default; // don't hold on to documents
            count--;
        }

        child = default;
        segment = null;
        return false;
    }

    public static void Return( ref ElementFrame[] frames, ref int count )
    {
        if ( frames == null )
            return;

        frames.AsSpan( 0, count ).Clear();
        ArrayPool<ElementFrame>.Shared.Return( frames );
        frames = null;
        count = 0;
    }

    private static void Grow( ref ElementFrame[] frames )
    {
        var array = ArrayPool<ElementFrame>.Shared.Rent( frames.Length * 2 );
        frames.CopyTo( array, 0 );

        var count = frames.Length;
        Return( ref frames, ref count );
        frames = array;
    }

    private bool MoveNext( out JsonElement child )
    {
        while ( _isArray ? _items.MoveNext() : _properties.MoveNext() )
        {
            child = _isArray ? _items.Current : _properties.Current.Value;

            if ( !_complexTypesOnly || child.ValueKind is JsonValueKind.Array or JsonValueKind.Object )
                return true;
        }

        child = default;
        return false;
    }
}
