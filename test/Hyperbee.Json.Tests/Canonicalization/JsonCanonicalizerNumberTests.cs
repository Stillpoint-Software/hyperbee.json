using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Canonicalization;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Canonicalization;

[TestClass]
public class JsonCanonicalizerNumberTests
{
    [TestMethod]
    [DataRow( 0x0000000000000000, "0" )]
    [DataRow( unchecked((long) 0x8000000000000000), "0" )]
    [DataRow( 0x0000000000000001, "5e-324" )]
    [DataRow( unchecked((long) 0x8000000000000001), "-5e-324" )]
    [DataRow( 0x7fefffffffffffff, "1.7976931348623157e+308" )]
    [DataRow( unchecked((long) 0xffefffffffffffff), "-1.7976931348623157e+308" )]
    [DataRow( 0x4340000000000000, "9007199254740992" )]
    [DataRow( unchecked((long) 0xc340000000000000), "-9007199254740992" )]
    [DataRow( 0x4430000000000000, "295147905179352830000" )]
    [DataRow( 0x44b52d02c7e14af5, "9.999999999999997e+22" )]
    [DataRow( 0x44b52d02c7e14af6, "1e+23" )]
    [DataRow( 0x44b52d02c7e14af7, "1.0000000000000001e+23" )]
    [DataRow( 0x444b1ae4d6e2ef4e, "999999999999999700000" )]
    [DataRow( 0x444b1ae4d6e2ef4f, "999999999999999900000" )]
    [DataRow( 0x444b1ae4d6e2ef50, "1e+21" )]
    [DataRow( 0x3eb0c6f7a0b5ed8c, "9.999999999999997e-7" )]
    [DataRow( 0x3eb0c6f7a0b5ed8d, "0.000001" )]
    [DataRow( 0x41b3de4355555553, "333333333.3333332" )]
    [DataRow( 0x41b3de4355555554, "333333333.33333325" )]
    [DataRow( 0x41b3de4355555555, "333333333.3333333" )]
    [DataRow( 0x41b3de4355555556, "333333333.3333334" )]
    [DataRow( 0x41b3de4355555557, "333333333.33333343" )]
    [DataRow( unchecked((long) 0xbecbf647612f3696), "-0.0000033333333333333333" )]
    [DataRow( 0x43143ff3c1cb0959, "1424953923781206.2" )]
    public void Number_ShouldMatchRfcAppendixB( long bits, string expected )
    {
        var value = BitConverter.Int64BitsToDouble( bits );
        var text = value.ToString( "E16", CultureInfo.InvariantCulture );

        Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( JsonValue.Create( value ) ) );

