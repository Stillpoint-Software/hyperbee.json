using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Patch;

[TestClass]
public class JsonPatchCopyLimitTests
{
    private static JsonPatch Doubling( int count )
    {
        var patch = new JsonPatch();

        for ( var i = 0; i < count; i++ )
            patch.Copy( "", $"/c{i}" );

        return patch;
    }

    private static JsonNode Nested( int depth )
    {
        JsonNode node = 1;

        for ( var i = 0; i < depth; i++ )
            node = i % 2 == 0 ? new JsonObject { ["a"] = node } : new JsonArray( node );

        return node;
    }

    [TestMethod]
    [Timeout( 30_000 )]
    public void Copy_StopsARunawayPatch_AndRollsBack()
    {
        var node = JsonNode.Parse( """{"b":1,"a":[2]}""" );

        Assert.IsFalse( Doubling( 64 ).TryApply( node, out var result, out var error ) );

        Assert.IsNull( result );
        Assert.AreEqual( JsonPatchErrorKind.CopyTooLarge, error.Kind );
        Assert.AreEqual( "", error.Path );
        Assert.IsTrue( error.OperationIndex is > 10 and < 30, $"Stopped at {error.OperationIndex}." );
        StringAssert.Contains( error.Message, nameof( JsonPatch.MaxCopySize ) );
        Assert.AreEqual( """{"b":1,"a":[2]}""", node!.ToJsonString() );
    }

    [TestMethod]
    [Timeout( 30_000 )]
    public void Copy_StopsARunawayPatch_OnEveryEntryPoint()
    {
        using var document = JsonDocument.Parse( """{"a":1}""" );
        var element = document.RootElement;
        var patch = Doubling( 64 );

        Assert.IsFalse( patch.TryApply( element, out _, out var error ) );
        Assert.AreEqual( JsonPatchErrorKind.CopyTooLarge, error.Kind );

        AssertThrows( () => patch.Apply( element ) );
        AssertThrows( () => patch.Apply( JsonNode.Parse( """{"a":1}""" ) ) );
        AssertThrows( () => patch.ApplyTo( JsonNode.Parse( """{"a":1}""" ) ) );
        AssertThrows( () => JsonPatch.Apply( JsonNode.Parse( """{"a":1}""" ), patch.ToList() ) );
        return;

        static void AssertThrows( Action action ) =>
            Assert.AreEqual( JsonPatchErrorKind.CopyTooLarge, Assert.ThrowsExactly<JsonPatchException>( action ).Error.Kind );
    }

    [TestMethod]
    [DataRow( "null" )]
    [DataRow( "true" )]
    [DataRow( "12345" )]
    [DataRow( "-1.25e10" )]
    [DataRow( "\"text\"" )]
    [DataRow( "\"\"" )]
    [DataRow( "{}" )]
    [DataRow( "[]" )]
    public void Copy_CountsTheLengthOfAValue( string json )
    {
        AssertLimit( JsonNode.Parse( $$"""{"a":{{json}}}""" ), json.Length );
    }

    [TestMethod]
    public void Copy_CountsNamesAndNestedValues()
    {
        const string value = """{"bc":[10,null],"d":{}}""";

        AssertLimit( JsonNode.Parse( $$"""{"a": {{value}} }""" ), value.Length );
        AssertLimit( JsonNode.Parse( """{"a": { "bc" : [ 10, null ], "d": {} } }""" ), value.Length ); // spaces do not count
    }

    [TestMethod]
    public void Copy_CountsValuesCreatedInCode()
    {
        AssertLimit( new JsonObject { ["a"] = "text" }, 6 );
        AssertLimit( new JsonObject { ["a"] = 5 }, 1 );
        AssertLimit( new JsonObject { ["a"] = 5.5m }, 3 );
        AssertLimit( new JsonObject { ["a"] = true }, 4 );
        AssertLimit( new JsonObject { ["a"] = JsonValue.Create( Guid.Empty ) }, 38 );
        AssertLimit( new JsonObject { ["a"] = JsonValue.Create( new byte[300] ) }, 402 ); // base64 text
    }

    [TestMethod]
    public void Copy_AcceptsANumberWithoutJsonText()
    {
        var node = new JsonObject { ["a"] = new JsonArray( 1, double.NaN ) };

        Assert.IsTrue( new JsonPatch().Copy( "/a", "/b" ).TryApply( node, out _, out var error ), error.Message );
        Assert.IsTrue( double.IsNaN( (double) node["b"]![1] ) );

        AssertLimit( new JsonObject { ["a"] = 5 }, 1 ); // the next copy counts from zero
    }

    [TestMethod]
    public void Copy_FromAClosedDocument_Throws()
    {
        var document = JsonDocument.Parse( """{"a":{"b":1}}""" );
        var element = document.RootElement;
        document.Dispose();

        Assert.ThrowsExactly<ObjectDisposedException>( () => new JsonPatch().Copy( "/a", "/b" ).Apply( element ) );
    }

