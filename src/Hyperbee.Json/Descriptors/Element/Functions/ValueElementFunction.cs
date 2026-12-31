using System.Reflection;
using System.Text.Json;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors.Element.Functions;

public class ValueElementFunction() : ExtensionFunction( ValueMethod, CompareConstraint.MustCompare, BuiltInFunction.Value )
{
    public const string Name = "value";
    private static readonly MethodInfo ValueMethod = GetMethod<ValueElementFunction>( nameof( Value ) );

    public static IValueType Value( IValueType argument )
    {
        if ( argument is not NodeList<JsonElement> nodes )
            throw new NotSupportedException( $"Function `{Name}` does not support kind {argument.ValueKind}" );

        var node = nodes.OneOrDefault();

        return node.ValueKind switch
        {
            JsonValueKind.Number => ValueTypeComparer<JsonElement>.ReadNode( node ).ToNumericScalar(),
            JsonValueKind.String => Scalar.Value( node.GetString() ),
            JsonValueKind.Object or JsonValueKind.Array => new NodeList<JsonElement>( [node], isNormalized: true ),
            JsonValueKind.Null => Scalar.Null,
            JsonValueKind.True => Scalar.True,
            JsonValueKind.False => Scalar.False,
            _ => Scalar.Nothing
        };
    }
}
