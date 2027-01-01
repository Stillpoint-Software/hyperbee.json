using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Pointer;

namespace Hyperbee.Json.Extensions;

/// <summary>
/// Finds one value in a document by its location in JSONPath notation, such as <c>$.store.book[0]</c>.
/// </summary>
/// <remarks>
/// The path must identify one location. Selectors that can match several values, such as <c>*</c>, <c>..</c> and
/// <c>[0,1]</c>, are not supported.
/// </remarks>
public static class JsonPathPointerExtensions
{
    /// <summary>
    /// Finds the value, and returns an element with a <see cref="JsonElement.ValueKind"/> of
    /// <see cref="JsonValueKind.Undefined"/> when the location does not exist.
    /// </summary>
    /// <param name="element">The element to search.</param>
    /// <param name="path">The path, such as <c>$.store.book[0]</c>.</param>
    /// <exception cref="NotSupportedException">The path is not valid, or can match several values.</exception>
    public static JsonElement FromJsonPathPointer( this JsonElement element, string path ) =>
        JsonPathPointer<JsonElement>.FromPointer( element, Text( path ) );

    /// <summary>
    /// Finds the value, and returns an element with a <see cref="JsonElement.ValueKind"/> of
    /// <see cref="JsonValueKind.Undefined"/> when the location does not exist.
    /// </summary>
    /// <param name="document">The document to search.</param>
    /// <param name="path">The path, such as <c>$.store.book[0]</c>.</param>
    /// <exception cref="NotSupportedException">The path is not valid, or can match several values.</exception>
    public static JsonElement FromJsonPathPointer( this JsonDocument document, string path ) =>
        JsonPathPointer<JsonElement>.FromPointer( document.RootElement, Text( path ) );

    /// <summary>
    /// Finds the value, and returns null when the location does not exist.
    /// </summary>
    /// <param name="node">The node to search.</param>
    /// <param name="path">The path, such as <c>$.store.book[0]</c>.</param>
    /// <exception cref="NotSupportedException">The path is not valid, or can match several values.</exception>
    public static JsonNode FromJsonPathPointer( this JsonNode node, string path ) =>
        JsonPathPointer<JsonNode>.FromPointer( node, Text( path ) );

    /// <summary>
    /// Finds the value, and returns false when the location does not exist, or the path is not valid or can match
    /// several values.
    /// </summary>
    /// <param name="element">The element to search.</param>
    /// <param name="path">The path, such as <c>$.store.book[0]</c>.</param>
    /// <param name="value">The value that was found.</param>
    public static bool TryGetFromJsonPathPointer( this JsonElement element, string path, out JsonElement value ) =>
        JsonPathPointer<JsonElement>.TryGetFromPointer( element, Text( path ), out value );

    /// <summary>
    /// Finds the value, and returns false when the location does not exist, or the path is not valid or can match
    /// several values.
    /// </summary>
    /// <param name="document">The document to search.</param>
    /// <param name="path">The path, such as <c>$.store.book[0]</c>.</param>
    /// <param name="value">The value that was found.</param>
    public static bool TryGetFromJsonPathPointer( this JsonDocument document, string path, out JsonElement value ) =>
        JsonPathPointer<JsonElement>.TryGetFromPointer( document.RootElement, Text( path ), out value );

    /// <summary>
    /// Finds the value, and returns false when the location does not exist, or the path is not valid or can match
    /// several values.
    /// </summary>
    /// <param name="node">The node to search.</param>
    /// <param name="path">The path, such as <c>$.store.book[0]</c>.</param>
    /// <param name="value">The value, which is null when the document holds a JSON null there.</param>
    public static bool TryGetFromJsonPathPointer( this JsonNode node, string path, out JsonNode value ) =>
        JsonPathPointer<JsonNode>.TryGetFromPointer( node, Text( path ), out value );

    // A null string would become an empty span, and then be reported as a path that is not valid

    private static ReadOnlySpan<char> Text( string path )
    {
        Internal.ThrowIf.Null( path );
        return path.AsSpan();
    }
}
