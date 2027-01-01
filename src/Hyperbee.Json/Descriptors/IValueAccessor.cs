namespace Hyperbee.Json.Descriptors;

/// <summary>Reads the nodes of a document model.</summary>
/// <typeparam name="TNode">The node type, <see cref="System.Text.Json.JsonElement"/> or <see cref="System.Text.Json.Nodes.JsonNode"/>.</typeparam>
public interface IValueAccessor<TNode>
{
    /// <summary>Returns the kind of a node.</summary>
    /// <param name="value">The node.</param>
    /// <returns>The kind.</returns>
    NodeKind GetNodeKind( in TNode value );

    /// <summary>Enumerates the members of an object.</summary>
    /// <param name="value">The object.</param>
    /// <param name="excludeValues">True to return only objects and arrays.</param>
    /// <returns>The values and their names. Nothing when the node is not an object.</returns>
    IEnumerable<(TNode, string)> EnumerateObject( in TNode value, bool excludeValues = false );
    /// <summary>Enumerates the items of an array.</summary>
    /// <param name="value">The array.</param>
    /// <param name="excludeValues">True to return only objects and arrays.</param>
    /// <returns>The items. Nothing when the node is not an array.</returns>
    IEnumerable<TNode> EnumerateArray( in TNode value, bool excludeValues = false );

    /// <summary>Returns the length of an array.</summary>
    /// <param name="value">The array.</param>
    /// <returns>The number of items.</returns>
    int GetArrayLength( in TNode value );
    /// <summary>Returns an item of an array.</summary>
    /// <param name="value">The array.</param>
    /// <param name="index">The index of the item. A negative index counts from the end.</param>
    /// <returns>The item.</returns>
    TNode IndexAt( in TNode value, int index );
    /// <summary>Finds an item of an array.</summary>
    /// <param name="value">The array.</param>
    /// <param name="index">The index of the item. A negative index counts from the end.</param>
    /// <param name="item">The item.</param>
    /// <returns>True when the item exists.</returns>
    bool TryGetIndexAt( in TNode value, int index, out TNode item );
    /// <summary>Finds a member of an object.</summary>
    /// <param name="value">The object.</param>
    /// <param name="propertyName">The name of the member.</param>
    /// <param name="propertyValue">The value of the member.</param>
    /// <returns>True when the member exists.</returns>
    bool TryGetProperty( in TNode value, string propertyName, out TNode propertyValue );
    /// <summary>Reads a string, a number, a boolean or null.</summary>
    /// <param name="node">The node.</param>
    /// <param name="value">The value.</param>
    /// <returns>True when the node has such a value.</returns>
    bool TryGetValue( TNode node, out IConvertible value );
}
