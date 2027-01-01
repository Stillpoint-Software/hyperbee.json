using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Canonicalization;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Canonicalization;

[TestClass]
public class JsonCanonicalizerTests
{
    // Examples from the RFC and its author

    [TestMethod]
    [DataRow( "arrays" )]
    [DataRow( "french" )]
    [DataRow( "structures" )]
    [DataRow( "unicode" )]
    [DataRow( "values" )]
    [DataRow( "weird" )]
    public void Canonicalize_ShouldMatchRfcAuthorTestData( string name )
    {
        var input = JcsTestData.ReadInput( name );
        var expected = JcsTestData.ReadOutput( name );

        foreach ( var source in Enum.GetValues<JcsSource>() )
        {
            CollectionAssert.AreEqual( expected, JcsTestData.Canonicalize( source, input ), $"{source}" );
            CollectionAssert.AreEqual( expected, JcsTestData.Canonicalize( source, expected ), $"{source} again" );
        }
    }

    [TestMethod]
    public void Canonicalize_ShouldMatchRfcSection324()
    {
        const string json =
            """
            {
              "numbers": [333333333.33333329, 1E30, 4.50,
                          2e-3, 0.000000000000000000000000001],
              "string": "\u20ac$\u000F\u000aA'\u0042\u0022\u005c\\\"\/",
              "literals": [null, true, false]
            }
            """;

        var expected = Convert.FromHexString(
            "7b226c69746572616c73223a5b6e756c6c2c747275652c66616c73655d2c226e756d62657273223a" +
            "5b3333333333333333332e333333333333332c31652b33302c342e352c302e3030322c31652d3237" +
            "5d2c22737472696e67223a22e282ac245c75303030665c6e4127425c225c5c5c5c5c222f227d" );

        foreach ( var source in Enum.GetValues<JcsSource>() )
            CollectionAssert.AreEqual( expected, JcsTestData.Canonicalize( source, Encoding.UTF8.GetBytes( json ) ), $"{source}" );
    }

    [TestMethod]
    public void Canonicalize_ShouldSortLikeRfcSection323()
    {
        const string json =
            """
            {
              "\u20ac": "Euro Sign",
              "\r": "Carriage Return",
              "\ufb33": "Hebrew Letter Dalet With Dagesh",
              "1": "One",
              "\ud83d\ude00": "Emoji: Grinning Face",
              "\u0080": "Control",
              "\u00f6": "Latin Small Letter O With Diaeresis"
            }
            """;

        string[] expected =
        [
            "Carriage Return", "One", "Control", "Latin Small Letter O With Diaeresis", "Euro Sign",
            "Emoji: Grinning Face", "Hebrew Letter Dalet With Dagesh"
        ];

        foreach ( var source in Enum.GetValues<JcsSource>() )
        {
            using var document = JsonDocument.Parse( JcsTestData.Canonicalize( source, json ) );
            CollectionAssert.AreEqual( expected, document.RootElement.EnumerateObject().Select( x => x.Value.GetString() ).ToArray() );
        }
    }

    // Sorting

    // Names chosen to differ only after an escape, a prefix, or a surrogate
    private static readonly string[] AwkwardNames =
    [
        "", "\0", "\0\0", "\u0001", "\n", "\n1", "\u001f", " ", "!", "\"", "#", "/", "\\", "]", "a", "a\0", "a\0b", "aa", "ab",
        "abcdefg", "abcdefgh", "abcdefgh\0", "abcdefgh\n", "abcdefgh\"", "abcdefgh#", "abcdefghi", "abcdefgé", "abcdefg\ue000",
        "abcdefg\U00010000", "abcdefghijklmnop", "abcdefghijklmnoq", "\u007f", "\u0080", "é", "e\u0301", "\u07ff", "\u0800", "€",
        "\ud7ff", "\U00010000", "\U00010001", "\U0001F602", "\U0010FFFF", "\ue000", "\ue001", "\uf8ff", "\ufb33", "\uffff", "\uffffa"
    ];

