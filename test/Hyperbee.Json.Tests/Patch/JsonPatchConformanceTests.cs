using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Hyperbee.Json.Patch;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Patch;

[TestClass]
public class JsonPatchConformanceTests
{
    [TestMethod]
    // null is a value that exists
    [DataRow( """{"a":null}""", """[{"op":"remove","path":"/a"}]""", """{}""" )]
    [DataRow( """{"a":null}""", """[{"op":"replace","path":"/a","value":1}]""", """{"a":1}""" )]
    [DataRow( """{"a":null}""", """[{"op":"add","path":"/a","value":1}]""", """{"a":1}""" )]
    [DataRow( """{"a":null}""", """[{"op":"test","path":"/a","value":null}]""", """{"a":null}""" )]
    [DataRow( """{"a":null}""", """[{"op":"move","from":"/a","path":"/b"}]""", """{"b":null}""" )]
    [DataRow( """{"a":null}""", """[{"op":"copy","from":"/a","path":"/b"}]""", """{"a":null,"b":null}""" )]
    [DataRow( """[null,1]""", """[{"op":"remove","path":"/0"}]""", """[1]""" )]
    [DataRow( """[null,1]""", """[{"op":"move","from":"/0","path":"/1"}]""", """[1,null]""" )]
    // copy and move replace what is there
    [DataRow( """{"a":1,"b":2}""", """[{"op":"copy","from":"/a","path":"/b"}]""", """{"a":1,"b":1}""" )]
    [DataRow( """{"a":1,"b":2}""", """[{"op":"move","from":"/a","path":"/b"}]""", """{"b":1}""" )]
    [DataRow( """{"a":[1],"b":2}""", """[{"op":"move","from":"/a/0","path":"/b"}]""", """{"a":[],"b":1}""" )]
    // '-' is the end of the array for every operation that adds
    [DataRow( """{"a":1,"b":[2]}""", """[{"op":"copy","from":"/a","path":"/b/-"}]""", """{"a":1,"b":[2,1]}""" )]
    [DataRow( """{"a":1,"b":[2]}""", """[{"op":"move","from":"/a","path":"/b/-"}]""", """{"b":[2,1]}""" )]
    [DataRow( """[1,2,3]""", """[{"op":"copy","from":"/0","path":"/-"}]""", """[1,2,3,1]""" )]
    [DataRow( """[1,2,3]""", """[{"op":"move","from":"/0","path":"/-"}]""", """[2,3,1]""" )]
    [DataRow( """{"-":1}""", """[{"op":"remove","path":"/-"}]""", """{}""" )]
    // the index is checked against the target array
    [DataRow( """{"a":[1],"b":[2,3,4]}""", """[{"op":"copy","from":"/a/0","path":"/b/3"}]""", """{"a":[1],"b":[2,3,4,1]}""" )]
    [DataRow( """{"a":[1],"b":[2,3,4]}""", """[{"op":"move","from":"/a/0","path":"/b/3"}]""", """{"a":[],"b":[2,3,4,1]}""" )]
    // a move reads 'path' after the value is gone
    [DataRow( """[1,2,3]""", """[{"op":"move","from":"/0","path":"/2"}]""", """[2,3,1]""" )]
    [DataRow( """[1,{"a":2},{"b":3}]""", """[{"op":"move","from":"/0","path":"/1/c"}]""", """[{"a":2},{"b":3,"c":1}]""" )]
    [DataRow( """{"a":{"b":1}}""", """[{"op":"move","from":"/a/b","path":"/a"}]""", """{"a":1}""" )]
    [DataRow( """{"a":[1]}""", """[{"op":"move","from":"/a/0","path":"/a/0"}]""", """{"a":[1]}""" )]
    // a pointer is a parent only when whole parts match
    [DataRow( """{"a":1,"ab":{}}""", """[{"op":"move","from":"/a","path":"/ab/c"}]""", """{"ab":{"c":1}}""" )]
    [DataRow( """{"a":{"b":1}}""", """[{"op":"copy","from":"/a","path":"/a/c"}]""", """{"a":{"b":1,"c":{"b":1}}}""" )]
    // the whole document
    [DataRow( """{"a":1}""", """[{"op":"add","path":"","value":[1]}]""", """[1]""" )]
    [DataRow( """{"a":1}""", """[{"op":"replace","path":"","value":5}]""", """5""" )]
    [DataRow( """{"a":1}""", """[{"op":"remove","path":""}]""", """null""" )]
    [DataRow( """{"a":{"b":1}}""", """[{"op":"move","from":"/a","path":""}]""", """{"b":1}""" )]
    [DataRow( """{"a":{"b":1}}""", """[{"op":"copy","from":"/a","path":""}]""", """{"b":1}""" )]
    [DataRow( """{"a":1}""", """[{"op":"copy","from":"","path":"/b"}]""", """{"a":1,"b":{"a":1}}""" )]
    [DataRow( """{"a":1}""", """[{"op":"move","from":"","path":""}]""", """{"a":1}""" )]
    [DataRow( """{"a":1}""", """[{"op":"test","path":"","value":{"a":1}}]""", """{"a":1}""" )]
    [DataRow( """null""", """[{"op":"test","path":"","value":null},{"op":"add","path":"","value":{}},{"op":"add","path":"/a","value":1}]""", """{"a":1}""" )]
    // property names that look like something else
    [DataRow( """{"2024":{"x":1}}""", """[{"op":"replace","path":"/2024/x","value":2}]""", """{"2024":{"x":2}}""" )]
    [DataRow( """{"01":1}""", """[{"op":"replace","path":"/01","value":2}]""", """{"01":2}""" )]
    [DataRow( """{"a/b":1,"m~n":2,"~1":3}""", """[{"op":"remove","path":"/a~1b"},{"op":"remove","path":"/m~0n"},{"op":"remove","path":"/~01"}]""", """{}""" )]
    [DataRow( """{"":{"":1}}""", """[{"op":"replace","path":"//","value":2}]""", """{"":{"":2}}""" )]
    [DataRow( """{"c%d":1}""", """[{"op":"remove","path":"/c%d"}]""", """{}""" )]
    // numbers are equal when their values are
    [DataRow( """{"a":1}""", """[{"op":"test","path":"/a","value":1.0}]""", """{"a":1}""" )]
    [DataRow( """{"a":1e2}""", """[{"op":"test","path":"/a","value":100}]""", """{"a":1e2}""" )]
    public void Apply_ReturnsExpected( string source, string patchJson, string expected )
    {
        var patch = JsonSerializer.Deserialize<JsonPatch>( patchJson );

        AssertJson( expected, patch!.ApplyTo( JsonNode.Parse( source ) ) );
        AssertJson( expected, patch.Apply( JsonDocument.Parse( source ).RootElement ) );
    }

