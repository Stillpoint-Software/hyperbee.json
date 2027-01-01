using System;
using System.Globalization;
using System.Numerics;
using Hyperbee.Json.Canonicalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Canonicalization;

[TestClass]
public class ShortestDecimalTests
{
    [TestMethod]
    public void PowersOfTen_ShouldBeExactOrRoundedUp()
    {
        var table = ShortestDecimal.PowersOfTen;
        Assert.AreEqual( (324 + 292 + 1) * 2, table.Length );

        for ( var exponent = -292; exponent <= 324; exponent++ )
        {
            var power = BigInteger.Pow( 10, Math.Abs( exponent ) );
            var length = (int) power.GetBitLength();

            // The smallest 128-bit integer that is not less than the power of ten, scaled by a power of two
            var expected = exponent >= 0
                ? DivideRoundingUp( power << 128, BigInteger.One << length )
                : DivideRoundingUp( BigInteger.One << (127 + length), power );

            var index = (exponent + 292) * 2;
            var actual = ((BigInteger) table[index] << 64) | table[index + 1];

            Assert.AreEqual( expected, actual, $"10^{exponent}" );
        }

        static BigInteger DivideRoundingUp( BigInteger dividend, BigInteger divisor ) => (dividend + divisor - 1) / divisor;
    }

    // Every power of two, where the distance to the next double changes, and its neighbors
    [TestMethod]
    public void Find_ShouldMatchDotNet_AroundPowersOfTwo()
    {
        for ( var exponent = -1074; exponent <= 1023; exponent++ )
        {
            var value = Math.ScaleB( 1, exponent );

            AssertMatches( value );
            AssertMatches( Math.BitIncrement( value ) );

            if ( value > double.Epsilon )
                AssertMatches( Math.BitDecrement( value ) );
        }

        AssertMatches( double.MaxValue );

        static void AssertMatches( double value )
        {
            var (digits, exponent) = ShortestDecimal.Find( value );

            while ( digits % 10 == 0 )
            {
                digits /= 10;
                exponent++;
            }

            // .NET finds the shortest digits too
            var expected = decimal.Parse( value.ToString( "R", CultureInfo.InvariantCulture ).Split( 'E' )[0], CultureInfo.InvariantCulture );

            while ( expected != decimal.Truncate( expected ) )
                expected *= 10;

            while ( expected % 10 == 0 )
                expected /= 10;

            Assert.AreEqual( expected, digits, $"{value:R}" );
            Assert.AreEqual( value, double.Parse( $"{digits}E{exponent}", CultureInfo.InvariantCulture ), $"{value:R}" );
        }
    }
}
