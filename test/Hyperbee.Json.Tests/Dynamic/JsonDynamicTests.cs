using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Hyperbee.Json.Dynamic;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Dynamic;

[TestClass]
public class JsonDynamicTests : JsonTestBase
{
    static readonly JsonSerializerOptions SerializerOptions = new() { Converters = { new DynamicJsonConverter() } };

    private enum Thing
    {
        ThisThing,
        ThatThing
    }

    [TestMethod]
    public void DynamicHelperConvert()
    {
        var source = GetDocument<JsonDocument>();
        var element = JsonDynamicHelper.ConvertToDynamic( source );

        var book = element.store.book[0];
        var author = book.author;
        var price = book.price;

        var path = book.Path();

        Assert.IsTrue( price == 8.95 );
        Assert.IsTrue( author == "Nigel Rees" );
        Assert.AreEqual( "$['store']['book'][0]", path );
    }

    [TestMethod]
    public void DynamicSerializerConverter()
    {
        var jobject = JsonSerializer.Deserialize<dynamic>( ReadJsonString(), SerializerOptions );

        jobject!.store.thing = Thing.ThatThing;

        var output = JsonSerializer.Serialize<dynamic>( jobject, SerializerOptions ) as string;

        Assert.IsTrue( jobject.store.bicycle.color == "red" );
        Assert.IsTrue( jobject.store.thing == Thing.ThatThing );
        Assert.IsNotNull( output );
        Assert.Contains( "ThatThing", output );
    }

    [TestMethod]
    public void DynamicModifyExistingProperty()
    {
        var jobject = JsonSerializer.Deserialize<dynamic>( ReadJsonString(), SerializerOptions );

        jobject.store.book[0].price = 9.99;

        var modifiedPrice = jobject.store.book[0].price;

        Assert.AreEqual( 9.99, modifiedPrice );
    }

    [TestMethod]
    public void DynamicAddNewProperty()
    {
        var jobject = JsonSerializer.Deserialize<dynamic>( ReadJsonString(), SerializerOptions );

        jobject.store.newProperty = "NewValue";

        var newValue = jobject.store.newProperty;

        Assert.AreEqual( "NewValue", newValue );
    }

