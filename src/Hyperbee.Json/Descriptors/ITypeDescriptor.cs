using Hyperbee.Json.Path.Filters.Parser;

namespace Hyperbee.Json.Descriptors;

/// <summary>Describes a document model.</summary>
public interface ITypeDescriptor
{
    /// <summary>The functions that filters can call.</summary>
    public FunctionRegistry Functions { get; }
}

/// <summary>Describes how the library reads a document model.</summary>
/// <typeparam name="TNode">The node type, <see cref="System.Text.Json.JsonElement"/> or <see cref="System.Text.Json.Nodes.JsonNode"/>.</typeparam>
public interface ITypeDescriptor<TNode> : ITypeDescriptor
{
    /// <summary>Reads nodes.</summary>
    public IValueAccessor<TNode> ValueAccessor { get; }

    /// <summary>Works with nodes.</summary>
    public INodeActions<TNode> NodeActions { get; }

    /// <summary>Deconstructs the descriptor.</summary>
    /// <param name="valueAccessor">Reads nodes.</param>
    /// <param name="nodeActions">Works with nodes.</param>
    public void Deconstruct( out IValueAccessor<TNode> valueAccessor, out INodeActions<TNode> nodeActions )
    {
        valueAccessor = ValueAccessor;
        nodeActions = NodeActions;
    }
}
