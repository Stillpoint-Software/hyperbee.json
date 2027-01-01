using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hyperbee.Json.Patch;

/// <summary>
/// The operations that <see href="https://www.rfc-editor.org/rfc/rfc6902.html#section-4">RFC 6902</see> defines.
/// </summary>
public enum PatchOperationType
{
    /// <summary>Sets a property, or inserts an array item.</summary>
    Add,

    /// <summary>Copies the value at one location to another.</summary>
    Copy,

    /// <summary>Removes the value at one location and adds it at another.</summary>
    Move,

    /// <summary>Removes a value that exists.</summary>
    Remove,

    /// <summary>Replaces a value that exists.</summary>
    Replace,

    /// <summary>Fails the patch unless a location holds the given value.</summary>
    Test
}

/// <summary>
/// One operation of a <see cref="JsonPatch"/>.
/// </summary>
/// <param name="Operation">What the operation does.</param>
/// <param name="Path">A JSON Pointer to the location the operation changes or tests.</param>
/// <param name="From">A JSON Pointer to the source of a <c>move</c> or <c>copy</c>. Other operations ignore it.</param>
/// <param name="Value">
/// The value of an <c>add</c>, <c>replace</c> or <c>test</c>. Other operations ignore it. It can be null, a string,
/// a number, a boolean, a <see cref="System.Text.Json.Nodes.JsonNode"/>, a <see cref="JsonElement"/>, or an object
/// to serialize.
/// </param>
[JsonConverter( typeof( PatchOperationConverter ) )]
[DebuggerDisplay( "{Operation}, Path = {Path}, Value = {Value}, From = {From}" )]
public readonly record struct PatchOperation( PatchOperationType Operation, string Path, string From, object Value );

/// <summary>
/// Reads and writes a <see cref="PatchOperation"/> as an RFC 6902 operation object.
/// </summary>
public class PatchOperationConverter : JsonConverter<PatchOperation>
{
    private static readonly JsonEncodedText OpName = JsonEncodedText.Encode( "op" );
    private static readonly JsonEncodedText PathName = JsonEncodedText.Encode( "path" );
    private static readonly JsonEncodedText FromName = JsonEncodedText.Encode( "from" );
    private static readonly JsonEncodedText ValueName = JsonEncodedText.Encode( "value" );

    /// <inheritdoc />
    /// <exception cref="JsonException">
    /// A required member is missing or repeated, or the operation is not one that RFC 6902 defines.
    /// </exception>
    public override PatchOperation Read( ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options )
    {
        return ReadOperation( ref reader, options );
    }

    /// <inheritdoc />
    public override void Write( Utf8JsonWriter writer, PatchOperation value, JsonSerializerOptions options )
    {
        WriteOperation( writer, value, options );
    }

