using System.Text.Json;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Path;
using Hyperbee.Json.Pointer;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Descriptors.Element;

internal class ElementActions : INodeActions<JsonElement>, IChildReader<JsonElement>
{
    public bool TryParse( ref Utf8JsonReader reader, out JsonElement element )
    {
        try
        {
            if ( JsonDocument.TryParseValue( ref reader, out var document ) )
            {
                element = document.RootElement;
                return true;
            }
        }
        catch
        {
            // ignored: fall through
        }

        element = default;
        return false;
    }

    public bool TryGetFromPointer( in JsonElement node, JsonSegment segment, out JsonElement value ) =>
        SegmentPointer<JsonElement>.TryGetFromPointer( node, segment, out _, out value );

    public bool DeepEquals( JsonElement left, JsonElement right ) =>
        left.DeepEquals( right );

    public IEnumerable<JsonElement> GetChildren( JsonElement value, ChildEnumerationOptions options )
    {
        bool complexTypesOnly = options.HasFlag( ChildEnumerationOptions.ComplexTypesOnly );
        bool reverse = options.HasFlag( ChildEnumerationOptions.Reverse );

        // allocating is faster than using yield return and less memory intensive.
        // using a collection results in fewer overall allocations than calling
        // LINQ reverse, which internally allocates, and then discards, a new array.

        List<JsonElement> results;

        switch ( value.ValueKind )
        {
            case JsonValueKind.Array:
                {
                    results = new List<JsonElement>( value.GetArrayLength() );

                    // enumerate, because the JsonElement indexer walks the array from its start
                    foreach ( var child in value.EnumerateArray() )
                    {
                        if ( complexTypesOnly && child.ValueKind is not (JsonValueKind.Array or JsonValueKind.Object) )
                            continue;

                        results.Add( child );
                    }

                    return reverse ? results.EnumerateReverse() : results;
                }
            case JsonValueKind.Object:
                {
                    results = new List<JsonElement>( 8 );

                    foreach ( var child in value.EnumerateObject() )
                    {
                        if ( complexTypesOnly && child.Value.ValueKind is not (JsonValueKind.Array or JsonValueKind.Object) )
                            continue;

                        results.Add( child.Value );
                    }

                    return reverse ? results.EnumerateReverse() : results;
                }
        }

        return [];
    }

    public IEnumerable<(JsonElement Value, string Key)> GetChildrenWithName( in JsonElement value, ChildEnumerationOptions options )
    {
        bool complexTypesOnly = options.HasFlag( ChildEnumerationOptions.ComplexTypesOnly );
        bool reverse = options.HasFlag( ChildEnumerationOptions.Reverse );

        // allocating is faster than using yield return and less memory intensive.
        // using a collection results in fewer overall allocations than calling
        // LINQ reverse, which internally allocates, and then discards, a new array.

        List<(JsonElement, string)> results;

        switch ( value.ValueKind )
        {
            case JsonValueKind.Array:
                {
                    results = new List<(JsonElement, string)>( value.GetArrayLength() );
                    var index = -1;

                    // enumerate, because the JsonElement indexer walks the array from its start
                    foreach ( var child in value.EnumerateArray() )
                    {
                        index++;

                        if ( complexTypesOnly && child.ValueKind is not (JsonValueKind.Array or JsonValueKind.Object) )
                            continue;

                        results.Add( (child, IndexHelper.GetIndexString( index )) );
                    }

                    return reverse ? results.EnumerateReverse() : results;
                }
            case JsonValueKind.Object:
                {
                    results = new List<(JsonElement, string)>( 8 );

                    foreach ( var child in value.EnumerateObject() )
                    {
                        if ( complexTypesOnly && child.Value.ValueKind is not (JsonValueKind.Array or JsonValueKind.Object) )
                            continue;

                        results.Add( (child.Value, child.Name) );
                    }

                    return reverse ? results.EnumerateReverse() : results;
                }
        }

        return [];
    }

    public void PushChildren( ref NodeStack<JsonElement> stack, in JsonElement value, JsonSegment segment, NodeFlags flags, bool complexTypesOnly, bool keys )
    {
        var start = stack.Count;
        var parent = keys ? value : default;

        switch ( value.ValueKind )
        {
            // the number of children is known, so fill the stack from the last entry to the first

            case JsonValueKind.Array when !complexTypesOnly:
                {
                    var index = 0;
                    var children = stack.PushSpan( value.GetArrayLength() );

                    foreach ( var child in value.EnumerateArray() )
                    {
                        children[^(index + 1)] = new NodeArgs<JsonElement>( parent, child, keys ? IndexHelper.GetIndexString( index ) : null, segment, flags );
                        index++;
                    }

                    return;
                }

#if NET9_0_OR_GREATER
            case JsonValueKind.Object when !complexTypesOnly:
                {
                    var index = value.GetPropertyCount();
                    var children = stack.PushSpan( index );

                    foreach ( var property in value.EnumerateObject() )
                        children[--index] = new NodeArgs<JsonElement>( parent, property.Value, keys ? property.Name : null, segment, flags );

                    return;
                }
#endif

            // otherwise add them in document order, and reverse the ones that were added

            case JsonValueKind.Array:
                {
                    var index = 0;

                    // enumerate, because the JsonElement indexer walks the array from its start
                    foreach ( var child in value.EnumerateArray() )
                    {
                        if ( !complexTypesOnly || child.ValueKind is JsonValueKind.Array or JsonValueKind.Object )
                            stack.Push( parent, child, keys ? IndexHelper.GetIndexString( index ) : null, segment, flags );

                        index++;
                    }

                    break;
                }

            case JsonValueKind.Object:
                {
                    foreach ( var property in value.EnumerateObject() )
                    {
                        var child = property.Value;

                        if ( !complexTypesOnly || child.ValueKind is JsonValueKind.Array or JsonValueKind.Object )
                            stack.Push( parent, child, keys ? property.Name : null, segment, flags );
                    }

                    break;
                }
        }

        stack.GetSpan( start ).Reverse();
    }

    public void PushItems( ref NodeStack<JsonElement> stack, in JsonElement value, JsonSegment segment, int start, int step, int count, bool keys )
    {
        if ( count == 0 )
            return;

        var parent = keys ? value : default;

        if ( count == 1 )
        {
            stack.Push( parent, value[start], keys ? IndexHelper.GetIndexString( start ) : null, segment );
            return;
        }

        // enumerate once, because the JsonElement indexer walks the array from its start

        var items = stack.PushSpan( count );
        var last = start + step * (count - 1);
        var (next, stride) = (Math.Min( start, last ), Math.Abs( step ));
        var index = 0;

        foreach ( var child in value.EnumerateArray() )
        {
            if ( index == next )
            {
                items[(index - start) / step] = new NodeArgs<JsonElement>( parent, child, keys ? IndexHelper.GetIndexString( index ) : null, segment, NodeFlags.Default );

                if ( --count == 0 )
                    break;

                next += stride;
            }

            index++;
        }
    }
}
