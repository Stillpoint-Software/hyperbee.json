using System;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Pointer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Pointer;

// Every rule is tested on JsonElement and JsonNode, with the text and with a parsed pointer

[TestClass]
public class JsonPointerRfc6901Tests
{
    // The document and the examples of RFC 6901, sections 5 and 6

    private const string RfcDocument =
        """
        {
            "foo": ["bar", "baz"],
            "": 0,
            "a/b": 1,
            "c%d": 2,
            "e^f": 3,
            "g|h": 4,
            "i\\j": 5,
            "k\"l": 6,
            " ": 7,
            "m~n": 8
        }
        """;

    private static void AssertFound( string json, string pointer, string expected )
    {
        using var document = JsonDocument.Parse( json );
        var element = document.RootElement;
        var node = JsonNode.Parse( json );
        var parsed = JsonPointer.Parse( pointer );

        Assert.IsTrue( JsonPointer<JsonElement>.TryGetFromPointer( element, pointer, out var elementValue ), "element, text" );
        AssertJson( expected, elementValue );

        Assert.IsTrue( parsed.TryGetValue( element, out elementValue ), "element, parsed" );
        AssertJson( expected, elementValue );

        AssertJson( expected, JsonPointer<JsonElement>.FromPointer( element, pointer ) );
        AssertJson( expected, JsonPointer<JsonElement>.FromPointer( element, parsed ) );

        Assert.IsTrue( JsonPointer<JsonNode>.TryGetFromPointer( node, pointer, out var nodeValue ), "node, text" );
        AssertJson( expected, nodeValue );

        Assert.IsTrue( parsed.TryGetValue( node, out nodeValue ), "node, parsed" );
        AssertJson( expected, nodeValue );

        AssertJson( expected, JsonPointer<JsonNode>.FromPointer( node, pointer ) );
        AssertJson( expected, JsonPointer<JsonNode>.FromPointer( node, parsed ) );
    }

    private static void AssertMissing( string json, string pointer )
    {
        using var document = JsonDocument.Parse( json );
        var element = document.RootElement;
        var node = JsonNode.Parse( json );
        var parsed = JsonPointer.Parse( pointer );

        Assert.IsFalse( JsonPointer<JsonElement>.TryGetFromPointer( element, pointer, out var elementValue ), "element, text" );
        Assert.AreEqual( JsonValueKind.Undefined, elementValue.ValueKind );
        Assert.IsFalse( parsed.TryGetValue( element, out elementValue ), "element, parsed" );
        Assert.AreEqual( JsonValueKind.Undefined, elementValue.ValueKind );
        Assert.AreEqual( JsonValueKind.Undefined, JsonPointer<JsonElement>.FromPointer( element, pointer ).ValueKind );

        Assert.IsFalse( JsonPointer<JsonNode>.TryGetFromPointer( node, pointer, out var nodeValue ), "node, text" );
        Assert.IsNull( nodeValue );
        Assert.IsFalse( parsed.TryGetValue( node, out nodeValue ), "node, parsed" );
        Assert.IsNull( nodeValue );
        Assert.IsNull( JsonPointer<JsonNode>.FromPointer( node, pointer ) );
    }

    private static void AssertJson( string expected, JsonElement actual ) => AssertJson( expected, JsonNode.Parse( actual.GetRawText() ) );

    private static void AssertJson( string expected, JsonNode actual ) =>
        Assert.IsTrue( JsonNode.DeepEquals( JsonNode.Parse( expected ), actual ), $"Expected {expected}, and found {actual?.ToJsonString() ?? "null"}" );

    [TestMethod]
    [DataRow( "", RfcDocument )]
    [DataRow( "/foo", """["bar", "baz"]""" )]
    [DataRow( "/foo/0", "\"bar\"" )]
    [DataRow( "/", "0" )]
    [DataRow( "/a~1b", "1" )]
    [DataRow( "/c%d", "2" )]
    [DataRow( "/e^f", "3" )]
    [DataRow( "/g|h", "4" )]
    [DataRow( "/i\\j", "5" )]
    [DataRow( "/k\"l", "6" )]
    [DataRow( "/ ", "7" )]
    [DataRow( "/m~0n", "8" )]
    [DataRow( "#", RfcDocument )]
    [DataRow( "#/foo", """["bar", "baz"]""" )]
    [DataRow( "#/foo/0", "\"bar\"" )]
    [DataRow( "#/", "0" )]
    [DataRow( "#/a~1b", "1" )]
    [DataRow( "#/c%25d", "2" )]
    [DataRow( "#/e%5Ef", "3" )]
    [DataRow( "#/g%7Ch", "4" )]
    [DataRow( "#/i%5Cj", "5" )]
    [DataRow( "#/k%22l", "6" )]
    [DataRow( "#/%20", "7" )]
    [DataRow( "#/m~0n", "8" )]
    public void Should_match_the_examples_of_the_rfc( string pointer, string expected ) => AssertFound( RfcDocument, pointer, expected );

