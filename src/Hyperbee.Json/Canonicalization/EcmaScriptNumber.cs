using System.Buffers.Text;
using System.Diagnostics;

namespace Hyperbee.Json.Canonicalization;

/// <summary>
/// Writes numbers the way ECMAScript's Number::toString does, as RFC 8785 section 3.2.2.3 requires.
/// </summary>
internal static class EcmaScriptNumber
{
    /// <summary>
    /// The longest text <see cref="Format"/> writes: a sign, "0.", 5 zeros, and 17 digits.
    /// </summary>
    public const int MaxLength = 25;

    // A decimal with up to 15 significant digits survives a round trip through a double (DBL_DIG), so no two of them
    // share a double. That makes the text itself the shortest form of its double, with nothing to parse or format.
    private const int MaxExactDigits = 15;

    // The longest text with 15 significant digits: a sign, "0.", 5 zeros, and 15 digits.
    private const int MaxExactLength = 23;

    /// <summary>
    /// Returns whether a valid JSON number is already in canonical form. May return <see langword="false"/> for
    /// canonical text that takes more than a scan to recognize.
    /// </summary>
    public static bool IsCanonical( ReadOnlySpan<byte> number )
    {
        if ( number.Length > MaxExactLength )
            return false;

        var index = number[0] == '-' ? 1 : 0;
        var digits = 0;

        if ( number[index] == '0' )
        {
            if ( ++index == number.Length )
                return index == 1; // "0", but not "-0"
        }
        else
        {
            while ( index < number.Length && IsDigit( number[index] ) )
            {
                index++;
                digits++;
            }

            if ( index == number.Length )
                return digits <= MaxExactDigits;
        }

        if ( number[index] != '.' )
            return false; // an exponent

        index++;

        if ( digits == 0 )
        {
            var start = index;

            while ( index < number.Length && number[index] == '0' )
                index++;

            if ( index - start > 5 )
                return false; // less than 0.000001, which is written with an exponent
        }

        for ( ; index < number.Length; index++ )
        {
            if ( !IsDigit( number[index] ) )
                return false; // an exponent

            digits++;
        }

        return digits <= MaxExactDigits && number[^1] != '0';
    }

    /// <summary>
    /// Reads a valid JSON number as the nearest double. Returns <see langword="false"/> when it is out of range.
    /// </summary>
    public static bool TryParse( ReadOnlySpan<byte> number, out double value )
    {
        return Utf8Parser.TryParse( number, out value, out var consumed )
               && consumed == number.Length
               && double.IsFinite( value );
    }

    /// <summary>
    /// Writes a finite double, and returns the number of bytes written.
    /// </summary>
    public static int Format( double value, Span<byte> destination )
    {
        Debug.Assert( double.IsFinite( value ) );

        if ( value == 0 )
        {
            destination[0] = (byte) '0'; // negative zero too
            return 1;
        }

        var (decimalDigits, decimalExponent) = ShortestDecimal.Find( Math.Abs( value ) );

        Span<byte> digits = stackalloc byte[20];
        Utf8Formatter.TryFormat( decimalDigits, digits, out var count );

        // The position of the decimal point among the digits
        var point = count + decimalExponent;

        while ( digits[count - 1] == '0' )
            count--;

        digits = digits[..count];

        var length = 0;

        if ( value < 0 )
            destination[length++] = (byte) '-';

        switch ( point )
        {
            case > 0 and <= 21 when count <= point: // 12300
                digits.CopyTo( destination[length..] );
                destination.Slice( length + count, point - count ).Fill( (byte) '0' );
                return length + point;

            case > 0 and <= 21: // 12.3
                digits[..point].CopyTo( destination[length..] );
                length += point;
                destination[length++] = (byte) '.';
                digits[point..].CopyTo( destination[length..] );
                return length + count - point;

            case > -6 and <= 0: // 0.00123
                destination[length++] = (byte) '0';
                destination[length++] = (byte) '.';
                destination.Slice( length, -point ).Fill( (byte) '0' );
                length -= point;
                digits.CopyTo( destination[length..] );
                return length + count;
        }

        destination[length++] = digits[0]; // 1.23e+45

        if ( count > 1 )
        {
            destination[length++] = (byte) '.';
            digits[1..].CopyTo( destination[length..] );
            length += count - 1;
        }

        var exponent = point - 1;
        destination[length++] = (byte) 'e';
        destination[length++] = (byte) (exponent < 0 ? '-' : '+');
        Utf8Formatter.TryFormat( Math.Abs( exponent ), destination[length..], out var exponentLength );
        return length + exponentLength;
    }

    private static bool IsDigit( byte value ) => (uint) (value - '0') <= 9;
}
