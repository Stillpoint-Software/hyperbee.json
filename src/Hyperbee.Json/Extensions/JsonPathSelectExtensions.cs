using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Core;
using Hyperbee.Json.Path;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Extensions;

/// <summary>
/// Extension methods that select values with a JSONPath query
/// (<see href="https://www.rfc-editor.org/rfc/rfc9535.html">RFC 9535</see>).
/// </summary>
/// <remarks>
/// A query is parsed once and then reused. Matches are found as they are read, so taking only the first match doesn't
/// search the rest of the document.
/// </remarks>
public static class JsonPathSelectExtensions
{
    /// <summary>
    /// Selects the nodes that match a query.
    /// </summary>
    /// <param name="node">The node that <c>$</c> stands for.</param>
    /// <param name="query">The JSONPath query.</param>
    /// <returns>The matches. A JSON null is returned as <see langword="null"/>.</returns>
    /// <exception cref="NotSupportedException">The query is not valid.</exception>
    public static IEnumerable<JsonNode> Select( this JsonNode node, string query )
    {
        return JsonPath<JsonNode>.Select( node, query );
    }

    /// <summary>
    /// Selects the elements that match a query.
    /// </summary>
    /// <param name="element">The element that <c>$</c> stands for.</param>
    /// <param name="query">The JSONPath query.</param>
    /// <returns>The matches.</returns>
    /// <exception cref="NotSupportedException">The query is not valid.</exception>
    public static IEnumerable<JsonElement> Select( this JsonElement element, string query )
    {
        return JsonPath<JsonElement>.Select( element, query );
    }

    /// <summary>
    /// Selects the elements of a document that match a query.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="query">The JSONPath query.</param>
    /// <returns>The matches.</returns>
    /// <exception cref="NotSupportedException">The query is not valid.</exception>
    public static IEnumerable<JsonElement> Select( this JsonDocument document, string query )
    {
        return JsonPath<JsonElement>.Select( document.RootElement, query );
    }

    /// <summary>
    /// Selects the elements of a document that match a query, with the location of each.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="query">The JSONPath query.</param>
    /// <returns>The matches, and their normalized paths, such as <c>$['store']['book'][0]</c>.</returns>
    /// <exception cref="NotSupportedException">The query is not valid.</exception>
    public static IEnumerable<(JsonElement Node, string Path)> SelectPath( this JsonDocument document, string query )
    {
        return document.RootElement.SelectPath( query );
    }

    /// <summary>
    /// Selects the elements that match a query, with the location of each.
    /// </summary>
    /// <param name="element">The element that <c>$</c> stands for.</param>
    /// <param name="query">The JSONPath query.</param>
    /// <returns>The matches, and their normalized paths, such as <c>$['store']['book'][0]</c>.</returns>
    /// <exception cref="NotSupportedException">The query is not valid.</exception>
    public static IEnumerable<(JsonElement Node, string Path)> SelectPath( this JsonElement element, string query )
    {
        return Enumerate( element, JsonPath<JsonElement>.Select( element, query ) ); // finds errors in the query now

        static IEnumerable<(JsonElement, string)> Enumerate( JsonElement root, IEnumerable<JsonElement> matches )
        {
            using var locator = new JsonElementLocator( root, pooled: true );

            foreach ( var match in matches )
                yield return (match, locator.GetPath( match ));
        }
    }

    /// <summary>
    /// Selects the nodes that match a query, with the location of each.
    /// </summary>
    /// <param name="node">The node that <c>$</c> stands for.</param>
    /// <param name="query">The JSONPath query.</param>
    /// <returns>
    /// The matches, and their normalized paths, such as <c>$['store']['book'][0]</c>. A JSON null is returned as
    /// <see langword="null"/>, with its path.
    /// </returns>
    /// <exception cref="NotSupportedException">The query is not valid.</exception>
    public static IEnumerable<(JsonNode Node, string Path)> SelectPath( this JsonNode node, string query )
    {
        return Enumerate( node, JsonPath<JsonNode>.GetQuery( query ) ); // finds errors in the query now

        static IEnumerable<(JsonNode, string)> Enumerate( JsonNode root, JsonQuery query )
        {
            using var tracker = new NodePathTracker( root );

            foreach ( var match in JsonPath<JsonNode>.SelectInternal( root, root, query, tracker.Visit ) )
                yield return (match, tracker.Path);
        }
    }
}