    [TestMethod]
    [DataRow( """{"a":1}""", """[{"op":"remove","path":"/b"}]""", JsonPatchErrorKind.LocationNotFound, "/b" )]
    [DataRow( """{"a":1}""", """[{"op":"add","path":"/a/b","value":1}]""", JsonPatchErrorKind.LocationNotFound, "/a/b" )]
    [DataRow( """{"a":null}""", """[{"op":"add","path":"/a/b","value":1}]""", JsonPatchErrorKind.LocationNotFound, "/a/b" )]
    [DataRow( """{"a":null}""", """[{"op":"remove","path":"/a/b"}]""", JsonPatchErrorKind.LocationNotFound, "/a/b" )]
    [DataRow( """{"a":null}""", """[{"op":"replace","path":"/a/b","value":1}]""", JsonPatchErrorKind.LocationNotFound, "/a/b" )]
    [DataRow( """{"a":1}""", """[{"op":"replace","path":"/b","value":1}]""", JsonPatchErrorKind.LocationNotFound, "/b" )]
    [DataRow( """{"a":1}""", """[{"op":"copy","from":"/b","path":"/c"}]""", JsonPatchErrorKind.LocationNotFound, "/b" )]
    [DataRow( """{"a":1}""", """[{"op":"copy","from":"/a","path":"/b/c"}]""", JsonPatchErrorKind.LocationNotFound, "/b/c" )]
    [DataRow( """{"a":1}""", """[{"op":"move","from":"/b","path":"/c"}]""", JsonPatchErrorKind.LocationNotFound, "/b" )]
    [DataRow( """{"a":1}""", """[{"op":"move","from":"/b","path":"/b"}]""", JsonPatchErrorKind.LocationNotFound, "/b" )]
    [DataRow( """{"a":1}""", """[{"op":"test","path":"/b","value":null}]""", JsonPatchErrorKind.LocationNotFound, "/b" )]
    [DataRow( """[1]""", """[{"op":"remove","path":"/-"}]""", JsonPatchErrorKind.IndexOutOfRange, "/-" )]
    [DataRow( """[1]""", """[{"op":"replace","path":"/-","value":1}]""", JsonPatchErrorKind.IndexOutOfRange, "/-" )]
    [DataRow( """[1]""", """[{"op":"test","path":"/-","value":1}]""", JsonPatchErrorKind.IndexOutOfRange, "/-" )]
    [DataRow( """[1]""", """[{"op":"remove","path":"/1"}]""", JsonPatchErrorKind.IndexOutOfRange, "/1" )]
    [DataRow( """[[1]]""", """[{"op":"remove","path":"/1/0"}]""", JsonPatchErrorKind.IndexOutOfRange, "/1/0" )]
    [DataRow( """[1]""", """[{"op":"move","from":"/0","path":"/1"}]""", JsonPatchErrorKind.IndexOutOfRange, "/1" )]
    [DataRow( """[1,2]""", """[{"op":"remove","path":"/01"}]""", JsonPatchErrorKind.InvalidIndex, "/01" )]
    [DataRow( """[1,2]""", """[{"op":"remove","path":"/+1"}]""", JsonPatchErrorKind.InvalidIndex, "/+1" )]
    [DataRow( """[1,2]""", """[{"op":"remove","path":"/-1"}]""", JsonPatchErrorKind.InvalidIndex, "/-1" )]
    [DataRow( """[1,2]""", """[{"op":"add","path":"/ 1","value":1}]""", JsonPatchErrorKind.InvalidIndex, "/ 1" )]
    [DataRow( """[1,2]""", """[{"op":"add","path":"/","value":1}]""", JsonPatchErrorKind.InvalidIndex, "/" )]
    [DataRow( """{"a":{"b":1}}""", """[{"op":"move","from":"/a","path":"/a/c"}]""", JsonPatchErrorKind.MoveIntoChild, "/a/c" )]
    [DataRow( """{"a":1}""", """[{"op":"move","from":"","path":"/b"}]""", JsonPatchErrorKind.MoveIntoChild, "/b" )]
    [DataRow( """{"a":1}""", """[{"op":"test","path":"/a","value":"1"}]""", JsonPatchErrorKind.TestFailed, "/a" )]
    [DataRow( """{"a":1}""", """[{"op":"remove","path":"a"}]""", JsonPatchErrorKind.InvalidPointer, "a" )]
    [DataRow( """{"a":1}""", """[{"op":"remove","path":"#/a"}]""", JsonPatchErrorKind.InvalidPointer, "#/a" )]
    [DataRow( """{"a":1}""", """[{"op":"remove","path":"/a~"}]""", JsonPatchErrorKind.InvalidPointer, "/a~" )]
    [DataRow( """{"a":1}""", """[{"op":"remove","path":"/~2"}]""", JsonPatchErrorKind.InvalidPointer, "/~2" )]
    [DataRow( """{"a":1}""", """[{"op":"copy","from":"a","path":"/b"}]""", JsonPatchErrorKind.InvalidPointer, "a" )]
    public void TryApply_ReportsError( string source, string patchJson, JsonPatchErrorKind kind, string path )
    {
        // Put a good operation first, so there is also something to undo.
        var patch = JsonSerializer.Deserialize<JsonPatch>( patchJson );
        var longer = new JsonPatch( new[] { new PatchOperation( PatchOperationType.Test, "", null, JsonNode.Parse( source ) ) }.Concat( patch! ) );

        var node = JsonNode.Parse( source );

        Assert.IsFalse( patch.TryApply( node, out var result, out var error ) );
        Assert.IsNull( result );
        Assert.AreEqual( kind, error.Kind );
        Assert.AreEqual( path, error.Path );
        Assert.AreEqual( 0, error.OperationIndex );
        Assert.AreEqual( patch.First(), error.Operation );
        Assert.AreEqual( source, node!.ToJsonString() );

        Assert.IsFalse( longer.TryApply( node, out _, out error ) );
        Assert.AreEqual( kind, error.Kind );
        Assert.AreEqual( 1, error.OperationIndex );

        Assert.IsFalse( patch.TryApply( JsonDocument.Parse( source ).RootElement, out result, out error ) );
        Assert.IsNull( result );
        Assert.AreEqual( kind, error.Kind );

        var exception = Assert.ThrowsExactly<JsonPatchException>( () => patch.Apply( node ) );
        Assert.AreEqual( kind, exception.Error.Kind );
        Assert.AreEqual( error.Message, exception.Message );
        Assert.IsFalse( string.IsNullOrEmpty( exception.Message ) );
        Assert.AreEqual( source, node.ToJsonString() );
    }

