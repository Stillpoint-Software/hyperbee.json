namespace Hyperbee.Json.Canonicalization;

/// <summary>
/// Finds the shortest decimal that reads back as a double, and of those the closest to it.
/// </summary>
/// <remarks>
/// <para>
/// This is the Schubfach algorithm by Raffaello Giulietti ("The Schubfach way to render doubles", 2020), with the
/// 128-bit powers of ten of the version by Alexander Bolz (https://github.com/abolz/Drachennest).
/// </para>
/// <para>
/// .NET finds the same digits, but takes several times as long. Having them here also makes the result independent of
/// the runtime, so netstandard2.1 gives the same bytes everywhere.
/// </para>
/// </remarks>
internal static partial class ShortestDecimal
{
    private const int SignificandBits = 52;
    private const ulong HiddenBit = 1UL << SignificandBits;
    private const int ExponentBias = 1075; // for a significand that is read as an integer

    private const int MinPower = -292;

    /// <summary>
    /// Returns a positive, finite double as <c>digits * 10^exponent</c>. The digits can end with zeros.
    /// </summary>
    public static (ulong Digits, int Exponent) Find( double value )
    {
        var bits = (ulong) BitConverter.DoubleToInt64Bits( value );
        var fraction = bits & (HiddenBit - 1);
        var biasedExponent = (int) (bits >> SignificandBits) & 0x7FF;

        // The value is c * 2^q
        ulong c;
        int q;

        if ( biasedExponent == 0 )
        {
            c = fraction;
            q = 1 - ExponentBias;
        }
        else
        {
            c = HiddenBit | fraction;
            q = biasedExponent - ExponentBias;

            // An integer below 2^53 is its own shortest form
            if ( q is <= 0 and > -(SignificandBits + 1) && (c & ((1UL << -q) - 1)) == 0 )
                return (c >> -q, 0);
        }

        // Every decimal between the midpoints to the neighboring doubles reads back as this one. The midpoints
        // themselves do when c is even. The lower neighbor of a power of two is only half as far away.
        var isLowerCloser = fraction == 0 && biasedExponent > 1;
        var outside = c & 1;

        // Scale by a power of ten that leaves 16 or 17 digits before the decimal point, with 2 extra bits after it
        var k = (q * 1262611 - (isLowerCloser ? 524031 : 0)) >> 22; // floor( log10( 2^q ) ), or of 3/4 * 2^q
        var shift = q + ((-k * 1741647) >> 19) + 1; // q + floor( log2( 10^-k ) ) + 1
        var index = (-k - MinPower) * 2;
        var powerHigh = PowersOfTen[index];
        var powerLow = PowersOfTen[index + 1];

        var lower = Scale( powerHigh, powerLow, (4 * c - (isLowerCloser ? 1UL : 2UL)) << shift ) + outside;
        var scaled = Scale( powerHigh, powerLow, (4 * c) << shift );
        var upper = Scale( powerHigh, powerLow, (4 * c + 2) << shift ) - outside;

        var digits = scaled / 4;

        // Try one digit less first
        if ( digits >= 10 )
        {
            var shorter = digits / 10;
            var isBelowInside = lower <= 40 * shorter;
            var isAboveInside = 40 * shorter + 40 <= upper;

            if ( isBelowInside != isAboveInside )
                return (isAboveInside ? shorter + 1 : shorter, k + 1);
        }

        {
            var isBelowInside = lower <= 4 * digits;
            var isAboveInside = 4 * digits + 4 <= upper;

            if ( isBelowInside != isAboveInside )
                return (isAboveInside ? digits + 1 : digits, k);
        }

        // Both are inside, so take the closest, or the even one of two that are equally close
        var middle = 4 * digits + 2;
        var roundUp = scaled > middle || (scaled == middle && (digits & 1) != 0);

        return (roundUp ? digits + 1 : digits, k);
    }

    // The upper 64 bits of a 192-bit product. The lowest bit is set when anything below them was lost.
    private static ulong Scale( ulong powerHigh, ulong powerLow, ulong value )
    {
        var carry = BigMul( powerLow, value, out _ );
        var high = BigMul( powerHigh, value, out var middle );

        middle += carry;

        if ( middle < carry )
            high++;

        return high | (middle > 1 ? 1UL : 0UL);
    }

    private static ulong BigMul( ulong left, ulong right, out ulong low )
    {
#if NETSTANDARD
        var leftLow = (ulong) (uint) left;
        var leftHigh = left >> 32;
        var rightLow = (ulong) (uint) right;
        var rightHigh = right >> 32;

        var lowest = leftLow * rightLow;
        var middle = leftHigh * rightLow + (lowest >> 32);
        var middleLow = leftLow * rightHigh + (uint) middle;

        low = left * right;
        return leftHigh * rightHigh + (middle >> 32) + (middleLow >> 32);
#else
        return Math.BigMul( left, right, out low );
#endif
    }
}
