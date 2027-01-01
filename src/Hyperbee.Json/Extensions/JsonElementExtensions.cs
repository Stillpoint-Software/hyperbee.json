using System.Text.Json;
using Hyperbee.Json.Core;

namespace Hyperbee.Json.Extensions;

/// <summary>
/// Extension methods for <see cref="JsonElement"/>.
/// </summary>
public static class JsonElementExtensions
{
    /// <summary>
    /// Returns whether two elements have the same content.
    /// </summary>
    /// <remarks>
    /// Numbers are compared by value at full precision, so <c>1</c> equals <c>1.0</c>. The order of the members of an
    /// object doesn't matter, and the order of the items of an array does.
    /// </remarks>
    /// <param name="element1">The first element.</param>
    /// <param name="element2">The second element.</param>
    /// <param name="options">Not used. Both elements are already parsed.</param>
    public static bool DeepEquals( this JsonElement element1, JsonElement element2, JsonDocumentOptions options = default ) =>
        JsonElementEquality.DeepEquals( element1, element2 );
}
