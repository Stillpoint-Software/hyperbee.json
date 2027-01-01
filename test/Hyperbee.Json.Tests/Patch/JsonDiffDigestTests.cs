using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch.Diff;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Patch;

// Equal values need equal hashes. Otherwise an equal item is not found, and the patch is larger than it has to be.

[TestClass]
public class JsonDiffDigestTests
{
    [TestMethod]
    [DataRow( "0", "-0", "0.0", "0e5", "-0.00", "0e-7" )]
    [DataRow( "1", "1.0", "10e-1", "0.1e1", "1E+0", "1.00000000000000000000000000" )]
    [DataRow( "-1", "-1.0", "-10e-1", "-0.1e1" )]
    [DataRow( "100", "1e2", "100.00", "1000e-1", "0.001e5" )]
    [DataRow( "12.5", "12.50", "125e-1", "0.125e2", "12.5000000000000000000000000" )]
    [DataRow( "-0.05", "-5e-2", "-0.050", "-0.00005e3" )]
    [DataRow( "100000000000000000000000000000", "1e29", "1.0e29", "1000e26" )]
    [DataRow( "12345678901234567890123", "12345678901234567890123.0", "1234567890123456789012.3e1", "12345678901234567890123000e-3" )]
    [DataRow( "1e100", "10e99", "0.1e101" )]
    public void FromNumber_ShouldBeTheSame_ForEqualNumbers( params string[] numbers )
    {
        var hashes = numbers.Select( GetHash ).Distinct();

        Assert.AreEqual( 1, hashes.Count(), string.Join( ", ", numbers ) );
    }

    [TestMethod]
    public void FromNumber_ShouldDiffer_ForDifferentNumbers()
    {
        string[] numbers = ["0", "1", "-1", "10", "100", "0.1", "-0.1", "0.01", "1.1", "11", "1.01", "-11", "1e30", "1e-30", "9223372036854775807", "-9223372036854775808"];

        Assert.AreEqual( numbers.Length, numbers.Select( GetHash ).Distinct().Count() );
    }

    [TestMethod]
    public void FromNumber_ShouldBeTheSame_ForRandomNumbersInOtherForms()
    {
        var random = new Random( 1 );

        for ( var count = 0; count < 20_000; count++ )
        {
            var number = Math.Round( (decimal) (random.NextDouble() - 0.5) * random.Next( 1, 1_000_000 ), random.Next( 8 ) );
            var text = number.ToString( CultureInfo.InvariantCulture );
            var padded = text.Contains( '.' ) ? text + "00" : text + ".00";

            Assert.AreEqual( GetHash( text ), GetHash( padded ), text );
            Assert.AreEqual( GetHash( text ), GetHash( padded + "e0" ), text );
            Assert.AreEqual( GetHash( text ), GetHash( (number * 1000).ToString( CultureInfo.InvariantCulture ) + "e-3" ), text );
        }
    }

    [TestMethod]
    public void GetValueDigest_ShouldBeTheSame_ForParsedAndCreatedValues()
    {
        JsonNode[] values =
        [
            0, 7, 10, -10, int.MinValue, int.MaxValue, long.MinValue, long.MaxValue, 1_000_000_000_000,
            0.5, -2.25, 1e-7, 100.0, 12.5m, true, false, (byte) 200, 3.5f, (ulong) 18446744073709551615,
            "", "a", "abc", "abcd", "abcdefg", "abcdefgh", "abcdefghijk", "\u00e9\ud83d\ude00", new DateTime( 2027, 1, 1 )
        ];

        foreach ( var value in values )
        {
            using var document = JsonDocument.Parse( value.ToJsonString( new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping } ) );

            var expected = ElementDiffReader.Read( document.RootElement );

            Assert.AreEqual( expected.Hash, new NodeDiffReader().GetValueDigest( new NodeRef( value ) ).Hash, value.ToJsonString() );
            Assert.AreEqual( expected, new NodeDiffReader().GetValueDigest( new NodeRef( JsonNode.Parse( document.RootElement.GetRawText() ) ) ), value.ToJsonString() );
        }
    }

    [TestMethod]
    public void FromBytes_ShouldDiffer_ForShortTexts()
    {
        // every text of up to three letters from a small alphabet, and longer ones that differ in one place

        const string letters = "abcdefgh";

        var texts = new[] { "" }
            .Concat( letters.Select( x => $"{x}" ) )
            .Concat( from x in letters from y in letters select $"{x}{y}" )
            .Concat( from x in letters from y in letters from z in letters select $"{x}{y}{z}" )
            .Concat( from length in Enumerable.Range( 4, 20 ) from place in Enumerable.Range( 0, length ) select new string( 'a', place ) + "b" + new string( 'a', length - place - 1 ) )
            .ToArray();

        Assert.AreEqual( texts.Length, texts.Select( x => DigestHash.FromBytes( Encoding.UTF8.GetBytes( x ) ) ).Distinct().Count() );
    }

    private static ulong GetHash( string number ) => DigestHash.FromNumber( Encoding.UTF8.GetBytes( number ) );
}
