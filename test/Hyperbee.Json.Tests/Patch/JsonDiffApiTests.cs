using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Patch;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Patch;

[TestClass]
public partial class JsonDiffApiTests
{
    private const string Source = """{"first":"John","age":41}""";
    private const string Target = """{"first":"Mark"}""";
    private const string Expected = """[{"op":"replace","path":"/first","value":"Mark"},{"op":"remove","path":"/age"}]""";

    [TestMethod]
    public void Extensions_ShouldDiff_EachType()
    {
        using var source = JsonDocument.Parse( Source );
        using var target = JsonDocument.Parse( Target );

        Assert.AreEqual( Expected, JsonSerializer.Serialize( JsonNode.Parse( Source ).Diff( JsonNode.Parse( Target ) ) ) );
        Assert.AreEqual( Expected, JsonSerializer.Serialize( source.RootElement.Diff( target.RootElement ) ) );
        Assert.AreEqual( Expected, JsonSerializer.Serialize( source.Diff( target ) ) );
    }

    [TestMethod]
    public void Diff_ShouldReadNull_AsAJsonValue()
    {
        Assert.IsEmpty( ((JsonNode) null).Diff( null ) );
        Assert.AreEqual( """[{"op":"replace","path":"","value":1}]""", JsonSerializer.Serialize( ((JsonNode) null).Diff( 1 ) ) );
        Assert.AreEqual( """[{"op":"replace","path":"","value":null}]""", JsonSerializer.Serialize( JsonValue.Create( 1 ).Diff( null ) ) );
    }

    [TestMethod]
    public void Diff_ShouldBeDone_WhenItReturns()
    {
        var source = JsonNode.Parse( "[1,2]" );
        var target = JsonNode.Parse( "[1,2,3]" );

        var operations = source.Diff( target );

        source.AsArray().Clear();

        Assert.AreEqual( """[{"op":"add","path":"/2","value":3}]""", JsonSerializer.Serialize( operations ) );
    }

    [TestMethod]
    [DataRow( "1", "1" )]
    [DataRow( "{}", "{}" )]
    [DataRow( "[]", "[]" )]
    [DataRow( """{"a":1,"b":[{"c":null}]}""", """{"b":[{"c":null}],"a":1}""" )] // the order of names doesn't matter
    [DataRow( """{"\u0061":"\u0062"}""", """{"a":"b"}""" )] // nor does an escape
    [DataRow( """["\u0061",{"\u0061":1}]""", """["a",{"a":1}]""" )]
    public void Diff_ShouldBeEmpty_ForEqualDocuments( string source, string target )
    {
        using var sourceDocument = JsonDocument.Parse( source );
        using var targetDocument = JsonDocument.Parse( target );

        Assert.IsEmpty( sourceDocument.Diff( targetDocument ) );
        Assert.IsEmpty( JsonNode.Parse( source ).Diff( JsonNode.Parse( target ) ) );
    }

    [TestMethod]
    public void Diff_ShouldSeeNumbers_ThatAFloatCannotTellApart()
    {
        using var source = JsonDocument.Parse( "[16777216.5,9007199254740992,0.1]" );
        using var target = JsonDocument.Parse( "[16777217.5,9007199254740993,0.10000000000000000001]" );

        Assert.HasCount( 3, source.Diff( target ).ToArray() );
    }

    [TestMethod]
    public void Diff_ShouldReadValues_ThatWereCreatedInCode()
    {
        var id = Guid.NewGuid();
        var date = new DateTime( 2027, 1, 1, 0, 0, 0, DateTimeKind.Utc );

        var source = new JsonArray( 1, 2L, 3.5, 4.5m, 6f, "text", true, JsonValue.Create( id ), JsonValue.Create( date ) );
        var target = new JsonArray( [.. source.Select( x => x.DeepClone() )] );

        target.Insert( 0, "first" );
        target.Add( "last" );

        Assert.HasCount( 2, source.Diff( target ).ToArray() );
        Assert.HasCount( 2, source.Diff( JsonNode.Parse( target.ToJsonString() ) ).ToArray() );
    }

    [TestMethod]
    public void Diff_ShouldEscapePaths_AfterALongPath()
    {
        var source = JsonNode.Parse( """{"a~/b":[{"/~":{"\u00e9\n":1,"x":1}}]}""" );
        var target = JsonNode.Parse( """{"a~/b":[{"/~":{"\u00e9\n":2,"x":2}}]}""" );

        var (sourceText, targetText) = (source.ToJsonString(), target.ToJsonString());
        using var sourceDocument = JsonDocument.Parse( sourceText );
        using var targetDocument = JsonDocument.Parse( targetText );

        string[] expected = ["/a~0~1b/0/~1~0/é\n", "/a~0~1b/0/~1~0/x"];

        CollectionAssert.AreEqual( expected, source.Diff( target ).Select( x => x.Path ).ToArray() );
        CollectionAssert.AreEqual( expected, sourceDocument.Diff( targetDocument ).Select( x => x.Path ).ToArray() );
    }

