using System.Text.Json.Nodes;
using Hyperbee.Json.Descriptors.Node.Functions;

namespace Hyperbee.Json.Descriptors.Node;

/// <summary>Describes how the library reads a <see cref="System.Text.Json.Nodes.JsonNode"/>.</summary>
public class NodeTypeDescriptor : ITypeDescriptor<JsonNode>
{
    /// <inheritdoc/>
    public IValueAccessor<JsonNode> ValueAccessor { get; } = new NodeValueAccessor();
    /// <inheritdoc/>
    public INodeActions<JsonNode> NodeActions { get; } = new NodeActions();
    /// <inheritdoc/>
    public FunctionRegistry Functions { get; } = new();

    /// <summary>Creates the descriptor, with the functions of RFC 9535.</summary>
    public NodeTypeDescriptor()
    {
        Functions.Register( CountNodeFunction.Name, () => new CountNodeFunction() );
        Functions.Register( LengthNodeFunction.Name, () => new LengthNodeFunction() );
        Functions.Register( MatchNodeFunction.Name, () => new MatchNodeFunction() );
        Functions.Register( SearchNodeFunction.Name, () => new SearchNodeFunction() );
        Functions.Register( ValueNodeFunction.Name, () => new ValueNodeFunction() );
    }
}
