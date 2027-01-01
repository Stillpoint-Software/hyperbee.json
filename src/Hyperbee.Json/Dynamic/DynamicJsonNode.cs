using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Core;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Internal;

namespace Hyperbee.Json.Dynamic;

/// <summary>
/// Gives access to a <see cref="System.Text.Json.Nodes.JsonNode"/> through <see langword="dynamic"/>, such as
/// <c>root.store.book[0].title</c>. Values can be read, changed and added.
/// </summary>
/// <remarks>
/// A value converts to the type of the variable that it is assigned to. <c>Path()</c> returns the normalized path of the
/// node in its document.
/// </remarks>
/// <seealso cref="JsonDynamicHelper"/>
#if !NETSTANDARD
[RequiresDynamicCode( DynamicCode.Message )]
[RequiresUnreferencedCode( DynamicCode.Message )]
#endif
public class DynamicJsonNode : DynamicObject
{
    private readonly JsonNode Node;

    internal JsonNode JsonNode => Node;

    /// <summary>Converts the value to a <see cref="short"/>. Digits after the decimal point are dropped.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator short( DynamicJsonNode proxy ) => GetNumber<short>( proxy.Node );

    /// <summary>Converts the value to a <see cref="int"/>. Digits after the decimal point are dropped.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator int( DynamicJsonNode proxy ) => GetNumber<int>( proxy.Node );

    /// <summary>Converts the value to a <see cref="long"/>. Digits after the decimal point are dropped.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator long( DynamicJsonNode proxy ) => GetNumber<long>( proxy.Node );

    /// <summary>Converts the value to a <see cref="double"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator double( DynamicJsonNode proxy ) => GetNumber<double>( proxy.Node );

    /// <summary>Converts the value to a <see cref="decimal"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator decimal( DynamicJsonNode proxy ) => GetNumber<decimal>( proxy.Node );

    /// <summary>Converts the value to a <see cref="bool"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator bool( DynamicJsonNode proxy ) => proxy.Node.GetValue<bool>();

    /// <summary>Converts the value to a <see cref="byte"/>. Digits after the decimal point are dropped.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator byte( DynamicJsonNode proxy ) => GetNumber<byte>( proxy.Node );

    /// <summary>Converts the value to a <see cref="sbyte"/>. Digits after the decimal point are dropped.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator sbyte( DynamicJsonNode proxy ) => GetNumber<sbyte>( proxy.Node );

    /// <summary>Converts the value to a <see cref="float"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator float( DynamicJsonNode proxy ) => GetNumber<float>( proxy.Node );

    /// <summary>Converts the value to a <see cref="Guid"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator Guid( DynamicJsonNode proxy ) => proxy.Node.GetValue<Guid>();

    /// <summary>Converts the value to a <see cref="DateTime"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator DateTime( DynamicJsonNode proxy ) => proxy.Node.GetValue<DateTime>();

    /// <summary>Converts the value to a <see cref="DateTimeOffset"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator DateTimeOffset( DynamicJsonNode proxy ) => proxy.Node.GetValue<DateTimeOffset>();

    /// <summary>Converts the value to a <see cref="string"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator string( DynamicJsonNode proxy ) => proxy.Node.GetValue<string>();


    /// <summary>
    /// Wraps a node.
    /// </summary>
    /// <param name="node">The node.</param>
    public DynamicJsonNode( ref JsonNode node ) => Node = node;

    /// <inheritdoc/>
    public override bool TryConvert( ConvertBinder binder, out object result )
    {
        result = Node;
        return true;
    }

    /// <inheritdoc/>
    public override bool TryGetIndex( GetIndexBinder binder, object[] indexes, out object result )
    {
        if ( Node is JsonArray )
        {
            var resultValue = Node[(int) indexes[0]];
            result = new DynamicJsonNode( ref resultValue );
            return true;
        }

        result = null!;
        return false;
    }

    /// <inheritdoc/>
    public override bool TryGetMember( GetMemberBinder binder, out object result )
    {
        ThrowIf.Null( binder );

        switch ( Node )
        {
            case JsonObject jObject when jObject.TryGetPropertyValue( binder.Name, out var resultValue ):
                result = new DynamicJsonNode( ref resultValue );
                return true;
            case JsonArray jArray:
                var arrayValue = jArray[binder.Name];
                result = new DynamicJsonNode( ref arrayValue );
                return true;
            default:
                result = null!;
                return false;
        }
    }

    /// <inheritdoc/>
    public override bool TrySetIndex( SetIndexBinder binder, object[] indexes, object value )
    {
        Node[(int) indexes[0]] = CreateNode( value );
        return true;
    }

    /// <inheritdoc/>
    public override bool TrySetMember( SetMemberBinder binder, object value )
    {
        ThrowIf.Null( binder );

        Node[binder.Name] = CreateNode( value );
        return true;
    }

    /// <inheritdoc/>
    public override bool TryInvokeMember( InvokeMemberBinder binder, object[] args, out object result )
    {
        ThrowIf.Null( binder );

        if ( binder.Name.Equals( "path", StringComparison.OrdinalIgnoreCase ) )
        {
            result = Node.GetNormalizedPath();
            return true;
        }

        result = null!;
        return false;
    }

    private static JsonNode CreateNode( object value )
    {
        switch ( value )
        {
            case null:
                return null;
            case DynamicJsonNode proxy:
                return CreateNode( proxy.Node );
            case DynamicJsonElement proxy:
                return JsonNodeFactory.Create( proxy.Element );
            case JsonElement element:
                return JsonNodeFactory.Create( element );
            case JsonNode node:
                return node.Parent == null ? node : node.DeepClone(); // a node can only be in one place
            default:
                return JsonSerializer.SerializeToNode( value, value.GetType() );
        }
    }

    // A number converts to any number type, whatever type it was created from

    private static T GetNumber<T>( JsonNode node ) where T : struct, IConvertible
    {
        var source = node.AsValue();

        if ( source.TryGetValue<T>( out _ ) || source.GetValueKind() != JsonValueKind.Number )
            return source.GetValue<T>(); // throws when it is not a number

        var text = source.ToJsonString();
        var culture = CultureInfo.InvariantCulture;

        if ( typeof( T ) == typeof( float ) || typeof( T ) == typeof( double ) )
            return (T) Convert.ChangeType( double.Parse( text, NumberStyles.Float, culture ), typeof( T ), culture );

        var number = decimal.Parse( text, NumberStyles.Float, culture );

        if ( typeof( T ) != typeof( decimal ) )
            number = decimal.Truncate( number ); // ChangeType would round it

        return (T) Convert.ChangeType( number, typeof( T ), culture );
    }
}
