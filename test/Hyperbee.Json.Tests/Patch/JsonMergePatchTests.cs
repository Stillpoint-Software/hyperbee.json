using System;
using System.Buffers;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Hyperbee.Json.Patch;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Patch;

[TestClass]
public class JsonMergePatchTests
{
    // RFC 7396, appendix A, all 15 cases in order, then the examples in sections 1 and 3
    public static IEnumerable<object[]> RfcExamples =>
    [
        ["""{"a":"b"}""", """{"a":"c"}""", """{"a":"c"}"""],
        ["""{"a":"b"}""", """{"b":"c"}""", """{"a":"b","b":"c"}"""],
        ["""{"a":"b"}""", """{"a":null}""", """{}"""],
        ["""{"a":"b","b":"c"}""", """{"a":null}""", """{"b":"c"}"""],
        ["""{"a":["b"]}""", """{"a":"c"}""", """{"a":"c"}"""],
        ["""{"a":"c"}""", """{"a":["b"]}""", """{"a":["b"]}"""],
        ["""{"a":{"b":"c"}}""", """{"a":{"b":"d","c":null}}""", """{"a":{"b":"d"}}"""],
        ["""{"a":[{"b":"c"}]}""", """{"a":[1]}""", """{"a":[1]}"""],
        ["""["a","b"]""", """["c","d"]""", """["c","d"]"""],
        ["""{"a":"b"}""", """["c"]""", """["c"]"""],
        ["""{"a":"foo"}""", """null""", """null"""],
        ["""{"a":"foo"}""", "\"bar\"", "\"bar\""],
        ["""{"e":null}""", """{"a":1}""", """{"e":null,"a":1}"""],
        ["""[1,2]""", """{"a":"b","c":null}""", """{"a":"b"}"""],
        ["""{}""", """{"a":{"bb":{"ccc":null}}}""", """{"a":{"bb":{}}}"""],
        ["""{"a":"b","c":{"d":"e","f":"g"}}""", """{"a":"z","c":{"f":null}}""", """{"a":"z","c":{"d":"e"}}"""],
        [
            """{"title":"Goodbye!","author":{"givenName":"John","familyName":"Doe"},"tags":["example","sample"],"content":"This will be unchanged"}""",
            """{"title":"Hello!","phoneNumber":"+01-123-456-7890","author":{"familyName":null},"tags":["example"]}""",
            """{"title":"Hello!","author":{"givenName":"John"},"tags":["example"],"content":"This will be unchanged","phoneNumber":"+01-123-456-7890"}"""
        ]
    ];

    // Cases beyond the RFC's own
    public static IEnumerable<object[]> ApplyCases =>
    [
        // nothing to do
        ["""{"a":1}""", """{}""", """{"a":1}"""],
        ["""{}""", """{}""", """{}"""],
        ["""{"a":1}""", """{"b":null}""", """{"a":1}"""],

        // an empty object in a patch still replaces a value that is not an object
        ["""[1]""", """{}""", """{}"""],
        ["""null""", """{"a":1}""", """{"a":1}"""],
        ["""{"a":1}""", """{"a":{}}""", """{"a":{}}"""],
        ["""{"a":{"b":1}}""", """{"a":{}}""", """{"a":{"b":1}}"""],
        ["""{"a":[1,2]}""", """{"a":{"0":null,"b":1}}""", """{"a":{"b":1}}"""],

        // nulls
        ["""{"a":null}""", """{"a":1}""", """{"a":1}"""],
        ["""{"a":null}""", """{"a":null}""", """{}"""],
        ["""{"a":null}""", """{"a":{"b":null}}""", """{"a":{}}"""],
        ["""{"a":1}""", """{"a":[null,{"b":null}]}""", """{"a":[null,{"b":null}]}"""],
        ["""1""", """[null]""", """[null]"""],

        // every kind of value
        ["""{"a":{"b":1}}""", """{"a":true,"b":false,"c":"","d":1.50,"e":[]}""", """{"a":true,"b":false,"c":"","d":1.50,"e":[]}"""],
        ["""1""", """2""", """2"""],

        // existing properties keep their place, and new ones go last
        ["""{"c":1,"b":2,"a":3}""", """{"z":9,"a":4,"c":5}""", """{"c":5,"b":2,"a":4,"z":9}"""],

        // names that need care
        ["""{"":1,"a/b":1,"m~n":1,"a b":1}""", """{"":2,"a/b":null,"m~n":3}""", """{"":2,"m~n":3,"a b":1}"""],
        ["""{"\u0061":1,"q\"q":1,"\\":1}""", """{"a":2,"q\u0022q":2,"\u005C":null}""", """{"a":2,"q\"q":2}"""],
        ["""{"a":1}""", """{"\u0061":null}""", """{}"""],
        ["""{"é":1,"😀":1}""", """{"\u00e9":2,"\uD83D\uDE00":null}""", """{"é":2}"""],
        ["""{"a":1}""", """{"A":2}""", """{"a":1,"A":2}""" ]
    ];

