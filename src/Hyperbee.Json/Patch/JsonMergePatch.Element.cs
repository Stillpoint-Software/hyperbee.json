using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using Hyperbee.Json.Extensions;
#if !NETSTANDARD
using System.Runtime.InteropServices;
#endif

namespace Hyperbee.Json.Patch;

public static partial class JsonMergePatch
{
    // Apply

    private static JsonElement ApplyElement( JsonElement target, JsonElement patch )
    {
        if ( patch.ValueKind != JsonValueKind.Object )
            return patch.Clone();

        var output = ElementWriter.Rent();

        try
        {
            WriteMerged( output.Json, target, patch, raw: true );
            return output.ToElement();
        }
        finally
        {
            output.Return();
        }
    }

    private static void WriteChange( Utf8JsonWriter writer, JsonElement target, JsonElement change, bool raw )
    {
        if ( change.ValueKind == JsonValueKind.Object )
            WriteMerged( writer, target, change, raw );
        else
            WriteValue( writer, change, raw );
    }

    // Writes the target's properties in order, then the ones that only the patch has. The target may be any value.
    private static void WriteMerged( Utf8JsonWriter writer, JsonElement target, JsonElement patch, bool raw )
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var patchProperties = new PropertyFinder( patch, target );
        var hasProperties = target.ValueKind == JsonValueKind.Object;

        writer.WriteStartObject();

        if ( hasProperties )
        {
            foreach ( var property in target.EnumerateObject() )
            {
                if ( !patchProperties.TryFind( property, out var change ) )
                {
                    WriteName( writer, property );
                    WriteValue( writer, property.Value, raw );
                }
                else if ( change.ValueKind != JsonValueKind.Null )
                {
                    WriteName( writer, property );
                    WriteChange( writer, property.Value, change, raw );
                }
            }
        }

        foreach ( var property in patch.EnumerateObject() )
        {
            if ( property.Value.ValueKind == JsonValueKind.Null )
                continue;

            if ( hasProperties ? !patchProperties.IsMissingFrom( target, property ) : !patchProperties.IsLast( property ) )
                continue;

            WriteName( writer, property );
            WriteChange( writer, default, property.Value, raw );
        }

        writer.WriteEndObject();

