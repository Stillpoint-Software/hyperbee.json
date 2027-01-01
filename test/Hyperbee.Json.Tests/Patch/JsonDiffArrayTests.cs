using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Patch;

// The operations for arrays, and how many there are. JsonDiffRoundTripTests covers that they are correct.

[TestClass]
public class JsonDiffArrayTests
{
    [TestMethod]
    [DataRow( "[]", "[1,2,3]", """[{"op":"add","path":"/0","value":1},{"op":"add","path":"/1","value":2},{"op":"add","path":"/2","value":3}]""" )]
    [DataRow( "[1,2,3]", "[]", """[{"op":"remove","path":"/2"},{"op":"remove","path":"/1"},{"op":"remove","path":"/0"}]""" )]
    [DataRow( "[1,2,3]", "[1,2,3]", "[]" )]
    [DataRow( "[1,2,3]", "[0,1,2,3]", """[{"op":"add","path":"/0","value":0}]""" )]
    [DataRow( "[1,2,3]", "[1,9,2,3]", """[{"op":"add","path":"/1","value":9}]""" )]
    [DataRow( "[1,2,3]", "[1,3]", """[{"op":"remove","path":"/1"}]""" )]
    [DataRow( "[1,2,3]", "[1,9,3]", """[{"op":"replace","path":"/1","value":9}]""" )]
    [DataRow( "[1,2,3,4,5]", "[1,5]", """[{"op":"remove","path":"/3"},{"op":"remove","path":"/2"},{"op":"remove","path":"/1"}]""" )]
    [DataRow( "[1,1,1]", "[1,1]", """[{"op":"remove","path":"/2"}]""" )]
    [DataRow( "[1,null]", "[null]", """[{"op":"remove","path":"/0"}]""" )]
    [DataRow( "[null]", "[null,null]", """[{"op":"add","path":"/1","value":null}]""" )]
    [DataRow( "[1]", "[\"1\"]", """[{"op":"replace","path":"/0","value":"1"}]""" )]
    [DataRow( "[1]", "[[1]]", """[{"op":"replace","path":"/0","value":[1]}]""" )]
    [DataRow( "[[1,2],[3]]", "[[1,2],[3,4]]", """[{"op":"add","path":"/1/1","value":4}]""" )]
    [DataRow( "[[[1]]]", "[[[2]]]", """[{"op":"replace","path":"/0/0/0","value":2}]""" )]
    public void Diff_ShouldReturnTheShortestEdit( string source, string target, string expected )
    {
        Assert.AreEqual( expected, DiffNodes( source, target ) );
        Assert.AreEqual( expected, DiffElements( source, target ) );
    }

    [TestMethod]
    public void Diff_ShouldUseTheTargetIndex_ForAnItemAfterAnInsert()
    {
        const string source = """[{"id":1,"name":"one","qty":1},{"id":2,"name":"two","qty":1}]""";
        const string target = """[{"id":0,"name":"zero","qty":1},{"id":1,"name":"one","qty":1},{"id":2,"name":"two","qty":5}]""";

        const string expected = """[{"op":"add","path":"/0","value":{"id":0,"name":"zero","qty":1}},{"op":"replace","path":"/2/qty","value":5}]""";

        Assert.AreEqual( expected, DiffNodes( source, target ) );
        Assert.AreEqual( expected, DiffElements( source, target ) );
    }

    [TestMethod]
    public void Diff_ShouldReplaceAnItem_WhenThatIsSmaller()
    {
        // one replace is smaller than an operation for each property

        const string source = """[{"a":1,"b":2,"c":3}]""";
        const string target = """[{"a":4,"b":5,"c":6}]""";

        const string expected = """[{"op":"replace","path":"/0","value":{"a":4,"b":5,"c":6}}]""";

        Assert.AreEqual( expected, DiffNodes( source, target ) );
        Assert.AreEqual( expected, DiffElements( source, target ) );
    }

    [TestMethod]
    [DataRow( 8 )]
    [DataRow( 15 )]
    [DataRow( 31 )]
    [DataRow( 32 )]
    public void Diff_ShouldNotThrow_WhenMediumArraysHaveEqualLength( int count )
    {
        var source = Numbers( 0, count );
        var target = Numbers( 1000, count );

        Assert.HasCount( count, Operations( source, target ) );
    }

    [TestMethod]
    [DataRow( 10 )]
    [DataRow( 100 )]
    [DataRow( 1000 )]
    [DataRow( 5000 )]
    public void Diff_ShouldReturnOneOperation_ForOneEdit( int count )
    {
        foreach ( var index in new[] { 0, count / 2, count - 1 } )
        {
            var source = Records( count );

            var inserted = Records( count );
            inserted.Insert( index, Record( -1 ) );
            AssertOperation( PatchOperationType.Add, $"/{index}", source, inserted );

            var removed = Records( count );
            removed.RemoveAt( index );
            AssertOperation( PatchOperationType.Remove, $"/{index}", source, removed );

            var changed = Records( count );
            changed[index]!["name"] = "changed";
            AssertOperation( PatchOperationType.Replace, $"/{index}/name", source, changed );
        }
    }

