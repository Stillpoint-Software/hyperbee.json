using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Path.Query;

[TestClass]
public class JsonPathEditTests
{
    private static readonly string[] Queries =
    [
        "$..*", "$.*", "$[*]", "$..a", "$..['a b']", "$..[0]", "$..[-1]", "$..[::-1]", "$..[1:]", "$..['a','b',0,-1]",
        "$..[?@ == null]", "$..[?@ == 1]", "$..*..a", "$..*..*", "$..[*][*]", "$..[*]..[0]", "$[-1]", "$[0,0,-1]", "$.a", "$..[0,0]", "$..[?@.a]..a"
    ];

    [TestMethod]
    [DataRow( "$..password", """{"users":[{"name":"Ann"},{"name":"Bob"}]}""", 3 )]
    [DataRow( "$.users[*]", """{"users":[],"password":null}""", 2 )]
    [DataRow( "$.users[0]", """{"users":[{"name":"Bob","password":"y"}],"password":null}""", 1 )]
    [DataRow( "$.users[-1]", """{"users":[{"name":"Ann","password":"x"}],"password":null}""", 1 )]
    [DataRow( "$.users[0,1,-1,0]", """{"users":[],"password":null}""", 2 )]
    [DataRow( "$.users[?@.name == 'Ann']", """{"users":[{"name":"Bob","password":"y"}],"password":null}""", 1 )]
    [DataRow( "$.password", """{"users":[{"name":"Ann","password":"x"},{"name":"Bob","password":"y"}]}""", 1 )]
    [DataRow( "$.missing", """{"users":[{"name":"Ann","password":"x"},{"name":"Bob","password":"y"}],"password":null}""", 0 )]
    [DataRow( "$.users[5]", """{"users":[{"name":"Ann","password":"x"},{"name":"Bob","password":"y"}],"password":null}""", 0 )]
    public void RemoveMatches( string query, string expected, int count )
    {
        var node = Users();

        Assert.AreEqual( count, node.RemoveMatches( query ) );
        Assert.AreEqual( expected, node.ToJsonString() );
    }

    [TestMethod]
    public void SetMatches()
    {
        var node = Users();

        Assert.AreEqual( 3, node.SetMatches( "$..password", "***" ) );
        Assert.AreEqual( """{"users":[{"name":"Ann","password":"***"},{"name":"Bob","password":"***"}],"password":"***"}""", node.ToJsonString() );

        Assert.AreEqual( 2, node.SetMatches( "$.users[*]", null ) );
        Assert.AreEqual( """{"users":[null,null],"password":"***"}""", node.ToJsonString() );

        Assert.AreEqual( 1, node.SetMatches( "$.users[-1]", 5 ) );
        Assert.AreEqual( 0, node.SetMatches( "$.users[7]", 5 ) );
        Assert.AreEqual( """{"users":[null,5],"password":"***"}""", node.ToJsonString() );
    }

    [TestMethod]
    public void SetMatches_ShouldCopyTheValue()
    {
        var node = JsonNode.Parse( "[1,2]" )!;
        var value = new JsonObject { ["x"] = 1 };

        node.SetMatches( "$[*]", value );
        value["x"] = 2;
        node[0]!["x"] = 3;

        Assert.IsNull( value.Parent );
        Assert.AreEqual( """[{"x":3},{"x":1}]""", node.ToJsonString() );
    }

    [TestMethod]
    public void SetMatches_ShouldTakeAPartOfTheSameDocument()
    {
        var node = JsonNode.Parse( """{"a":{"b":1},"c":[0,0]}""" )!;

        node.SetMatches( "$.a.b", node );
        Assert.AreEqual( """{"a":{"b":{"a":{"b":1},"c":[0,0]}},"c":[0,0]}""", node.ToJsonString() );

        node.SetMatches( "$.c[*]", node["a"]!["b"]!["a"] );
        Assert.AreEqual( """[{"b":1},{"b":1}]""", node["c"]!.ToJsonString() );
    }

    [TestMethod]
    public void UpdateMatches()
    {
        var node = JsonNode.Parse( """{"items":[{"price":1.5},{"price":2},{"price":null}]}""" )!;

        Assert.AreEqual( 3, node.UpdateMatches( "$..price", price => price == null ? 0 : price.GetValue<decimal>() * 2 ) );
        Assert.AreEqual( """{"items":[{"price":3.0},{"price":4},{"price":0}]}""", node.ToJsonString() );
    }

    [TestMethod]
    public void UpdateMatches_ShouldPassInnerChangesToTheOuterMatch()
    {
        var node = JsonNode.Parse( """{"a":{"a":{"a":1}}}""" )!;

        var seen = new List<string>();
        var count = node.UpdateMatches( "$..a", value =>
        {
            seen.Add( value!.ToJsonString() );
            return new JsonArray( value.DeepClone() );
        } );

        Assert.AreEqual( 3, count );
        CollectionAssert.AreEqual( new[] { "1", """{"a":[1]}""", """{"a":[{"a":[1]}]}""" }, seen );
        Assert.AreEqual( """{"a":[{"a":[{"a":[1]}]}]}""", node.ToJsonString() );
    }

