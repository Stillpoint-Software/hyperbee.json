using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Hyperbee.Json.Core;

// Compares nodes by content, with the same rules as JsonElementEquality. System.Text.Json 8, which the
// netstandard2.1 build uses, compares the text of numbers, so 1 and 1.0 are different to it.

internal static class JsonNodeEquality
{
    public static bool DeepEquals( JsonNode left, JsonNode right )
    {
#if !NETSTANDARD
        try
        {
            return JsonNode.DeepEquals( left, right );
        }
        catch ( ArgumentOutOfRangeException )
        {
            // .NET can't compare a number with a very large exponent, such as 1e9999999999
        }
#endif
        return PortableDeepEquals( left, right );
    }

    // Uses only what System.Text.Json 8 has

    internal static bool PortableDeepEquals( JsonNode left, JsonNode right )
    {
        if ( ReferenceEquals( left, right ) )
            return true;

        if ( left is null || right is null )
            return false;

        switch ( left )
        {
            case JsonObject leftObject when right is JsonObject rightObject:
                RuntimeHelpers.EnsureSufficientExecutionStack();
                return ObjectEquals( leftObject, rightObject );

            case JsonArray leftArray when right is JsonArray rightArray:
                RuntimeHelpers.EnsureSufficientExecutionStack();
                return ArrayEquals( leftArray, rightArray );

            case JsonValue leftValue when right is JsonValue rightValue
                && leftValue.TryGetValue<string>( out var leftText )
                && rightValue.TryGetValue<string>( out var rightText ):
                return leftText == rightText;
        }

        // A value that was made in code has no element, and can even be a whole .NET object

        return left.GetValueKind() == right.GetValueKind()
            && JsonElementEquality.PortableDeepEquals( GetElement( left ), GetElement( right ) );
    }

    private static bool ObjectEquals( JsonObject left, JsonObject right )
    {
        if ( left.Count != right.Count )
            return false;

        foreach ( var (name, value) in left )
        {
            if ( !right.TryGetPropertyValue( name, out var other ) || !PortableDeepEquals( value, other ) )
                return false;
        }

        return true;
    }

    private static bool ArrayEquals( JsonArray left, JsonArray right )
    {
        if ( left.Count != right.Count )
            return false;

        for ( var i = 0; i < left.Count; i++ )
        {
            if ( !PortableDeepEquals( left[i], right[i] ) )
                return false;
        }

        return true;
    }

    private static JsonElement GetElement( JsonNode node )
    {
        if ( node is JsonValue value && value.TryGetValue<JsonElement>( out var element ) )
            return element;

        using var document = JsonDocument.Parse( node.ToJsonString() );
        return document.RootElement.Clone();
    }
}