    [TestMethod]
    [DynamicData( nameof( RfcExamples ) )]
    [DynamicData( nameof( ApplyCases ) )]
    public void Apply_ShouldMatchExpected( string target, string patch, string expected )
    {
        foreach ( var (name, result) in ApplyEveryWay( target, patch ) )
            AssertSameText( expected, result, name );
    }

    [TestMethod]
    [DynamicData( nameof( RfcExamples ) )]
    [DynamicData( nameof( ApplyCases ) )]
    public void Apply_ShouldGiveTheSameResult_WhenAppliedTwice( string target, string patch, string expected )
    {
        foreach ( var (name, result) in ApplyEveryWay( target, patch ) )
        {
            foreach ( var (again, second) in ApplyEveryWay( result, patch ) )
                AssertSameText( expected, second, $"{name}, then {again}" );
        }
    }

    [TestMethod]
    [DataRow( """{"a":1}""", """{"x":1,"x":null}""", """{"a":1}""" )]
    [DataRow( """{"a":1}""", """{"x":null,"x":1}""", """{"a":1,"x":1}""" )]
    [DataRow( """{"a":1}""", """{"a":2,"a":3}""", """{"a":3}""" )]
    [DataRow( """{"a":1}""", """{"a":null,"a":3}""", """{"a":3}""" )]
    [DataRow( """{"a":1}""", """{"a":3,"a":null}""", """{}""" )]
    [DataRow( """{"a":{"z":0}}""", """{"a":{"b":1},"a":{"c":2}}""", """{"a":{"z":0,"c":2}}""" )]
    [DataRow( """{}""", """{"n":{"x":1,"x":null}}""", """{"n":{}}""" )]
    [DataRow( """{}""", """{"x":1,"\u0078":2}""", """{"x":2}""" )]
    public void Apply_ShouldUseTheLastValue_WhenPatchRepeatsAName( string target, string patch, string expected )
    {
        // JsonNode can't hold repeated names
        AssertSameText( expected, ApplyElement( target, patch ), nameof( ApplyElement ) );
        AssertSameText( expected, ApplyWriter( target, patch ), nameof( ApplyWriter ) );
        AssertSameText( expected, ApplyNodeWithElement( target, patch ), nameof( ApplyNodeWithElement ) );
    }

    [TestMethod]
    public void Apply_ShouldChangeNodeInPlace_WhenBothAreObjects()
    {
        var target = JsonNode.Parse( """{"a":{"b":1},"c":[1]}""" )!;
        var nested = target["a"];
        var array = target["c"];

        var result = JsonMergePatch.Apply( target, JsonNode.Parse( """{"a":{"d":2}}""" ) );

        Assert.AreSame( target, result );
        Assert.AreSame( nested, result["a"] );
        Assert.AreSame( array, result["c"] );
        Assert.AreEqual( """{"a":{"b":1,"d":2},"c":[1]}""", target.ToJsonString() );
    }

    [TestMethod]
    public void Apply_ShouldReturnNewNode_WhenTargetIsNotAnObject()
    {
        var target = JsonNode.Parse( "[1]" );

        var result = JsonMergePatch.Apply( target, JsonNode.Parse( """{"a":1}""" ) );

        Assert.AreEqual( """{"a":1}""", result.ToJsonString() );
        Assert.AreEqual( "[1]", target!.ToJsonString() );
    }

    [TestMethod]
    public void Apply_ShouldNotShareNodes_WithThePatch()
    {
        var patch = JsonNode.Parse( """{"a":[1],"b":{"c":[2],"d":null}}""" )!;
        var before = patch.ToJsonString();

        var first = JsonMergePatch.Apply( new JsonObject(), patch );
        var second = JsonMergePatch.Apply( new JsonObject(), patch );

        first["a"]!.AsArray().Add( 9 );
        first["b"]!["c"]!.AsArray().Add( 9 );

        Assert.AreEqual( before, patch.ToJsonString() );
        Assert.AreEqual( """{"a":[1],"b":{"c":[2]}}""", second.ToJsonString() );
    }

    [TestMethod]
    public void Apply_ShouldWork_WhenPatchIsPartOfTheTarget()
    {
        var target = JsonNode.Parse( """{"changes":{"changes":{"changes":null,"x":1},"y":2},"y":1}""" )!;

        var result = JsonMergePatch.Apply( target, target["changes"] );

        Assert.AreEqual( """{"changes":{"y":2,"x":1},"y":2}""", result.ToJsonString() );
    }

