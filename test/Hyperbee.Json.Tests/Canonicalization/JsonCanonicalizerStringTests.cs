using System;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Canonicalization;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Canonicalization;

[TestClass]
public class JsonCanonicalizerStringTests
{
    // Every UTF-16 code unit, as a value and as a name, written as an escape sequence and as itself
    [TestMethod]
    public void String_ShouldEscapeOnlyWhatTheRfcLists()
    {
        for ( var code = 0; code <= char.MaxValue; code++ )
        {
            if ( char.IsSurrogate( (char) code ) )
                continue;

            var expected = ExpectedString( ((char) code).ToString() );

            var lower = $"\"\\u{code:x4}\"";
            var upper = $"\"\\u{code:X4}\"";
            var node = JsonValue.Create( ((char) code).ToString() );

            AssertEqual( expected, JsonCanonicalizer.Canonicalize( lower ), code );
            AssertEqual( expected, JsonCanonicalizer.Canonicalize( upper ), code );
            AssertEqual( expected, JsonCanonicalizer.Canonicalize( expected ), code );
            AssertEqual( expected, JsonCanonicalizer.Canonicalize( node ), code );
            AssertEqual( expected, JsonCanonicalizer.Canonicalize( JsonValue.Create( (char) code ) ), code );
            AssertEqual( $"{{{expected}:1}}", JsonCanonicalizer.Canonicalize( $"{{{lower}:1}}" ), code );
            AssertEqual( $"{{{expected}:1}}", JsonCanonicalizer.Canonicalize( new JsonObject { [((char) code).ToString()] = 1 } ), code );
        }

        static void AssertEqual( string expected, byte[] actual, int code )
        {
            if ( !Encoding.UTF8.GetBytes( expected ).AsSpan().SequenceEqual( actual ) )
                Assert.Fail( $"U+{code:X4}: expected {expected}, got {Encoding.UTF8.GetString( actual )}" );
        }
    }

    [TestMethod]
    [DataRow( """ "\b\t\n\f\r" """, """ "\b\t\n\f\r" """ )]
    [DataRow( """ "\u0008\u0009\u000A\u000C\u000D" """, """ "\b\t\n\f\r" """ )]
    [DataRow( """ "\u0000\u000B\u001F\u007F" """, "\"\\u0000\\u000b\\u001f\u007f\"" )]
    [DataRow( """ "\/\"\\\u002F\u0022\u005C" """, """ "/\"\\/\"\\" """ )]
    [DataRow( """ "<script>&'+" """, """ "<script>&'+" """ )]
    [DataRow( """ "\u20ac$\u000F\u000aA'\u0042\u0022\u005c\\\"\/" """, """ "€$\u000f\nA'B\"\\\\\"/" """ )]
    [DataRow( """ "\ud83d\uDE02 and \u00e9" """, "\"\U0001F602 and é\"" )]
    [DataRow( """ "A\u030a" """, "\"A\u030a\"" )] // not normalized
    [DataRow( """ "\udbff\udfff\ud800\udc00" """, "\"\U0010FFFF\U00010000\"" )]
    [DataRow( """ "" """, """ "" """ )]
    public void String_ShouldBeCanonical( string json, string expected )
    {
        foreach ( var source in Enum.GetValues<JcsSource>() )
            Assert.AreEqual( expected.Trim( ' ' ), JcsTestData.Canonicalize( source, json ), $"{source}" );
    }

    [TestMethod]
    [DataRow( """ "\ud800" """ )]
    [DataRow( """ "\udead" """ )]
    [DataRow( """ "\ud800x" """ )]
    [DataRow( """ "\ud800\n12345" """ )]
    [DataRow( """ "\ud800\u0041" """ )]
    [DataRow( """ "\ud800\ud800" """ )]
    [DataRow( """ "\udc00\ud800" """ )]
    [DataRow( """ "\ud83d\ude02\ud83d" """ )]
    public void String_ShouldThrow_WhenSurrogateHasNoPair( string json )
    {
        foreach ( var source in Enum.GetValues<JcsSource>() )
        {
            Assert.ThrowsExactly<JsonCanonicalizationException>( () => JcsTestData.Canonicalize( source, json ), $"{source}" );
            Assert.ThrowsExactly<JsonCanonicalizationException>( () => JcsTestData.Canonicalize( source, $"[{{ {json}: 1 }}]" ), $"{source} name" );
        }
    }

    [TestMethod]
    public void String_ShouldThrow_WhenNodeHoldsSurrogateWithoutPair()
    {
        // Not data rows, because an attribute can't hold these strings
        foreach ( var value in new[] { "\ud800", "a\udead", "\n\ud83dx", "\udc00\ud800" } )
        {
            Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( JsonValue.Create( value ) ) );
            Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( new JsonObject { [value] = 1 } ) );
            Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( $"\"{value}\"" ) );
        }
    }

    [TestMethod]
    public void String_ShouldThrow_WhenNodeHoldsSurrogateCharacter()
    {
        Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( JsonValue.Create( '\ud800' ) ) );
    }

    [TestMethod]
    [DataRow( new byte[] { 0x22, 0xFF, 0x22 } )]
    [DataRow( new byte[] { 0x22, 0xC3, 0x22 } )] // a truncated sequence
    [DataRow( new byte[] { 0x22, 0xC0, 0x80, 0x22 } )] // an overlong sequence
    [DataRow( new byte[] { 0x22, 0xED, 0xA0, 0x80, 0x22 } )] // a surrogate
    public void String_ShouldThrow_WhenTextIsNotUtf8( byte[] utf8Json )
    {
        Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( utf8Json ) );

        using var document = JsonDocument.Parse( utf8Json );
        Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( document.RootElement ) );
    }

    [TestMethod]
    [DataRow( 1_000 )]
    [DataRow( 100_000 )]
    public void String_ShouldBeCanonical_WhenLong( int length )
    {
        var text = new StringBuilder();

        for ( var index = 0; index < length; index++ )
            text.Append( "aé€\n\"\u0001"[index % 6] ).Append( "\U0001F602" );

        var value = text.ToString();
        var expected = ExpectedString( value );

        Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( JsonValue.Create( value ) ) );
        Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( JsonSerializer.Serialize( value ) ) ); // escapes everything
        Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( expected ) );
    }

    private static string ExpectedString( string value ) => JcsReference.Canonicalize( value );
}
