using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors.Node.Functions;

public class ValueNodeFunction() : ExtensionFunction( ValueMethod, CompareConstraint.MustCompare, BuiltInFunction.Value )
{
    public const string Name = "value";
    private static readonly MethodInfo ValueMethod = GetMethod<ValueNodeFunction>( nameof( Value ) );

    public static IValueType Value( IValueType argument )
    {
        if ( argument is not NodeList<JsonNode> nodes )
            throw new NotSupportedException( $"Function `{Name}` does not support kind {argument.ValueKind}" );

        using var enumerator = nodes.GetEnumerator();

        if ( !enumerator.MoveNext() )
            return Scalar.Nothing;

        var node = enumerator.Current;

        if ( enumerator.MoveNext() )
            return Scalar.Nothing; // more than one node

        return node?.GetValueKind() switch
        {
            JsonValueKind.Number => ValueTypeComparer<JsonNode>.ReadNode( node ).ToNumericScalar(),
            JsonValueKind.String => Scalar.Value( node.GetValue<string>() ),
            JsonValueKind.Object or JsonValueKind.Array => new NodeList<JsonNode>( [node], isNormalized: true ),
            null or JsonValueKind.Null => Scalar.Null, // a JSON null is a null JsonNode
            JsonValueKind.True => Scalar.True,
            JsonValueKind.False => Scalar.False,
            _ => Scalar.Nothing
        };
    }
}