    [TestMethod]
    public void Apply_ShouldWork_WhenPatchIsTheTarget()
    {
        var target = JsonNode.Parse( """{"a":null,"b":{"c":null,"d":1}}""" );

        var result = JsonMergePatch.Apply( target, target );

        Assert.AreEqual( """{"b":{"d":1}}""", result.ToJsonString() );
    }

    [TestMethod]
    public void Apply_ShouldPatchPartOfADocument()
    {
        var document = JsonNode.Parse( """{"user":{"name":"Ann","age":1}}""" )!;

        JsonMergePatch.Apply( document["user"], JsonNode.Parse( """{"age":null}""" ) );

        Assert.AreEqual( """{"user":{"name":"Ann"}}""", document.ToJsonString() );
    }

    [TestMethod]
    public void Apply_ShouldUseNodeOptions_WhenNamesIgnoreCase()
    {
        var options = new JsonNodeOptions { PropertyNameCaseInsensitive = true };
        var target = JsonNode.Parse( """{"Name":"Ann","Age":1,"Home":{"City":"Oslo"}}""", options );
        var patch = """{"name":"Bob","AGE":null,"home":{"CITY":"Bergen"},"new":{"a":1}}""";

        foreach ( var result in new[]
        {
            JsonMergePatch.Apply( target!.DeepClone(), JsonNode.Parse( patch ) ),
            JsonMergePatch.Apply( target.DeepClone(), ParseElement( patch ) )
        } )
        {
            Assert.HasCount( 3, result.AsObject() );
            Assert.AreEqual( "Bob", result["Name"]!.GetValue<string>() );
            Assert.AreEqual( "Bergen", result["Home"]!["City"]!.GetValue<string>() );
            Assert.AreEqual( 1, result["NEW"]!["A"]!.GetValue<int>() );
        }
    }

    [TestMethod]
    public void Apply_ShouldAcceptNodesMadeInCode()
    {
        var target = new JsonObject { ["count"] = 1, ["at"] = new DateTime( 2027, 1, 1 ), ["tags"] = new JsonArray( "a" ) };
        var patch = new JsonObject { ["count"] = 2L, ["id"] = Guid.Empty, ["tags"] = null };

        var result = JsonMergePatch.Apply( target, patch );

        Assert.AreEqual( """{"count":2,"at":"2027-01-01T00:00:00","id":"00000000-0000-0000-0000-000000000000"}""", result.ToJsonString() );
    }

    [TestMethod]
    public void Apply_ShouldTreatCSharpNullAsJsonNull()
    {
        Assert.IsNull( JsonMergePatch.Apply( JsonNode.Parse( """{"a":1}""" ), null ) );
        Assert.AreEqual( """{"a":1}""", JsonMergePatch.Apply( null, JsonNode.Parse( """{"a":1,"b":null}""" ) ).ToJsonString() );
        Assert.AreEqual( """{"a":1}""", JsonMergePatch.Apply( null, ParseElement( """{"a":1,"b":null}""" ) ).ToJsonString() );
    }

    [TestMethod]
    public void Apply_ShouldNotDependOnTheInputDocuments()
    {
        JsonElement element;
        JsonElement replaced;
        JsonNode node;

        using ( var target = JsonDocument.Parse( """{"a":1,"keep":[1,2]}""" ) )
        using ( var patch = JsonDocument.Parse( """{"b":[3],"c":{"d":"x"}}""" ) )
        using ( var array = JsonDocument.Parse( "[1]" ) )
        {
            element = JsonMergePatch.Apply( target.RootElement, patch.RootElement );
            replaced = JsonMergePatch.Apply( target.RootElement, array.RootElement );
            node = JsonMergePatch.Apply( new JsonObject(), patch.RootElement );
        }

        Assert.AreEqual( """{"a":1,"keep":[1,2],"b":[3],"c":{"d":"x"}}""", element.GetRawText() );
        Assert.AreEqual( "[1]", replaced.GetRawText() );
        Assert.AreEqual( """{"b":[3],"c":{"d":"x"}}""", node.ToJsonString() );
    }

    [TestMethod]
    public void Apply_ShouldTreatUndefinedTargetAsMissing()
    {
        var patch = ParseElement( """{"a":{"b":null,"c":1}}""" );

        Assert.AreEqual( """{"a":{"c":1}}""", JsonMergePatch.Apply( default( JsonElement ), patch ).GetRawText() );
    }