        foreach ( var source in Enum.GetValues<JcsSource>() )
        {
            Assert.AreEqual( expected, JcsTestData.Canonicalize( source, text ), $"{source} {text}" );
            Assert.AreEqual( expected, JcsTestData.Canonicalize( source, expected ), $"{source} {expected}" );
        }
    }

    // The hashes are from the RFC author's test data, which was generated with V8. The first 10 million and 100 million
    // lines have known hashes too; they take too long to run every time.
    [TestMethod]
    [DataRow( 1_000, "be18b62b6f69cdab33a7e0dae0d9cfa869fda80ddc712221570f9f40a5878687" )]
    [DataRow( 10_000, "b9f7a8e75ef22a835685a52ccba7f7d6bdc99e34b010992cbc5864cd12be6892" )]
    [DataRow( 100_000, "22776e6d4b49fa294a0d0f349268e5c28808fe7e0cb2bcbe28f63894e494d4c7" )]
    [DataRow( 1_000_000, "49415fee2c56c77864931bd3624faad425c3c577d6d74e89a83bc725506dad16" )]
    public void Number_ShouldMatchRfcAuthorTestData( int count, string expectedHash )
    {
        using var hash = IncrementalHash.CreateHash( HashAlgorithmName.SHA256 );
        var line = new byte[64];

        foreach ( var value in NumberSequence( count ) )
        {
            BitConverter.DoubleToInt64Bits( value ).TryFormat( line, out var length, "x" );
            line[length++] = (byte) ',';
            length += EcmaScriptNumber.Format( value, line.AsSpan( length ) );
            line[length++] = (byte) '\n';

            hash.AppendData( line, 0, length );
        }

        Assert.AreEqual( expectedHash, Convert.ToHexString( hash.GetHashAndReset() ), ignoreCase: true );
    }

    [TestMethod]
    public void Number_ShouldNotChange_WhenTextIsAlreadyCanonical()
    {
        var buffer = new byte[EcmaScriptNumber.MaxLength];

        foreach ( var value in NumberSequence( 50_000 ) )
        {
            var canonical = buffer.AsSpan( 0, EcmaScriptNumber.Format( value, buffer ) );

            Assert.IsTrue( EcmaScriptNumber.TryParse( canonical, out var parsed ) );
            Assert.AreEqual( value, parsed );
            Assert.AreEqual( Encoding.ASCII.GetString( canonical ), CanonicalizeText( Encoding.ASCII.GetString( canonical ) ) );
        }
    }

    // IsCanonical skips the parsing and formatting, so it may only accept text that they would not change.
    [TestMethod]
    public void IsCanonical_ShouldAgreeWithFormat()
    {
        var random = new Random( 8785 );
        var buffer = new byte[EcmaScriptNumber.MaxLength];
        var accepted = 0;

        for ( var count = 0; count < 500_000; count++ )
        {
            var text = RandomNumberText( random );
            var utf8 = Encoding.ASCII.GetBytes( text );

            if ( !EcmaScriptNumber.IsCanonical( utf8 ) )
                continue;

            accepted++;

            Assert.IsTrue( EcmaScriptNumber.TryParse( utf8, out var value ) );
            var length = EcmaScriptNumber.Format( value, buffer );

            if ( !utf8.AsSpan().SequenceEqual( buffer.AsSpan( 0, length ) ) )
                Assert.Fail( $"{text} is not canonical. Expected {Encoding.ASCII.GetString( buffer, 0, length )}." );
        }

        Assert.IsGreaterThan( 50_000, accepted );
    }

    [TestMethod]
    [DataRow( "0", true )]
    [DataRow( "7", true )]
    [DataRow( "-7", true )]
    [DataRow( "100", true )]
    [DataRow( "999999999999999", true )]
    [DataRow( "-999999999999999", true )]
    [DataRow( "9999999999999999", false )] // 16 digits
    [DataRow( "0.5", true )]
    [DataRow( "-0.5", true )]
    [DataRow( "0.000001", true )]
    [DataRow( "-0.00000123456789012345", true )]
    [DataRow( "0.0000001", false )]
    [DataRow( "1.5", true )]
    [DataRow( "1.50", false )]
    [DataRow( "1.0", false )]
    [DataRow( "0.0", false )]
    [DataRow( "-0", false )]
    [DataRow( "-0.0", false )]
    [DataRow( "1e5", false )]
    [DataRow( "0e0", false )]
    [DataRow( "1.5e5", false )]
    [DataRow( "1.5E5", false )]
    [DataRow( "123456789.012345", true )]
    [DataRow( "123456789.0123456", false )]
    public void IsCanonical_ShouldRecognizeCanonicalText( string text, bool expected )
    {
        Assert.AreEqual( expected, EcmaScriptNumber.IsCanonical( Encoding.ASCII.GetBytes( text ) ) );
    }

    [TestMethod]
    [DataRow( "1E30", "1e+30" )]
    [DataRow( "4.50", "4.5" )]
    [DataRow( "2e-3", "0.002" )]
    [DataRow( "0.000000000000000000000000001", "1e-27" )]
    [DataRow( "333333333.33333329", "333333333.3333333" )]
    [DataRow( "56.0", "56" )]
    [DataRow( "1e0", "1" )]
    [DataRow( "1e+2", "100" )]
    [DataRow( "1e20", "100000000000000000000" )]
    [DataRow( "1e21", "1e+21" )]
    [DataRow( "123e19", "1.23e+21" )]
    [DataRow( "0.1e-6", "1e-7" )]
    [DataRow( "0.00000012", "1.2e-7" )]
    [DataRow( "-0", "0" )]
    [DataRow( "-0.0", "0" )]
    [DataRow( "0.00", "0" )]
    [DataRow( "0e10", "0" )]
    [DataRow( "0E-999", "0" )]
    [DataRow( "1e-400", "0" )] // rounds to zero
    [DataRow( "-1e-400", "0" )]
    [DataRow( "1e-99999999999999999999", "0" )]
    [DataRow( "0e99999999999999999999", "0" )]
    [DataRow( "9007199254740993", "9007199254740992" )] // rounds to even
    [DataRow( "9007199254740995", "9007199254740996" )]
    [DataRow( "18446744073709551615", "18446744073709552000" )]
    [DataRow( "1.7976931348623158e308", "1.7976931348623157e+308" )] // rounds down to the largest double
    [DataRow( "2.2250738585072011e-308", "2.225073858507201e-308" )]
    public void Number_ShouldFollowEcmaScript( string text, string expected )
    {
        foreach ( var source in Enum.GetValues<JcsSource>() )
            Assert.AreEqual( expected, JcsTestData.Canonicalize( source, text ), $"{source}" );
    }

    [TestMethod]
    public void Number_ShouldRoundCorrectly_WhenTextHasHundredsOfDigits()
    {
        // 1 + 2^-53 is halfway between 1 and the next double. A digit far to the right decides which one is nearest.
        const string halfway = "1.00000000000000011102230246251565404236316680908203125";

        Assert.AreEqual( "1", CanonicalizeText( halfway ) );
        Assert.AreEqual( "1", CanonicalizeText( halfway + new string( '0', 600 ) ) );
        Assert.AreEqual( "1.0000000000000002", CanonicalizeText( halfway + new string( '0', 600 ) + "1" ) );
        Assert.AreEqual( "1e+300", CanonicalizeText( "1" + new string( '0', 300 ) ) );
        Assert.AreEqual( "1", CanonicalizeText( "0." + new string( '0', 299 ) + "1e300" ) );
    }

    [TestMethod]
    [DataRow( "1e309" )]
    [DataRow( "-1e309" )]
    [DataRow( "1e400" )]
    [DataRow( "1.7976931348623159e308" )]
    [DataRow( "1e99999999999999999999" )]
    public void Number_ShouldThrow_WhenOutOfRange( string text )
    {
        foreach ( var source in Enum.GetValues<JcsSource>() )
        {
            var ex = Assert.ThrowsExactly<JsonCanonicalizationException>( () => JcsTestData.Canonicalize( source, $"[{text}]" ), $"{source}" );
            Assert.Contains( text, ex.Message );
        }

        Assert.ThrowsExactly<JsonCanonicalizationException>( () => JcsTestData.Canonicalize( JcsSource.Text, new string( '9', 400 ) ) );
    }

    [TestMethod]
    [DataRow( double.NaN )]
    [DataRow( double.PositiveInfinity )]
    [DataRow( double.NegativeInfinity )]
    public void Number_ShouldThrow_WhenNotFinite( double value )
    {
        Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( JsonValue.Create( value ) ) );
        Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( JsonValue.Create( (float) value ) ) );
    }

    [TestMethod]
    [DataRow( "-0" )]
    [DataRow( "-0.0" )]
    [DataRow( "-0e5" )]
    [DataRow( "-1e-400" )]
    public void NegativeZero_ShouldThrow_WhenRejected( string text )
    {
        var options = new JsonCanonicalizerOptions { RejectNegativeZero = true };

        foreach ( var source in Enum.GetValues<JcsSource>() )
        {
            Assert.AreEqual( "0", JcsTestData.Canonicalize( source, text ) );
            Assert.AreEqual( "[0,0,-1]", JcsTestData.Canonicalize( source, "[0, 0.0, -1]", options ) );
            Assert.ThrowsExactly<JsonCanonicalizationException>( () => JcsTestData.Canonicalize( source, text, options ), $"{source}" );
        }

        Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( JsonValue.Create( -0.0 ), options ) );
    }

    private static string CanonicalizeText( string text ) => JsonCanonicalizer.CanonicalizeToString( text );

    private static string RandomNumberText( Random random )
    {
        var text = new StringBuilder();

        if ( random.Next( 4 ) == 0 )
            text.Append( '-' );

        if ( random.Next( 2 ) == 0 )
        {
            text.Append( '0' );
        }
        else
        {
            text.Append( (char) random.Next( '1', '9' + 1 ) );
            AppendDigits( random.Next( 18 ) );
        }

        if ( random.Next( 3 ) > 0 )
        {
            text.Append( '.' );
            text.Append( '0', random.Next( 8 ) );
            AppendDigits( random.Next( 1, 18 ) );
        }

        if ( random.Next( 8 ) == 0 )
            text.Append( 'e' ).Append( random.Next( -30, 30 ) );

        return text.ToString();

        void AppendDigits( int count )
        {
            for ( var index = 0; index < count; index++ )
                text.Append( (char) random.Next( '0', '9' + 1 ) );
        }
    }

    // The sequence that testdata/numgen.js in the RFC author's repository generates
    private static IEnumerable<double> NumberSequence( int count )
    {
        foreach ( var bits in JcsTestData.ReadNumbers() )
        {
            yield return BitConverter.Int64BitsToDouble( bits );
            count--;
        }

        for ( var index = 0; index < 2000 && count > 0; index++, count-- )
            yield return BitConverter.Int64BitsToDouble( 0x0010000000000000 + index );

        var block = new byte[32];

        while ( count > 0 )
        {
            block = SHA256.HashData( block );

            for ( var offset = 0; offset < block.Length && count > 0; offset += sizeof( double ) )
            {
                var value = BitConverter.ToDouble( block, offset );

                if ( value == 0 || !double.IsFinite( value ) )
                    continue;

                yield return value;
                count--;
            }
        }
    }
}
