using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Hyperbee.Json.Internal;
using Hyperbee.Json.Path;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Extensions;

/// <summary>
/// Extension methods that change every value of a <see cref="JsonNode"/> that matches a JSONPath query.
/// </summary>
/// <remarks>
/// All matches are found before the first change, so a change can't affect what the query matches. A query that matches
/// a value more than once changes it once.
/// </remarks>
public static class JsonPathEditExtensions
{
    private const int MaxSingleRemovals = 16; // from one array

    /// <summary>
    /// Removes every match from its object or array.
    /// </summary>
    /// <example>
    /// <code>
    /// node.RemoveMatches( "$..password" );
    /// </code>
    /// </example>
    /// <param name="node">The node that <c>$</c> stands for. It is changed in place.</param>
    /// <param name="query">The JSONPath query.</param>
    /// <returns>The number of values that were removed.</returns>
    /// <exception cref="NotSupportedException">The query is not valid.</exception>
    /// <exception cref="InvalidOperationException">The query selects the root, which can't be removed.</exception>
    public static int RemoveMatches( this JsonNode node, string query )
    {
        var matches = FindMatches( node, query );
        var items = 0;

        for ( var i = 0; i < matches.Count; i++ )
        {
            var match = matches[i];

            if ( match.Parent is JsonObject parent )
                parent.Remove( match.Name );
            else
                matches[items++] = match;
        }

        RemoveItems( matches, items );
        return matches.Count;
    }

    /// <summary>
    /// Replaces every match with a value.
    /// </summary>
    /// <remarks>
    /// Each match gets its own copy of the value. The value itself is not added to the document.
    /// </remarks>
    /// <example>
    /// <code>
    /// node.SetMatches( "$..password", "***" );
    /// </code>
    /// </example>
    /// <param name="node">The node that <c>$</c> stands for. It is changed in place.</param>
    /// <param name="query">The JSONPath query.</param>
    /// <param name="value">The new value, or <see langword="null"/> for a JSON null.</param>
    /// <returns>The number of values that were replaced.</returns>
    /// <exception cref="NotSupportedException">The query is not valid.</exception>
    /// <exception cref="InvalidOperationException">The query selects the root, which can't be replaced.</exception>
    public static int SetMatches( this JsonNode node, string query, JsonNode value )
    {
        var matches = FindMatches( node, query );

        if ( matches.Count == 0 )
            return 0;

        value = value?.DeepClone(); // it could be a part of the document that changes

        for ( var i = 0; i < matches.Count; i++ )
        {
            var match = matches[i];
            match.Value = value?.Parent == null ? value : value.DeepClone();
        }

        return matches.Count;
    }

    /// <summary>
    /// Replaces every match with a value that is made from it.
    /// </summary>
    /// <remarks>
    /// A match that is inside another match is replaced first, so the outer one is passed to
    /// <paramref name="update"/> with that change in it.
    /// </remarks>
    /// <example>
    /// <code>
    /// node.UpdateMatches( "$..price", price => price.GetValue&lt;decimal&gt;() * 2 );
    /// </code>
    /// </example>
    /// <param name="node">The node that <c>$</c> stands for. It is changed in place.</param>
    /// <param name="query">The JSONPath query.</param>
    /// <param name="update">
    /// Gets the current value, which is <see langword="null"/> for a JSON null, and returns the new one. A node that is
    /// already part of a document is copied.
    /// </param>
    /// <returns>The number of values that matched.</returns>
    /// <exception cref="NotSupportedException">The query is not valid.</exception>
    /// <exception cref="InvalidOperationException">The query selects the root, which can't be replaced.</exception>
    public static int UpdateMatches( this JsonNode node, string query, Func<JsonNode, JsonNode> update )
    {
        ThrowIf.Null( update );

        var matches = FindMatches( node, query );

        for ( var i = matches.Count - 1; i >= 0; i-- ) // a query finds a container before what is in it
        {
            var match = matches[i];
            var current = match.Value;
            var value = update( current );

            if ( !ReferenceEquals( value, current ) )
                match.Value = value?.Parent == null ? value : value.DeepClone();
        }

        return matches.Count;
    }