    [TestMethod]
    [DataRow( """{}""" )]
    [DataRow( """[1]""" )]
    [DataRow( """[null]""" )]
    [DataRow( """[{"path":"/a","value":1}]""" )]
    [DataRow( """[{"op":"add","value":1}]""" )]
    [DataRow( """[{"op":"add","path":"/a"}]""" )]
    [DataRow( """[{"op":"replace","path":"/a"}]""" )]
    [DataRow( """[{"op":"test","path":"/a"}]""" )]
    [DataRow( """[{"op":"move","path":"/a"}]""" )]
    [DataRow( """[{"op":"copy","path":"/a"}]""" )]
    [DataRow( """[{"op":"copy","path":"/a","from":1}]""" )]
    [DataRow( """[{"op":"add","path":null,"value":1}]""" )]
    [DataRow( """[{"op":"add","path":1,"value":1}]""" )]
    [DataRow( """[{"op":1,"path":"/a","value":1}]""" )]
    [DataRow( """[{"op":null,"path":"/a","value":1}]""" )]
    [DataRow( """[{"op":"0","path":"/a","value":1}]""" )]
    [DataRow( """[{"op":"ADD","path":"/a","value":1}]""" )]
    [DataRow( """[{"op":"add","path":"/a","value":1,"op":"remove"}]""" )]
    [DataRow( """[{"op":"remove","path":"/a","path":"/b"}]""" )]
    [DataRow( """[{"op":"add","path":"/a","value":1,"value":2}]""" )]
    [DataRow( """[{"op":"move","path":"/a","from":"/b","from":"/c"}]""" )]
    public void Deserialize_WhenNotValid_Throws( string json )
    {
        Assert.ThrowsExactly<JsonException>( () => JsonSerializer.Deserialize<JsonPatch>( json ) );
    }

