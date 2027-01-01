using System.Text.Json;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Descriptors;

/// <summary>What the library does with the nodes of a document model.</summary>
/// <typeparam name="TNode">The node type, <see cref="System.Text.Json.JsonElement"/> or <see cref="System.Text.Json.Nodes.JsonNode"/>.</typeparam>
public interface INodeActions<TNode>
{
    /// <summary>Reads a node from JSON.</summary>
    /// <param name="reader">The reader, at the start of the value.</param>
    /// <param name="value">The node.</param>
    /// <returns>True when a node was read.</returns>
    bool TryParse( ref Utf8JsonReader reader, out TNode value );

    /// <summary>Finds the node that a path of names and indexes leads to.</summary>
    /// <param name="node">The node to start from.</param>
    /// <param name="segment">The first segment of the path.</param>
    /// <param name="value">The node that was found.</param>
    /// <returns>True when the node exists.</returns>
    public bool TryGetFromPointer( in TNode node, JsonSegment segment, out TNode value );

    /// <summary>Compares two nodes by value.</summary>
    /// <param name="left">The left node.</param>
    /// <param name="right">The right node.</param>
    /// <returns>True when the nodes are equal.</returns>
    public bool DeepEquals( TNode left, TNode right );

    /// <summary>Enumerates the children of a node, with their names or indexes.</summary>
    /// <param name="value">The node.</param>
    /// <param name="options">Which children to enumerate.</param>
    /// <returns>The children.</returns>
    public IEnumerable<(TNode Value, string Key)> GetChildrenWithName( in TNode value, ChildEnumerationOptions options );
    /// <summary>Enumerates the children of a node.</summary>
    /// <param name="value">The node.</param>
    /// <param name="options">Which children to enumerate.</param>
    /// <returns>The children.</returns>
    public IEnumerable<TNode> GetChildren( TNode value, ChildEnumerationOptions options );
}
