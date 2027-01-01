using System.Diagnostics.CodeAnalysis;
using System.Dynamic;
using System.Text.Json;
using Hyperbee.Json.Core;
using Hyperbee.Json.Internal;

namespace Hyperbee.Json.Dynamic;

/// <summary>
/// Gives access to a <see cref="JsonElement"/> through <see langword="dynamic"/>, such as <c>root.store.book[0].title</c>.
/// </summary>
/// <remarks>
/// A value converts to the type of the variable that it is assigned to. <c>Path()</c> returns the normalized path of the
/// element in its document.
/// </remarks>
/// <seealso cref="JsonDynamicHelper"/>
#if !NETSTANDARD
[RequiresDynamicCode( DynamicCode.Message )]
[RequiresUnreferencedCode( DynamicCode.Message )]
#endif
public class DynamicJsonElement : DynamicObject
{
    private readonly JsonElement Value;

    internal JsonElement Element => Value;

    /// <summary>Converts the value to a <see cref="double"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator double( DynamicJsonElement proxy ) => proxy.Value.GetDouble();

    /// <summary>Converts the value to a <see cref="decimal"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator decimal( DynamicJsonElement proxy ) => proxy.Value.GetDecimal();

    /// <summary>Converts the value to a <see cref="short"/>. Digits after the decimal point are dropped.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator short( DynamicJsonElement proxy ) => GetNumberAsInt16( proxy.Value );

    /// <summary>Converts the value to a <see cref="int"/>. Digits after the decimal point are dropped.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator int( DynamicJsonElement proxy ) => GetNumberAsInt32( proxy.Value );

    /// <summary>Converts the value to a <see cref="long"/>. Digits after the decimal point are dropped.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator long( DynamicJsonElement proxy ) => GetNumberAsInt64( proxy.Value );

    /// <summary>Converts the value to a <see cref="bool"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator bool( DynamicJsonElement proxy ) => proxy.Value.GetBoolean();

    /// <summary>Converts the value to a <see cref="byte"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator byte( DynamicJsonElement proxy ) => proxy.Value.GetByte();

    /// <summary>Converts the value to a <see cref="sbyte"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator sbyte( DynamicJsonElement proxy ) => proxy.Value.GetSByte();

    /// <summary>Converts the value to a <see cref="float"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator float( DynamicJsonElement proxy ) => proxy.Value.GetSingle();

    /// <summary>Converts the value to a <see cref="Guid"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator Guid( DynamicJsonElement proxy ) => proxy.Value.GetGuid();

    /// <summary>Converts the value to a <see cref="DateTime"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator DateTime( DynamicJsonElement proxy ) => proxy.Value.GetDateTime();

    /// <summary>Converts the value to a <see cref="DateTimeOffset"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator DateTimeOffset( DynamicJsonElement proxy ) => proxy.Value.GetDateTimeOffset();

    /// <summary>Converts the value to a <see cref="string"/>.</summary>
    /// <param name="proxy">The value.</param>
    public static implicit operator string( DynamicJsonElement proxy ) => proxy.Value.GetString();


    /// <summary>
    /// Wraps an element.
    /// </summary>
    /// <param name="value">The element.</param>
    public DynamicJsonElement( ref JsonElement value )
    {
        Value = value;
    }

    /// <inheritdoc/>
    public override bool TryConvert( ConvertBinder binder, out object result )
    {
        result = Value;
        return true;
    }

    /// <inheritdoc/>
    public override bool TryGetIndex( GetIndexBinder binder, object[] indexes, out object result )
    {
        if ( Value.ValueKind == JsonValueKind.Array )
        {
            var resultValue = Value[(int) indexes[0]];
            result = new DynamicJsonElement( ref resultValue );
            return true;
        }

        result = null!;
        return false;
    }

    /// <inheritdoc/>
    public override bool TryGetMember( GetMemberBinder binder, out object result )
    {
        ThrowIf.Null( binder );

        if ( Value.ValueKind is JsonValueKind.Array or JsonValueKind.Object )
        {
            if ( Value.TryGetProperty( binder.Name, out var resultValue ) )
            {
                result = new DynamicJsonElement( ref resultValue );
                return true;
            }
        }

        result = null!;
        return false;
    }

    /// <inheritdoc/>
    public override bool TryInvokeMember( InvokeMemberBinder binder, object[] args, out object result )
    {
        ThrowIf.Null( binder );

        if ( binder.Name.Equals( "path", StringComparison.OrdinalIgnoreCase ) )
        {
            result = new JsonPathBuilder().GetPath( Value );
            return true;
        }

        result = null!;
        return false;
    }

    // Value extensions

    private static short GetNumberAsInt16( JsonElement value )
    {
        if ( value.TryGetInt16( out var number ) )
            return number;

        return (short) value.GetDouble(); // for cases where the number contains fractional digits
    }

    private static int GetNumberAsInt32( JsonElement value )
    {
        if ( value.TryGetInt32( out var number ) )
            return number;

        return (int) value.GetDouble(); // for cases where the number contains fractional digits
    }

    private static long GetNumberAsInt64( JsonElement value )
    {
        if ( value.TryGetInt64( out var number ) )
            return number;

        return (long) value.GetDouble(); // for cases where the number contains fractional digits
    }
}
