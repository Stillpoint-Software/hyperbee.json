using System.Buffers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
#if !NETSTANDARD
using System.Runtime.InteropServices;
using System.Text.Unicode;
#endif

namespace Hyperbee.Json.Canonicalization;

/// <summary>
/// Reads JSON from text, a <see cref="JsonElement"/>, or a <see cref="JsonNode"/> into a <see cref="CanonicalWriter"/>.
/// </summary>
/// <remarks>
/// Nothing here recurses, so a deeply nested value can't overflow the stack.
/// </remarks>
internal static class CanonicalReader
{
    private static readonly UTF8Encoding StrictUtf8 = new( encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true );

    // For text that was parsed before, with whatever comments, trailing commas, and depth the parser allowed.
    private static readonly JsonReaderOptions ParsedJsonOptions = new()
    {
        AllowTrailingCommas = true,
        CommentHandling = JsonCommentHandling.Skip,
        MaxDepth = int.MaxValue
    };

    public static void ReadText( ReadOnlySpan<byte> utf8Json, ref CanonicalWriter writer )
    {
        ReadJson( utf8Json, default, ref writer );
    }

    public static void ReadText( string json, ref CanonicalWriter writer )
    {
        ReadText( json, default, ref writer );
    }

    private static void ReadText( string json, JsonReaderOptions options, ref CanonicalWriter writer )
    {
        var bytes = ArrayPool<byte>.Shared.Rent( StrictUtf8.GetMaxByteCount( json.Length ) );

        try
        {
            var length = StrictUtf8.GetBytes( json, bytes );
            ReadJson( bytes.AsSpan( 0, length ), options, ref writer );
        }
        catch ( EncoderFallbackException ex )
        {
            throw InvalidText( ex );
        }
        finally
        {
            ArrayPool<byte>.Shared.Return( bytes, clearArray: true );
        }
    }

    public static void ReadElement( JsonElement element, ref CanonicalWriter writer )
    {
        if ( element.ValueKind == JsonValueKind.Undefined )
            throw new JsonCanonicalizationException( "An undefined JsonElement has no canonical form." );

#if !NETSTANDARD
        var utf8Json = JsonMarshal.GetRawUtf8Value( element );
        ThrowIfInvalidUtf8( utf8Json ); // the parser lets invalid UTF-8 inside strings through

        writer.Reserve( utf8Json.Length );

        if ( element.ValueKind is JsonValueKind.Object or JsonValueKind.Array )
            WalkElement( element, ref writer );
        else
            ReadScalar( element, ref writer );
#else
        string text;

        try
        {
            text = element.GetRawText();
        }
        catch ( InvalidOperationException ex ) when ( ex is not ObjectDisposedException )
        {
            throw InvalidText( ex );
        }

        ReadText( text, ParsedJsonOptions, ref writer );
#endif
    }

#if !NETSTANDARD
    // The document already knows where every value starts and ends, so walking its elements is faster than reading the
    // text again. Names and values come straight from the text, without creating strings.
    private static void WalkElement( JsonElement element, ref CanonicalWriter writer )
    {
        var frames = ArrayPool<ElementFrame>.Shared.Rent( 16 );
        var depth = 0;

        try
        {
            while ( true )
            {
                if ( element.ValueKind is JsonValueKind.Object or JsonValueKind.Array )
                {
                    if ( depth == frames.Length )
                        Grow( ref frames );

                    frames[depth++].Start( element, ref writer );
                }
                else
                {
                    ReadScalar( element, ref writer );
                }

                while ( !frames[depth - 1].MoveNext( ref writer, out element ) )
                {
                    if ( --depth == 0 )
                        return;
                }
            }
        }
        finally
        {
            ArrayPool<ElementFrame>.Shared.Return( frames, clearArray: true ); // the frames refer to the document
        }
    }

    private static void ReadScalar( JsonElement element, ref CanonicalWriter writer )
    {
        switch ( element.ValueKind )
        {
            case JsonValueKind.String:
                var text = JsonMarshal.GetRawUtf8Value( element )[1..^1];
                writer.WriteString( text, escaped: text.Contains( (byte) '\\' ) );
                break;
            case JsonValueKind.Number:
                writer.WriteNumber( JsonMarshal.GetRawUtf8Value( element ) );
                break;
            case JsonValueKind.True:
                writer.WriteBoolean( true );
                break;
            case JsonValueKind.False:
                writer.WriteBoolean( false );
                break;
            default:
                writer.WriteNull();
                break;
        }
    }