    [TestMethod]
    public void Apply_ShouldThrow_WhenArgumentsAreInvalid()
    {
        var target = ParseElement( "{}" );
        using var writer = new Utf8JsonWriter( new ArrayBufferWriter<byte>() );

        Assert.ThrowsExactly<ArgumentException>( () => JsonMergePatch.Apply( target, default( JsonElement ) ) );
        Assert.ThrowsExactly<ArgumentException>( () => JsonMergePatch.Apply( target, default, writer ) );
        Assert.ThrowsExactly<ArgumentException>( () => JsonMergePatch.Apply( new JsonObject(), default( JsonElement ) ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => JsonMergePatch.Apply( target, target, null ) );
    }

    [TestMethod]
    public void Apply_ShouldKeepTheTextOfUntouchedValues()
    {
        var target = ParseElement( """{"a":1.0,"b":1e2,"c":12345678901234567890.123456789,"d":"<é>"}""" );

        var result = JsonMergePatch.Apply( target, ParseElement( """{"e":2.50}""" ) );

        Assert.AreEqual( """{"a":1.0,"b":1e2,"c":12345678901234567890.123456789,"d":"<é>","e":2.50}""", result.GetRawText() );
    }

    [TestMethod]
    public void Apply_ShouldWriteValidJson_WhenDocumentsHaveComments()
    {
        var options = new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };
        using var target = JsonDocument.Parse( """{ /* one */ "a": [ 1, /* two */ 2, ], }""", options );
        using var patch = JsonDocument.Parse( """{ "b": [ 3, ], /* three */ }""", options );

        var result = JsonMergePatch.Apply( target.RootElement, patch.RootElement );
        Assert.AreEqual( """{"a":[1,2],"b":[3]}""", JsonSerializer.Serialize( result ) );

        var buffer = new ArrayBufferWriter<byte>();
        using ( var writer = new Utf8JsonWriter( buffer ) )
            JsonMergePatch.Apply( target.RootElement, patch.RootElement, writer );

        Assert.AreEqual( """{"a":[1,2],"b":[3]}""", Encoding.UTF8.GetString( buffer.WrittenSpan ) );
    }

    [TestMethod]
    public void Apply_ShouldWriteInsideAnotherDocument()
    {
        var buffer = new ArrayBufferWriter<byte>();

        using ( var writer = new Utf8JsonWriter( buffer ) )
        {
            writer.WriteStartArray();
            JsonMergePatch.Apply( ParseElement( """{"a":1}""" ), ParseElement( """{"b":2}""" ), writer );
            JsonMergePatch.Apply( ParseElement( """{"a":1}""" ), ParseElement( "3" ), writer );
            writer.WriteEndArray();
        }

        Assert.AreEqual( """[{"a":1,"b":2},3]""", Encoding.UTF8.GetString( buffer.WrittenSpan ) );
    }

    [TestMethod]
    public void ApplyAndCreate_ShouldHandleDeepDocuments()
    {
        const int depth = 500;
        var options = new JsonDocumentOptions { MaxDepth = depth + 1 };

        string Nest( string value ) => string.Concat( Enumerable.Repeat( """{"a":""", depth ) ) + value + new string( '}', depth );

        using var source = JsonDocument.Parse( Nest( "1" ), options );
        using var target = JsonDocument.Parse( Nest( "2" ), options );

        var patch = JsonMergePatch.Create( source.RootElement, target.RootElement );
        Assert.AreEqual( Nest( "2" ), patch.GetRawText() );
        Assert.AreEqual( Nest( "2" ), JsonMergePatch.Apply( source.RootElement, patch ).GetRawText() );
    }

    [TestMethod]
    public void ApplyAndCreate_ShouldHandleLargeObjects()
    {
        // enough properties to use the name index, in a different order in each document
        var source = new JsonObject();
        var target = new JsonObject();

        for ( var i = 0; i < 500; i++ )
            source[$"n{i}"] = i;

        for ( var i = 699; i >= 100; i-- )
            target[i % 50 == 0 ? $"q\"{i}" : $"n{i}"] = i % 3 == 0 ? i + 1 : i;

        AssertRoundTrip( source.ToJsonString(), target.ToJsonString() );
    }

    [TestMethod]
    public void Apply_ShouldUseTheLastValue_WhenLargePatchRepeatsNames()
    {
        var names = Enumerable.Range( 0, 100 ).ToArray();
        var target = "{" + string.Join( ",", names.Select( i => $"\"n{i}\":0" ) ) + "}";
        var patch = "{" + string.Join( ",", names.Concat( names ).Select( ( i, n ) => $"\"{(i % 2 == 0 ? "n" : "m")}{i}\":{n}" ) ) + "}";

        var expected = JsonNode.Parse( target )!;
        foreach ( var i in names )
            expected[$"{(i % 2 == 0 ? "n" : "m")}{i}"] = i + 100;

        AssertSameText( expected.ToJsonString(), ApplyElement( target, patch ), nameof( ApplyElement ) );
        AssertSameText( expected.ToJsonString(), ApplyNodeWithElement( target, patch ), nameof( ApplyNodeWithElement ) );
    }

