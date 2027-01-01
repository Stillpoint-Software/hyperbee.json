using System.Reflection;
using System.Text.Json.Nodes;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors.Node.Functions;

/// <summary>The JSONPath function <c>count()</c> for <see cref="System.Text.Json.Nodes.JsonNode"/>.</summary>
public class CountNodeFunction() : ExtensionFunction( CountMethod, CompareConstraint.MustCompare, BuiltInFunction.Count )
{
    /// <summary>The name that filters use.</summary>
    public const string Name = "count";
    private static readonly MethodInfo CountMethod = GetMethod<CountNodeFunction>( nameof( Count ) );

    /// <summary>Counts the nodes that a query selects.</summary>
    /// <param name="argument">The result of the query.</param>
    /// <returns>The number of nodes.</returns>
    public static ScalarValue<int> Count( IValueType argument )
    {
        if ( argument.ValueKind != ValueKind.NodeList )
            throw new NotSupportedException( $"Function `{Name}` must be a node list." );

        var nodes = (NodeList<JsonNode>) argument;

        return nodes.Count();
    }
}
