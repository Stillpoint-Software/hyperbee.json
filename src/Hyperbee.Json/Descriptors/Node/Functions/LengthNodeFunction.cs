using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Internal;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors.Node.Functions;

/// <summary>The JSONPath function <c>length()</c> for <see cref="System.Text.Json.Nodes.JsonNode"/>.</summary>
public class LengthNodeFunction() : ExtensionFunction( LengthMethod, CompareConstraint.MustCompare | CompareConstraint.ExpectNormalized, BuiltInFunction.Length )
{
    /// <summary>The name that filters use.</summary>
    public const string Name = "length";
    private static readonly MethodInfo LengthMethod = GetMethod<LengthNodeFunction>( nameof( Length ) );

    /// <summary>Returns the length of a string, an array or an object.</summary>
    /// <param name="argument">The value.</param>
    /// <returns>The number of characters, items or members, or nothing for any other value.</returns>
    public static ScalarValue<int> Length( IValueType argument )
    {
        return argument.ValueKind switch
        {
            ValueKind.Scalar when argument.TryGetValue<string>( out var value ) => StringEx.CountScalars( value ),
            ValueKind.NodeList when argument.TryGetNode<JsonNode>( out var node ) => node?.GetValueKind() switch
            {
                JsonValueKind.String => StringEx.CountScalars( node.GetValue<string>() ),
                JsonValueKind.Array => node.AsArray().Count,
                JsonValueKind.Object => node.AsObject().Count,
                _ => Scalar.Nothing
            },
            _ => Scalar.Nothing
        };
    }
}
