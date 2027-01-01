namespace Hyperbee.Json.Path.Filters;

/// <summary>The nodes that a filter reads.</summary>
/// <typeparam name="TNode">The node type, <see cref="System.Text.Json.JsonElement"/> or <see cref="System.Text.Json.Nodes.JsonNode"/>.</typeparam>
/// <param name="Current">The node under test, <c>@</c>.</param>
/// <param name="Root">The root of the document, <c>$</c>.</param>
public record FilterRuntimeContext<TNode>( TNode Current, TNode Root );
