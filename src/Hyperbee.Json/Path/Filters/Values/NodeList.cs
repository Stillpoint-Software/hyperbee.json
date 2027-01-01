using System.Collections;

namespace Hyperbee.Json.Path.Filters.Values;

/// <summary>The nodes that a query in a filter selects.</summary>
/// <typeparam name="TNode">The node type, <see cref="System.Text.Json.JsonElement"/> or <see cref="System.Text.Json.Nodes.JsonNode"/>.</typeparam>
/// <param name="value">The nodes.</param>
/// <param name="isNormalized">True when the query selects at most one node.</param>
public readonly struct NodeList<TNode>( IEnumerable<TNode> value, bool isNormalized ) : IValueType, IEnumerable<TNode>
{
    /// <summary>True when the query selects at most one node.</summary>
    public bool IsNormalized => isNormalized;
    /// <inheritdoc/>
    public ValueKind ValueKind => ValueKind.NodeList;

    /// <summary>The nodes.</summary>
    public IEnumerable<TNode> Value { get; } = value;

    /// <summary>Enumerates the nodes.</summary>
    /// <returns>The enumerator.</returns>
    public IEnumerator<TNode> GetEnumerator() => Value.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