        patchProperties.Dispose();
    }

    // Create

    private static bool CreateElement( JsonElement source, JsonElement target, NullMode nulls, out JsonElement patch )
    {
        if ( target.ValueKind != JsonValueKind.Object )
        {
            patch = target.Clone();
            return true;
        }

        var output = ElementWriter.Rent();

        try
        {
            output.Json.WriteStartObject();

            var created = source.ValueKind == JsonValueKind.Object
                ? TryWriteChanges( output, source, target, nulls )
                : TryWriteCopy( output, target, nulls );

            if ( !created )
            {
                patch = default;
                return false;
            }

            output.Json.WriteEndObject();
            patch = output.ToElement();
            return true;
        }
        finally
        {
            output.Return();
        }
    }

    private static bool TryWriteChanges( ElementWriter output, JsonElement source, JsonElement target, NullMode nulls )
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var sourceProperties = new PropertyFinder( source, target );
        var targetProperties = new PropertyFinder( target, default );

        foreach ( var property in target.EnumerateObject() )
        {
            var value = property.Value;
            var exists = sourceProperties.TryFind( property, out var sourceValue );

            if ( value.ValueKind != JsonValueKind.Object && exists && AreEqual( sourceValue, value ) )
                continue;

            if ( !targetProperties.IsLast( property ) )
                continue;

            switch ( value.ValueKind )
            {
                case JsonValueKind.Null when nulls == NullMode.Omit:
                    if ( exists )
                    {
                        output.WriteName( property );
                        output.Json.WriteNullValue();
                    }

                    break;

                case JsonValueKind.Null:
                    return output.FailOnNull( property, nulls );

                case JsonValueKind.Object:
                    output.Enter( property );

                    if ( exists && sourceValue.ValueKind == JsonValueKind.Object )
                    {
                        if ( !TryWriteChanges( output, sourceValue, value, nulls ) )
                            return false;
                    }
                    else
                    {
                        output.Open();

                        if ( !TryWriteCopy( output, value, nulls ) )
                            return false;
                    }

                    output.Leave();
                    break;

                default:
                    output.WriteName( property );
                    WriteValue( output.Json, value, raw: true );
                    break;
            }
        }

        foreach ( var property in source.EnumerateObject() )
        {
            if ( !sourceProperties.IsMissingFrom( target, property ) )
                continue;

            output.WriteName( property );
            output.Json.WriteNullValue();
        }

        sourceProperties.Dispose();
        targetProperties.Dispose();
        return true;
    }

    // Writes the properties of an object that is new in the target. Null properties can't be written.
    private static bool TryWriteCopy( ElementWriter output, JsonElement value, NullMode nulls )
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var properties = new PropertyFinder( value, default );

        foreach ( var property in value.EnumerateObject() )
        {
            if ( !properties.IsLast( property ) )
                continue;

            switch ( property.Value.ValueKind )
            {
                case JsonValueKind.Null when nulls == NullMode.Omit:
                    break;

                case JsonValueKind.Null:
                    return output.FailOnNull( property, nulls );

                case JsonValueKind.Object:
                    output.Enter( property );
                    output.Open();

                    if ( !TryWriteCopy( output, property.Value, nulls ) )
                        return false;

                    output.Leave();
                    break;

                default:
                    output.WriteName( property );
                    WriteValue( output.Json, property.Value, raw: true );
                    break;
            }
        }

        properties.Dispose();
        return true;
    }

    // Helpers

    private static bool AreEqual( JsonElement left, JsonElement right )
    {
#if NETSTANDARD
        return left.DeepEquals( right );
#else
        return JsonElement.DeepEquals( left, right );
#endif
    }

    private static void WriteName( Utf8JsonWriter writer, JsonProperty property )
    {
#if !NETSTANDARD
        var name = JsonMarshal.GetRawUtf8PropertyName( property );

        if ( !name.Contains( (byte) '\\' ) )
        {
            writer.WritePropertyName( name );
            return;
        }
#endif
        writer.WritePropertyName( property.Name );
    }

    // Raw copies the original text, comments included, so it is only for output that is parsed again
    private static void WriteValue( Utf8JsonWriter writer, JsonElement value, bool raw )
    {
#if !NETSTANDARD
        if ( raw )
        {
            writer.WriteRawValue( JsonMarshal.GetRawUtf8Value( value ), skipInputValidation: true );
            return;
        }
#endif
        value.WriteTo( writer );
    }

    // A reusable writer over a pooled buffer. It writes the nested objects of a patch only once they have a change.
    private sealed class ElementWriter : IBufferWriter<byte>
    {
        private const int InitialCapacity = 1024;

        [ThreadStatic]
        private static ElementWriter _cached;

        private byte[] _buffer = [];
        private int _written;

        private JsonProperty[] _path = new JsonProperty[8]; // the objects around the current property
        private int _depth;
        private int _opened; // how many of them are written

        public Utf8JsonWriter Json { get; }

        private ElementWriter()
        {
            Json = new Utf8JsonWriter( this, new JsonWriterOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // the output is only parsed again
                MaxDepth = int.MaxValue,
                SkipValidation = true
            } );
        }

        public static ElementWriter Rent()
        {
            var writer = _cached ?? new ElementWriter();
            _cached = null;

            return writer;
        }

        public void Return()
        {
            Json.Reset();

            // the same care as System.Text.Json, which does not leave documents in the shared pool
            _buffer.AsSpan( 0, _written ).Clear();

            if ( _buffer.Length > 0 )
                ArrayPool<byte>.Shared.Return( _buffer );

            _buffer = [];
            _written = 0;

            Array.Clear( _path, 0, _depth );
            _depth = 0;
            _opened = 0;

            _cached = this;
        }

        public JsonElement ToElement()
        {
            Json.Flush();

            // copied text can have the comments and trailing commas that the original document was allowed to have
            var reader = new Utf8JsonReader( _buffer.AsSpan( 0, _written ), new JsonReaderOptions
            {
                AllowTrailingCommas = true,
                CommentHandling = JsonCommentHandling.Skip,
                MaxDepth = int.MaxValue
            } );

            return JsonElement.ParseValue( ref reader );
        }

        public void Enter( JsonProperty property )
        {
            if ( _depth == _path.Length )
                Array.Resize( ref _path, _depth * 2 );

            _path[_depth++] = property;
        }

        public void Open()
        {
            for ( ; _opened < _depth; _opened++ )
            {
                JsonMergePatch.WriteName( Json, _path[_opened] );
                Json.WriteStartObject();
            }
        }

        public void Leave()
        {
            if ( _opened == _depth )
            {
                Json.WriteEndObject();
                _opened--;
            }

            _path[--_depth] = default;
        }

        public void WriteName( JsonProperty property )
        {
            Open();
            JsonMergePatch.WriteName( Json, property );
        }

        public bool FailOnNull( JsonProperty property, NullMode nulls )
        {
            if ( nulls == NullMode.Fail )
                return false;

            var path = string.Concat( _path.Take( _depth ).Append( property ).Select( x => ToSegment( x.Name ) ) );
            throw NullNotSupported( path );
        }

        void IBufferWriter<byte>.Advance( int count ) => _written += count;

        Memory<byte> IBufferWriter<byte>.GetMemory( int sizeHint )
        {
            EnsureCapacity( sizeHint );
            return _buffer.AsMemory( _written );
        }

        Span<byte> IBufferWriter<byte>.GetSpan( int sizeHint )
        {
            EnsureCapacity( sizeHint );
            return _buffer.AsSpan( _written );
        }

        private void EnsureCapacity( int sizeHint )
        {
            var required = checked(_written + Math.Max( sizeHint, 1 ));

            if ( required <= _buffer.Length )
                return;

            // required can be over a third of the largest array, so do not let the doubled size overflow
            var capacity = (int) Math.Min( Math.Max( _buffer.Length * 2L, InitialCapacity ), int.MaxValue / 2 );
            var buffer = ArrayPool<byte>.Shared.Rent( Math.Max( required, capacity ) );

            _buffer.AsSpan( 0, _written ).CopyTo( buffer );
            _buffer.AsSpan( 0, _written ).Clear();

            if ( _buffer.Length > 0 )
                ArrayPool<byte>.Shared.Return( _buffer );

            _buffer = buffer;
        }
    }
}
