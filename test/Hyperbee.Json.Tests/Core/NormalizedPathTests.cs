using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Core;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Path;
using Hyperbee.Json.Query;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Core;

[TestClass]
public class NormalizedPathTests
{
    private static readonly string[] Queries =
    [
        "$..*", "$.*", "$[*]", "$..a", "$..['a b']", "$..[0]", "$..[-1]", "$..[::-1]", "$..[1:]", "$..['a','b',0,-1]",
        "$..[?@ == null]", "$..[?@.a]", "$..*..a", "$..[*][*]", "$[-1]", "$[0]", "$.a", "$.a[-1]", "$['it\\'s']", "$..[0,0]", "$"
    ];

    // https://www.rfc-editor.org/rfc/rfc9535.html#section-2.7

    [TestMethod]
    [DataRow( "a", "$['a']" )]
    [DataRow( "a b", "$['a b']" )]
    [DataRow( "a.b", "$['a.b']" )]
    [DataRow( "0", "$['0']" )]
    [DataRow( "", "$['']" )]
    [DataRow( "it's", "$['it\\'s']" )]
    [DataRow( "\"", "$['\"']" )]
    [DataRow( "\\", "$['\\\\']" )]
    [DataRow( "/", "$['/']" )]
    [DataRow( "\b\t\n\f\r", "$['\\b\\t\\n\\f\\r']" )]
    [DataRow( "\0", "$['\\u0000']" )]
    [DataRow( "\u000b", "$['\\u000b']" )]
    [DataRow( "\u001f", "$['\\u001f']" )]
    [DataRow( "\u007f", "$['\u007f']" )]
    [DataRow( "é☺😀", "$['é☺😀']" )]
    public void Name_ShouldBeEscapedAsTheRfcSays( string name, string expected )
    {
        foreach ( var json in new[] { JsonSerializer.Serialize( name ), JsonSerializer.Serialize( name, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping } ) } )
        {
            using var document = JsonDocument.Parse( $"{{{json}:[1]}}" );
            var node = JsonNode.Parse( $"{{{json}:[1]}}" )!;

            Assert.AreEqual( expected, document.SelectPath( "$.*" ).Single().Path );
            Assert.AreEqual( expected + "[0]", document.SelectPath( "$.*[0]" ).Single().Path );
            Assert.AreEqual( expected, node.SelectPath( "$.*" ).Single().Path );
            Assert.AreEqual( expected + "[0]", node.SelectPath( "$.*[0]" ).Single().Path );
            Assert.AreEqual( expected + "[0]", node[name]![0]!.GetNormalizedPath() );
            Assert.AreEqual( expected, new JsonPathBuilder( document ).GetPath( document.RootElement.GetProperty( name ) ) );

            // the library can read the path that it writes
            Assert.AreEqual( 1, document.Select( expected + "[0]" ).Single().GetInt32() );
        }
    }

    [TestMethod]
    public void LongNames_ShouldGrowThePath()
    {
        var name = new string( 'n', 300 );
        var escaped = new string( '\n', 300 );
        using var document = JsonDocument.Parse( JsonSerializer.Serialize( new Dictionary<string, object> { [name] = new Dictionary<string, object> { [escaped] = 1 } } ) );

        var expected = $"$['{name}']['{string.Concat( Enumerable.Repeat( "\\n", 300 ) )}']";

        Assert.AreEqual( expected, document.SelectPath( "$.*.*" ).Single().Path );
        Assert.AreEqual( expected, JsonNode.Parse( document.RootElement.GetRawText() )!.SelectPath( "$.*.*" ).Single().Path );
    }

    [TestMethod]
    public void DeepDocument_ShouldGiveThePath()
    {
        var json = string.Concat( Enumerable.Repeat( "{\"a\":[", 30 ) ) + "1" + string.Concat( Enumerable.Repeat( "]}", 30 ) );
        var expected = "$" + string.Concat( Enumerable.Repeat( "['a'][0]", 30 ) );
        using var document = JsonDocument.Parse( json );

        Assert.AreEqual( expected, document.SelectPath( "$..*" ).Last().Path );
        Assert.AreEqual( expected, JsonNode.Parse( json )!.SelectPath( "$..*" ).Last().Path );
        Assert.AreEqual( expected, new JsonPathBuilder().GetPath( document.Select( "$..*" ).Last() ) );
    }

    // Every path has to lead back to its match, and to nothing else. The matches have to be those of Select.

    [TestMethod]
    public void SelectPath_ShouldGiveAPathThatSelectsTheMatch()
    {
        var count = 0;

        for ( var seed = 0; seed < 400; seed++ )
        {
            var json = new RandomJson( seed ).Document();
            using var document = JsonDocument.Parse( json );
            var node = JsonNode.Parse( json )!;

            foreach ( var query in Queries )
            {
                var because = $"{query} on {json}";
                var elements = document.SelectPath( query ).ToList();
                var nodes = node.SelectPath( query ).ToList();

                CollectionAssert.AreEqual( document.Select( query ).Select( Location ).ToList(), elements.Select( x => Location( x.Node ) ).ToList(), because );
                CollectionAssert.AreEqual( node.Select( query ).ToList(), nodes.Select( x => x.Node ).ToList(), because );
                CollectionAssert.AreEqual( elements.Select( x => x.Path ).ToList(), nodes.Select( x => x.Path ).ToList(), because );

                foreach ( var (element, path) in elements )
                    Assert.AreEqual( Location( element ), Location( document.Select( path ).Single() ), because );

                foreach ( var (match, path) in nodes )
                {
                    Assert.AreSame( match, node.Select( path ).Single(), because );

                    if ( match != null )
                        Assert.AreEqual( path, match.GetNormalizedPath(), because );
                }

                count += elements.Count;
            }
        }

        Assert.IsGreaterThan( 10_000, count );
    }

    [TestMethod]
    public void GetPath_ShouldNotDependOnTheOrderOfTheCalls()
    {
        for ( var seed = 0; seed < 200; seed++ )
        {
            var random = new RandomJson( seed );
            using var document = JsonDocument.Parse( random.Document() );
            var elements = document.Select( "$..*" ).Append( document.RootElement ).ToList();
            var shared = new JsonPathBuilder( document );

            for ( var i = 0; i < 40; i++ )
            {
                var element = random.Pick( elements );
                var path = shared.GetPath( element );

                Assert.AreEqual( new JsonPathBuilder().GetPath( element ), path );
                Assert.AreEqual( Location( element ), Location( document.Select( path ).Single() ) );
            }
        }
    }

    [TestMethod]
    public void GetPath_ShouldWork_WhenABuilderIsUsedAgain()
    {
        using var document = JsonDocument.Parse( """{"a b":{"x":[1,{"y":2}]},"arr":[1,2,3]}""" );
        var builder = new JsonPathBuilder( document );

        Assert.AreEqual( "$['arr'][0]", builder.GetPath( document.RootElement.GetProperty( "arr" )[0] ) );
        Assert.AreEqual( "$['a b']['x'][1]['y']", builder.GetPath( document.RootElement.GetProperty( "a b" ).GetProperty( "x" )[1].GetProperty( "y" ) ) );
        Assert.AreEqual( "$", builder.GetPath( document.RootElement ) );
    }

    [TestMethod]
    public void GetPath_ShouldBeNull_WhenTheElementIsNotUnderTheRoot()
    {
        using var document = JsonDocument.Parse( """{"before":1,"root":{"in":{},"last":[2]},"after":{"x":3}}""" );
        using var other = JsonDocument.Parse( """{"before":1}""" );

        var builder = new JsonPathBuilder( document.RootElement.GetProperty( "root" ) );

        Assert.AreEqual( "$", builder.GetPath( document.RootElement.GetProperty( "root" ) ) );
        Assert.AreEqual( "$['last'][0]", builder.GetPath( document.RootElement.GetProperty( "root" ).GetProperty( "last" )[0] ) );
        Assert.IsNull( builder.GetPath( document.RootElement ) );
        Assert.IsNull( builder.GetPath( document.RootElement.GetProperty( "before" ) ) );
        Assert.IsNull( builder.GetPath( document.RootElement.GetProperty( "after" ) ) );
        Assert.IsNull( builder.GetPath( document.RootElement.GetProperty( "after" ).GetProperty( "x" ) ) );
        Assert.IsNull( builder.GetPath( other.RootElement.GetProperty( "before" ) ) );
        Assert.IsNull( builder.GetPath( default ) );
        Assert.IsNull( new JsonPathBuilder().GetPath( default ) );
        Assert.IsNull( new JsonPathBuilder( default( JsonElement ) ).GetPath( document.RootElement ) );
        Assert.AreEqual( "$['last'][0]", builder.GetPath( document.RootElement.GetProperty( "root" ).GetProperty( "last" )[0] ) );
    }

    [TestMethod]
    public void SelectPath_ShouldStartAtTheElementThatIsQueried()
    {
        const string json = """{"store":{"book":[{"title":"x"}]}}""";
        using var document = JsonDocument.Parse( json );

        Assert.AreEqual( "$[0]['title']", document.RootElement.GetProperty( "store" ).GetProperty( "book" ).SelectPath( "$..title" ).Single().Path );
        Assert.AreEqual( "$[0]['title']", JsonNode.Parse( json )!["store"]!["book"]!.SelectPath( "$..title" ).Single().Path );
    }

    [TestMethod]
    public void SelectPath_ShouldReportAnInvalidQuery_BeforeItIsEnumerated()
    {
        using var document = JsonDocument.Parse( "{}" );

        Assert.ThrowsExactly<NotSupportedException>( () => document.SelectPath( "$[" ) );
        Assert.ThrowsExactly<NotSupportedException>( () => JsonNode.Parse( "{}" ).SelectPath( "$[" ) );
    }

    [TestMethod]
    public void SelectPath_ShouldGiveTheSamePaths_WhenItIsEnumeratedTwiceAtOnce()
    {
        const string json = """{"a":[{"b":1},{"b":2}],"c":{"b":3}}""";
        using var document = JsonDocument.Parse( json );

        foreach ( var paths in new[] { document.SelectPath( "$..b" ).Select( x => x.Path ), JsonNode.Parse( json )!.SelectPath( "$..b" ).Select( x => x.Path ) } )
        {
            foreach ( var (first, second) in paths.Zip( paths ) )
                Assert.AreEqual( first, second );

            CollectionAssert.AreEqual( new[] { "$['a'][0]['b']", "$['a'][1]['b']", "$['c']['b']" }, paths.ToArray() );
        }
    }

    [TestMethod]
    public void SelectPath_ShouldGiveTheNameInTheDocument_WhenCaseIsIgnored()
    {
        var node = JsonNode.Parse( """{"Name":{"First":1}}""", new JsonNodeOptions { PropertyNameCaseInsensitive = true } )!;

        Assert.AreEqual( "$['Name']['First']", node.SelectPath( "$.name.first" ).Single().Path );
    }

    [TestMethod]
    public void Processor_ShouldBeCalled_ForAQueryWithOneMatch()
    {
        var keys = new List<string>();
        using var document = JsonDocument.Parse( """{"a":[1]}""" );

        _ = JsonPath<JsonElement>.Select( document.RootElement, "$.a[0]", Process ).Single();

        CollectionAssert.AreEqual( new[] { "a", "0" }, keys );

        void Process( in JsonElement parent, in JsonElement value, string key, in JsonSegment segment ) => keys.Add( key );
    }

    // The time has to grow with the length of the array, and not with its square

    [TestMethod]
    [Timeout( 10_000 )]
    [DataRow( "$[*].price" )]
    [DataRow( "$[::-1].price" )]
    [DataRow( "$..price" )]
    public void SelectPath_ShouldTakeLinearTime( string query )
    {
        var json = $"[{string.Join( ',', Enumerable.Range( 0, 60_000 ).Select( i => $$"""{"price":{{i}}}""" ) )}]";
        using var document = JsonDocument.Parse( json );

        foreach ( var (element, path) in document.SelectPath( query ) )
            Assert.AreEqual( $"$[{element.GetInt32()}]['price']", path );

        foreach ( var (node, path) in JsonNode.Parse( json )!.SelectPath( query ) )
            Assert.AreEqual( $"$[{node.GetValue<int>()}]['price']", path );
    }

    private static int Location( JsonElement element ) => JsonElementAccessor.GetIdx( element );
}
