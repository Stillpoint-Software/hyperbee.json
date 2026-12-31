using System.Collections.Concurrent;
using Hyperbee.Json.Path.Filters.Parser;

namespace Hyperbee.Json.Path.Filters;

public record FilterRuntimeContext<TNode>( TNode Current, TNode Root );

public sealed class FilterRuntime<TNode> : IFilterRuntime<TNode>
{
    private static readonly ConcurrentDictionary<string, FilterNode<TNode>> Filters = new();

    public bool Evaluate( string filter, TNode current, TNode root ) =>
        Filters.GetOrAdd( filter, static key => FilterParser<TNode>.Parse( key ) ).IsMatch( current, root );
}
