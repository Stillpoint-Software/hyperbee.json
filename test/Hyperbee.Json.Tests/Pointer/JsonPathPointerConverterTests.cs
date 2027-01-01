using System;
using System.Linq;
using Hyperbee.Json.Pointer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Pointer;

[TestClass]
public class JsonPathPointerConverterTests
{
    [TestMethod]
    [DataRow( "$['store'].book[0].title", "#/store/book/0/title", true )]
    [DataRow( "$['store'].book[0].title", "/store/book/0/title", false )]
    [DataRow( "$.store.book[0].title", "#/store/book/0/title", true )]
    [DataRow( "$.store.book[0].title", "/store/book/0/title", false )]
    [DataRow( "$", "#", true )]
    [DataRow( "$", "", false )]
    [DataRow( "$['store']['book'][1]['author']", "#/store/book/1/author", true )]
    [DataRow( "$['store']['book'][1]['author']", "/store/book/1/author", false )]
    [DataRow( "$.store.book[1].author", "#/store/book/1/author", true )]
    [DataRow( "$.store.book[1].author", "/store/book/1/author", false )]
    [DataRow( "$['store'].book[0].price", "#/store/book/0/price", true )]
    [DataRow( "$['store'].book[0].price", "/store/book/0/price", false )]
    [DataRow( "$.store.book[0].price", "#/store/book/0/price", true )]
    [DataRow( "$.store.book[0].price", "/store/book/0/price", false )]
    [DataRow( "$['store'].bestseller", "#/store/bestseller", true )]
    [DataRow( "$['store'].bestseller", "/store/bestseller", false )]
    [DataRow( "$.store.bestseller", "#/store/bestseller", true )]
    [DataRow( "$.store.bestseller", "/store/bestseller", false )]
    [DataRow( "$['store'].book[0].isbn", "#/store/book/0/isbn", true )]
    [DataRow( "$['store'].book[0].isbn", "/store/book/0/isbn", false )]
    [DataRow( "$.store.book[0].isbn", "#/store/book/0/isbn", true )]
    [DataRow( "$.store.book[0].isbn", "/store/book/0/isbn", false )]
    [DataRow( "$['complex~0name']", "#/complex~00name", true )]
    [DataRow( "$['complex~0name']", "/complex~00name", false )]
    [DataRow( "$.store['complex/name']", "#/store/complex~1name", true )]
    [DataRow( "$.store['complex/name']", "/store/complex~1name", false )]
    [DataRow( "", "", false )]
    [DataRow( "$['']", "/", false )]
    [DataRow( "$['']", "#/", true )]
    [DataRow( "$['a b']", "#/a%20b", true )]
    [DataRow( "$['a\\'b']", "/a'b", false )]
    [DataRow( "$[\"a\\\"b\"]", "/a\"b", false )]
    [DataRow( "$['a\\\\b']", "/a\\b", false )]
    [DataRow( "$['a\\nb']", "/a\nb", false )]
    [DataRow( "$['\\u00e9']", "/é", false )]
    [DataRow( "$['a.b']['c]d']", "/a.b/c]d", false )]
    [DataRow( "$['0'][0]", "/0/0", false )]
    [DataRow( "$.é", "#/%C3%A9", true )]
    public void TestConvertJsonPathToJsonPointer( string jsonPath, string expected, bool asFragment )
    {
        var options = asFragment ? JsonPointerConvertOptions.Fragment : JsonPointerConvertOptions.Default;
        var jsonPointer = JsonPathPointerConverter.ConvertJsonPathToJsonPointer( jsonPath.AsSpan(), options );

        Assert.AreEqual( expected, jsonPointer );
    }