    [TestMethod]
    public void UpdateMatches_ShouldTakeTheSameNodeForEveryMatch()
    {
        var node = JsonNode.Parse( "[1,2,3]" )!;
        var shared = JsonValue.Create( "x" );

        Assert.AreEqual( 3, node.UpdateMatches( "$[*]", _ => shared ) );
        Assert.AreEqual( 3, node.UpdateMatches( "$[*]", value => value ) );
        Assert.AreEqual( """["x","x","x"]""", node.ToJsonString() );
    }

    [TestMethod]
    public void Matches_ShouldBeChangedOnce_WhenCaseIsIgnored()
    {
        var node = JsonNode.Parse( """{"Name":1}""", new JsonNodeOptions { PropertyNameCaseInsensitive = true } )!;

        Assert.AreEqual( 1, node.UpdateMatches( "$['name','NAME']", value => value!.GetValue<int>() + 1 ) );
        Assert.AreEqual( """{"Name":2}""", node.ToJsonString() );
        Assert.AreEqual( 1, node.RemoveMatches( "$['name','NAME']" ) );
    }

    [TestMethod]
    public void Root_ShouldBeRejected()
    {
        var node = Users();

        Assert.ThrowsExactly<InvalidOperationException>( () => node.RemoveMatches( "$" ) );
        Assert.ThrowsExactly<InvalidOperationException>( () => node.SetMatches( "$", 1 ) );
        Assert.ThrowsExactly<InvalidOperationException>( () => node.UpdateMatches( "$", x => x ) );
    }

    [TestMethod]
    public void InvalidArguments_ShouldBeRejected()
    {
        var node = Users();

        Assert.ThrowsExactly<NotSupportedException>( () => node.RemoveMatches( "$[" ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => node.UpdateMatches( "$.a", null ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => default( JsonNode ).RemoveMatches( "$.a" ) );
    }

    // Compares with changes that are made one at a time, by path, from the last place in the document to the first

    [TestMethod]
    public void Matches_ShouldBeThoseOfTheQuery()
    {
        var count = 0;

        for ( var seed = 0; seed < 400; seed++ )
        {
            var json = new RandomJson( seed ).Document();

            foreach ( var query in Queries )
            {
                var because = $"{query} on {json}";
                using var document = JsonDocument.Parse( json );
                var places = document.SelectPath( query ).Select( x => x.Path ).Distinct().ToList();

                foreach ( var remove in new[] { true, false } )
                {
                    var expected = JsonNode.Parse( json )!;
                    var targets = places.Select( path => Place( expected, path ) ).OrderByDescending( x => x.Index ).ToList();

                    foreach ( var (parent, name, index) in targets )
                    {
                        if ( parent is JsonArray array && remove )
                            array.RemoveAt( index );
                        else if ( parent is JsonArray )
                            parent[index] = "new";
                        else if ( remove )
                            ((JsonObject) parent).Remove( name );
                        else
                            parent[name] = "new";
                    }

                    var actual = JsonNode.Parse( json )!;

                    Assert.AreEqual( places.Count, remove ? actual.RemoveMatches( query ) : actual.SetMatches( query, "new" ), because );
                    Assert.AreEqual( expected.ToJsonString(), actual.ToJsonString(), because );
                }

                count += places.Count;
            }
        }

        Assert.IsGreaterThan( 10_000, count );

        static (JsonNode Parent, string Name, int Index) Place( JsonNode root, string path )
        {
            var start = path.LastIndexOf( path[^2] == '\'' ? "['" : "[", StringComparison.Ordinal );
            var parent = root.Select( path[..start] ).Single();

            if ( parent is JsonArray )
                return (parent, null, int.Parse( path[(start + 1)..^1] ));

            return (parent, ((JsonObject) parent).Single( x => new JsonObject { [x.Key] = null }.SelectPath( "$.*" ).Single().Path == "$" + path[start..] ).Key, -1);
        }
    }

    [TestMethod]
    [Timeout( 10_000 )]
    [DataRow( "$[?@.x == 1]", 100_000 )]
    [DataRow( "$[*]", 200_000 )]
    [DataRow( "$[0]", 1 )]
    [DataRow( "$[*].x", 200_000 )]
    public void RemoveMatches_ShouldTakeLinearTime( string query, int expected )
    {
        var node = JsonNode.Parse( $"[{string.Join( ',', Enumerable.Range( 0, 200_000 ).Select( i => $$"""{"x":{{i % 2}},"i":{{i}}}""" ) )}]" )!;

        Assert.AreEqual( expected, node.RemoveMatches( query ) );
        Assert.AreEqual( query.EndsWith( ".x" ) ? 200_000 : 200_000 - expected, node.AsArray().Count );
        Assert.IsTrue( node.AsArray().Zip( node.AsArray().Skip( 1 ) ).All( x => (int) x.First!["i"]! < (int) x.Second!["i"]! ) );
    }

    private static JsonNode Users() =>
        JsonNode.Parse( """{"users":[{"name":"Ann","password":"x"},{"name":"Bob","password":"y"}],"password":null}""" )!;
}
