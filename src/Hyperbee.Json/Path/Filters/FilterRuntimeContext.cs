namespace Hyperbee.Json.Path.Filters;

public record FilterRuntimeContext<TNode>( TNode Current, TNode Root );