    // Create

    [TestMethod]
    [DataRow( """{"a":1}""", """{"a":1}""", """{}""" )]
    [DataRow( """{"a":1}""", """{"a":2}""", """{"a":2}""" )]
    [DataRow( """{"a":1}""", """{}""", """{"a":null}""" )]
    [DataRow( """{}""", """{"a":1}""", """{"a":1}""" )]
    [DataRow( """{"a":null}""", """{}""", """{"a":null}""" )]
    [DataRow( """{"a":{"b":1,"c":2},"d":3}""", """{"a":{"b":1,"c":4},"d":3}""", """{"a":{"c":4}}""" )]
    [DataRow( """{"a":{"b":1}}""", """{"a":{}}""", """{"a":{"b":null}}""" )]
    [DataRow( """{"a":{"b":{"c":1}},"d":1}""", """{"a":{"b":{"c":1}},"d":2}""", """{"d":2}""" )]
    [DataRow( """{"a":1}""", """{"a":{}}""", """{"a":{}}""" )]
    [DataRow( """{"a":1}""", """{"a":{"b":{}}}""", """{"a":{"b":{}}}""" )]
    [DataRow( """{"a":{"b":1}}""", """{"a":1}""", """{"a":1}""" )]
    [DataRow( """{"a":[1,2]}""", """{"a":[1,2,3]}""", """{"a":[1,2,3]}""" )]
    [DataRow( """{"a":[{"b":1}]}""", """{"a":[{"b":1}]}""", """{}""" )]
    // numbers are compared by value, even when .NET can't compare them
    [DataRow( """{"a":1,"b":[10]}""", """{"a":1.0,"b":[1e1]}""", """{}""" )]
    [DataRow( """{"a":1e9999999999}""", """{"a":1e9999999999}""", """{}""" )]
    [DataRow( """{"a":1e9999999999}""", """{"a":2e9999999999}""", """{"a":2e9999999999}""" )]
    // an array or a value is replaced even when it is the same, because {} would turn it into an object
    [DataRow( """[1]""", """[1]""", """[1]""" )]
    [DataRow( """1""", """1""", """1""" )]
    [DataRow( """[1]""", """{}""", """{}""" )]
    [DataRow( """[1]""", """{"a":{"b":1}}""", """{"a":{"b":1}}""" )]
    [DataRow( """{"a":1}""", """null""", """null""" )]
    [DataRow( """null""", """{"a":1}""", """{"a":1}""" )]
    // nulls that are unchanged or in arrays
    [DataRow( """{"a":null,"b":1}""", """{"a":null,"b":2}""", """{"b":2}""" )]
    [DataRow( """{"a":{"n":null,"b":1}}""", """{"a":{"n":null}}""", """{"a":{"b":null}}""" )]
    [DataRow( """{"a":1}""", """{"a":[null,{"b":null}]}""", """{"a":[null,{"b":null}]}""" )]
    [DataRow( """{"a":1}""", """[{"b":null}]""", """[{"b":null}]""" )]
    // names
    [DataRow( """{"\u0061":1,"q\"q":1}""", """{"a":1,"q\u0022q":2}""", """{"q\"q":2}""" )]
    public void Create_ShouldMatchExpected( string source, string target, string expected )
    {
        foreach ( var nullHandling in new[] { MergePatchNullHandling.Throw, MergePatchNullHandling.Omit } )
        {
            AssertSameText( expected, CreateElement( source, target, nullHandling ), $"element, {nullHandling}" );
            AssertSameText( expected, CreateNode( source, target, nullHandling ), $"node, {nullHandling}" );
        }

        // .NET can't compare the result when a number has a very large exponent
        if ( !target.Contains( "e9999999999" ) )
            AssertRoundTrip( source, target );
    }

