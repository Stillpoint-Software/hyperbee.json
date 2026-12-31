using System.Reflection;
using System.Text.Json;
using Hyperbee.Json.Internal;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors.Element.Functions;

public class LengthElementFunction() : ExtensionFunction( LengthMethod, CompareConstraint.MustCompare | CompareConstraint.ExpectNormalized, BuiltInFunction.Length )
{
    public const string Name = "length";
    private static readonly MethodInfo LengthMethod = GetMethod<LengthElementFunction>( nameof( Length ) );

    public static ScalarValue<int> Length( IValueType argument )
    {
        return argument.ValueKind switch
        {
            ValueKind.Scalar when argument.TryGetValue<string>( out var value ) => StringEx.CountScalars( value ),
            ValueKind.NodeList when argument.TryGetNode<JsonElement>( out var node ) => node.ValueKind switch
            {
                JsonValueKind.String => StringEx.CountScalars( node.GetString() ),
                JsonValueKind.Array => node.GetArrayLength(),
                JsonValueKind.Object => node.EnumerateObject().Count(),
                _ => Scalar.Nothing
            },
            _ => Scalar.Nothing
        };
    }
}
