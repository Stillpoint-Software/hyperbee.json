namespace Hyperbee.Json.Core;

// A JSON number as it is written, for comparing numbers of any size and precision without rounding them.
//
// The value is 0.DIGITS x 10^scale, where DIGITS starts and ends with a digit that isn't zero. That form is the
// same for every way to write a number: 1, 1.0 and 10e-1 are all 0.1 x 10^1.

internal readonly ref struct JsonNumberText
{
    private const long MaxHashScale = 100_000_000_000_000_000;

    private readonly ReadOnlySpan<byte> _digits; // can have a decimal point in it; empty when the number is zero
    private readonly bool _isNegative;

    private readonly ReadOnlySpan<byte> _exponent; // without its sign and leading zeros
    private readonly bool _isExponentNegative;
    private readonly int _shift; // the scale, without the exponent

    public JsonNumberText( ReadOnlySpan<byte> text )
    {
        this = default;

        if ( text[0] == '-' )
        {
            _isNegative = true;
            text = text[1..];
        }

        var mantissa = text;
        var exponentAt = text.IndexOfAny( (byte) 'e', (byte) 'E' );

        if ( exponentAt >= 0 )
        {
            mantissa = text[..exponentAt];
            var exponent = text[(exponentAt + 1)..];

            if ( exponent[0] is (byte) '-' or (byte) '+' )
            {
                _isExponentNegative = exponent[0] == '-';
                exponent = exponent[1..];
            }

            while ( exponent.Length > 0 && exponent[0] == '0' )
                exponent = exponent[1..];

            _exponent = exponent;
        }

        var first = 0;

        while ( first < mantissa.Length && mantissa[first] is (byte) '0' or (byte) '.' )
            first++;

        if ( first == mantissa.Length )
            return; // zero

        var last = mantissa.Length - 1;

        var point = mantissa.IndexOf( (byte) '.' );

        if ( point < 0 )
            point = mantissa.Length;

        while ( mantissa[last] is (byte) '0' or (byte) '.' )
            last--;

        _digits = mantissa[first..(last + 1)];
        _shift = first < point ? point - first : point - first + 1;
    }

    public bool Equals( in JsonNumberText other )
    {
        if ( _digits.IsEmpty || other._digits.IsEmpty )
            return _digits.IsEmpty && other._digits.IsEmpty;

        return _isNegative == other._isNegative && ScaleEquals( other ) && DigitsEqual( _digits, other._digits );
    }

    public override int GetHashCode()
    {
        if ( _digits.IsEmpty )
            return 0;

        var hash = new HashCode();
        hash.Add( _isNegative );

        // the scale is left out when it is too large to add up

        if ( TryGetScale( out var scale ) && Math.Abs( scale ) < MaxHashScale )
            hash.Add( scale );

        var digits = 0UL;

        foreach ( var digit in _digits )
        {
            if ( digit != '.' )
                digits = digits * 31 + digit;
        }

        hash.Add( digits );
        return hash.ToHashCode();
    }

    private bool TryGetScale( out long scale )
    {
        scale = 0;

        if ( _exponent.Length > 18 ) // could be too large for a long
            return false;

        foreach ( var digit in _exponent )
            scale = scale * 10 + (digit - '0');

        scale = (_isExponentNegative ? -scale : scale) + _shift;
        return true;
    }

    private bool ScaleEquals( in JsonNumberText other )
    {
        if ( TryGetScale( out var scale ) && other.TryGetScale( out var otherScale ) )
            return scale == otherScale;

        if ( _isExponentNegative != other._isExponentNegative )
            return false; // at least one is very large, so they are far apart

        // Subtract the exponents from the first digit to the last. Once the difference is large, no digit that
        // follows can make it small again.

        var length = Math.Max( _exponent.Length, other._exponent.Length );
        var difference = 0L;

        for ( var i = length; i > 0; i-- )
        {
            difference = difference * 10 + DigitAt( _exponent, i ) - DigitAt( other._exponent, i );

            if ( Math.Abs( difference ) > uint.MaxValue )
                return false;
        }

        return (_isExponentNegative ? -difference : difference) == (long) other._shift - _shift;

        static int DigitAt( ReadOnlySpan<byte> digits, int fromEnd ) =>
            fromEnd > digits.Length ? 0 : digits[^fromEnd] - '0';
    }

    private static bool DigitsEqual( ReadOnlySpan<byte> left, ReadOnlySpan<byte> right )
    {
        if ( left.SequenceEqual( right ) )
            return true;

        int i = 0, j = 0;

        while ( i < left.Length && j < right.Length )
        {
            if ( left[i] == '.' )
                i++; // a digit always follows
            else if ( right[j] == '.' )
                j++;
            else if ( left[i++] != right[j++] )
                return false;
        }

        return i == left.Length && j == right.Length;
    }
}