    // The limit allows exactly the given size, and no less.
    private static void AssertLimit( JsonNode node, int size )
    {
        var patch = new JsonPatch().Copy( "/a", "/z" );

        patch.MaxCopySize = size - 1;
        Assert.IsFalse( patch.TryApply( node, out _, out var error ), $"{size - 1} is enough." );
        Assert.AreEqual( JsonPatchErrorKind.CopyTooLarge, error.Kind );
        Assert.AreEqual( "/a", error.Path );

        patch.MaxCopySize = size;
        Assert.IsTrue( patch.TryApply( node, out _, out error ), $"{size} is not enough. {error.Message}" );
    }

    [TestMethod]
    public void Copy_CountsTheWholePatch_AndStartsAgainForEachRun()
    {
        var patch = new JsonPatch().Copy( "/a", "/b" ).Copy( "/a", "/b" ).Copy( "/a", "/b" );

        patch.MaxCopySize = 18; // three times "text"

        for ( var i = 0; i < 3; i++ )
            Assert.IsTrue( patch.TryApply( JsonNode.Parse( """{"a":"text"}""" ), out _ ) );

        patch.MaxCopySize = 17;
        Assert.IsFalse( patch.TryApply( JsonNode.Parse( """{"a":"text"}""" ), out _, out var error ) );
        Assert.AreEqual( 2, error.OperationIndex );
    }

    [TestMethod]
    public void Copy_CountsLongStringsAndNumbers()
    {
        // A copy of a long value shares its text in memory, but the result is as long as the text when it is written.
        var patch = new JsonPatch { MaxCopySize = 50_000 }.Copy( "/a", "/b" ).Copy( "/a", "/c" );

        Assert.IsFalse( patch.TryApply( JsonNode.Parse( $$"""{"a":"{{new string( 'x', 30_000 )}}"}""" ), out _ ) );
        Assert.IsFalse( patch.TryApply( JsonNode.Parse( $$"""{"a":1{{new string( '0', 30_000 )}}}""" ), out _ ) );
        Assert.IsFalse( patch.TryApply( new JsonObject { ["a"] = new string( 'x', 30_000 ) }, out _ ) );
        Assert.IsFalse( patch.TryApply( new JsonObject { ["a"] = new JsonObject { [new string( 'x', 30_000 )] = 1 } }, out _ ) );
    }

    [TestMethod]
    public void MaxCopySize_DoesNotCountOtherOperations()
    {
        var patch = new JsonPatch { MaxCopySize = 0 }
            .Add( "/b", new string( 'x', 1000 ) )
            .Move( "/b", "/c" )
            .Replace( "/a", new string( 'y', 1000 ) )
            .Remove( "/c" );

        Assert.IsTrue( patch.TryApply( JsonNode.Parse( """{"a":1}""" ), out _, out var error ), error.Message );
    }

    [TestMethod]
    public void MaxCopySize_ReportsAMissingLocationFirst()
    {
        var patch = new JsonPatch { MaxCopySize = 0 }.Copy( "/missing", "/b" );

        Assert.IsFalse( patch.TryApply( JsonNode.Parse( """{"a":1}""" ), out _, out var error ) );
        Assert.AreEqual( JsonPatchErrorKind.LocationNotFound, error.Kind );
    }

    [TestMethod]
    public void MaxCopySize_HasADefault_AndRejectsNegativeValues()
    {
        var patch = new JsonPatch();

        Assert.AreEqual( JsonPatch.DefaultMaxCopySize, patch.MaxCopySize );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => patch.MaxCopySize = -1 );
        Assert.AreEqual( JsonPatch.DefaultMaxCopySize, JsonSerializer.Deserialize<JsonPatch>( "[]" )!.MaxCopySize );
    }

    [TestMethod]
    public void MaxCopySize_CanBeRaised()
    {
        var text = new string( 'x', (int) JsonPatch.DefaultMaxCopySize );
        var patch = new JsonPatch().Copy( "/a", "/b" );

        Assert.IsFalse( patch.TryApply( new JsonObject { ["a"] = text }, out _ ) );

        patch.MaxCopySize = long.MaxValue;
        Assert.IsTrue( patch.TryApply( new JsonObject { ["a"] = text }, out _ ) );
    }

    [TestMethod]
    public void Copy_AllowsTheDeepestDocumentThatCanBeWritten()
    {
        var patch = new JsonPatch().Copy( "/a", "/b" );

        Assert.IsTrue( patch.TryApply( new JsonObject { ["a"] = Nested( 1000 ) }, out _, out var error ), error.Message );
    }

    [TestMethod]
    [DataRow( 1001 )]
    [DataRow( 50_000 )] // without the limit, this overflows the stack and ends the process
    public void Copy_RefusesAValueNestedTooDeeply( int depth )
    {
        var patch = new JsonPatch { MaxCopySize = long.MaxValue }.Copy( "/a", "/b" );
        var node = new JsonObject { ["a"] = Nested( depth ) };

        Assert.IsFalse( patch.TryApply( node, out _, out var error ) );

        Assert.AreEqual( JsonPatchErrorKind.CopyTooDeep, error.Kind );
        Assert.AreEqual( "/a", error.Path );
        Assert.AreEqual( 1, node.Count );

        AssertLimit( new JsonObject { ["a"] = 5 }, 1 ); // the next copy works
    }
}