    [TestMethod]
    [DataRow( """{"a":1}""", """{"a":null}""", "/a", """{"a":null}""" )]
    [DataRow( """{}""", """{"a":null}""", "/a", """{}""" )]
    [DataRow( """[]""", """{"a":null,"b":1}""", "/a", """{"b":1}""" )]
    [DataRow( """{"a":{"b":1}}""", """{"a":{"b":null,"c":2}}""", "/a/b", """{"a":{"b":null,"c":2}}""" )]
    [DataRow( """{"a":1}""", """{"a":{"b":{"c":null}}}""", "/a/b/c", """{"a":{"b":{}}}""" )]
    [DataRow( """{"a":null}""", """{"a":{"b":null}}""", "/a/b", """{"a":{}}""" )]
    [DataRow( """{"x":{"y":1}}""", """{"x":{"y":1,"a/b":{"m~n":null}}}""", "/x/a~1b/m~0n", """{"x":{"a/b":{}}}""" )]
    [DataRow( """{"x":{"y":1}}""", """{"x":{"y":1,"z":null}}""", "/x/z", """{}""" )]
    public void Create_ShouldHandleNulls_ThatAPatchCannotSet( string source, string target, string path, string omitted )
    {
        var elementError = Assert.ThrowsExactly<JsonPatchException>( () => JsonMergePatch.Create( ParseElement( source ), ParseElement( target ) ) );
        var nodeError = Assert.ThrowsExactly<JsonPatchException>( () => JsonMergePatch.Create( JsonNode.Parse( source ), JsonNode.Parse( target ) ) );

        Assert.Contains( $"'{path}'", elementError.Message );
        Assert.AreEqual( elementError.Message, nodeError.Message );

        Assert.IsFalse( JsonMergePatch.TryCreate( ParseElement( source ), ParseElement( target ), out var element ) );
        Assert.AreEqual( JsonValueKind.Undefined, element.ValueKind );

        Assert.IsFalse( JsonMergePatch.TryCreate( JsonNode.Parse( source ), JsonNode.Parse( target ), out var node ) );
        Assert.IsNull( node );

        AssertSameText( omitted, CreateElement( source, target, MergePatchNullHandling.Omit ), "element" );
        AssertSameText( omitted, CreateNode( source, target, MergePatchNullHandling.Omit ), "node" );

        // a failure leaves nothing behind for the next call on this thread
        Assert.AreEqual( """{"a":2}""", CreateElement( """{"a":1}""", """{"a":2}""" ) );
    }

    [TestMethod]
    [DataRow( """{"a":2}""", """{"a":1,"a":2}""", """{}""" )]
    [DataRow( """{"a":1}""", """{"a":1,"a":2}""", """{"a":2}""" )]
    [DataRow( """{"a":1,"a":2}""", """{"a":2}""", """{}""" )]
    [DataRow( """{"a":1,"a":2}""", """{"a":1}""", """{"a":1}""" )]
    [DataRow( """{"a":1,"a":2}""", """{}""", """{"a":null}""" )]
    [DataRow( """{}""", """{"a":null,"a":{"b":null,"b":1}}""", """{"a":{"b":1}}""" )]
    [DataRow( """{"a":{"b":1}}""", """{"a":{"b":2},"a":{"b":1}}""", """{}""" )]
    public void Create_ShouldUseTheLastValue_WhenNamesRepeat( string source, string target, string expected )
    {
        AssertSameText( expected, CreateElement( source, target ), "element" );
    }

    [TestMethod]
    public void Create_ShouldTreatUndefinedSourceAsMissing()
    {
        var target = ParseElement( """{"a":1}""" );

        Assert.AreEqual( """{"a":1}""", JsonMergePatch.Create( default( JsonElement ), target ).GetRawText() );
        Assert.IsTrue( JsonMergePatch.TryCreate( default( JsonElement ), target, out _ ) );
    }

