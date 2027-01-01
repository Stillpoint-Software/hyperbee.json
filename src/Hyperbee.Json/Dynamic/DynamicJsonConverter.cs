using System.Dynamic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Hyperbee.Json.Core;

namespace Hyperbee.Json.Dynamic;

/// <summary>
/// Reads JSON as <see langword="dynamic"/> objects, and writes them back.
/// </summary>
/// <remarks>
/// <para>
/// An object is read as an <see cref="ExpandoObject"/>, an array as a list, a number as a <see cref="long"/> or a
/// <see cref="double"/>, and a string that holds an ISO 8601 date as a <see cref="DateTime"/>.
/// </para>
/// <para>
/// Any value can be written. An enum is written as its name. A value of a type that this converter doesn't know is
/// written the way <see cref="JsonSerializer"/> writes it.
/// </para>
/// <para>Several threads can share one converter.</para>
/// </remarks>
/// <example>
/// <code>
/// var options = new JsonSerializerOptions { Converters = { new DynamicJsonConverter() } };
/// var root = JsonSerializer.Deserialize&lt;dynamic&gt;( json, options );
/// </code>
/// </example>
public class DynamicJsonConverter : JsonConverter<dynamic>
{
    /// <summary>
    /// Converts a string or a number while it is read, such as to an enum.
    /// </summary>
    /// <param name="reader">The reader, at the value.</param>
    /// <param name="tokenType">The type of the value: a string or a number.</param>
    /// <param name="options">The serializer options.</param>
    /// <param name="jsonPath">The normalized path of the value, such as <c>$['store']['book'][0]['price']</c>.</param>
    /// <param name="value">The converted value.</param>
    /// <returns><see langword="true"/> to use <paramref name="value"/>, or <see langword="false"/> to read the value as usual.</returns>
    public delegate bool TryReadJsonValue( ref Utf8JsonReader reader, JsonTokenType tokenType, JsonSerializerOptions options, string jsonPath, out IConvertible value );

    /// <summary>
    /// Gets or sets the handler that can convert each string and number. Set it before the converter is used. The handler
    /// is called by every thread that uses the converter.
    /// </summary>
    public TryReadJsonValue TryReadValueHandler { get; set; }

    /// <inheritdoc/>
    public override dynamic Read( ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options )
    {
        var handler = TryReadValueHandler;

        if ( handler == null ) // no one needs the path
        {
            NormalizedPathWriter none = default;
            return ReadValue( ref reader, options, null, ref none );
        }

        var path = new NormalizedPathWriter( pooled: true );

        try
        {
            return ReadValue( ref reader, options, handler, ref path );
        }
        finally
        {
            path.Dispose();
        }
    }

    private static object ReadValue( ref Utf8JsonReader reader, JsonSerializerOptions options, TryReadJsonValue handler, ref NormalizedPathWriter path )
    {
        switch ( reader.TokenType )
        {
            case JsonTokenType.StartObject:
                return ReadObject( ref reader, options, handler, ref path );

            case JsonTokenType.StartArray:
                return ReadArray( ref reader, options, handler, ref path );

            case JsonTokenType.Number:
            case JsonTokenType.String:
                if ( handler != null && handler( ref reader, reader.TokenType, options, path.ToString(), out var value ) )
                    return value;

                return ReadPrimitive( ref reader );

            case JsonTokenType.True:
                return true;

            case JsonTokenType.False:
                return false;

            case JsonTokenType.Null:
                return null;

            default:
                throw new JsonException();
        }
    }

    private static ExpandoObject ReadObject( ref Utf8JsonReader reader, JsonSerializerOptions options, TryReadJsonValue handler, ref NormalizedPathWriter path )
    {
        var result = new ExpandoObject();
        IDictionary<string, object> members = result;

        var pathLength = path.Length;

        while ( reader.Read() )
        {
            if ( reader.TokenType == JsonTokenType.EndObject )
                return result;

            if ( reader.TokenType != JsonTokenType.PropertyName )
                throw new JsonException();

            var name = reader.GetString()!;
            reader.Read();

            if ( handler != null )
            {
                path.Truncate( pathLength );
                path.AppendName( name.AsSpan() );
            }

            members[name] = ReadValue( ref reader, options, handler, ref path );
        }

        throw new JsonException();
    }

    private static List<object> ReadArray( ref Utf8JsonReader reader, JsonSerializerOptions options, TryReadJsonValue handler, ref NormalizedPathWriter path )
    {
        var items = new List<object>();
        var pathLength = path.Length;

        while ( reader.Read() )
        {
            if ( reader.TokenType == JsonTokenType.EndArray )
                return items;

            if ( handler != null )
            {
                path.Truncate( pathLength );
                path.AppendIndex( items.Count );
            }

            items.Add( ReadValue( ref reader, options, handler, ref path ) );
        }

        throw new JsonException();
    }

    private static object ReadPrimitive( ref Utf8JsonReader reader )
    {
        if ( reader.TokenType == JsonTokenType.Number )
            return reader.TryGetInt64( out var integer ) ? integer : reader.GetDouble();

        return reader.TryGetDateTime( out var dateTime ) ? dateTime : reader.GetString();
    }

    /// <inheritdoc/>
    public override void Write( Utf8JsonWriter writer, dynamic value, JsonSerializerOptions options )
    {
        WriteValue( writer, (object) value, options );
    }

    private static void WriteValue( Utf8JsonWriter writer, object value, JsonSerializerOptions options )
    {
        switch ( value )
        {
            case null:
                writer.WriteNullValue();
                break;
            case string s:
                writer.WriteStringValue( s );
                break;
            case long l:
                writer.WriteNumberValue( l );
                break;
            case double d:
                writer.WriteNumberValue( d );
                break;
            case bool b:
                writer.WriteBooleanValue( b );
                break;
            case Enum e:
                writer.WriteStringValue( e.ToString() );
                break;
            case int i:
                writer.WriteNumberValue( i );
                break;
            case decimal m:
                writer.WriteNumberValue( m );
                break;
            case DateTime dateTime:
                writer.WriteStringValue( dateTime );
                break;
            case JsonElement element:
                element.WriteTo( writer );
                break;
            case JsonNode node: // before the collections, because an object or an array is one
                node.WriteTo( writer, options );
                break;
            case DynamicJsonElement element:
                element.Element.WriteTo( writer );
                break;
            case DynamicJsonNode node:
                WriteValue( writer, node.JsonNode, options );
                break;
            case IDictionary<string, object> members:
                writer.WriteStartObject();

                foreach ( var (name, member) in members )
                {
                    writer.WritePropertyName( name );
                    WriteValue( writer, member, options );
                }

                writer.WriteEndObject();
                break;
            case IEnumerable<object> items:
                writer.WriteStartArray();

                foreach ( var item in items )
                    WriteValue( writer, item, options );

                writer.WriteEndArray();
                break;
            default:
                WriteOther( writer, value, options );
                break;
        }
    }

    private static void WriteOther( Utf8JsonWriter writer, object value, JsonSerializerOptions options )
    {
        var type = value.GetType();

        if ( type == typeof( object ) ) // the serializer would come back to this converter
        {
            writer.WriteStartObject();
            writer.WriteEndObject();
            return;
        }

        JsonSerializer.Serialize( writer, value, options.GetTypeInfo( type ) );
    }
}
