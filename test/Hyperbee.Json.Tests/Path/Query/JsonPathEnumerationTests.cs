using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Path;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Path.Query;

[TestClass]
public class JsonPathEnumerationTests
{
    // The children of a JsonElement are read one at a time. With a processor, or for a JsonNode, they are put
    // on a stack first. The results and their order must be the same.

    [TestMethod]
    [DataRow( "$.*" )]
    [DataRow( "$[*]" )]
    [DataRow( "$..*" )]
    [DataRow( "$..id" )]
    [DataRow( "$..[0]" )]
    [DataRow( "$..[*].id" )]
    [DataRow( "$..*..id" )]
    [DataRow( "$..*.*" )]
    [DataRow( "$.items[*].tags[*]" )]
    [DataRow( "$.items[*]..*" )]
    [DataRow( "$.items[*]['id','tags']" )]
    [DataRow( "$.items[*]['tags','id']..*" )]
    [DataRow( "$.items[1:4].tags[*]" )]
    [DataRow( "$.items[::-1].tags[*]" )]
    [DataRow( "$.items[*,0]" )]
    [DataRow( "$.items[0,*,1:3].tags[*]" )]
    [DataRow( "$.items[?@.id > 1]" )]
    [DataRow( "$.items[?@.id > 1].tags[*]" )]
    [DataRow( "$.items[?@.id > 1, ?@.id < 3].id" )]
    [DataRow( "$.items[?@.tags[?@ == 'b']].id" )]
    [DataRow( "$.items[?count(@..*) > 3]..*" )]
    [DataRow( "$..[?@.id]" )]
    [DataRow( "$..[?@.id == $.items[2].id]" )]
    [DataRow( "$..[?@.none]" )]
    [DataRow( "$.none[*]" )]
    [DataRow( "$.empty[*]" )]
    public void Select_ReturnsSameOrder_ForEveryWayToReadChildren( string query )
    {
        const string json = """
        {
            "items": [
                { "id": 1, "tags": ["a", "b"], "child": { "id": 10, "tags": [["x", { "id": 11 }], "y"] } },
                { "id": 2, "tags": [] },
                { "id": 3, "tags": ["b", { "id": 30, "tags": ["c"] }] },
                { "id": 4 },
                [{ "id": 5 }, [{ "id": 6 }]]
            ],
            "id": 0,
            "empty": [],
            "none": null
        }
        """;

        AssertSameResults( json, query );
    }

    [TestMethod]
    [DataRow( "$..*" )]
    [DataRow( "$..id" )]
    [DataRow( "$..[?@.id > 90]" )]
    [DataRow( "$..child..id" )]
    public void Select_ReturnsSameOrder_ForDeepDocument( string query )
    {
        // deeper than the pooled arrays, so that they have to grow

        const int depth = 60;
        var json = new StringBuilder();

        for ( var i = 0; i < depth; i++ )
            json.Append( $$"""{"before":[{{i}}],"id":{{i + 50}},"child":""" );

        json.Append( "[]" );

        for ( var i = 0; i < depth; i++ )
            json.Append( $$$""","after":{"id":{{{i}}}}}""" );

        AssertSameResults( json.ToString(), query );
    }

    [TestMethod]
    public void Select_ReturnsDocumentOrder_ForLargeArray()
    {
        const int count = 5000;
        var root = JsonDocument.Parse( $"[{string.Join( ',', Enumerable.Range( 0, count ).Select( i => $$"""{"id":{{i}}}""" ) )}]" ).RootElement;

        var all = JsonPath<JsonElement>.Select( root, "$[*].id" ).Select( x => x.GetInt32() );
        var filtered = JsonPath<JsonElement>.Select( root, "$[?@.id >= 2500].id" ).Select( x => x.GetInt32() );
        var descendants = JsonPath<JsonElement>.Select( root, "$..id" ).Select( x => x.GetInt32() );

        CollectionAssert.AreEqual( Enumerable.Range( 0, count ).ToArray(), all.ToArray() );
        CollectionAssert.AreEqual( Enumerable.Range( 2500, 2500 ).ToArray(), filtered.ToArray() );
        CollectionAssert.AreEqual( Enumerable.Range( 0, count ).ToArray(), descendants.ToArray() );
    }

    [TestMethod]
    [DataRow( "$[*]" )]
    [DataRow( "$..*" )]
    [DataRow( "$[?@ > 0]" )]
    public void Select_CanStopEarlyAndStartAgain( string query )
    {
        var root = JsonDocument.Parse( "[1,2,3,4]" ).RootElement;
        var matches = JsonPath<JsonElement>.Select( root, query );

        Assert.AreEqual( 1, matches.First().GetInt32() );
        CollectionAssert.AreEqual( new[] { 1, 2 }, matches.Take( 2 ).Select( x => x.GetInt32() ).ToArray() );
        CollectionAssert.AreEqual( new[] { 1, 2, 3, 4 }, matches.Select( x => x.GetInt32() ).ToArray() );
    }

    [TestMethod]
    public void Select_CanRunInsideAnotherEnumeration()
    {
        var root = JsonDocument.Parse( "[[1,2],[3,4]]" ).RootElement;
        var outer = JsonPath<JsonElement>.Select( root, "$[*]" );

        var results = outer
            .SelectMany( x => JsonPath<JsonElement>.Select( x, "$[*]" ) )
            .Zip( JsonPath<JsonElement>.Select( root, "$[*][*]" ), ( x, y ) => (x.GetInt32(), y.GetInt32()) );

        CollectionAssert.AreEqual( new[] { (1, 1), (2, 2), (3, 3), (4, 4) }, results.ToArray() );
    }

    [TestMethod]
    public void Select_AllowsChangesToNodes_WhileEnumerating()
    {
        var root = JsonNode.Parse( "[1,2,3,4]" )!;

        foreach ( var match in JsonPath<JsonNode>.Select( root, "$[*]" ) )
            root.AsArray().Remove( match );

        Assert.IsEmpty( root.AsArray() );
    }

    private static void AssertSameResults( string json, string query )
    {
        var element = JsonDocument.Parse( json ).RootElement;
        var node = JsonNode.Parse( json );

        var expected = JsonPath<JsonElement>.Select( element, query, NoProcessor ).Select( x => x.GetRawText() ).ToList();
        var actual = JsonPath<JsonElement>.Select( element, query ).Select( x => x.GetRawText() ).ToList();

        CollectionAssert.AreEqual( expected, actual );
        CollectionAssert.AreEqual( actual.Select( Compact ).ToList(), JsonPath<JsonNode>.Select( node, query ).Select( x => x?.ToJsonString() ?? "null" ).ToList() );
        return;

        static void NoProcessor( in JsonElement parent, in JsonElement value, string key, in Json.Query.JsonSegment segment ) { }
        static string Compact( string raw ) => JsonNode.Parse( raw )?.ToJsonString() ?? "null";
    }
}
