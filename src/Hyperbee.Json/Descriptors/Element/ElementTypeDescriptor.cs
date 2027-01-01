using System.Text.Json;
using Hyperbee.Json.Descriptors.Element.Functions;

namespace Hyperbee.Json.Descriptors.Element;

/// <summary>Describes how the library reads a <see cref="System.Text.Json.JsonElement"/>.</summary>
public class ElementTypeDescriptor : ITypeDescriptor<JsonElement>
{
    /// <inheritdoc/>
    public IValueAccessor<JsonElement> ValueAccessor { get; } = new ElementValueAccessor();
    /// <inheritdoc/>
    public INodeActions<JsonElement> NodeActions { get; } = new ElementActions();

    /// <inheritdoc/>
    public FunctionRegistry Functions { get; } = new();

    /// <summary>Creates the descriptor, with the functions of RFC 9535.</summary>
    public ElementTypeDescriptor()
    {
        Functions.Register( CountElementFunction.Name, () => new CountElementFunction() );
        Functions.Register( LengthElementFunction.Name, () => new LengthElementFunction() );
        Functions.Register( MatchElementFunction.Name, () => new MatchElementFunction() );
        Functions.Register( SearchElementFunction.Name, () => new SearchElementFunction() );
        Functions.Register( ValueElementFunction.Name, () => new ValueElementFunction() );
    }

}