    [TestMethod]
    [DataRow( """{"note":{"op":"x","path":[1]},"op":"remove","path":"/a"}""" )]
    [DataRow( """{"op":"remove","path":"/a","from":5,"value":{"b":[]}}""" )]
    [DataRow( """{"from":{"x":1},"path":"/a","op":"remove"}""" )]
    [DataRow( """{"\u006fp":"remo\u0076e","path":"/a"}""" )]
    public void Deserialize_IgnoresMembersTheOperationDoesNotDefine( string json )
    {
        var operation = JsonSerializer.Deserialize<PatchOperation>( json );

        Assert.AreEqual( new PatchOperation( PatchOperationType.Remove, "/a", null, null ), operation );
    }

    [TestMethod]
    public void Apply_WhenMoveFails_KeepsTheDocument()
    {
        var node = JsonNode.Parse( """{"a":1,"b":2,"c":3}""" );

        var patch = new JsonPatch().Remove( "/b" ).Move( "/a", "/missing/x" );

        Assert.ThrowsExactly<JsonPatchException>( () => patch.Apply( node ) );
        Assert.AreEqual( """{"a":1,"b":2,"c":3}""", node!.ToJsonString() );
    }

    [TestMethod]
    public void Apply_WhenItFails_RestoresOrderAndNodes()
    {
        const string source = """{"a":{"x":1},"b":[1,2,3],"c":null,"d":4}""";

        var node = JsonNode.Parse( source )!;
        var a = node["a"];
        var item = node["b"]![1];

        var patch = new JsonPatch()
            .Remove( "/c" )
            .Move( "/a", "/b/0" )
            .Replace( "/b/2", "two" )
            .Remove( "/b/1" )
            .Copy( "/b", "/d" )
            .Add( "/e", 5 )
            .Add( "", new JsonArray() )
            .Add( "/-", 1 )
            .Test( "/0", 2 );

        Assert.IsFalse( patch.TryApply( node, out _, out var error ) );
        Assert.AreEqual( 8, error.OperationIndex );
        Assert.AreEqual( source, node.ToJsonString() );
        Assert.AreSame( a, node["a"] );
        Assert.AreSame( item, node["b"]![1] );
    }

