using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Hyperbee.Json.Patch;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Patch;

[TestClass]
public partial class JsonPatchBuilderTests
{
    private enum Color { Red, Green }

    internal record Book( string Title, decimal Price );

    [JsonSourceGenerationOptions( PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase )]
    [JsonSerializable( typeof( Book ) )]
    [JsonSerializable( typeof( JsonPatch ) )]
    internal partial class BookContext : JsonSerializerContext;

    [TestMethod]
    public void Build_WritesPatchDocument()
    {
        var patch = new JsonPatch()
            .Add( "/a", 1 )
            .Remove( "/b" )
            .Replace( "/c", "x" )
            .Move( "/d", "/e" )
            .Copy( "/f", "/g" )
            .Test( "/h", null );

        Assert.AreEqual(
            """[{"op":"add","path":"/a","value":1},{"op":"remove","path":"/b"},{"op":"replace","path":"/c","value":"x"},{"op":"move","path":"/e","from":"/d"},{"op":"copy","path":"/g","from":"/f"},{"op":"test","path":"/h","value":null}]""",
            JsonSerializer.Serialize( patch ) );
    }

    [TestMethod]
    public void Build_WhenArgumentIsNull_Throws()
    {
        Assert.ThrowsExactly<ArgumentNullException>( () => new JsonPatch().Add( null, 1 ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => new JsonPatch().Remove( null ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => new JsonPatch().Move( null, "/a" ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => new JsonPatch().Copy( "/a", null ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => new JsonPatch().Add( "/a", 1, null ) );
    }

    [TestMethod]
    public void Build_WhenFromOperations_CopiesThem()
    {
        List<PatchOperation> operations = [new( PatchOperationType.Add, "/a", null, 1 )];

        var patch = new JsonPatch( operations );
        operations.Clear();

        Assert.AreEqual( 1, patch.Count() );
        Assert.AreEqual( 1, new JsonPatch( patch.Where( x => x.Path == "/a" ) ).Count() );
    }

    public static IEnumerable<object[]> Values =>
    [
        [null, "null"],
        ["text", "\"text\""],
        ['c', "\"c\""],
        [true, "true"],
        [(byte) 1, "1"],
        [(sbyte) -1, "-1"],
        [(short) -2, "-2"],
        [(ushort) 2, "2"],
        [3, "3"],
        [3u, "3"],
        [4L, "4"],
        [4UL, "4"],
        [1.5f, "1.5"],
        [2.5d, "2.5"],
        [3.50m, "3.50"],
        [Guid.Empty, "\"00000000-0000-0000-0000-000000000000\""],
        [new DateTime( 2027, 1, 2, 3, 4, 5, DateTimeKind.Utc ), "\"2027-01-02T03:04:05Z\""],
        [new DateTimeOffset( 2027, 1, 2, 3, 4, 5, TimeSpan.Zero ), "\"2027-01-02T03:04:05+00:00\""],
        [Color.Green, "1"],
        [new[] { 1, 2 }, "[1,2]"],
        [new Dictionary<string, int> { ["x"] = 1 }, """{"x":1}"""],
        [new Book( "a", 1.5m ), """{"Title":"a","Price":1.5}"""],
        [JsonNode.Parse( """{"x":[1]}""" ), """{"x":[1]}"""],
        [JsonDocument.Parse( """{"x":[1]}""" ).RootElement, """{"x":[1]}"""],
        [JsonDocument.Parse( """{"x":[1]}""" ), """{"x":[1]}"""]
    ];

    [TestMethod]
    [DynamicData( nameof( Values ) )]
    public void Apply_ConvertsEveryKindOfValue( object value, string expected )
    {
        var node = new JsonArray( "old" );

        new JsonPatch()
            .Replace( "/0", value )
            .Add( "/-", value )
            .Test( "/0", value )
            .Test( "/1", value )
            .Apply( node );

        Assert.AreEqual( $"[{expected},{expected}]", node.ToJsonString() );

        // The same patch, after it has been written and read.
        var patch = JsonSerializer.Deserialize<JsonPatch>( JsonSerializer.Serialize( new JsonPatch().Add( "/-", value ) ) );
        Assert.IsTrue( JsonNode.DeepEquals( JsonNode.Parse( $"[{expected}]" ), patch!.ApplyTo( new JsonArray() ) ) );
    }

    [TestMethod]
    public void Apply_WhenObjectValueChangesLater_KeepsTheFirstResult()
    {
        var value = new Dictionary<string, int> { ["x"] = 1 };
        var patch = new JsonPatch().Add( "/a", value );

        patch.Apply( new JsonObject() );
        value["x"] = 2;

        Assert.AreEqual( """{"a":{"x":1}}""", patch.ApplyTo( new JsonObject() )!.ToJsonString() );
    }

    [TestMethod]
    public void Build_WithTypeInfo_UsesItsOptions()
    {
        var typeInfo = BookContext.Default.Book;
        var node = new JsonObject { ["old"] = 1 };

        new JsonPatch()
            .Add( "/new", new Book( "a", 1 ), typeInfo )
            .Replace( "/old", new Book( "b", 2 ), typeInfo )
            .Test( "/old", new Book( "b", 2 ), typeInfo )
            .Apply( node );

        Assert.AreEqual( """{"old":{"title":"b","price":2},"new":{"title":"a","price":1}}""", node.ToJsonString() );
    }

    [TestMethod]
    public void Serialize_WithSourceGeneration_RoundTrips()
    {
        // The context does not know int, string or JsonElement, and the patch does not need it to.
        var json = JsonSerializer.Serialize( new JsonPatch().Add( "/a", 1 ).Add( "/b", "x" ).Add( "/c", new JsonArray( 1 ) ), BookContext.Default.JsonPatch );
        var patch = JsonSerializer.Deserialize( json, BookContext.Default.JsonPatch );

        Assert.AreEqual( """{"a":1,"b":"x","c":[1]}""", patch!.ApplyTo( new JsonObject() )!.ToJsonString() );
        Assert.AreEqual( json, JsonSerializer.Serialize( patch, BookContext.Default.JsonPatch ) );
    }

    [TestMethod]
    public void Serialize_UsesTheCallersOptions()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            NumberHandling = JsonNumberHandling.WriteAsString,
            Converters = { new JsonStringEnumConverter() }
        };

        var patch = new JsonPatch().Add( "/a", Color.Green ).Add( "/b", new Book( "x", 1 ) ).Add( "/c", 5 );

        Assert.AreEqual(
            """[{"op":"add","path":"/a","value":"Green"},{"op":"add","path":"/b","value":{"title":"x","price":"1"}},{"op":"add","path":"/c","value":"5"}]""",
            JsonSerializer.Serialize( patch, options ) );
    }

    [TestMethod]
    public void Deserialize_WhenDuplicatesAreNotAllowed_RejectsThemInValues()
    {
        // The option is new in .NET 10, so the netstandard2.1 build cannot read it.
        if ( typeof( JsonPatch ).Assembly.GetCustomAttribute<TargetFrameworkAttribute>()!.FrameworkName.StartsWith( ".NETStandard" ) )
            Assert.Inconclusive( "Not available in the netstandard2.1 build." );

        const string json = """[{"op":"add","path":"/a","value":{"x":1,"x":2}}]""";

        Assert.IsNotNull( JsonSerializer.Deserialize<JsonPatch>( json ) );
        Assert.Throws<JsonException>( () => JsonSerializer.Deserialize<JsonPatch>( json, new JsonSerializerOptions { AllowDuplicateProperties = false } ) );
    }
}