    // The place of a match, because a JSON null has no node that could be found again

    private readonly record struct Match( JsonNode Parent, string Name, int Index )
    {
        public JsonNode Value
        {
            get => Parent is JsonObject ? Parent[Name] : Parent[Index];
            set
            {
                if ( Parent is JsonObject )
                    Parent[Name] = value;
                else
                    Parent[Index] = value;
            }
        }
    }

    private static List<Match> FindMatches( JsonNode node, string query )
    {
        ThrowIf.Null( node );

        var compiledQuery = JsonPath<JsonNode>.GetQuery( query );

        if ( compiledQuery.Segments.Next.IsFinal )
            throw new InvalidOperationException( "The query selects the root, which is not in an object or an array." );

        JsonNode lastParent = null;
        string lastKey = null;

        var matches = new List<Match>();
        var distinct = CanRepeat( compiledQuery ) ? new HashSet<Match>() : null;

        foreach ( var _ in JsonPath<JsonNode>.SelectInternal( node, node, compiledQuery, Visit ) )
        {
            var match = lastParent is JsonArray array
                ? new Match( array, null, NodePathTracker.ResolveIndex( array, lastKey ) )
                : new Match( lastParent, NodePathTracker.ResolveName( (JsonObject) lastParent, lastKey ), 0 );

            if ( distinct == null || distinct.Add( match ) )
                matches.Add( match );
        }

        return matches;

        void Visit( in JsonNode parent, in JsonNode value, string key, in JsonSegment segment )
        {
            lastParent = parent;
            lastKey = key;
        }
    }

    // A value can only match twice through a union, such as $[0,0], or through two descendant segments

    private static bool CanRepeat( JsonQuery query )
    {
        var descendants = 0;

        foreach ( var segment in query.Segments )
        {
            if ( segment.Selectors.Length > 1 )
                return true;

            if ( segment.Selectors[0].SelectorKind == SelectorKind.Descendant )
                descendants++;
        }

        return descendants > 1;
    }

    // Removes the array items at the start of the list. The list is sorted, so that the items of an array are
    // together, from the last to the first. Removing an item then doesn't move one that is still to be removed.

    private static void RemoveItems( List<Match> matches, int count )
    {
        matches.Sort( 0, count, ItemComparer.Instance );

        for ( int start = 0, end; start < count; start = end )
        {
            var array = (JsonArray) matches[start].Parent;

            for ( end = start + 1; end < count && ReferenceEquals( matches[end].Parent, array ); )
                end++;

            if ( end - start > MaxSingleRemovals )
                RemoveMany( array, matches, start, end );
            else
            {
                for ( var i = start; i < end; i++ )
                    array.RemoveAt( matches[i].Index );
            }
        }
    }

    // Takes the same time for any number of items, where removing them one by one moves the rest each time

    private static void RemoveMany( JsonArray array, List<Match> matches, int start, int end )
    {
        var kept = ArrayPool<JsonNode>.Shared.Rent( array.Count );
        var keptCount = 0;

        for ( var index = 0; index < array.Count; index++ )
        {
            if ( end > start && matches[end - 1].Index == index )
                end--;
            else
                kept[keptCount++] = array[index];
        }

        array.Clear();

        for ( var i = 0; i < keptCount; i++ )
            array.Add( kept[i] );

        kept.AsSpan( 0, keptCount ).Clear();
        ArrayPool<JsonNode>.Shared.Return( kept );
    }

    // Two arrays can have the same hash code, and then their items are mixed. That is still correct, because the
    // items of each are from the last to the first.

    private sealed class ItemComparer : IComparer<Match>
    {
        public static readonly ItemComparer Instance = new();

        public int Compare( Match x, Match y )
        {
            var order = RuntimeHelpers.GetHashCode( x.Parent ).CompareTo( RuntimeHelpers.GetHashCode( y.Parent ) );
            return order != 0 ? order : y.Index.CompareTo( x.Index );
        }
    }
}
