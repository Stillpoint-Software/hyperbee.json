using System.Text;
using Hyperbee.Json.Internal;
using Hyperbee.Json.Path;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Pointer;

/// <summary>
/// Options for <see cref="JsonPathPointerConverter"/>.
/// </summary>
[Flags]
public enum JsonPointerConvertOptions
{
    /// <summary>
    /// A plain pointer, or a path that uses dots where it can.
    /// </summary>
    Default = 0x00,

    /// <summary>
    /// Returns the pointer as a URI fragment, such as <c>#/store/book/0</c>.
    /// </summary>
    Fragment = 0x01,

    /// <summary>
    /// Returns the path as an RFC 9535 normalized path, such as <c>$['store']['book'][0]</c>.
    /// </summary>
    Normalized = 0x02,
}

/// <summary>
/// Converts between JSON Pointer (RFC 6901) and JSONPath (RFC 9535).
/// </summary>
public static class JsonPathPointerConverter
{
    /// <summary>
    /// Converts a path that identifies one location to a pointer.
    /// </summary>
    /// <param name="jsonPath">The path, such as <c>$.store.book[0]</c>.</param>
    /// <param name="options">Use <see cref="JsonPointerConvertOptions.Fragment"/> for a URI fragment.</param>
    /// <returns>The pointer. The root <c>$</c> gives an empty pointer, or <c>#</c> as a fragment.</returns>
    /// <exception cref="NotSupportedException">
    /// The path is not valid, can match several values, or has a negative index. A pointer cannot express the last two.
    /// </exception>
    public static string ConvertJsonPathToJsonPointer( ReadOnlySpan<char> jsonPath, JsonPointerConvertOptions options = JsonPointerConvertOptions.Default )
    {
        var builder = new StringBuilder( jsonPath.Length + 8 );

        if ( !jsonPath.IsEmpty )
            AppendPointer( builder, jsonPath );

        var pointer = builder.ToString();

        return (options & JsonPointerConvertOptions.Fragment) != 0
            ? PointerText.EncodeFragment( pointer.AsSpan() )
            : pointer;
    }

    private static void AppendPointer( StringBuilder builder, ReadOnlySpan<char> jsonPath )
    {
        var query = Rfc9535QueryParser.Parse( jsonPath );

        if ( jsonPath[0] != '$' || !query.Normalized )
            throw new NotSupportedException( $"The path '{jsonPath.ToString()}' can match more than one location, so it has no JSON Pointer." );

        for ( var segment = query.Segments.Next; !segment.IsFinal; segment = segment.Next )
        {
            var (value, kind) = segment.Selectors[0];

            if ( kind == SelectorKind.Index && value[0] == '-' )
                throw new NotSupportedException( $"The path '{jsonPath.ToString()}' has a negative index, which JSON Pointer does not support." );

            PointerText.AppendEscaped( builder, value.AsSpan() );
        }
    }

    /// <summary>
    /// Converts a pointer to a path.
    /// </summary>
    /// <param name="jsonPointer">The pointer, or its URI fragment form.</param>
    /// <param name="options">Use <see cref="JsonPointerConvertOptions.Normalized"/> for a normalized path.</param>
    /// <returns>The path. An empty pointer gives <c>$</c>.</returns>
    /// <remarks>
    /// A pointer does not say if <c>/0</c> is an array index or a property name, and a path must. A segment that
    /// can be an array index becomes one.
    /// </remarks>
    /// <exception cref="FormatException">The text is not a valid pointer.</exception>
    public static string ConvertJsonPointerToJsonPath( ReadOnlySpan<char> jsonPointer, JsonPointerConvertOptions options = JsonPointerConvertOptions.Default )
    {
        var normalized = (options & JsonPointerConvertOptions.Normalized) != 0;
        var builder = new StringBuilder( "$", jsonPointer.Length + 16 );

        foreach ( var segment in JsonPointer.Parse( jsonPointer ).Segments )
        {
            if ( JsonPointer.TryParseIndex( segment.AsSpan(), out _ ) )
                builder.Append( '[' ).Append( segment ).Append( ']' );
            else if ( !normalized && IsShorthandName( segment ) )
                builder.Append( '.' ).Append( segment );
            else
                AppendQuotedName( builder, segment );
        }

        return builder.ToString();
    }

    // The names that RFC 9535 allows after a dot

    private static bool IsShorthandName( string name )
    {
        if ( name.Length == 0 || CharEx.IsAsciiDigit( name[0] ) )
            return false;

        foreach ( var c in name )
        {
            if ( c is not (>= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '_' or >= '\u0080') )
                return false;
        }

        return true;
    }

    // The escapes of a normalized path, RFC 9535 section 2.7

    private static void AppendQuotedName( StringBuilder builder, string name )
    {
        builder.Append( "['" );

        foreach ( var c in name )
        {
            switch ( c )
            {
                case '\'':
                    builder.Append( @"\'" );
                    break;
                case '\\':
                    builder.Append( @"\\" );
                    break;
                case '\b':
                    builder.Append( @"\b" );
                    break;
                case '\f':
                    builder.Append( @"\f" );
                    break;
                case '\n':
                    builder.Append( @"\n" );
                    break;
                case '\r':
                    builder.Append( @"\r" );
                    break;
                case '\t':
                    builder.Append( @"\t" );
                    break;
                case < ' ':
                    builder.Append( @"\u00" ).Append( ((int) c).ToString( "x2" ) );
                    break;
                default:
                    builder.Append( c );
                    break;
            }
        }

        builder.Append( "']" );
    }
}