    /// <summary>A position in an array or object element.</summary>
    private struct ElementFrame
    {
        private bool _isObject;
        private JsonElement.ObjectEnumerator _properties;
        private JsonElement.ArrayEnumerator _items;

        public void Start( JsonElement element, ref CanonicalWriter writer )
        {
            _isObject = element.ValueKind == JsonValueKind.Object;

            if ( _isObject )
            {
                _properties = element.EnumerateObject();
                writer.StartObject();
            }
            else
            {
                _items = element.EnumerateArray();
                writer.StartArray();
            }
        }

        // Moves to the next child and writes its name, or closes the array or object after the last one.
        public bool MoveNext( ref CanonicalWriter writer, out JsonElement element )
        {
            if ( !_isObject )
            {
                if ( _items.MoveNext() )
                {
                    element = _items.Current;
                    return true;
                }

                writer.EndArray();
                element = default;
                return false;
            }

            if ( _properties.MoveNext() )
            {
                var property = _properties.Current;
                var name = JsonMarshal.GetRawUtf8PropertyName( property );

                writer.WriteName( name, escaped: name.Contains( (byte) '\\' ) );
                element = property.Value;
                return true;
            }

            writer.EndObject();
            element = default;
            return false;
        }
    }
#endif

    private static void ReadJson( ReadOnlySpan<byte> utf8Json, JsonReaderOptions options, ref CanonicalWriter writer )
    {
        // Utf8JsonReader passes invalid UTF-8 inside strings through
        ThrowIfInvalidUtf8( utf8Json );

        // The canonical form is rarely longer than the text
        writer.Reserve( utf8Json.Length );

        var reader = new Utf8JsonReader( utf8Json, options );

        while ( reader.Read() )
        {
            switch ( reader.TokenType )
            {
                case JsonTokenType.StartObject:
                    writer.StartObject();
                    break;
                case JsonTokenType.EndObject:
                    writer.EndObject();
                    break;
                case JsonTokenType.StartArray:
                    writer.StartArray();
                    break;
                case JsonTokenType.EndArray:
                    writer.EndArray();
                    break;
                case JsonTokenType.PropertyName:
                    writer.WriteName( reader.ValueSpan, reader.ValueIsEscaped );
                    break;
                case JsonTokenType.String:
                    writer.WriteString( reader.ValueSpan, reader.ValueIsEscaped );
                    break;
                case JsonTokenType.Number:
                    writer.WriteNumber( reader.ValueSpan );
                    break;
                case JsonTokenType.True:
                    writer.WriteBoolean( true );
                    break;
                case JsonTokenType.False:
                    writer.WriteBoolean( false );
                    break;
                case JsonTokenType.Null:
                    writer.WriteNull();
                    break;
            }
        }
    }

    private static void ThrowIfInvalidUtf8( ReadOnlySpan<byte> utf8Json )
    {
#if NETSTANDARD
        try
        {
            StrictUtf8.GetCharCount( utf8Json );
        }
        catch ( DecoderFallbackException ex )
        {
            throw InvalidText( ex );
        }
#else
        if ( !Utf8.IsValid( utf8Json ) )
            throw InvalidText();
#endif
    }

    private static JsonCanonicalizationException InvalidText( Exception innerException = null ) =>
        new( "The JSON text is not valid Unicode.", innerException );

    // Nodes

    public static void ReadNode( JsonNode node, ref CanonicalWriter writer )
    {
        var frames = ArrayPool<NodeFrame>.Shared.Rent( 16 );
        var depth = 0;
        ValueBuffer valueBuffer = null;

        try
        {
            while ( true )
            {
                switch ( node )
                {
                    case null:
                        writer.WriteNull();
                        break;

                    case JsonObject or JsonArray:
                        if ( depth == frames.Length )
                            Grow( ref frames );

                        frames[depth++] = NodeFrame.Start( node, ref writer );
                        break;

                    default:
                        ReadValue( (JsonValue) node, ref valueBuffer, ref writer );
                        break;
                }

                while ( depth > 0 && !frames[depth - 1].MoveNext( ref writer, out node ) )
                    depth--;

                if ( depth == 0 )
                    return;
            }
        }
        finally
        {
            valueBuffer?.Dispose();
            ArrayPool<NodeFrame>.Shared.Return( frames, clearArray: true );
        }
    }

