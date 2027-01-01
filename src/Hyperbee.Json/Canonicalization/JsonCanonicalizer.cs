using System.Buffers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Internal;

namespace Hyperbee.Json.Canonicalization;

/// <summary>
/// Converts JSON to its canonical form, as defined by the JSON Canonicalization Scheme (RFC 8785), so that equal
/// documents have equal bytes to hash or sign.
/// </summary>
/// <remarks>
/// <para>
/// The canonical form has no white space, sorts the properties of every object by the UTF-16 code units of their names,
/// and writes strings and numbers the way ECMAScript does.
/// </para>
/// <para>
/// Every method throws a <see cref="JsonCanonicalizationException"/> for input that RFC 8785 excludes: duplicate
/// property names, strings that are not valid Unicode, and numbers outside the range of an IEEE 754 double.
/// </para>
/// <para>
/// Numbers are doubles, so two numbers that round to the same double have the same canonical form. RFC 8785 recommends
/// strings for values that need more precision, such as 64-bit identifiers.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// using var document = JsonDocument.Parse( """{ "b": 2.50, "a": "x" }""" );
///
/// var canonical = JsonCanonicalizer.Canonicalize( document.RootElement ); // {"a":"x","b":2.5}
/// var hash = SHA256.HashData( canonical );
/// </code>
/// </example>
public static class JsonCanonicalizer
{
    // JsonElement

    /// <summary>Returns the canonical form of an element as UTF-8.</summary>
    /// <param name="element">The element to canonicalize.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <returns>The canonical form, encoded as UTF-8.</returns>
    /// <exception cref="JsonCanonicalizationException">The element has no canonical form.</exception>
    public static byte[] Canonicalize( JsonElement element, JsonCanonicalizerOptions options = default ) =>
        ToArray( new Source( element ), options );

    /// <summary>Writes the canonical form of an element to a buffer as UTF-8.</summary>
    /// <param name="element">The element to canonicalize.</param>
    /// <param name="destination">The buffer to write to. Nothing is written to it when this method throws.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <exception cref="ArgumentNullException"><paramref name="destination"/> is <see langword="null"/>.</exception>
    /// <exception cref="JsonCanonicalizationException">The element has no canonical form.</exception>
    public static void Canonicalize( JsonElement element, IBufferWriter<byte> destination, JsonCanonicalizerOptions options = default ) =>
        WriteTo( destination, new Source( element ), options );

    /// <summary>Returns the canonical form of an element as a string.</summary>
    /// <param name="element">The element to canonicalize.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <returns>The canonical form. Encode it as UTF-8 to hash or sign it.</returns>
    /// <exception cref="JsonCanonicalizationException">The element has no canonical form.</exception>
    public static string CanonicalizeToString( JsonElement element, JsonCanonicalizerOptions options = default ) =>
        ToString( new Source( element ), options );

    // JsonNode

    /// <summary>Returns the canonical form of a node as UTF-8.</summary>
    /// <param name="node">The node to canonicalize. <see langword="null"/> is the JSON value <c>null</c>.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <returns>The canonical form, encoded as UTF-8.</returns>
    /// <exception cref="JsonCanonicalizationException">The node has no canonical form.</exception>
    public static byte[] Canonicalize( JsonNode node, JsonCanonicalizerOptions options = default ) =>
        ToArray( new Source( node ), options );

    /// <summary>Writes the canonical form of a node to a buffer as UTF-8.</summary>
    /// <param name="node">The node to canonicalize. <see langword="null"/> is the JSON value <c>null</c>.</param>
    /// <param name="destination">The buffer to write to. Nothing is written to it when this method throws.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <exception cref="ArgumentNullException"><paramref name="destination"/> is <see langword="null"/>.</exception>
    /// <exception cref="JsonCanonicalizationException">The node has no canonical form.</exception>
    public static void Canonicalize( JsonNode node, IBufferWriter<byte> destination, JsonCanonicalizerOptions options = default ) =>
        WriteTo( destination, new Source( node ), options );

    /// <summary>Returns the canonical form of a node as a string.</summary>
    /// <param name="node">The node to canonicalize. <see langword="null"/> is the JSON value <c>null</c>.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <returns>The canonical form. Encode it as UTF-8 to hash or sign it.</returns>
    /// <exception cref="JsonCanonicalizationException">The node has no canonical form.</exception>
    public static string CanonicalizeToString( JsonNode node, JsonCanonicalizerOptions options = default ) =>
        ToString( new Source( node ), options );

    // UTF-8 text

    /// <summary>Returns the canonical form of UTF-8 JSON text as UTF-8.</summary>
    /// <param name="utf8Json">    /// The JSON text. Comments and trailing commas are errors, and so is nesting of more than 64 levels.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <returns>The canonical form, encoded as UTF-8.</returns>
    /// <exception cref="JsonException">The text is not valid JSON.</exception>
    /// <exception cref="JsonCanonicalizationException">The JSON has no canonical form.</exception>
    public static byte[] Canonicalize( ReadOnlySpan<byte> utf8Json, JsonCanonicalizerOptions options = default ) =>
        ToArray( new Source( utf8Json ), options );

    /// <summary>Writes the canonical form of UTF-8 JSON text to a buffer as UTF-8.</summary>
    /// <param name="utf8Json">    /// The JSON text. Comments and trailing commas are errors, and so is nesting of more than 64 levels.</param>
    /// <param name="destination">The buffer to write to. Nothing is written to it when this method throws.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <exception cref="ArgumentNullException"><paramref name="destination"/> is <see langword="null"/>.</exception>
    /// <exception cref="JsonException">The text is not valid JSON.</exception>
    /// <exception cref="JsonCanonicalizationException">The JSON has no canonical form.</exception>
    public static void Canonicalize( ReadOnlySpan<byte> utf8Json, IBufferWriter<byte> destination, JsonCanonicalizerOptions options = default ) =>
        WriteTo( destination, new Source( utf8Json ), options );