    [TestMethod]
    public void Canonicalize_ShouldSortNamesByUtf16CodeUnit()
    {
        foreach ( var left in AwkwardNames )
        {
            foreach ( var right in AwkwardNames )
            {
                if ( left == right )
                    continue;

                var properties = new Dictionary<string, object> { [left] = new StringBuilder( "1" ), [right] = new StringBuilder( "2" ) };
                var expected = JcsReference.Canonicalize( properties );

                var node = new JsonObject { [left] = 1, [right] = 2 };

                Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( node ) );
                Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( node.ToJsonString() ) ); // escaped
                Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( expected ) ); // not escaped
            }
        }
    }

    [TestMethod]
    [DataRow( 2 )]
    [DataRow( 15 )]
    [DataRow( 16 )]
    [DataRow( 17 )]
    [DataRow( 32 )]
    [DataRow( 33 )]
    [DataRow( 100 )]
    [DataRow( 5_000 )]
    public void Canonicalize_ShouldSortObjectsOfAnySize( int count )
    {
        var random = new Random( count );
        var names = Enumerable.Range( 0, count ).Select( x => $"name{x}{AwkwardNames[x % AwkwardNames.Length]}" ).ToArray();

        foreach ( var order in new[] { names, names.Reverse(), names.OrderBy( _ => random.Next() ), names.OrderBy( x => x, StringComparer.Ordinal ) } )
        {
            var properties = order.Select( x => KeyValuePair.Create( x, (object) new List<object> { x, null } ) ).ToList();
            var json = $"{{{string.Join( ", ", properties.Select( x => $"{JsonSerializer.Serialize( x.Key )}: [ {JsonSerializer.Serialize( x.Key )}, null ]" ) )}}}";

            var expected = JcsReference.Canonicalize( new Dictionary<string, object>( properties ) );

            foreach ( var source in Enum.GetValues<JcsSource>() )
                Assert.AreEqual( expected, JcsTestData.Canonicalize( source, json ), $"{source}" );
        }
    }

    [TestMethod]
    [DataRow( """{ "a": 1, "a": 1 }""" )]
    [DataRow( """{ "a": 1, "b": 2, "a": 3 }""" )]
    [DataRow( """{ "b": 1, "a": 2, "b": 3 }""" )]
    [DataRow( """{ "a": 1, "\u0061": 2 }""" )]
    [DataRow( """{ "\n": 1, "\u000a": 2 }""" )]
    [DataRow( """{ "é": 1, "\u00e9": 2 }""" )]
    [DataRow( """{ "": 1, "": 2 }""" )]
    [DataRow( """[ { "x": { "long enough to fill the prefix": 1, "long enough to fill the prefix": 2 } } ]""" )]
    public void Canonicalize_ShouldThrow_WhenNameIsRepeated( string json )
    {
        foreach ( var source in Enum.GetValues<JcsSource>() )
            Assert.ThrowsExactly<JsonCanonicalizationException>( () => JcsTestData.Canonicalize( source, json ), $"{source}" );
    }

    [TestMethod]
    public void Canonicalize_ShouldThrow_WhenNameIsRepeatedInLargeObject()
    {
        var names = Enumerable.Range( 0, 1000 ).Reverse().Select( x => $"\"name{x}\": {x}" );
        var json = $"{{ {string.Join( ", ", names )}, \"name500\": 0 }}";

        var ex = Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( json ) );
        Assert.Contains( "name500", ex.Message );
    }

    [TestMethod]
    public void Canonicalize_ShouldAllowSameNameInDifferentObjects()
    {
        const string json = """{ "b": { "a": { "b": 1 } }, "a": [ { "b": 1 }, { "b": 1 } ] }""";

        foreach ( var source in Enum.GetValues<JcsSource>() )
            Assert.AreEqual( """{"a":[{"b":1},{"b":1}],"b":{"a":{"b":1}}}""", JcsTestData.Canonicalize( source, json ), $"{source}" );
    }

    // Structure

    [TestMethod]
    [DataRow( "null", "null" )]
    [DataRow( " true ", "true" )]
    [DataRow( "false", "false" )]
    [DataRow( "[ ]", "[]" )]
    [DataRow( "{ }", "{}" )]
    [DataRow( "[ [ ], { }, [ [ ] ] ]", "[[],{},[[]]]" )]
    [DataRow( """{ "b": "[", "a": ":", "c": [ "{", "," ] }""", """{"a":":","b":"[","c":["{",","]}""" )]
    [DataRow( """{ "a": [ 1, null, "x", { } ], "b": { "d": [ ], "c": null } }""", """{"a":[1,null,"x",{}],"b":{"c":null,"d":[]}}""" )]
    [DataRow( """{ "c": 1, "a": 2, "b": 3, "d": 4 }""", """{"a":2,"b":3,"c":1,"d":4}""" )]
    [DataRow( """{ "a": 1, "b": 2, "d": 3, "c": 4 }""", """{"a":1,"b":2,"c":4,"d":3}""" )]
    public void Canonicalize_ShouldWriteStructure( string json, string expected )
    {
        foreach ( var source in Enum.GetValues<JcsSource>() )
            Assert.AreEqual( expected, JcsTestData.Canonicalize( source, json ), $"{source}" );
    }

    [TestMethod]
    public void Canonicalize_ShouldGiveTheSameBytes_ForRandomDocuments()
    {
        var random = new Random( 8785 );

        for ( var count = 0; count < 1_000; count++ )
        {
            var value = RandomValue( random, 0 );
            var expected = JcsReference.Canonicalize( value );

            foreach ( var source in Enum.GetValues<JcsSource>() )
            {
                Assert.AreEqual( expected, JcsTestData.Canonicalize( source, Write( value, random ) ), $"{source}" );
                Assert.AreEqual( expected, JcsTestData.Canonicalize( source, expected ), $"{source}" );
            }
        }
    }

    [TestMethod]
    public void Canonicalize_ShouldNotOverflowStack_WhenDeeplyNested()
    {
        const int elementDepth = 5_000; // the time JsonDocument.Parse takes grows with the square of the depth
        const int nodeDepth = 20_000;

        using var document = JsonDocument.Parse( Nested( elementDepth ), new JsonDocumentOptions { MaxDepth = elementDepth * 2 } );
        Assert.AreEqual( Nested( elementDepth ), JsonCanonicalizer.CanonicalizeToString( document.RootElement ) );

        JsonNode node = 1;

        for ( var index = 0; index < nodeDepth; index++ )
            node = new JsonArray( new JsonObject { ["a"] = node } );

        Assert.AreEqual( Nested( nodeDepth ), JsonCanonicalizer.CanonicalizeToString( node ) );

        static string Nested( int depth ) =>
            $"{string.Concat( Enumerable.Repeat( "[{\"a\":", depth ) )}1{string.Concat( Enumerable.Repeat( "}]", depth ) )}";
    }

    // JsonElement

    [TestMethod]
    public void Canonicalize_ShouldReadOnlyTheGivenElement()
    {
        using var document = JsonDocument.Parse( """{ "a": [ 1, { "c": 2.0, "b": "x" } ], "z": 0 }""" );
        var array = document.RootElement.GetProperty( "a" );

        Assert.AreEqual( """[1,{"b":"x","c":2}]""", JsonCanonicalizer.CanonicalizeToString( array ) );
        Assert.AreEqual( """{"b":"x","c":2}""", JsonCanonicalizer.CanonicalizeToString( array[1] ) );
        Assert.AreEqual( "\"x\"", JsonCanonicalizer.CanonicalizeToString( array[1].GetProperty( "b" ) ) );
        Assert.AreEqual( "2", JsonCanonicalizer.CanonicalizeToString( array[1].GetProperty( "c" ) ) );
    }

    [TestMethod]
    public void Canonicalize_ShouldIgnoreCommentsAndTrailingCommas_WhenTheParserAllowedThem()
    {
        const string json =
            """
            { // one
              "b": [ 1, /* two */ 2, ],
              "a": 1,
            }
            """;

        var options = new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

        using var document = JsonDocument.Parse( json, options );

        Assert.AreEqual( """{"a":1,"b":[1,2]}""", JsonCanonicalizer.CanonicalizeToString( document.RootElement ) );
        Assert.AreEqual( """{"a":1,"b":[1,2]}""", JsonCanonicalizer.CanonicalizeToString( JsonNode.Parse( json, documentOptions: options ) ) );
    }

    [TestMethod]
    public void Canonicalize_ShouldThrow_WhenElementIsUndefined()
    {
        Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( default( JsonElement ) ) );
    }

    [TestMethod]
    public void Canonicalize_ShouldThrow_WhenDocumentIsDisposed()
    {
        var document = JsonDocument.Parse( """{ "a": 1 }""" );
        var element = document.RootElement;
        document.Dispose();

        Assert.ThrowsExactly<ObjectDisposedException>( () => JsonCanonicalizer.Canonicalize( element ) );
    }

    // JsonNode

    [TestMethod]
    public void Canonicalize_ShouldWriteNull_WhenNodeIsNull()
    {
        Assert.AreEqual( "null", JsonCanonicalizer.CanonicalizeToString( (JsonNode) null ) );
        Assert.AreEqual( """{"a":null,"b":[null]}""", JsonCanonicalizer.CanonicalizeToString( new JsonObject { ["b"] = new JsonArray( (JsonNode) null ), ["a"] = null } ) );
    }

    // A node can hold any .NET value. Its canonical form is that of the JSON it serializes to.
    [TestMethod]
    public void Canonicalize_ShouldMatchSerializedJson_WhenNodeHoldsDotNetValues()
    {
        JsonNode[] nodes =
        [
            true, (byte) 255, (sbyte) -128, (short) -1, (ushort) 1, int.MinValue, uint.MaxValue, long.MinValue, long.MaxValue, ulong.MaxValue,
            9007199254740992L, 9007199254740993L, -9007199254740993L, 0.1f, 1e10f, 16777216f, 0.1, 1e21, -0.0, 1.10m, 0.0000001m, decimal.MaxValue,
            'x', '"', "text", new DateTime( 2027, 1, 1, 12, 30, 0, DateTimeKind.Utc ), new DateTimeOffset( 2027, 1, 1, 0, 0, 0, TimeSpan.FromHours( 2 ) ),
            Guid.Parse( "6ba7b810-9dad-11d1-80b4-00c04fd430c8" ),
            JsonValue.Create( new Uri( "https://example.com/?a=b&c=é" ) ),
            JsonValue.Create( TimeSpan.FromSeconds( 90 ) ),
            JsonValue.Create( new { Zebra = 1.50m, Apple = new[] { "é", "+" } } ),
            JsonValue.Create( DayOfWeek.Friday ),
            JsonSerializer.SerializeToNode( new { B = 1, A = (string) null } )
        ];

        foreach ( var node in nodes )
        {
            var expected = JsonCanonicalizer.CanonicalizeToString( node.ToJsonString() );

            Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( node ), node.ToJsonString() );
            Assert.AreEqual( $"[{expected}]", JsonCanonicalizer.CanonicalizeToString( new JsonArray( node ) ), node.ToJsonString() );
        }

        Assert.AreEqual( "0.1", JsonCanonicalizer.CanonicalizeToString( JsonValue.Create( 0.1f ) ) );
        Assert.AreEqual( "1.1", JsonCanonicalizer.CanonicalizeToString( JsonValue.Create( 1.10m ) ) );
        Assert.AreEqual( "9007199254740992", JsonCanonicalizer.CanonicalizeToString( JsonValue.Create( 9007199254740993L ) ) );
        Assert.AreEqual( "-9223372036854776000", JsonCanonicalizer.CanonicalizeToString( JsonValue.Create( long.MinValue ) ) );
    }

    [TestMethod]
    public void Canonicalize_ShouldReadElementsInsideNodes()
    {
        using var document = JsonDocument.Parse( """{ "b": [ 1.0, "\u0041" ], "a": null }""" );

        var node = new JsonObject
        {
            ["y"] = JsonObject.Create( document.RootElement ),
            ["x"] = JsonValue.Create( document.RootElement.GetProperty( "b" )[1] )
        };

        Assert.AreEqual( """{"x":"A","y":{"a":null,"b":[1,"A"]}}""", JsonCanonicalizer.CanonicalizeToString( node ) );
    }

    [TestMethod]
    public void Canonicalize_ShouldReflectChanges_WhenNodeIsEdited()
    {
        var node = JsonNode.Parse( """{ "b": 1, "c": [ 1, 2 ], "a": 3 }""" );

        node!["c"]![0] = "x";
        node.AsObject().Remove( "b" );
        node["0"] = 2.5;

        Assert.AreEqual( """{"0":2.5,"a":3,"c":["x",2]}""", JsonCanonicalizer.CanonicalizeToString( node ) );
    }

    // Text

    [TestMethod]
    [DataRow( "" )]
    [DataRow( " " )]
    [DataRow( "{" )]
    [DataRow( "[1,]" )]
    [DataRow( "[1] 2" )]
    [DataRow( "// comment\n1" )]
    [DataRow( "{ a: 1 }" )]
    [DataRow( "'a'" )]
    [DataRow( "01" )]
    [DataRow( "+1" )]
    [DataRow( "1." )]
    [DataRow( ".5" )]
    [DataRow( "NaN" )]
    [DataRow( "Infinity" )]
    [DataRow( "\"\n\"" )]
    [DataRow( "\"\\x\"" )]
    [DataRow( "\"\\u12G4\"" )]
    [DataRow( "\ufeff1" )] // a byte order mark
    public void Canonicalize_ShouldThrow_WhenTextIsNotJson( string json )
    {
        Assert.Throws<JsonException>( () => JsonCanonicalizer.Canonicalize( json ) );
        Assert.Throws<JsonException>( () => JsonCanonicalizer.Canonicalize( Encoding.UTF8.GetBytes( json ) ) );
    }

    [TestMethod]
    public void Canonicalize_ShouldThrow_WhenTextIsNestedTooDeeply()
    {
        Assert.AreEqual( Nested( 64 ), JsonCanonicalizer.CanonicalizeToString( Nested( 64 ) ) );
        Assert.Throws<JsonException>( () => JsonCanonicalizer.Canonicalize( Nested( 65 ) ) );

        static string Nested( int depth ) => new string( '[', depth ) + new string( ']', depth );
    }

    // A string converts to a JsonNode implicitly, which would make the text a JSON string.
    [TestMethod]
    public void Canonicalize_ShouldParseStrings()
    {
        var destination = new ArrayBufferWriter<byte>();
        JsonCanonicalizer.Canonicalize( "{ }", destination );

        Assert.AreEqual( "{}", Encoding.UTF8.GetString( destination.WrittenSpan ) );
        Assert.AreEqual( "{}", Encoding.UTF8.GetString( JsonCanonicalizer.Canonicalize( "{ }" ) ) );
        Assert.AreEqual( "{}", JsonCanonicalizer.CanonicalizeToString( "{ }" ) );
    }

    // Output

    [TestMethod]
    public void Canonicalize_ShouldGiveTheSameResult_FromEveryOverload()
    {
        const string json = """{ "b": "é", "a": [ 1.0 ] }""";
        const string expected = """{"a":[1],"b":"é"}""";

        using var document = JsonDocument.Parse( json );
        var element = document.RootElement;
        var node = JsonNode.Parse( json );
        var utf8 = Encoding.UTF8.GetBytes( json );

        Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( element ) );
        Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( node ) );
        Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( utf8 ) );
        Assert.AreEqual( expected, JsonCanonicalizer.CanonicalizeToString( json ) );

        var destination = new ArrayBufferWriter<byte>();
        JsonCanonicalizer.Canonicalize( element, destination );
        JsonCanonicalizer.Canonicalize( node, destination );
        JsonCanonicalizer.Canonicalize( utf8, destination );
        JsonCanonicalizer.Canonicalize( json, destination );

        Assert.AreEqual( expected + expected + expected + expected, Encoding.UTF8.GetString( destination.WrittenSpan ) );
    }

    [TestMethod]
    public void Canonicalize_ShouldWriteNothing_WhenItThrows()
    {
        var destination = new ArrayBufferWriter<byte>();

        Assert.ThrowsExactly<JsonCanonicalizationException>( () => JsonCanonicalizer.Canonicalize( """[ 1, 2, 1e999 ]""", destination ) );
        Assert.AreEqual( 0, destination.WrittenCount );
    }

    [TestMethod]
    public void Canonicalize_ShouldThrow_WhenArgumentIsNull()
    {
        using var document = JsonDocument.Parse( "1" );
        var element = document.RootElement;

        Assert.AreEqual( "destination", Assert.ThrowsExactly<ArgumentNullException>( () => JsonCanonicalizer.Canonicalize( element, null ) ).ParamName );
        Assert.AreEqual( "json", Assert.ThrowsExactly<ArgumentNullException>( () => JsonCanonicalizer.Canonicalize( (string) null ) ).ParamName );
    }

    [TestMethod]
    public void Canonicalize_ShouldNotAllocate_WhenDestinationIsReused()
    {
        var target = typeof( JsonCanonicalizer ).Assembly.GetCustomAttributes( false ).OfType<TargetFrameworkAttribute>().Single();

        if ( target.FrameworkName.StartsWith( ".NETStandard", StringComparison.Ordinal ) )
            Assert.Inconclusive( "netstandard2.1 has no way to read the text of an element without copying it." );

        var utf8 = JcsTestData.ReadInput( "weird" );
        using var document = JsonDocument.Parse( utf8 );
        var element = document.RootElement;
        var destination = new ArrayBufferWriter<byte>( 1024 );

        Run(); // rents the pooled buffers

        var before = GC.GetAllocatedBytesForCurrentThread();

        for ( var count = 0; count < 100; count++ )
            Run();

        Assert.AreEqual( 0, GC.GetAllocatedBytesForCurrentThread() - before );

        void Run()
        {
            destination.Clear();
            JsonCanonicalizer.Canonicalize( element, destination );
            JsonCanonicalizer.Canonicalize( utf8, destination );
        }
    }

    [TestMethod]
    public void Canonicalize_ShouldGiveAStableHash()
    {
        const string sent = """{ "amount": 45.00, "currency": "EUR", "to": "Zoë" }""";
        const string received = """{"to":"Zo\u00eb","currency":"EUR","amount":4.5e1}""";

        const string expected = "{\"amount\":45,\"currency\":\"EUR\",\"to\":\"Zoë\"}";

        CollectionAssert.AreEqual(
            SHA256.HashData( JsonCanonicalizer.Canonicalize( sent ) ),
            SHA256.HashData( JsonCanonicalizer.Canonicalize( received ) ) );

        CollectionAssert.AreEqual(
            SHA256.HashData( Encoding.UTF8.GetBytes( expected ) ),
            SHA256.HashData( JsonCanonicalizer.Canonicalize( received ) ) );
    }

    // Random documents

    private static object RandomValue( Random random, int depth )
    {
        switch ( random.Next( depth > 3 ? 4 : 7 ) )
        {
            case 0:
                return random.Next( 3 ) switch { 0 => null, 1 => true, _ => false };
            case 1:
            case 2:
                return RandomText( random );
            case 3:
                var buffer = new byte[EcmaScriptNumber.MaxLength];
                var number = random.Next( 2 ) == 0 ? random.Next( -1000, 1000 ) / 8.0 : (random.NextDouble() - 0.5) * Math.Pow( 10, random.Next( -20, 30 ) );
                return new StringBuilder( Encoding.ASCII.GetString( buffer, 0, EcmaScriptNumber.Format( number, buffer ) ) );
            case 4:
                return Enumerable.Range( 0, random.Next( 6 ) ).Select( _ => RandomValue( random, depth + 1 ) ).ToList();
            default:
                var properties = new Dictionary<string, object>();

                for ( var count = random.Next( 12 ); count > 0; count-- )
                    properties[RandomText( random )] = RandomValue( random, depth + 1 );

                return properties;
        }
    }

    private static string RandomText( Random random )
    {
        return string.Concat( Enumerable.Range( 0, random.Next( 1, 4 ) ).Select( _ => AwkwardNames[random.Next( AwkwardNames.Length )] ) );
    }

    // Writes a document in a random property order, with random white space and escaping.
    private static string Write( object value, Random random )
    {
        var space = new string( " \t\r\n"[random.Next( 4 )], random.Next( 3 ) );

        return space + value switch
        {
            string text => WriteText( text ),
            List<object> list => $"[{string.Join( ',', list.Select( x => Write( x, random ) ) )}{space}]",
            Dictionary<string, object> properties =>
                $"{{{string.Join( ',', properties.OrderBy( _ => random.Next() ).Select( x => $"{space}{WriteText( x.Key )}{space}:{Write( x.Value, random )}" ) )}{space}}}",
            StringBuilder number when number.ToString().IndexOf( 'e' ) < 0 && random.Next( 2 ) == 0 => $"{number}e0",
            _ => JcsReference.Canonicalize( value )
        } + space;

        string WriteText( string text )
        {
            return random.Next( 3 ) switch
            {
                0 => JcsReference.Canonicalize( text ),
                1 => JsonSerializer.Serialize( text ),
                _ => $"\"{string.Concat( text.Select( x => $"\\u{(int) x:x4}" ) )}\""
            };
        }
    }
}
