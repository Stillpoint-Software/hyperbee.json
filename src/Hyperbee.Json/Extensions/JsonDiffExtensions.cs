using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

namespace Hyperbee.Json.Extensions;

/// <summary>
/// Extension methods that compare two JSON documents with <see cref="JsonDiff{TNode}"/>.
/// </summary>
public static class JsonDiffExtensions
{
    /// <summary>
    /// Returns the JSON Patch operations that turn this node into another.
    /// </summary>
    /// <param name="source">The node to start from. Null is the JSON value <c>null</c>.</param>
    /// <param name="target">The node to end with. Null is the JSON value <c>null</c>.</param>
    /// <returns>The operations, in the order to apply them. It is empty when the nodes are equal.</returns>
    /// <example>
    /// <code>
    /// var patch = new JsonPatch( source.Diff( target ).ToArray() );
    /// patch.Apply( source );
    /// </code>
    /// </example>
    public static IEnumerable<PatchOperation> Diff( this JsonNode source, JsonNode target )
    {
        return JsonDiff<JsonNode>.Diff( source, target );
    }

    /// <summary>
    /// Returns the JSON Patch operations that turn this element into another.
    /// </summary>
    /// <param name="source">The element to start from.</param>
    /// <param name="target">The element to end with.</param>
    /// <returns>The operations, in the order to apply them. It is empty when the elements are equal. The values are
    /// elements of <paramref name="target"/>, so use them before its document is disposed.</returns>
    public static IEnumerable<PatchOperation> Diff( this JsonElement source, JsonElement target )
    {
        return JsonDiff<JsonElement>.Diff( source, target );
    }

    /// <summary>
    /// Returns the JSON Patch operations that turn this document into another.
    /// </summary>
    /// <param name="source">The document to start from.</param>
    /// <param name="target">The document to end with.</param>
    /// <returns>The operations, in the order to apply them. It is empty when the documents are equal. The values are
    /// elements of <paramref name="target"/>, so use them before it is disposed.</returns>
    public static IEnumerable<PatchOperation> Diff( this JsonDocument source, JsonDocument target )
    {
        return JsonDiff<JsonElement>.Diff( source.RootElement, target.RootElement );
    }
}
