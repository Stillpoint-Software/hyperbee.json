using System.Text.Json.Nodes;
using Hyperbee.Json.Internal;
using Hyperbee.Json.Path;

namespace Hyperbee.Json.Extensions;

/// <summary>
/// Extension methods for <see cref="JsonNode"/>.
/// </summary>
public static class JsonNodeExtensions
{
    /// <summary>
    /// Gets the location of a node in its document, as an
    /// <see href="https://www.rfc-editor.org/rfc/rfc9535.html#section-2.7">RFC 9535 normalized path</see>
    /// such as <c>$['store']['book'][0]</c>.
    /// </summary>
    /// <remarks>
    /// Every node has exactly one normalized path, so the paths can be compared as text. <see cref="JsonNode.GetPath"/>
    /// uses another notation.
    /// </remarks>
    /// <param name="node">The node.</param>
    public static string GetNormalizedPath( this JsonNode node )
    {
        ThrowIf.Null( node );
        return NodePathTracker.GetPath( node );
    }
}