    [TestMethod]
    [DataRow( """{"0":"a"}""", "/0", "\"a\"" )]
    [DataRow( """{"2024":{"x":1}}""", "/2024/x", "1" )]
    [DataRow( """{"-1":1}""", "/-1", "1" )]
    [DataRow( """{"01":1}""", "/01", "1" )]
    [DataRow( """{"-":1}""", "/-", "1" )]
    [DataRow( """{"99999999999999999999":1}""", "/99999999999999999999", "1" )]
    [DataRow( """[{"0":[5,6]}]""", "/0/0/1", "6" )]
    public void Should_read_digits_as_a_name_in_an_object( string json, string pointer, string expected ) => AssertFound( json, pointer, expected );

    [TestMethod]
    [DataRow( """{"":{"":1}}""", "//", "1" )]
    [DataRow( """{"a":{"":1}}""", "/a/", "1" )]
    [DataRow( """{"~1":1}""", "/~01", "1" )]
    [DataRow( """{"~/~":1}""", "/~0~1~0", "1" )]
    [DataRow( """{"é":{"😀":1}}""", "/é/😀", "1" )]
    [DataRow( """{"é":{"😀":1}}""", "#/%C3%A9/%F0%9F%98%80", "1" )]
    [DataRow( """{"é":{"😀":1}}""", "#/é/😀", "1" )]
    [DataRow( """{"a":{"b":1}}""", "#/a%2Fb", "1" )]
    [DataRow( """{"a/b":1}""", "#/a%7E1b", "1" )]
    [DataRow( """{"a":{"b":1}}""", "#%2Fa/b", "1" )]
    [DataRow( """{"\u0061":1}""", "/a", "1" )]
    public void Should_decode_names( string json, string pointer, string expected ) => AssertFound( json, pointer, expected );

    [TestMethod]
    [DataRow( "null", "" )]
    [DataRow( """{"a":null}""", "/a" )]
    [DataRow( """{"a":[null]}""", "/a/0" )]
    public void Should_find_null( string json, string pointer ) => AssertFound( json, pointer, "null" );

    [TestMethod]
    [DataRow( "[1,2,3]", "/3" )]
    [DataRow( "[1,2,3]", "/-1" )]
    [DataRow( "[1,2,3]", "/+1" )]
    [DataRow( "[1,2,3]", "/01" )]
    [DataRow( "[1,2,3]", "/00" )]
    [DataRow( "[1,2,3]", "/-0" )]
    [DataRow( "[1,2,3]", "/1.0" )]
    [DataRow( "[1,2,3]", "/1e0" )]
    [DataRow( "[1,2,3]", "/ 1" )]
    [DataRow( "[1,2,3]", "/1 " )]
    [DataRow( "[1,2,3]", "/\u0661" )] // an Arabic digit
    [DataRow( "[1,2,3]", "/-" )]
    [DataRow( "[1,2,3]", "/" )]
    [DataRow( "[1,2,3]", "/a" )]
    [DataRow( "[1,2,3]", "/2147483648" )]
    [DataRow( "[1,2,3]", "/4294967297" )]
    [DataRow( "[1,2,3]", "/18446744073709551617" )]
    [DataRow( "[1,2,3]", "/1/0" )]
    [DataRow( """{"a":1}""", "/b" )]
    [DataRow( """{"a":1}""", "/A" )]
    [DataRow( """{"a":1}""", "/" )]
    [DataRow( """{"a":1}""", "/a/b" )]
    [DataRow( """{"a":1}""", "/a/" )]
    [DataRow( """{"a":"text"}""", "/a/0" )]
    [DataRow( """{"a":null}""", "/a/b" )]
    [DataRow( "1", "/0" )]
    public void Should_not_find_a_missing_location( string json, string pointer ) => AssertMissing( json, pointer );

    [TestMethod]
    [DataRow( "foo" )]
    [DataRow( "0" )]
    [DataRow( " " )]
    [DataRow( "foo/0" )]
    [DataRow( "/~" )]
    [DataRow( "/a~" )]
    [DataRow( "/~2" )]
    [DataRow( "/a~/b" )]
    [DataRow( "/~~0" )]
    [DataRow( "#a" )]
    [DataRow( "##" )]
    [DataRow( "#%23/a" )]
    [DataRow( "#/%" )]
    [DataRow( "#/%2" )]
    [DataRow( "#/%2G" )]
    [DataRow( "#/%G2" )]
    [DataRow( "#/%41%4" )]
    [DataRow( "#/%FF" )]
    [DataRow( "#/%C3" )]
    [DataRow( "#/%C3a" )]
    [DataRow( "#/%ED%A0%80" )] // a surrogate in UTF-8
    [DataRow( "#/%7E2" )]
    public void Should_reject_malformed_text( string pointer ) => AssertMalformed( pointer );

