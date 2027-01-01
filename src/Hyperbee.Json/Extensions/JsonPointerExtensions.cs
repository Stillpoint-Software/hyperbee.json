using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Pointer;

namespace Hyperbee.Json.Extensions;

/// <summary>
/// Finds one value in a document by its JSON Pointer (RFC 6901).
/// </summary>
public static class JsonPointerExtensions
{
    /// <summary>
    /// Finds the value, and returns an element with a <see cref="JsonElement.ValueKind"/> of
    /// <see cref="JsonValueKind.Undefined"/> when the location does not exist.
    /// </summary>
    /// <param name="element">The element to search.</param>
    /// <param name="pointer">The pointer, such as <c>/store/book/0</c>.</param>
    /// <exception cref="ArgumentException">The text is not a valid pointer.</exception>
    public static JsonElement FromJsonPointer( this JsonElement element, string pointer ) =>
        JsonPointer<JsonElement>.FromPointer( element, Text( pointer ) );

    /// <inheritdoc cref="FromJsonPointer(JsonElement,string)" />
    public static JsonElement FromJsonPointer( this JsonElement element, JsonPointer pointer ) =>
        JsonPointer<JsonElement>.FromPointer( element, pointer );

    /// <summary>
    /// Finds the value, and returns an element with a <see cref="JsonElement.ValueKind"/> of
    /// <see cref="JsonValueKind.Undefined"/> when the location does not exist.
    /// </summary>
    /// <param name="document">The document to search.</param>
    /// <param name="pointer">The pointer, such as <c>/store/book/0</c>.</param>
    /// <exception cref="ArgumentException">The text is not a valid pointer.</exception>
    public static JsonElement FromJsonPointer( this JsonDocument document, string pointer ) =>
        JsonPointer<JsonElement>.FromPointer( document.RootElement, Text( pointer ) );

    /// <inheritdoc cref="FromJsonPointer(JsonDocument,string)" />
    public static JsonElement FromJsonPointer( this JsonDocument document, JsonPointer pointer ) =>
        JsonPointer<JsonElement>.FromPointer( document.RootElement, pointer );

    /// <summary>
    /// Finds the value, and returns null when the location does not exist.
    /// </summary>
    /// <param name="node">The node to search.</param>
    /// <param name="pointer">The pointer, such as <c>/store/book/0</c>.</param>
    /// <exception cref="ArgumentException">The text is not a valid pointer.</exception>
    public static JsonNode FromJsonPointer( this JsonNode node, string pointer ) =>
        JsonPointer<JsonNode>.FromPointer( node, Text( pointer ) );

    /// <inheritdoc cref="FromJsonPointer(JsonNode,string)" />
    public static JsonNode FromJsonPointer( this JsonNode node, JsonPointer pointer ) =>
        JsonPointer<JsonNode>.FromPointer( node, pointer );

    /// <summary>
    /// Finds the value, and returns false when the location does not exist or the text is not a valid pointer.
    /// </summary>
    /// <param name="element">The element to search.</param>
    /// <param name="pointer">The pointer, such as <c>/store/book/0</c>.</param>
    /// <param name="value">The value that was found.</param>
    public static bool TryGetFromJsonPointer( this JsonElement element, string pointer, out JsonElement value ) =>
        JsonPointer<JsonElement>.TryGetFromPointer( element, Text( pointer ), out value );

    /// <inheritdoc cref="TryGetFromJsonPointer(JsonElement,string,out JsonElement)" />
    public static bool TryGetFromJsonPointer( this JsonElement element, JsonPointer pointer, out JsonElement value ) =>
        JsonPointer<JsonElement>.TryGetFromPointer( element, pointer, out value );

    /// <summary>
    /// Finds the value, and returns false when the location does not exist or the text is not a valid pointer.
    /// </summary>
    /// <param name="document">The document to search.</param>
    /// <param name="pointer">The pointer, such as <c>/store/book/0</c>.</param>
    /// <param name="value">The value that was found.</param>
    public static bool TryGetFromJsonPointer( this JsonDocument document, string pointer, out JsonElement value ) =>
        JsonPointer<JsonElement>.TryGetFromPointer( document.RootElement, Text( pointer ), out value );

    /// <inheritdoc cref="TryGetFromJsonPointer(JsonDocument,string,out JsonElement)" />
    public static bool TryGetFromJsonPointer( this JsonDocument document, JsonPointer pointer, out JsonElement value ) =>
        JsonPointer<JsonElement>.TryGetFromPointer( document.RootElement, pointer, out value );

    /// <summary>
    /// Finds the value, and returns false when the location does not exist or the text is not a valid pointer.
    /// </summary>
    /// <param name="node">The node to search.</param>
    /// <param name="pointer">The pointer, such as <c>/store/book/0</c>.</param>
    /// <param name="value">The value, which is null when the document holds a JSON null there.</param>
    public static bool TryGetFromJsonPointer( this JsonNode node, string pointer, out JsonNode value ) =>
        JsonPointer<JsonNode>.TryGetFromPointer( node, Text( pointer ), out value );

    /// <inheritdoc cref="TryGetFromJsonPointer(JsonNode,string,out JsonNode)" />
    public static bool TryGetFromJsonPointer( this JsonNode node, JsonPointer pointer, out JsonNode value ) =>
        JsonPointer<JsonNode>.TryGetFromPointer( node, pointer, out value );

    // A null string would become an empty span, which is the pointer of the whole document

    private static ReadOnlySpan<char> Text( string pointer )
    {
        Internal.ThrowIf.Null( pointer );
        return pointer.AsSpan();
    }
}