    /// <summary>Returns the canonical form of UTF-8 JSON text as a string.</summary>
    /// <param name="utf8Json">    /// The JSON text. Comments and trailing commas are errors, and so is nesting of more than 64 levels.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <returns>The canonical form. Encode it as UTF-8 to hash or sign it.</returns>
    /// <exception cref="JsonException">The text is not valid JSON.</exception>
    /// <exception cref="JsonCanonicalizationException">The JSON has no canonical form.</exception>
    public static string CanonicalizeToString( ReadOnlySpan<byte> utf8Json, JsonCanonicalizerOptions options = default ) =>
        ToString( new Source( utf8Json ), options );

    // Text

    /// <summary>Returns the canonical form of JSON text as UTF-8.</summary>
    /// <param name="json">    /// The JSON text. Comments and trailing commas are errors, and so is nesting of more than 64 levels.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <returns>The canonical form, encoded as UTF-8.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="json"/> is <see langword="null"/>.</exception>
    /// <exception cref="JsonException">The text is not valid JSON.</exception>
    /// <exception cref="JsonCanonicalizationException">The JSON has no canonical form.</exception>
    public static byte[] Canonicalize( string json, JsonCanonicalizerOptions options = default ) =>
        ToArray( new Source( json ), options );

    /// <summary>Writes the canonical form of JSON text to a buffer as UTF-8.</summary>
    /// <param name="json">    /// The JSON text. Comments and trailing commas are errors, and so is nesting of more than 64 levels.</param>
    /// <param name="destination">The buffer to write to. Nothing is written to it when this method throws.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <exception cref="ArgumentNullException"><paramref name="destination"/> or <paramref name="json"/> is <see langword="null"/>.</exception>
    /// <exception cref="JsonException">The text is not valid JSON.</exception>
    /// <exception cref="JsonCanonicalizationException">The JSON has no canonical form.</exception>
    public static void Canonicalize( string json, IBufferWriter<byte> destination, JsonCanonicalizerOptions options = default ) =>
        WriteTo( destination, new Source( json ), options );

    /// <summary>Returns the canonical form of JSON text as a string.</summary>
    /// <param name="json">    /// The JSON text. Comments and trailing commas are errors, and so is nesting of more than 64 levels.</param>
    /// <param name="options">Options that control the conversion.</param>
    /// <returns>The canonical form. Encode it as UTF-8 to hash or sign it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="json"/> is <see langword="null"/>.</exception>
    /// <exception cref="JsonException">The text is not valid JSON.</exception>
    /// <exception cref="JsonCanonicalizationException">The JSON has no canonical form.</exception>
    public static string CanonicalizeToString( string json, JsonCanonicalizerOptions options = default ) =>
        ToString( new Source( json ), options );

    // Implementation

    private static byte[] ToArray( Source source, JsonCanonicalizerOptions options )
    {
        var writer = new CanonicalWriter( options );

        try
        {
            source.Read( ref writer );
            return writer.WrittenSpan.ToArray();
        }
        finally
        {
            writer.Dispose();
        }
    }

    private static void WriteTo( IBufferWriter<byte> destination, Source source, JsonCanonicalizerOptions options )
    {
        ThrowIf.Null( destination );

        var writer = new CanonicalWriter( options );

        try
        {
            source.Read( ref writer );
            destination.Write( writer.WrittenSpan );
        }
        finally
        {
            writer.Dispose();
        }
    }

    private static string ToString( Source source, JsonCanonicalizerOptions options )
    {
        var writer = new CanonicalWriter( options );

        try
        {
            source.Read( ref writer );
            return Encoding.UTF8.GetString( writer.WrittenSpan );
        }
        finally
        {
            writer.Dispose();
        }
    }

    /// <summary>One of the types that can be canonicalized.</summary>
    private readonly ref struct Source
    {
        private enum SourceKind
        {
            Element,
            Node,
            Utf8Text,
            Text
        }

        private readonly SourceKind _kind;
        private readonly JsonElement _element;
        private readonly JsonNode _node;
        private readonly ReadOnlySpan<byte> _utf8Json;
        private readonly string _json;

        public Source( JsonElement element ) : this()
        {
            _kind = SourceKind.Element;
            _element = element;
        }

        public Source( JsonNode node ) : this()
        {
            _kind = SourceKind.Node;
            _node = node;
        }

        public Source( ReadOnlySpan<byte> utf8Json ) : this()
        {
            _kind = SourceKind.Utf8Text;
            _utf8Json = utf8Json;
        }

        public Source( string json ) : this()
        {
            ThrowIf.Null( json );

            _kind = SourceKind.Text;
            _json = json;
        }

        public void Read( ref CanonicalWriter writer )
        {
            switch ( _kind )
            {
                case SourceKind.Element:
                    CanonicalReader.ReadElement( _element, ref writer );
                    break;
                case SourceKind.Node:
                    CanonicalReader.ReadNode( _node, ref writer );
                    break;
                case SourceKind.Utf8Text:
                    CanonicalReader.ReadText( _utf8Json, ref writer );
                    break;
                case SourceKind.Text:
                    CanonicalReader.ReadText( _json, ref writer );
                    break;
            }
        }
    }
}