    [TestMethod]
    public void Should_reject_half_of_a_surrogate_pair()
    {
        // not data rows, because an attribute is stored as UTF-8, which replaces them

        AssertMalformed( "/\uD83D" );
        AssertMalformed( "/\uDE00" );
        AssertMalformed( "/\uD83Dx" );
        AssertMalformed( "/\uDE00\uD83D" );
    }

    private static void AssertMalformed( string pointer )
    {
        using var document = JsonDocument.Parse( RfcDocument );
        var element = document.RootElement;
        var node = JsonNode.Parse( RfcDocument );

        Assert.IsFalse( JsonPointer.TryParse( pointer, out var parsed ) );
        Assert.IsNull( parsed );
        Assert.IsFalse( JsonPointer.TryParse( pointer.AsSpan(), out _ ) );
        Assert.ThrowsExactly<FormatException>( () => JsonPointer.Parse( pointer ) );
        Assert.ThrowsExactly<FormatException>( () => JsonPointer.Parse( pointer.AsSpan() ) );

        Assert.IsFalse( JsonPointer<JsonElement>.TryGetFromPointer( element, pointer, out var elementValue ) );
        Assert.AreEqual( JsonValueKind.Undefined, elementValue.ValueKind );
        Assert.IsFalse( JsonPointer<JsonNode>.TryGetFromPointer( node, pointer, out var nodeValue ) );
        Assert.IsNull( nodeValue );

        Assert.ThrowsExactly<ArgumentException>( () => JsonPointer<JsonElement>.FromPointer( element, pointer ) );
        Assert.ThrowsExactly<ArgumentException>( () => JsonPointer<JsonNode>.FromPointer( node, pointer ) );
    }

    [TestMethod]
    [DataRow( 255 )]
    [DataRow( 256 )]
    [DataRow( 257 )]
    [DataRow( 5000 )]
    public void Should_support_long_names( int length )
    {
        var name = new string( 'x', length - 1 ) + "/";
        var json = new JsonObject { [name] = new JsonArray( 1, 2 ) }.ToJsonString();
        var pointer = JsonPointer.Root.Append( name ).Append( 1 );

        AssertFound( json, pointer.ToString(), "2" );
        AssertFound( json, pointer.ToFragment(), "2" );
        AssertFound( json, "#" + string.Concat( pointer.ToString()[..1], "%78", pointer.ToString()[2..] ), "2" );
    }

    [TestMethod]
    public void Should_support_extension_methods()
    {
        using var document = JsonDocument.Parse( RfcDocument );
        var node = JsonNode.Parse( RfcDocument );
        var parsed = JsonPointer.Parse( "/foo/0" );

        Assert.AreEqual( "bar", document.FromJsonPointer( "/foo/0" ).GetString() );
        Assert.AreEqual( "bar", document.FromJsonPointer( parsed ).GetString() );
        Assert.AreEqual( "bar", document.RootElement.FromJsonPointer( "/foo/0" ).GetString() );
        Assert.AreEqual( "bar", document.RootElement.FromJsonPointer( parsed ).GetString() );
        Assert.AreEqual( "bar", node.FromJsonPointer( "/foo/0" ).GetValue<string>() );
        Assert.AreEqual( "bar", node.FromJsonPointer( parsed ).GetValue<string>() );

        Assert.IsTrue( document.TryGetFromJsonPointer( "/foo/0", out _ ) );
        Assert.IsTrue( document.TryGetFromJsonPointer( parsed, out _ ) );
        Assert.IsTrue( document.RootElement.TryGetFromJsonPointer( "/foo/0", out _ ) );
        Assert.IsTrue( document.RootElement.TryGetFromJsonPointer( parsed, out _ ) );
        Assert.IsTrue( node.TryGetFromJsonPointer( "/foo/0", out _ ) );
        Assert.IsTrue( node.TryGetFromJsonPointer( parsed, out _ ) );

        Assert.IsFalse( document.TryGetFromJsonPointer( "/foo/2", out _ ) );
        Assert.IsFalse( document.TryGetFromJsonPointer( "foo", out _ ) );
        Assert.IsFalse( node.TryGetFromJsonPointer( "foo", out _ ) );

        Assert.ThrowsExactly<ArgumentNullException>( () => document.FromJsonPointer( (string) null ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => node.FromJsonPointer( (string) null ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => node.FromJsonPointer( (JsonPointer) null ) );
    }
}
