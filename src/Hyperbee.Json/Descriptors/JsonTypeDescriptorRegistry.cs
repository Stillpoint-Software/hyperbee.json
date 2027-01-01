using Hyperbee.Json.Descriptors.Element;
using Hyperbee.Json.Descriptors.Node;

namespace Hyperbee.Json.Descriptors;

/// <summary>The document models that the library can query. <see cref="System.Text.Json.JsonElement"/> and <see cref="System.Text.Json.Nodes.JsonNode"/> are registered.</summary>
public class JsonTypeDescriptorRegistry
{
    private static readonly Dictionary<Type, ITypeDescriptor> Descriptors = [];

    static JsonTypeDescriptorRegistry()
    {
        Register( new ElementTypeDescriptor() );
        Register( new NodeTypeDescriptor() );
    }

    /// <summary>Adds a document model, or replaces the one for the same node type. Register it at startup.</summary>
    /// <typeparam name="TNode">The node type.</typeparam>
    /// <param name="descriptor">Describes the document model.</param>
    public static void Register<TNode>( ITypeDescriptor<TNode> descriptor )
    {
        Descriptors[typeof( TNode )] = descriptor;
    }

    /// <summary>Returns the descriptor for a node type.</summary>
    /// <typeparam name="TNode">The node type.</typeparam>
    /// <returns>The descriptor.</returns>
    /// <exception cref="InvalidOperationException">The node type is not registered.</exception>
    public static ITypeDescriptor<TNode> GetDescriptor<TNode>()
    {
        if ( Descriptors.TryGetValue( typeof( TNode ), out var descriptor ) )
        {
            return descriptor as ITypeDescriptor<TNode>;
        }

        throw new InvalidOperationException( $"No JSON descriptors registered for type {typeof( TNode )}." );
    }
}