    private static void Grow<T>( ref T[] frames )
    {
        var larger = ArrayPool<T>.Shared.Rent( frames.Length * 2 );
        frames.CopyTo( larger, 0 );

        ArrayPool<T>.Shared.Return( frames, clearArray: true );
        frames = larger;
    }

    private static void ReadValue( JsonValue value, ref ValueBuffer valueBuffer, ref CanonicalWriter writer )
    {
        // The types a node most often holds. None of them convert, so each one matches only its own kind of node.
        if ( value.TryGetValue( out JsonElement element ) )
        {
            ReadElement( element, ref writer );
            return;
        }

        if ( value.TryGetValue( out string text ) )
        {
            writer.WriteString( text );
            return;
        }

        if ( value.TryGetValue( out char character ) )
        {
            writer.WriteString( character.ToString() );
            return;
        }

        if ( value.GetValueKind() == JsonValueKind.Number )
        {
            if ( value.TryGetValue( out int int32 ) )
            {
                writer.WriteNumber( (long) int32 );
                return;
            }

            if ( value.TryGetValue( out long int64 ) )
            {
                writer.WriteNumber( int64 );
                return;
            }

            if ( value.TryGetValue( out double number ) )
            {
                writer.WriteNumber( number );
                return;
            }
        }

        // Anything else has the canonical form of the JSON that System.Text.Json writes for it
        valueBuffer ??= new ValueBuffer();
        ReadJson( valueBuffer.Write( value ), ParsedJsonOptions, ref writer );
    }

    /// <summary>A place to serialize values to, kept for the rest of the document.</summary>
    private sealed class ValueBuffer : IDisposable
    {
        private readonly ArrayBufferWriter<byte> _buffer = new();
        private readonly Utf8JsonWriter _writer;

        public ValueBuffer() => _writer = new Utf8JsonWriter( _buffer );

        public ReadOnlySpan<byte> Write( JsonValue value )
        {
            _buffer.Clear();
            _writer.Reset();

            try
            {
                value.WriteTo( _writer );
            }
            catch ( ArgumentException ex )
            {
                throw new JsonCanonicalizationException( "A value can't be written as JSON.", ex ); // such as float.NaN
            }

            _writer.Flush();
            return _buffer.WrittenSpan;
        }

        public void Dispose() => _writer.Dispose();
    }

    /// <summary>A position in an array or object.</summary>
    private struct NodeFrame
    {
        private JsonArray _array;
        private int _index;
        private int _count;

#if !NETSTANDARD
        private JsonObject _object;
#else
        private IEnumerator<KeyValuePair<string, JsonNode>> _properties;
#endif

        public static NodeFrame Start( JsonNode node, ref CanonicalWriter writer )
        {
            var frame = new NodeFrame();

            if ( node is JsonArray array )
            {
                frame._array = array;
                frame._count = array.Count;
                writer.StartArray();
                return frame;
            }

            var jsonObject = (JsonObject) node;

            try
            {
                // A node made by JsonNode.Parse reads its properties on first use, and that finds bad names
                frame._count = jsonObject.Count;
            }
            catch ( ArgumentException ex )
            {
                throw new JsonCanonicalizationException( "The object has more than one property with the same name.", ex );
            }
            catch ( InvalidOperationException ex ) when ( ex is not ObjectDisposedException )
            {
                throw new JsonCanonicalizationException( "A property name is not valid Unicode.", ex );
            }

#if !NETSTANDARD
            frame._object = jsonObject;
#else
            frame._properties = jsonObject.GetEnumerator();
#endif
            writer.StartObject();
            return frame;
        }

        // Moves to the next child and writes its name, or closes the array or object after the last one.
        public bool MoveNext( ref CanonicalWriter writer, out JsonNode node )
        {
            if ( _index == _count )
            {
                node = null;

                if ( _array != null )
                    writer.EndArray();
                else
                    writer.EndObject();

                return false;
            }

            if ( _array != null )
            {
                node = _array[_index++];
                return true;
            }

#if !NETSTANDARD
            var property = _object.GetAt( _index++ );
#else
            _properties.MoveNext();
            _index++;
            var property = _properties.Current;
#endif
            writer.WriteName( property.Key );
            node = property.Value;
            return true;
        }
    }
}