    [TestMethod]
    public void Create_ShouldThrow_WhenArgumentsAreInvalid()
    {
        var source = ParseElement( "{}" );

        Assert.ThrowsExactly<ArgumentException>( () => JsonMergePatch.Create( source, default( JsonElement ) ) );
        Assert.ThrowsExactly<ArgumentException>( () => JsonMergePatch.TryCreate( source, default( JsonElement ), out _ ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => JsonMergePatch.Create( source, source, (MergePatchNullHandling) 9 ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => JsonMergePatch.Create( null, (JsonNode) null, (MergePatchNullHandling) 9 ) );
    }

    [TestMethod]
    public void Create_ShouldNotDependOnTheInputDocuments()
    {
        JsonElement patch;
        JsonElement replaced;

        using ( var source = JsonDocument.Parse( """{"a":1}""" ) )
        using ( var target = JsonDocument.Parse( """{"a":[1,{"b":null}]}""" ) )
        using ( var array = JsonDocument.Parse( "[1]" ) )
        {
            patch = JsonMergePatch.Create( source.RootElement, target.RootElement );
            replaced = JsonMergePatch.Create( source.RootElement, array.RootElement );
        }

        Assert.AreEqual( """{"a":[1,{"b":null}]}""", patch.GetRawText() );
        Assert.AreEqual( "[1]", replaced.GetRawText() );
    }

    [TestMethod]
    public void Create_ShouldNotShareNodes_WithTheDocuments()
    {
        var source = JsonNode.Parse( """{"a":1}""" );
        var target = JsonNode.Parse( """{"a":[1],"b":{"c":[2]}}""" )!;

        var patch = JsonMergePatch.Create( source, target );
        patch["a"]!.AsArray().Add( 9 );
        patch["b"]!["c"]!.AsArray().Add( 9 );

        Assert.AreEqual( """{"a":1}""", source!.ToJsonString() );
        Assert.AreEqual( """{"a":[1],"b":{"c":[2]}}""", target.ToJsonString() );
    }

    // Random documents, checked against the algorithm in the RFC

    [TestMethod]
    [DataRow( 1 )]
    [DataRow( 7396 )]
    [DataRow( 20270101 )]
    public void Apply_ShouldMatchTheRfcAlgorithm_OnRandomDocuments( int seed )
    {
        var random = new Random( seed );

        for ( var i = 0; i < 5_000; i++ )
        {
            var target = RandomText( random );
            var patch = RandomText( random );
            var expected = RfcMergePatch( JsonNode.Parse( target ), JsonNode.Parse( patch ) );

            foreach ( var (name, result) in ApplyEveryWay( target, patch ) )
                Assert.IsTrue( JsonNode.DeepEquals( expected, JsonNode.Parse( result ) ), $"{name}: {target} with {patch} gave {result}" );
        }
    }

    [TestMethod]
    [DataRow( 2 )]
    [DataRow( 6902 )]
    [DataRow( 20270102 )]
    public void Create_ShouldRoundTrip_OnRandomDocuments( int seed )
    {
        var random = new Random( seed );
        var exact = 0;
        var inexact = 0;

        for ( var i = 0; i < 5_000; i++ )
        {
            if ( AssertRoundTrip( RandomText( random ), RandomText( random ) ) )
                exact++;
            else
                inexact++;
        }

        // both outcomes are well covered
        Assert.IsGreaterThan( 500, exact );
        Assert.IsGreaterThan( 500, inexact );
    }

    [TestMethod]
    public void ApplyAndCreate_ShouldBeSafe_OnSeveralThreads()
    {
        var source = ParseElement( """{"a":{"b":1,"c":[1,2]},"d":"x"}""" );
        var target = ParseElement( """{"a":{"b":2,"c":[1,2],"e":{"f":1}}}""" );

        Parallel.For( 0, 2_000, _ =>
        {
            var patch = JsonMergePatch.Create( source, target );
            Assert.AreEqual( """{"a":{"b":2,"e":{"f":1}},"d":null}""", patch.GetRawText() );
            Assert.AreEqual( target.GetRawText(), JsonMergePatch.Apply( source, patch ).GetRawText() );
        } );
    }

    // Returns false when the target has a null that a merge patch can't set
    private static bool AssertRoundTrip( string source, string target )
    {
        var sourceNode = JsonNode.Parse( source );
        var targetNode = JsonNode.Parse( target );
        var reachable = Reachable( sourceNode, targetNode );
        var isExact = JsonNode.DeepEquals( reachable, targetNode );
        var message = $"{source} to {target}";

        Assert.AreEqual( isExact, JsonMergePatch.TryCreate( ParseElement( source ), ParseElement( target ), out var element ), message );
        Assert.AreEqual( isExact, JsonMergePatch.TryCreate( JsonNode.Parse( source ), JsonNode.Parse( target ), out var node ), message );

        if ( isExact )
        {
            AssertProduces( element.GetRawText(), targetNode );
            AssertProduces( ToText( node ), targetNode );
        }

        AssertProduces( CreateElement( source, target, MergePatchNullHandling.Omit ), reachable );
        AssertProduces( CreateNode( source, target, MergePatchNullHandling.Omit ), reachable );

        return isExact;

        void AssertProduces( string patch, JsonNode expected )
        {
            var rfc = RfcMergePatch( JsonNode.Parse( source ), JsonNode.Parse( patch ) );
            Assert.IsTrue( JsonNode.DeepEquals( expected, rfc ), $"{message} gave {patch}" );

            foreach ( var (name, result) in ApplyEveryWay( source, patch ) )
                Assert.IsTrue( JsonNode.DeepEquals( expected, JsonNode.Parse( result ) ), $"{name}: {message} gave {patch}, then {result}" );
        }
    }

    // The closest document to the target that a merge patch can produce
    private static JsonNode Reachable( JsonNode source, JsonNode target )
    {
        if ( target is not JsonObject targetObject )
            return target?.DeepClone();

        var result = new JsonObject();
        var sourceObject = source as JsonObject;

        foreach ( var (name, value) in targetObject )
        {
            JsonNode sourceValue = null;
            var exists = sourceObject?.TryGetPropertyValue( name, out sourceValue ) == true;

            if ( value is not null || (exists && sourceValue is null) )
                result[name] = Reachable( sourceValue, value );
        }

        return result;
    }

    // The pseudocode in section 2 of the RFC, line by line
    private static JsonNode RfcMergePatch( JsonNode target, JsonNode patch )
    {
        if ( patch is not JsonObject patchObject )
            return patch?.DeepClone();

        var result = target is JsonObject ? target.DeepClone().AsObject() : [];

        foreach ( var (name, value) in patchObject )
        {
            if ( value is null )
                result.Remove( name );
            else
                result[name] = RfcMergePatch( result[name], value );
        }

        return result;
    }

    private static string RandomText( Random random )
    {
        // mostly objects, because other documents are replaced as a whole
        return ToText( random.Next( 10 ) == 0 ? RandomNode( random, 0 ) : RandomObject( random, 0 ) );
    }

    private static JsonNode RandomNode( Random random, int depth )
    {
        return random.Next( depth >= 4 ? 7 : 11 ) switch
        {
            0 => null,
            1 => random.Next( 3 ),
            2 => random.Next( 3 ) + 0.5,
            3 => true,
            4 => false,
            5 => "",
            6 => new[] { "x", "é", "\"", "\\", "😀" }[random.Next( 5 )],
            7 => new JsonArray( Enumerable.Range( 0, random.Next( 3 ) ).Select( _ => RandomNode( random, depth + 1 ) ).ToArray() ),
            _ => RandomObject( random, depth )
        };
    }

    private static JsonObject RandomObject( Random random, int depth )
    {
        string[] names = ["a", "b", "c", "", "a/b", "q\"q", "é"];
        var result = new JsonObject();

        // now and then, more properties than the search limit
        var extra = random.Next( 20 ) == 0 ? 20 : 0;

        for ( var i = random.Next( 5 ) + extra; i > 0; i-- )
        {
            var name = extra > 0 ? $"n{random.Next( 30 )}" : names[random.Next( names.Length )];
            result[name] = RandomNode( random, depth + 1 );
        }

        return result;
    }

    // Helpers

    private static IEnumerable<(string Name, string Result)> ApplyEveryWay( string target, string patch )
    {
        yield return (nameof( ApplyElement ), ApplyElement( target, patch ));
        yield return (nameof( ApplyWriter ), ApplyWriter( target, patch ));
        yield return (nameof( ApplyNode ), ApplyNode( target, patch ));
        yield return (nameof( ApplyNodeWithElement ), ApplyNodeWithElement( target, patch ));
    }

    private static string ApplyElement( string target, string patch ) =>
        JsonMergePatch.Apply( ParseElement( target ), ParseElement( patch ) ).GetRawText();

    private static string ApplyWriter( string target, string patch )
    {
        var buffer = new ArrayBufferWriter<byte>();

        using ( var writer = new Utf8JsonWriter( buffer ) ) // validates what is written
            JsonMergePatch.Apply( ParseElement( target ), ParseElement( patch ), writer );

        return Encoding.UTF8.GetString( buffer.WrittenSpan );
    }

    private static string ApplyNode( string target, string patch )
    {
        var patchNode = JsonNode.Parse( patch );
        var result = JsonMergePatch.Apply( JsonNode.Parse( target ), patchNode );

        AssertSameText( patch, ToText( patchNode ), "the patch is unchanged" );
        return ToText( result );
    }

    private static string ApplyNodeWithElement( string target, string patch ) =>
        ToText( JsonMergePatch.Apply( JsonNode.Parse( target ), ParseElement( patch ) ) );

    private static string CreateElement( string source, string target, MergePatchNullHandling nullHandling = MergePatchNullHandling.Throw ) =>
        JsonMergePatch.Create( ParseElement( source ), ParseElement( target ), nullHandling ).GetRawText();

    private static string CreateNode( string source, string target, MergePatchNullHandling nullHandling = MergePatchNullHandling.Throw ) =>
        ToText( JsonMergePatch.Create( JsonNode.Parse( source ), JsonNode.Parse( target ), nullHandling ) );

    private static JsonElement ParseElement( string json )
    {
        using var document = JsonDocument.Parse( json );
        return document.RootElement.Clone();
    }

    private static string ToText( JsonNode node ) => node?.ToJsonString() ?? "null";

    // Compares the text without whitespace and escapes, so property order and number format count
    private static void AssertSameText( string expected, string actual, string message )
    {
        Assert.AreEqual( JsonSerializer.Serialize( ParseElement( expected ) ), JsonSerializer.Serialize( ParseElement( actual ) ), message );
    }
}