    [TestMethod]
    [DataRow( "/store/book/0/title", "$.store.book[0].title" )]
    [DataRow( "#/store/book/0/title", "$.store.book[0].title" )]
    [DataRow( "", "$" )]
    [DataRow( "#", "$" )]
    [DataRow( "/", "$['']" )]
    [DataRow( "#/", "$['']" )]
    [DataRow( "/a/", "$.a['']" )]
    [DataRow( "#/a%20b", "$['a b']" )]
    [DataRow( "/a'b", "$['a\\'b']" )]
    [DataRow( "/a\\b", "$['a\\\\b']" )]
    [DataRow( "/a\n\u0001", "$['a\\n\\u0001']" )]
    [DataRow( "/é_1", "$.é_1" )]
    [DataRow( "/2abc", "$['2abc']" )]
    [DataRow( "/01/-1/+1/-", "$['01']['-1']['+1']['-']" )]
    [DataRow( "/*", "$['*']" )]
    [DataRow( "/store/book/1/author", "$.store.book[1].author" )]
    [DataRow( "#/store/book/1/author", "$.store.book[1].author" )]
    [DataRow( "/store/book/0/price", "$.store.book[0].price" )]
    [DataRow( "#/store/book/0/price", "$.store.book[0].price" )]
    [DataRow( "/store/bestseller", "$.store.bestseller" )]
    [DataRow( "#/store/bestseller", "$.store.bestseller" )]
    [DataRow( "/store/book/0/isbn", "$.store.book[0].isbn" )]
    [DataRow( "#/store/book/0/isbn", "$.store.book[0].isbn" )]
    [DataRow( "/complex~0name", "$['complex~name']" )]
    [DataRow( "#/complex~0name", "$['complex~name']" )]
    [DataRow( "/complex~1name", "$['complex/name']" )]
    [DataRow( "#/complex~1name", "$['complex/name']" )]
    public void TestConvertJsonPointerToJsonPath( string jsonPointer, string expected )
    {
        var jsonPath = JsonPathPointerConverter.ConvertJsonPointerToJsonPath( jsonPointer.AsSpan() );
        Assert.AreEqual( expected, jsonPath );
    }

    [TestMethod]
    [DataRow( "", "$" )]
    [DataRow( "/store/book/0/title", "$['store']['book'][0]['title']" )]
    [DataRow( "/a'b\\\b\f\n\r\t\u001f", "$['a\\'b\\\\\\b\\f\\n\\r\\t\\u001f']" )]
    public void Should_convert_to_a_normalized_path( string jsonPointer, string expected )
    {
        Assert.AreEqual( expected, JsonPathPointerConverter.ConvertJsonPointerToJsonPath( jsonPointer, JsonPointerConvertOptions.Normalized ) );
    }

    [TestMethod]
    [DataRow( "$.*" )]
    [DataRow( "$.a[*]" )]
    [DataRow( "$..a" )]
    [DataRow( "$[0,1]" )]
    [DataRow( "$['a','b']" )]
    [DataRow( "$[0:1]" )]
    [DataRow( "$[?@.a]" )]
    [DataRow( "$[-1]" )]
    [DataRow( "@.a" )]
    [DataRow( "a" )]
    [DataRow( "$.a-b" )]
    [DataRow( "$['a" )]
    public void Should_reject_a_path_that_has_no_pointer( string jsonPath )
    {
        Assert.ThrowsExactly<NotSupportedException>( () => JsonPathPointerConverter.ConvertJsonPathToJsonPointer( jsonPath ) );
    }

    [TestMethod]
    [DataRow( "a" )]
    [DataRow( "/~2" )]
    [DataRow( "#/%" )]
    public void Should_reject_a_malformed_pointer( string jsonPointer )
    {
        Assert.ThrowsExactly<FormatException>( () => JsonPathPointerConverter.ConvertJsonPointerToJsonPath( jsonPointer ) );
    }

    [TestMethod]
    public void Should_round_trip_random_names()
    {
        string[] parts = ["a", "0", "1", "-", "~", "/", "%", " ", ".", "'", "\"", "\\", "[", "]", "$", "*", "\n", "\u0001", "é", "😀"];
        var random = new Random( 9535 );

        for ( var i = 0; i < 20_000; i++ )
        {
            var pointer = Enumerable.Range( 0, random.Next( 0, 5 ) )
                .Select( _ => string.Concat( Enumerable.Range( 0, random.Next( 0, 5 ) ).Select( _ => parts[random.Next( parts.Length )] ) ) )
                .Aggregate( JsonPointer.Root, ( current, name ) => current.Append( name ) )
                .ToString();

            foreach ( var options in new[] { JsonPointerConvertOptions.Default, JsonPointerConvertOptions.Normalized } )
            {
                var path = JsonPathPointerConverter.ConvertJsonPointerToJsonPath( pointer, options );
                Assert.AreEqual( pointer, JsonPathPointerConverter.ConvertJsonPathToJsonPointer( path ), path );
            }
        }
    }
}
