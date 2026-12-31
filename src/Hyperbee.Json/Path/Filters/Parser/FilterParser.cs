using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Path.Filters.Parser;

public abstract class FilterParser
{
    public const char EndLine = '\0'; // use null instead of newline
    public const char ArgClose = ')';
    public const char ArgComma = ',';
}

public class FilterParser<TNode> : FilterParser
{
    private static readonly ITypeDescriptor<TNode> Descriptor = JsonTypeDescriptorRegistry.GetDescriptor<TNode>();

    public static Func<FilterRuntimeContext<TNode>, bool> Compile( ReadOnlySpan<char> filter )
    {
        var node = Parse( filter );
        return context => node.Test( context.Current, context.Root );
    }

    internal static FilterNode<TNode> Parse( ReadOnlySpan<char> filter ) =>
        FilterBinder<TNode>.Bind( Rfc9535QueryParser.ParseFilter( filter, Descriptor.Functions ) );
}
