#if !NETSTANDARD
using System.Diagnostics.CodeAnalysis;
#endif
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Core;

namespace Hyperbee.Json.Patch;

/// <summary>
/// Converts the <see cref="PatchOperation.Value"/> of an operation to a <see cref="JsonNode"/>.
/// </summary>
internal static class PatchValue
{
    /// <summary>
    /// Returns a value that <see cref="ToNode"/> can turn into a node any number of times, always with
    /// the same result. Application objects are serialized here, once.
    /// </summary>
    public static object Normalize( object value )
    {
        return value switch
        {
            null or string or JsonNode or JsonElement => value,
            JsonDocument document => document.RootElement,
            _ => IsPrimitive( value ) ? value : SerializeObject( value )
        };
    }

    /// <summary>
    /// Creates a node that has no parent and is not shared with the patch.
    /// </summary>
    public static JsonNode ToNode( object value )
    {
        return value switch
        {
            null => null,
            JsonElement element => JsonNodeFactory.Create( element ),
            string text => JsonValue.Create( text ),
            JsonNode node => node.DeepClone(), // the document takes ownership, so never hand out the patch's own node
            int number => JsonValue.Create( number ),
            bool boolean => JsonValue.Create( boolean ),
            long number => JsonValue.Create( number ),
            double number => JsonValue.Create( number ),
            decimal number => JsonValue.Create( number ),
            float number => JsonValue.Create( number ),
            byte number => JsonValue.Create( number ),
            sbyte number => JsonValue.Create( number ),
            short number => JsonValue.Create( number ),
            ushort number => JsonValue.Create( number ),
            uint number => JsonValue.Create( number ),
            ulong number => JsonValue.Create( number ),
            char character => JsonValue.Create( character ),
            Guid guid => JsonValue.Create( guid ),
            DateTime date => JsonValue.Create( date ),
            DateTimeOffset date => JsonValue.Create( date ),
            _ => JsonNodeFactory.Create( SerializeObject( value ) )
        };
    }

    public static void Write( Utf8JsonWriter writer, object value, JsonSerializerOptions options )
    {
        switch ( value )
        {
            case null:
                writer.WriteNullValue();
                return;

            case JsonElement element:
                element.WriteTo( writer );
                return;

            case JsonNode node:
                node.WriteTo( writer, options );
                return;
        }

        // The type info comes from the caller's options, so this works with both reflection and source generation.

        if ( options.TryGetTypeInfo( value.GetType(), out var typeInfo ) )
        {
            JsonSerializer.Serialize( writer, value, typeInfo );
            return;
        }

        ToNode( value ).WriteTo( writer, options );
    }

    private static bool IsPrimitive( object value )
    {
        return value is int or bool or long or double or decimal or float
            or byte or sbyte or short or ushort or uint or ulong
            or char or Guid or DateTime or DateTimeOffset;
    }

#if !NETSTANDARD
    [UnconditionalSuppressMessage( "Trimming", "IL2026", Justification = "Runs only when the app has reflection-based serialization turned on, which trimmed and AOT apps do not by default." )]
    [UnconditionalSuppressMessage( "AOT", "IL3050", Justification = "Runs only when the app has reflection-based serialization turned on, which trimmed and AOT apps do not by default." )]
#endif
    private static JsonElement SerializeObject( object value )
    {
        if ( !JsonSerializer.IsReflectionEnabledByDefault )
        {
            throw new NotSupportedException(
                $"A patch value of type '{value.GetType()}' needs reflection-based serialization, which this app has turned off. " +
                "Pass a JsonTypeInfo to Add, Replace or Test, or pass a JsonNode or JsonElement." );
        }

        return JsonSerializer.SerializeToElement( value, value.GetType() );
    }
}
