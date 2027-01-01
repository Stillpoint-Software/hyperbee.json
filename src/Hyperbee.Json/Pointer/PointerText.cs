using System.Buffers;
using System.Text;
using Hyperbee.Json.Internal;

namespace Hyperbee.Json.Pointer;

/// <summary>
/// The RFC 6901 grammar: what makes a pointer valid, and how its text is escaped.
/// </summary>
internal static class PointerText
{
    internal const int StackLength = 256;

    private static readonly UTF8Encoding StrictUtf8 = new( encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true );

    // A pointer is empty or starts with `/`, and `~` is always followed by `0` or `1`. It is Unicode text, so a
    // surrogate must be a part of a pair.

    public static bool IsValid( ReadOnlySpan<char> pointer )
    {
        if ( pointer.IsEmpty )
            return true;

        return pointer[0] == '/' && HasValidEscapes( pointer ) && HasValidSurrogates( pointer );
    }

    private static bool HasValidEscapes( ReadOnlySpan<char> pointer )
    {
        int index;

        while ( (index = pointer.IndexOf( '~' )) >= 0 )
        {
            if ( index + 1 == pointer.Length || pointer[index + 1] is not ('0' or '1') )
                return false;

            pointer = pointer[(index + 2)..];
        }

        return true;
    }

    private static bool HasValidSurrogates( ReadOnlySpan<char> text )
    {
#if !NETSTANDARD
        if ( !text.ContainsAnyInRange( '\uD800', '\uDFFF' ) )
            return true;
#endif
        for ( var i = 0; i < text.Length; i++ )
        {
            if ( !char.IsSurrogate( text[i] ) )
                continue;

            if ( i + 1 == text.Length || !char.IsSurrogatePair( text[i], text[i + 1] ) )
                return false;

            i++;
        }

        return true;
    }

    /// <summary>
    /// Reads an array index, which is <c>0</c>, or digits that do not start with <c>0</c>.
    /// </summary>
    public static bool TryParseIndex( ReadOnlySpan<char> segment, out int index )
    {
        index = 0;

        if ( segment.IsEmpty || segment.Length > 10 || segment[0] == '0' && segment.Length > 1 )
            return false;

        long value = 0;

        foreach ( var c in segment )
        {
            if ( !CharEx.IsAsciiDigit( c ) )
                return false;

            value = value * 10 + (c - '0');
        }

        if ( value > int.MaxValue )
            return false;

        index = (int) value;
        return true;
    }

    /// <summary>
    /// Takes the first segment from a valid pointer that is not empty. The segment is still escaped.
    /// </summary>
    public static ReadOnlySpan<char> TakeSegment( ref ReadOnlySpan<char> pointer )
    {
        var rest = pointer[1..];
        var end = rest.IndexOf( '/' );

        if ( end < 0 )
        {
            pointer = default;
            return rest;
        }

        pointer = rest[end..];
        return rest[..end];
    }

    public static int Unescape( ReadOnlySpan<char> segment, Span<char> destination )
    {
        var written = 0;

        for ( var i = 0; i < segment.Length; i++ )
        {
            var c = segment[i];

            if ( c == '~' )
                c = segment[++i] == '0' ? '~' : '/';

            destination[written++] = c;
        }

        return written;
    }

    public static string Unescape( ReadOnlySpan<char> segment )
    {
        if ( segment.IndexOf( '~' ) < 0 )
            return segment.ToString();

        var buffer = segment.Length <= StackLength ? stackalloc char[segment.Length] : new char[segment.Length];
        return buffer[..Unescape( segment, buffer )].ToString();
    }

    public static void AppendEscaped( StringBuilder builder, ReadOnlySpan<char> segment )
    {
        builder.Append( '/' );

        while ( true )
        {
            var index = segment.IndexOfAny( '~', '/' );

            if ( index < 0 )
            {
                builder.Append( segment );
                return;
            }

            builder.Append( segment[..index] ).Append( segment[index] == '~' ? "~0" : "~1" );
            segment = segment[(index + 1)..];
        }
    }

    // URI fragments, RFC 6901 section 6

    /// <summary>
    /// Decodes the text after the <c>#</c>. The destination must be as long as the fragment.
    /// </summary>
    public static bool TryDecodeFragment( ReadOnlySpan<char> fragment, Span<char> destination, out int written )
    {
        written = 0;

        while ( true )
        {
            var index = fragment.IndexOf( '%' );
            var plain = index < 0 ? fragment : fragment[..index];

            plain.CopyTo( destination[written..] );
            written += plain.Length;

            if ( index < 0 )
                return true;

            fragment = fragment[index..];

            // a character can take several bytes, so decode a run of them together

            if ( !TryDecodeRun( ref fragment, destination[written..], out var count ) )
                return false;

            written += count;
        }
    }

    private static bool TryDecodeRun( ref ReadOnlySpan<char> fragment, Span<char> destination, out int written )
    {
        written = 0;

        var length = 0;

        while ( length < fragment.Length && fragment[length] == '%' )
            length += 3;

        if ( length > fragment.Length )
            return false;

        var bytes = ArrayPool<byte>.Shared.Rent( length / 3 );

        try
        {
            for ( var i = 0; i < length; i += 3 )
            {
                if ( !CharEx.IsAsciiHexDigit( fragment[i + 1] ) || !CharEx.IsAsciiHexDigit( fragment[i + 2] ) )
                    return false;

                bytes[i / 3] = (byte) (HexValue( fragment[i + 1] ) << 4 | HexValue( fragment[i + 2] ));
            }

            written = StrictUtf8.GetChars( bytes.AsSpan( 0, length / 3 ), destination );
            fragment = fragment[length..];

            return true;
        }
        catch ( DecoderFallbackException ) // the bytes are not UTF-8
        {
            return false;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return( bytes );
        }
    }

    public static string EncodeFragment( ReadOnlySpan<char> pointer )
    {
        var builder = new StringBuilder( "#", pointer.Length + 16 );
        var bytes = ArrayPool<byte>.Shared.Rent( StrictUtf8.GetMaxByteCount( pointer.Length ) );

        try
        {
            var count = StrictUtf8.GetBytes( pointer, bytes );

            foreach ( var value in bytes.AsSpan( 0, count ) )
            {
                if ( IsFragmentCharacter( (char) value ) )
                    builder.Append( (char) value );
                else
                    builder.Append( '%' ).Append( HexDigit( value >> 4 ) ).Append( HexDigit( value & 0xF ) );
            }

            return builder.ToString();
        }
        finally
        {
            ArrayPool<byte>.Shared.Return( bytes );
        }
    }

    // RFC 3986: pchar, `/` and `?`

    private static bool IsFragmentCharacter( char value ) =>
        value is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9'
            or '-' or '.' or '_' or '~'
            or '!' or '$' or '&' or '\'' or '(' or ')' or '*' or '+' or ',' or ';' or '='
            or ':' or '@' or '/' or '?';

    private static int HexValue( char value ) => value <= '9' ? value - '0' : (value | 0x20) - 'a' + 10;

    private static char HexDigit( int value ) => (char) (value < 10 ? '0' + value : 'A' + value - 10);
}