    [TestMethod]
    public void Apply_WhenManyOperationsFail_RestoresEverything()
    {
        var node = JsonNode.Parse( """{"a":[]}""" );
        var patch = new JsonPatch();

        for ( var i = 0; i < 500; i++ )
            patch.Add( "/a/-", i ).Move( "/a/0", "/a/-" );

        patch.Remove( "/missing" );

        Assert.IsFalse( patch.TryApply( node, out _ ) );
        Assert.AreEqual( """{"a":[]}""", node!.ToJsonString() );
    }

    [TestMethod]
    public void Apply_WhenWholeDocumentKeepsItsType_ChangesItInPlace()
    {
        var jsonObject = JsonNode.Parse( """{"a":{"b":1},"c":2}""" );
        new JsonPatch().Move( "/a", "" ).Add( "/d", 3 ).Apply( jsonObject );
        Assert.AreEqual( """{"b":1,"d":3}""", jsonObject!.ToJsonString() );

        var jsonArray = JsonNode.Parse( """[1,2]""" );
        new JsonPatch().Replace( "", new JsonArray( 3, null ) ).Apply( jsonArray );
        Assert.AreEqual( """[3,null]""", jsonArray!.ToJsonString() );
    }

    [TestMethod]
    public void Apply_WhenWholeDocumentChangesType_ThrowsAndRestores()
    {
        const string source = """{"a":[{"x":1},2],"b":3}""";
        var node = JsonNode.Parse( source );

        // The last operation changes a value that came from the original document, so it must be undone too.
        var patch = new JsonPatch().Remove( "/b" ).Move( "/a", "" ).Remove( "/0/x" );

        var exception = Assert.ThrowsExactly<JsonPatchException>( () => patch.Apply( node ) );

        Assert.AreEqual( JsonPatchErrorKind.RootTypeChanged, exception.Error.Kind );
        Assert.AreEqual( 1, exception.Error.OperationIndex );
        Assert.AreEqual( source, node!.ToJsonString() );

        Assert.AreEqual( """[{},2]""", patch.ApplyTo( node )!.ToJsonString() );
    }

    [TestMethod]
    public void Apply_WhenNodeHasParent_PatchesOnlyThatNode()
    {
        var root = JsonNode.Parse( """{"a":{"b":1},"c":2}""" )!;

        var patch = new JsonPatch().Add( "/d", 3 );

        Assert.AreSame( root["a"], patch.ApplyTo( root["a"] ) );
        Assert.AreEqual( """{"a":{"b":1,"d":3},"c":2}""", root.ToJsonString() );
    }

    [TestMethod]
    public void Apply_WhenPatchIsReused_GivesTheSameResult()
    {
        var value = new JsonObject { ["x"] = 1 };
        var patch = new JsonPatch().Add( "/a", value ).Add( "/a/y", 2 ).Test( "/a", new JsonObject { ["x"] = 1, ["y"] = 2 } );

        var first = new JsonObject();
        patch.Apply( first );
        first["a"]!["x"] = "changed";

        var second = new JsonObject();
        patch.Apply( second );

        Assert.AreEqual( """{"a":{"x":1,"y":2}}""", second.ToJsonString() );
        Assert.AreEqual( """{"x":1}""", value.ToJsonString() );
        Assert.IsNull( value.Parent );
    }

    [TestMethod]
    public void Apply_WhenPatchIsExtendedAfterUse_AppliesTheNewOperation()
    {
        var patch = new JsonPatch().Add( "/a", 1 );
        patch.Apply( new JsonObject() );
        patch.Add( "/b", 2 );

        AssertJson( """{"a":1,"b":2}""", patch.ApplyTo( new JsonObject() ) );
    }

    [TestMethod]
    public void Apply_WhenUsedByManyThreads_GivesTheSameResult()
    {
        for ( var round = 0; round < 50; round++ )
        {
            var patch = JsonSerializer.Deserialize<JsonPatch>(
                """[{"op":"test","path":"/a","value":{"x":[1,{"y":2}]}},{"op":"add","path":"/b","value":{"z":[3]}},{"op":"add","path":"/b/z/-","value":4}]""" )!;

            Parallel.For( 0, 16, _ =>
            {
                var node = JsonNode.Parse( """{"a":{"x":[1,{"y":2}]}}""" );
                patch.Apply( node );
                Assert.AreEqual( """{"a":{"x":[1,{"y":2}]},"b":{"z":[3,4]}}""", node!.ToJsonString() );
            } );
        }
    }