    [TestMethod]
    [DataRow( 20 )]
    [DataRow( 200 )]
    public void Diff_ShouldCompareObjects_WithNamesInAnotherOrder( int count )
    {
        var source = new JsonObject( Enumerable.Range( 0, count ).Select( x => new System.Collections.Generic.KeyValuePair<string, JsonNode>( $"n{x}", x ) ) );
        var target = new JsonObject( source.Reverse().Select( x => new System.Collections.Generic.KeyValuePair<string, JsonNode>( x.Key, x.Value.DeepClone() ) ) );

        target.Remove( "n3" );
        target["n4"] = "changed";
        target["added"] = true;

        var operations = source.Diff( target ).ToArray();
        string[] expected = ["/added", "/n3", "/n4"];

        CollectionAssert.AreEqual( expected, operations.Select( x => x.Path ).Order( StringComparer.Ordinal ).ToArray() );

        using var sourceDocument = JsonDocument.Parse( source.ToJsonString() );
        using var targetDocument = JsonDocument.Parse( target.ToJsonString() );

        Assert.AreEqual( JsonSerializer.Serialize( operations ), JsonSerializer.Serialize( sourceDocument.Diff( targetDocument ) ) );
    }

    [TestMethod]
    public void Diff_ShouldNotThrow_ForAnInvalidSurrogate()
    {
        using var source = JsonDocument.Parse( """["\ud800",1,2]""" );
        using var target = JsonDocument.Parse( """[3,"\ud801",1]""" );

        Assert.IsNotEmpty( source.Diff( target ) );
    }

    [TestMethod]
    public void Diff_ShouldWriteObjects_WithASerializerContext()
    {
        var source = new Person( "John", 41 );
        var target = new Person( "Mark", 41 );

        // the context writes the names in camel case

        const string expected = """[{"op":"replace","path":"/firstName","value":"Mark"}]""";

        Assert.AreEqual( expected, JsonSerializer.Serialize( JsonDiff<JsonElement>.Diff( source, target, PersonContext.Default.Person ) ) );
        Assert.AreEqual( expected, JsonSerializer.Serialize( JsonDiff<JsonNode>.Diff( source, target, PersonContext.Default.Person ) ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => JsonDiff<JsonNode>.Diff( source, target, null ) );
    }

    [TestMethod]
    public void Diff_ShouldWriteObjects_OfDifferentTypes()
    {
        object source = new { a = 1 };
        object target = JsonNode.Parse( """{"a":2}""" );

        const string expected = """[{"op":"replace","path":"/a","value":2}]""";

        Assert.AreEqual( expected, JsonSerializer.Serialize( JsonDiff<JsonElement>.Diff( source, target ) ) );
        Assert.AreEqual( expected, JsonSerializer.Serialize( JsonDiff<JsonNode>.Diff( source, target ) ) );
    }

    internal record Person( string FirstName, int Age );

    [JsonSourceGenerationOptions( PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase )]
    [JsonSerializable( typeof( Person ) )]
    internal partial class PersonContext : JsonSerializerContext;

    [TestMethod]
    [DataRow( "1e9999999999", "1e9999999998", false )]
    [DataRow( "1e9999999999", "10e9999999998", true )]
    [DataRow( """{"a":[1,1e9999999999]}""", """{"a":[1,2e9999999999]}""", false )]
    [DataRow( """[{"id":1,"v":2},{"id":2,"v":1e9999999999}]""", """[{"id":1.0,"v":20e-1},{"id":2,"v":10e9999999998}]""", true )]
    [DataRow( "1", "1.0", true )]
    [DataRow( "100", "1e2", true )]
    public void Diff_ShouldCompareNumbersByValue( string source, string target, bool equal )
    {
        var elements = JsonDocument.Parse( source ).Diff( JsonDocument.Parse( target ) ).ToArray();
        var nodes = JsonNode.Parse( source ).Diff( JsonNode.Parse( target ) ).ToArray();

        Assert.HasCount( equal ? 0 : 1, elements );
        Assert.HasCount( equal ? 0 : 1, nodes );
    }
}
