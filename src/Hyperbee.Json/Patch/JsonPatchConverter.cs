using System.Text.Json;
using System.Text.Json.Serialization;

namespace Hyperbee.Json.Patch;

/// <summary>
/// Reads and writes a <see cref="JsonPatch"/> as an RFC 6902 patch document.
/// </summary>
public class JsonPatchConverter : JsonConverter<JsonPatch>
{
    /// <inheritdoc />
    /// <exception cref="JsonException">The patch document is not valid.</exception>
    public override JsonPatch Read( ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options )
    {
        if ( reader.TokenType != JsonTokenType.StartArray )
            throw new JsonException( "A JSON Patch must be an array of operations." );

        var operations = new List<PatchOperation>();

        while ( reader.Read() && reader.TokenType != JsonTokenType.EndArray )
            operations.Add( PatchOperationConverter.ReadOperation( ref reader, options ) );

        return JsonPatch.FromList( operations );
    }

    /// <inheritdoc />
    public override void Write( Utf8JsonWriter writer, JsonPatch value, JsonSerializerOptions options )
    {
        writer.WriteStartArray();

        foreach ( var operation in value.Operations )
            PatchOperationConverter.WriteOperation( writer, operation, options );

        writer.WriteEndArray();
    }
}