    [TestMethod]
    public void DynamicArrayAccessOutOfBounds()
    {
        var jobject = JsonSerializer.Deserialize<dynamic>( ReadJsonString(), SerializerOptions );

        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () =>
        {
            _ = jobject.store.book[10];
        } );
    }

    [TestMethod]
    [DataRow( "[1,null,\"x\",true,[],{}]" )]
    [DataRow( "{\"a\":[1,null,{\"b\":[[2.5]]}],\"c\":null}" )]
    [DataRow( "{\"d\":\"2024-01-02T03:04:05Z\"}" )]
    [DataRow( "null" )]
    [DataRow( "5" )]
    [DataRow( "\"text\"" )]
    public void Converter_ShouldWriteWhatItReads( string json )
    {
        var value = JsonSerializer.Deserialize<dynamic>( json, SerializerOptions );

        Assert.AreEqual( json, JsonSerializer.Serialize<dynamic>( value, SerializerOptions ) );
    }

    [TestMethod]
    public void Converter_ShouldWriteEveryTypeAsJson()
    {
        using var document = JsonDocument.Parse( "{\"e\":1}" );

        var cases = new (object Value, string Expected)[]
        {
            (5, "5"), ((byte) 5, "5"), ((short) -5, "-5"), (5u, "5"), (ulong.MaxValue, "18446744073709551615"),
            (1.5f, "1.5"), (1.5m, "1.5"), (1.50m, "1.50"), ('c', "\"c\""), (Thing.ThatThing, "\"ThatThing\""),
            (Guid.Empty, "\"00000000-0000-0000-0000-000000000000\""),
            (new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Utc ), "\"2024-01-02T03:04:05Z\""),
            (new DateTimeOffset( 2024, 1, 2, 3, 4, 5, TimeSpan.Zero ), "\"2024-01-02T03:04:05+00:00\""),
            (TimeSpan.FromMinutes( 1 ), "\"00:01:00\""), (new byte[] { 1, 2 }, "\"AQI=\""),
            (new[] { 1, 2 }, "[1,2]"), (new[] { "a", null }, "[\"a\",null]"), (new List<int> { 1 }, "[1]"),
            (new Dictionary<string, int> { ["q"] = 1 }, "{\"q\":1}"), (new { X = 1, Y = new object[] { 2, Thing.ThisThing } }, "{\"X\":1,\"Y\":[2,\"ThisThing\"]}"),
            (new object(), "{}"), (document, "{\"e\":1}"), (document.RootElement, "{\"e\":1}"),
            (JsonNode.Parse( "{\"n\":[1]}" ), "{\"n\":[1]}"), (JsonNode.Parse( "[null]" ), "[null]"),
            (JsonDynamicHelper.ConvertToDynamic( document ), "{\"e\":1}"), (JsonDynamicHelper.ConvertToDynamic( JsonNode.Parse( "[1]" ) ), "[1]")
        };

        foreach ( var (value, expected) in cases )
        {
            dynamic root = new ExpandoObject();
            root.value = value;

            Assert.AreEqual( $"{{\"value\":{expected}}}", JsonSerializer.Serialize<dynamic>( root, SerializerOptions ), value.GetType().Name );
            Assert.AreEqual( $"[{expected}]", JsonSerializer.Serialize<dynamic>( new List<object> { value }, SerializerOptions ), value.GetType().Name );
        }
    }

    [TestMethod]
    public void Converter_ShouldBeSafeToShare_BetweenThreads()
    {
        var calls = 0;
        var converter = new DynamicJsonConverter
        {
            TryReadValueHandler = ( ref Utf8JsonReader reader, JsonTokenType tokenType, JsonSerializerOptions _, string jsonPath, out IConvertible value ) =>
            {
                Interlocked.Increment( ref calls );
                value = tokenType == JsonTokenType.String ? jsonPath : null;
                return value != null;
            }
        };

        var options = new JsonSerializerOptions { Converters = { converter } };

        Parallel.For( 0, 20_000, i =>
        {
            dynamic root = JsonSerializer.Deserialize<dynamic>( $$$"""{"n{{{i}}}":{"a":["x",{"b":"y"}],"c":{{{i}}} }}""", options );
            string json = JsonSerializer.Serialize<dynamic>( root, options );

            Assert.AreEqual( $$$"""{"n{{{i}}}":{"a":["$['n{{{i}}}']['a'][0]",{"b":"$['n{{{i}}}']['a'][1]['b']"}],"c":{{{i}}}""" + "}}", Regex.Unescape( json ) );
        } );

        Assert.AreEqual( 60_000, calls );
    }

    [TestMethod]
    public void Handler_ShouldGetTheNormalizedPath()
    {
        var paths = new List<string>();
        var converter = new DynamicJsonConverter
        {
            TryReadValueHandler = ( ref Utf8JsonReader reader, JsonTokenType tokenType, JsonSerializerOptions _, string jsonPath, out IConvertible value ) =>
            {
                paths.Add( jsonPath );
                value = jsonPath == "$['thing']" ? Enum.Parse<Thing>( reader.GetString()! ) : null;
                return value != null;
            }
        };

        var root = JsonSerializer.Deserialize<dynamic>( """{"thing":"ThatThing","a b":[1,[2],{"c":"x"}],"z":3}""", new JsonSerializerOptions { Converters = { converter } } );

        CollectionAssert.AreEqual( new[] { "$['thing']", "$['a b'][0]", "$['a b'][1][0]", "$['a b'][2]['c']", "$['z']" }, paths );
        Assert.AreEqual( Thing.ThatThing, root!.thing );
    }

    [TestMethod]
    public void DynamicNode_ShouldAcceptAnyValue()
    {
        var node = JsonNode.Parse( """{"a":{"b":1},"list":[0,0]}""" );
        using var document = JsonDocument.Parse( "[7]" );
        var root = JsonDynamicHelper.ConvertToDynamic( node );

        root.copy = root.a;
        root.a.b = 2;
        root.node = new JsonObject { ["z"] = 1 };
        root.element = JsonDynamicHelper.ConvertToDynamic( document );
        root.numbers = new[] { 1, 2 };
        root.none = null;
        root.list[0] = new { X = 1 };
        root.list[1] = Thing.ThatThing;

        Assert.AreEqual( """{"a":{"b":2},"list":[{"X":1},1],"copy":{"b":1},"node":{"z":1},"element":[7],"numbers":[1,2],"none":null}""", node!.ToJsonString() );
        Assert.AreEqual( "$['copy']['b']", root.copy.b.Path() );
    }

    [TestMethod]
    public void DynamicNode_ShouldConvertBetweenNumberTypes()
    {
        var root = JsonDynamicHelper.ConvertToDynamic( JsonNode.Parse( """{"n":123456789.9,"negative":-1.9,"text":"5","big":1e300}""" ) );
        root.i = 5;
        root.d = 2.9;

        Assert.AreEqual( 123456789, (int) root.n );
        Assert.AreEqual( 123456789L, (long) root.n );
        Assert.AreEqual( 123456789.9m, (decimal) root.n );
        Assert.AreEqual( -1, (short) root.negative );
        Assert.AreEqual( -1, (sbyte) root.negative );
        Assert.AreEqual( 5L, (long) root.i );
        Assert.AreEqual( 5.0, (double) root.i );
        Assert.AreEqual( 5m, (decimal) root.i );
        Assert.AreEqual( 5f, (float) root.i );
        Assert.AreEqual( (byte) 2, (byte) root.d );
        Assert.AreEqual( 1e300, (double) root.big );
        Assert.ThrowsExactly<InvalidOperationException>( () => (int) root.text );
        Assert.ThrowsExactly<OverflowException>( () => (byte) root.n );
    }
}