    [TestMethod]
    [DataRow( 40 )]
    [DataRow( 400 )]
    [DataRow( 2000 )]
    public void Diff_ShouldFindRecords_WhenAllOfThemChanged( int count )
    {
        // no item is equal to another one, so each record has to be found by what it still has in common

        var source = Records( count );
        var target = Records( count );

        foreach ( var record in target )
            record!["version"] = 2;

        target.Insert( 0, Record( -1 ) );
        target.RemoveAt( count / 2 );

        var operations = Operations( source, target );

        Assert.HasCount( count + 1, operations ); // one add, one remove, and a version for each of the others
        Assert.AreEqual( count - 1, operations.Count( x => x.Operation == PatchOperationType.Replace && x.Path.EndsWith( "/version" ) ) );
    }

    [TestMethod]
    public void Diff_ShouldFindEdits_InALongArrayOfRepeatedValues()
    {
        // no value occurs once, and both ends differ, so there is nothing to split the array at

        var random = new Random( 1 );
        var values = Enumerable.Range( 0, 5000 ).Select( _ => random.Next( 4 ) ).ToArray();

        var source = new JsonArray( [.. values.Select( x => (JsonNode) x )] );
        var target = new JsonArray( [7, .. values.Select( x => (JsonNode) x ), 8] );

        Assert.HasCount( 2, Operations( source, target ) );
    }

    [TestMethod]
    public void Diff_ShouldFindABlock_InALongArray()
    {
        var source = Records( 1000 );
        var target = Records( 1000 );

        for ( var index = 0; index < 1000; index++ )
            target.Insert( index, Record( 10_000 + index ) );

        target.Add( Record( -1 ) );

        var operations = Operations( source, target );

        Assert.HasCount( 1001, operations );
        Assert.IsTrue( operations.All( x => x.Operation == PatchOperationType.Add ) );
    }

    [TestMethod]
    public void Diff_ShouldKeepThePatchSmall_ForRandomEdits()
    {
        // a limit that any patch can meet: one that replaces each item by position, and adds or removes the rest

        for ( var seed = 0; seed < 2000; seed++ )
        {
            var random = new Random( seed );

            var source = Numbers( random, random.Next( 40 ), 10 );
            var target = Numbers( random, random.Next( 40 ), 10 );

            Assert.IsLessThanOrEqualTo( Math.Max( source.Count, target.Count ), Operations( source, target ).Length, $"Seed {seed}." );
        }
    }

    [TestMethod]
    [DataRow( 1000 )]
    [DataRow( 1_000_000 )]
    public void Diff_ShouldKeepThePatchSmall_ForLongUnrelatedArrays( int distinct )
    {
        // a few values are in both arrays by chance, far from each other, and to keep those would cost more than it saves

        var random = new Random( 1 );

        Assert.IsLessThanOrEqualTo( 2000, Operations( Numbers( random, 2000, distinct ), Numbers( random, 2000, distinct ) ).Length );
    }

    [TestMethod]
    public void Diff_ShouldKeepThePatchSmall_WhenRecordsAreShuffled()
    {
        var random = new Random( 1 );

        var source = Records( 300 );
        var target = new JsonArray( [.. source.OrderBy( _ => random.Next() ).Select( x => x.DeepClone() )] );

        Assert.IsLessThan( 2 * 300, Operations( source, target ).Length ); // less than to remove and add each one
    }

    private static void AssertOperation( PatchOperationType operation, string path, JsonNode source, JsonNode target )
    {
        var operations = Operations( source, target );

        Assert.HasCount( 1, operations );
        Assert.AreEqual( operation, operations[0].Operation );
        Assert.AreEqual( path, operations[0].Path );
    }

    private static PatchOperation[] Operations( JsonNode source, JsonNode target )
    {
        var operations = JsonDiff<JsonNode>.Diff( source, target ).ToArray();
        var patch = JsonSerializer.Serialize( operations );
        var (sourceText, targetText) = (source.ToJsonString(), target.ToJsonString());

        Assert.AreEqual( patch, DiffElements( sourceText, targetText ) ); // both node types give the same patch
        Assert.IsTrue( JsonNode.DeepEquals( target, JsonNode.Parse( JsonPatchReference.Apply( sourceText, patch ) ) ) );

        return operations;
    }

    private static string DiffNodes( string source, string target ) =>
        JsonSerializer.Serialize( JsonDiff<JsonNode>.Diff( JsonNode.Parse( source ), JsonNode.Parse( target ) ) );

    private static string DiffElements( string source, string target )
    {
        using var sourceDocument = JsonDocument.Parse( source );
        using var targetDocument = JsonDocument.Parse( target );

        return JsonSerializer.Serialize( JsonDiff<JsonElement>.Diff( sourceDocument.RootElement, targetDocument.RootElement ) );
    }

    private static JsonArray Numbers( int first, int count ) =>
        new( [.. Enumerable.Range( first, count ).Select( x => (JsonNode) x )] );

    private static JsonArray Numbers( Random random, int count, int distinct ) =>
        new( [.. Enumerable.Range( 0, count ).Select( _ => (JsonNode) random.Next( distinct ) )] );

    private static JsonArray Records( int count ) =>
        new( [.. Enumerable.Range( 0, count ).Select( x => (JsonNode) Record( x ) )] );

    private static JsonObject Record( int id ) => new()
    {
        ["id"] = id,
        ["name"] = $"name {id % 7}",
        ["version"] = 1
    };
}