    internal static PatchOperation ReadOperation( ref Utf8JsonReader reader, JsonSerializerOptions options )
    {
        if ( reader.TokenType != JsonTokenType.StartObject )
            throw new JsonException( "A JSON Patch operation must be an object." );

        PatchOperationType? operation = null;
        string path = null;
        string from = null;
        object value = null;

        var hasFrom = false;
        var hasValue = false;

        while ( reader.Read() && reader.TokenType != JsonTokenType.EndObject )
        {
            if ( reader.ValueTextEquals( "op"u8 ) )
            {
                ThrowIfRepeated( operation.HasValue, "op" );
                reader.Read();
                operation = ReadOperationType( ref reader );
            }
            else if ( reader.ValueTextEquals( "path"u8 ) )
            {
                ThrowIfRepeated( path != null, "path" );
                reader.Read();

                if ( reader.TokenType != JsonTokenType.String )
                    throw new JsonException( "The 'path' property must be a string." );

                path = reader.GetString();
            }
            else if ( reader.ValueTextEquals( "from"u8 ) )
            {
                ThrowIfRepeated( hasFrom, "from" );
                hasFrom = true;
                reader.Read();

                // Only move and copy define this member, and they may not have been read yet.
                if ( reader.TokenType == JsonTokenType.String )
                    from = reader.GetString();
                else
                    reader.Skip();
            }
            else if ( reader.ValueTextEquals( "value"u8 ) )
            {
                ThrowIfRepeated( hasValue, "value" );
                hasValue = true;
                reader.Read();
                value = ReadValue( ref reader, options );
            }
            else
            {
                reader.Skip(); // RFC 6902 section 4: ignore members the operation does not define
            }
        }

        if ( operation is null )
            throw new JsonException( "Missing 'op' property." );

        if ( path is null )
            throw new JsonException( "Missing 'path' property." );

        switch ( operation.Value )
        {
            case PatchOperationType.Add:
            case PatchOperationType.Replace:
            case PatchOperationType.Test:
                if ( !hasValue )
                    throw new JsonException( "Missing 'value' property." );

                return new PatchOperation( operation.Value, path, null, value );

            case PatchOperationType.Move:
            case PatchOperationType.Copy:
                if ( from is null )
                    throw new JsonException( hasFrom ? "The 'from' property must be a string." : "Missing 'from' property." );

                return new PatchOperation( operation.Value, path, from, null );

            default:
                return new PatchOperation( operation.Value, path, null, null );
        }
    }

    internal static void WriteOperation( Utf8JsonWriter writer, in PatchOperation value, JsonSerializerOptions options )
    {
        writer.WriteStartObject();
        writer.WriteString( OpName, GetName( value.Operation ) );
        writer.WriteString( PathName, value.Path );

        switch ( value.Operation )
        {
            case PatchOperationType.Add:
            case PatchOperationType.Replace:
            case PatchOperationType.Test:
                writer.WritePropertyName( ValueName );
                PatchValue.Write( writer, value.Value, options );
                break;
            case PatchOperationType.Move:
            case PatchOperationType.Copy:
                writer.WriteString( FromName, value.From );
                break;
        }

        writer.WriteEndObject();
    }

    private static object ReadValue( ref Utf8JsonReader reader, JsonSerializerOptions options )
    {
        var element = JsonElement.ParseValue( ref reader );

#if NET10_0_OR_GREATER
        if ( !options.AllowDuplicateProperties )
        {
            using var _ = JsonDocument.Parse( element.GetRawText(), new JsonDocumentOptions
            {
                AllowDuplicateProperties = false,
                MaxDepth = options.MaxDepth
            } );
        }
#endif

        return element;
    }

    private static PatchOperationType ReadOperationType( ref Utf8JsonReader reader )
    {
        if ( reader.TokenType != JsonTokenType.String )
            throw new JsonException( "The 'op' property must be a string." );

        if ( reader.ValueTextEquals( "add"u8 ) )
            return PatchOperationType.Add;

        if ( reader.ValueTextEquals( "remove"u8 ) )
            return PatchOperationType.Remove;

        if ( reader.ValueTextEquals( "replace"u8 ) )
            return PatchOperationType.Replace;

        if ( reader.ValueTextEquals( "move"u8 ) )
            return PatchOperationType.Move;

        if ( reader.ValueTextEquals( "copy"u8 ) )
            return PatchOperationType.Copy;

        if ( reader.ValueTextEquals( "test"u8 ) )
            return PatchOperationType.Test;

        throw new JsonException( $"Invalid operation '{reader.GetString()}'." );
    }

    private static string GetName( PatchOperationType operation )
    {
        return operation switch
        {
            PatchOperationType.Add => "add",
            PatchOperationType.Copy => "copy",
            PatchOperationType.Move => "move",
            PatchOperationType.Remove => "remove",
            PatchOperationType.Replace => "replace",
            PatchOperationType.Test => "test",
            _ => throw new JsonException( $"Invalid operation '{operation}'." )
        };
    }

    private static void ThrowIfRepeated( bool repeated, string name )
    {
        if ( repeated )
            throw new JsonException( $"The '{name}' property is repeated." );
    }
}