    [TestMethod]
    public void TryApply_WhenNamesRepeat_ReportsAndRestores()
    {
        const string source = """{"a":1,"b":{"x":1,"x":2}}""";

        var patch = new JsonPatch().Remove( "/a" ).Add( "/b/y", 1 );
        var node = JsonNode.Parse( source );

        Assert.IsFalse( patch.TryApply( node, out _, out var error ) );
        Assert.AreEqual( JsonPatchErrorKind.DuplicateProperty, error.Kind );
        Assert.AreEqual( 1, error.OperationIndex );
        Assert.AreEqual( source, node!.ToJsonString() );

        var exception = Assert.ThrowsExactly<JsonPatchException>( () => patch.Apply( node ) );
        Assert.IsInstanceOfType<ArgumentException>( exception.InnerException );

        // A move takes the value out before it finds the problem.
        Assert.IsFalse( new JsonPatch().Move( "/a", "/b/y" ).TryApply( node, out _, out error ) );
        Assert.AreEqual( JsonPatchErrorKind.DuplicateProperty, error.Kind );
        Assert.AreEqual( source, node.ToJsonString() );
    }

    [TestMethod]
    public void Apply_WhenNamesIgnoreCase_UsesTheDocumentOptions()
    {
        var options = new JsonNodeOptions { PropertyNameCaseInsensitive = true };
        var node = JsonNode.Parse( """{"Name":"a","Old":1,"Last":2}""", options );

        new JsonPatch().Replace( "/name", "b" ).Apply( node );
        Assert.AreEqual( """{"Name":"b","Old":1,"Last":2}""", node!.ToJsonString() );

        Assert.IsFalse( new JsonPatch().Remove( "/old" ).Remove( "/missing" ).TryApply( node, out _ ) );
        Assert.AreEqual( 3, node.AsObject().Count );
        Assert.AreEqual( 1, node["Old"]!.GetValue<int>() );
    }

    [TestMethod]
    public void TryApply_WhenOperationIsNotUsable_ReportsIt()
    {
        var node = new JsonObject();

        Assert.IsFalse( new JsonPatch( new PatchOperation( (PatchOperationType) 99, "/a", null, null ) ).TryApply( node, out _, out var error ) );
        Assert.AreEqual( JsonPatchErrorKind.InvalidOperation, error.Kind );

        Assert.IsFalse( new JsonPatch( new PatchOperation( PatchOperationType.Add, null, null, 1 ) ).TryApply( node, out _, out error ) );
        Assert.AreEqual( JsonPatchErrorKind.InvalidPointer, error.Kind );
        StringAssert.Contains( error.Message, "missing" );

        Assert.IsFalse( new JsonPatch( new PatchOperation( PatchOperationType.Move, "/a", null, null ) ).TryApply( node, out _, out error ) );
        Assert.AreEqual( JsonPatchErrorKind.InvalidPointer, error.Kind );

        Assert.IsFalse( new JsonPatch().Add( "/a", default( JsonElement ) ).TryApply( node, out _, out error ) );
        Assert.AreEqual( JsonPatchErrorKind.InvalidValue, error.Kind );
    }

    [TestMethod]
    public void Apply_WhenOperationList_AppliesInPlace()
    {
        var node = JsonNode.Parse( """{"a":1}""" );

        JsonPatch.Apply( node, [new PatchOperation( PatchOperationType.Move, "/b", "/a", null )] );
        Assert.AreEqual( """{"b":1}""", node!.ToJsonString() );

        List<PatchOperation> bad = [new( PatchOperationType.Remove, "/b", null, null ), new( PatchOperationType.Remove, "/c", null, null )];
        Assert.ThrowsExactly<JsonPatchException>( () => JsonPatch.Apply( node, bad ) );
        Assert.AreEqual( """{"b":1}""", node.ToJsonString() );
    }

