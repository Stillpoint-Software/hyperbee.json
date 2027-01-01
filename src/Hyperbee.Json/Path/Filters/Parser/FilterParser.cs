using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Path.Filters.Parser;

/// <summary>Compiles JSONPath filters.</summary>
/// <typeparam name="TNode">The node type, <see cref="System.Text.Json.JsonElement"/> or <see cref="System.Text.Json.Nodes.JsonNode"/>.</typeparam>
public class FilterParser<TNode>
{
    private static readonly ITypeDescriptor<TNode> Descriptor = JsonTypeDescriptorRegistry.GetDescriptor<TNode>();

    /// <summary>Compiles a filter, such as <c>@.price &lt; 10</c>. Keep the result when the filter is used again.</summary>
    /// <param name="filter">The filter, without the leading <c>?</c>.</param>
    /// <returns>A function that tests one node.</returns>
    public static Func<FilterRuntimeContext<TNode>, bool> Compile( ReadOnlySpan<char> filter )
    {
        var node = Parse( filter );
        return context => node.Test( context.Current, context.Root );
    }

    internal static FilterNode<TNode> Parse( ReadOnlySpan<char> filter ) =>
        FilterBinder<TNode>.Bind( Rfc9535QueryParser.ParseFilter( filter, Descriptor.Functions ) );
}
