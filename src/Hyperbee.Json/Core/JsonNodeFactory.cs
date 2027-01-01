using System.Text.Json;
using System.Text.Json.Nodes;

namespace Hyperbee.Json.Core;

/// <summary>
/// Converts a <see cref="JsonElement"/> to a <see cref="JsonNode"/>.
/// </summary>
public static class JsonNodeFactory
{
    /// <summary>
    /// Creates a node from an element, without parsing or serializing it again.
    /// </summary>
    /// <remarks>
    /// The node reads from the element until it is changed, so keep the <see cref="JsonDocument"/> of the element open
    /// for as long as you use the node.
    /// </remarks>
    /// <param name="element">The element to convert.</param>
    /// <returns>The node, or <see langword="null"/> when the element is a JSON null.</returns>
    public static JsonNode Create( in JsonElement element )
    {
        // use of Json*.Create results in a 20x performance increase.
        // the internal implementation of create, makes a JsonNode
        // that is backed by JsonElement.

        return element.ValueKind switch
        {
            JsonValueKind.Object => JsonObject.Create( element ),
            JsonValueKind.Array => JsonArray.Create( element ),
            _ => JsonValue.Create( element )
        };
    }
}