    // Properties that hold for every patch:
    //  - the operations give the same result together as one at a time
    //  - a failed patch leaves the exact document
    //  - JsonNode, JsonElement and in-place runs agree
    [TestMethod]
    public void Apply_WhenRandom_HoldsItsPromises()
    {
        var random = new Random( 6902 );
        var succeeded = 0;
        var failed = 0;

        for ( var round = 0; round < 20_000; round++ )
        {
            var source = Text( random.Next( 10 ) == 0
                ? RandomValue( random, 3 )
                : new JsonObject { ["a"] = RandomValue( random, 3 ), ["b"] = RandomValue( random, 3 ), ["0"] = new JsonArray( 1, RandomValue( random, 2 ) ) } );
            var operations = Enumerable.Range( 0, random.Next( 1, 5 ) ).Select( _ => RandomOperation( random ) ).ToArray();
            var description = $"{source} {JsonSerializer.Serialize( new JsonPatch( operations ) )}";

            var stepNode = JsonNode.Parse( source );
            var stepError = -1;

            for ( var i = 0; i < operations.Length && stepError < 0; i++ )
            {
                if ( new JsonPatch( operations[i] ).TryApply( stepNode, out var next ) )
                    stepNode = next;
                else
                    stepError = i;
            }

            var node = JsonNode.Parse( source );
            var inPlace = JsonNode.Parse( source );
            var patch = new JsonPatch( operations );

            var applied = patch.TryApply( node, out var result, out var error );
            var elementApplied = patch.TryApply( JsonDocument.Parse( source ).RootElement, out var elementResult );

            Assert.AreEqual( stepError < 0, applied, description );
            Assert.AreEqual( applied, elementApplied, description );

            if ( applied )
            {
                succeeded++;
                var expected = Text( stepNode );
                Assert.AreEqual( expected, Text( result ), description );
                Assert.AreEqual( expected, Text( elementResult ), description );

                try
                {
                    patch.Apply( inPlace );
                    Assert.AreEqual( expected, Text( inPlace ), description );
                }
                catch ( JsonPatchException ex ) when ( ex.Error.Kind == JsonPatchErrorKind.RootTypeChanged )
                {
                    Assert.AreEqual( source, Text( inPlace ), description );
                }
            }
            else
            {
                failed++;
                Assert.AreEqual( stepError, error.OperationIndex, description );
                Assert.AreEqual( source, Text( node ), description );
                Assert.ThrowsExactly<JsonPatchException>( () => patch.Apply( inPlace ), description );
                Assert.AreEqual( source, Text( inPlace ), description );
            }
        }

        Assert.IsTrue( succeeded > 1_000 && failed > 1_000, $"{succeeded} applied, {failed} failed" );
    }

    private static PatchOperation RandomOperation( Random random )
    {
        // Fewer tests than other operations, because most of them fail.
        var type = random.Next( 20 ) == 0 ? PatchOperationType.Test : (PatchOperationType) random.Next( 0, 5 );

        return type switch
        {
            PatchOperationType.Move or PatchOperationType.Copy => new PatchOperation( type, RandomPointer( random ), RandomPointer( random ), null ),
            PatchOperationType.Remove => new PatchOperation( type, RandomPointer( random ), null, null ),
            PatchOperationType.Test => new PatchOperation( type, RandomPointer( random ), null, random.Next( 3 ) ),
            _ => new PatchOperation( type, RandomPointer( random ), null, RandomValue( random, 2 ) )
        };
    }

    private static string RandomPointer( Random random )
    {
        string[] tokens = ["a", "a", "b", "0", "0", "1", "-"];
        int[] lengths = [0, 1, 1, 1, 1, 2, 2, 3];
        return string.Concat( Enumerable.Range( 0, lengths[random.Next( lengths.Length )] ).Select( _ => "/" + tokens[random.Next( tokens.Length )] ) );
    }

    private static JsonNode RandomValue( Random random, int depth )
    {
        switch ( depth == 0 ? random.Next( 2, 5 ) : random.Next( 0, 5 ) )
        {
            case 0:
                var jsonObject = new JsonObject();
                foreach ( var name in new[] { "a", "b", "0" } )
                {
                    if ( random.Next( 3 ) > 0 )
                        jsonObject[name] = RandomValue( random, depth - 1 );
                }

                return jsonObject;

            case 1:
                return new JsonArray( Enumerable.Range( 0, random.Next( 4 ) ).Select( _ => RandomValue( random, depth - 1 ) ).ToArray() );

            case 2:
                return null;

            default:
                return random.Next( 3 );
        }
    }

    private static string Text( JsonNode node ) => node?.ToJsonString() ?? "null";

    private static void AssertJson( string expected, JsonNode actual )
    {
        Assert.IsTrue( JsonNode.DeepEquals( JsonNode.Parse( expected ), actual ), $"Expected {expected}, got {Text( actual )}" );
    }
}
