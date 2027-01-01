using System;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Pointer;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Pointer;

[TestClass]
public class JsonPathPointerTests : JsonTestBase
{
    [TestMethod]
    [DataRow( "$.message", "The operation was successful" )]
    [DataRow( "$.status", 200 )]
    [DataRow( "$.timestamp['$date']", "2021-07-24T20:14:06.613Z" )]
    [DataRow( "$.assets[0].hash", "22e1ea7a1c694262159271851eb6cff001fb39bf8e5edc795a345a771b2c3ffc" )]
    [DataRow( "$.assets[0].asset['code']", "#load" )]
    public void ValueFromJsonPathPointer( string pointer, object expected )
    {
        // arrange
        const string json =
            """
            {
                "message": "The operation was successful",
                "status": 200,
                "timestamp": {
                    "$date": "2021-07-24T20:14:06.613Z"
                },
                "assets": [
                {
                    "hash": "22e1ea7a1c694262159271851eb6cff001fb39bf8e5edc795a345a771b2c3ffc",
                    "owners": [],
                    "asset": {
                        "code": "#load"
                    },
                    "votes": []
                }
                ]
            }
            """;

        var document = JsonDocument.Parse( json );

        // act
        var target = document.RootElement.FromJsonPathPointer( pointer );

        object result = target.ValueKind switch
        {
            JsonValueKind.String => target.GetString(),
            JsonValueKind.Number => target.GetInt32(),
            _ => target.GetRawText()
        };

        // assert
        Assert.AreEqual( expected, result );
    }

    [TestMethod]
    [DataRow( "$.a[-1]", true )]
    [DataRow( "$", true )]
    [DataRow( "$.a[2]", false )]
    [DataRow( "$.a['0']", false )] // a name is not an index in a path
    [DataRow( "$[0]", false )]
    public void TryGetFromPointer_reports_if_the_location_exists( string pointer, bool expected )
    {
        const string json = """{"a":[1,2],"0":3}""";
        using var document = JsonDocument.Parse( json );

        Assert.AreEqual( expected, JsonPathPointer<JsonElement>.TryGetFromPointer( document.RootElement, pointer, out _ ) );
        Assert.AreEqual( expected, JsonPathPointer<JsonNode>.TryGetFromPointer( JsonNode.Parse( json ), pointer, out _ ) );
    }

    [TestMethod]
    [DataRow( "$.*" )]
    [DataRow( "$..a" )]
    [DataRow( "$.a[0,1]" )]
    [DataRow( "$.a[" )]
    [DataRow( "a" )]
    [DataRow( "" )]
    public void Unsupported_paths_are_only_an_error_for_FromPointer( string pointer )
    {
        var node = JsonNode.Parse( """{"a":[1,2]}""" );

        Assert.IsFalse( JsonPathPointer<JsonNode>.TryGetFromPointer( node, pointer, out var value ) );
        Assert.IsNull( value );
        Assert.ThrowsExactly<NotSupportedException>( () => JsonPathPointer<JsonNode>.FromPointer( node, pointer ) );
    }

    [TestMethod]
    public void Extensions_find_the_value()
    {
        const string json = """{"a":[1,{"b c":2}],"n":null}""";
        using var document = JsonDocument.Parse( json );
        var element = document.RootElement;
        var node = JsonNode.Parse( json );

        foreach ( var path in new[] { "$.a[1]['b c']", "$['a'][-1]['b c']" } )
        {
            Assert.AreEqual( 2, element.FromJsonPathPointer( path ).GetInt32() );
            Assert.AreEqual( 2, document.FromJsonPathPointer( path ).GetInt32() );
            Assert.AreEqual( 2, node.FromJsonPathPointer( path ).GetValue<int>() );

            Assert.IsTrue( element.TryGetFromJsonPathPointer( path, out var fromElement ) );
            Assert.IsTrue( document.TryGetFromJsonPathPointer( path, out var fromDocument ) );
            Assert.IsTrue( node.TryGetFromJsonPathPointer( path, out var fromNode ) );

            Assert.AreEqual( 2, fromElement.GetInt32() );
            Assert.AreEqual( 2, fromDocument.GetInt32() );
            Assert.AreEqual( 2, fromNode.GetValue<int>() );
        }

        Assert.AreSame( node, node.FromJsonPathPointer( "$" ) );
    }

    [TestMethod]
    public void Extensions_tell_a_missing_value_from_null()
    {
        const string json = """{"n":null}""";
        using var document = JsonDocument.Parse( json );
        var element = document.RootElement;
        var node = JsonNode.Parse( json );

        Assert.AreEqual( JsonValueKind.Undefined, element.FromJsonPathPointer( "$.x" ).ValueKind );
        Assert.AreEqual( JsonValueKind.Undefined, document.FromJsonPathPointer( "$.x" ).ValueKind );
        Assert.IsNull( node.FromJsonPathPointer( "$.x" ) );

        Assert.IsFalse( element.TryGetFromJsonPathPointer( "$.x", out _ ) );
        Assert.IsFalse( document.TryGetFromJsonPathPointer( "$.x", out _ ) );
        Assert.IsFalse( node.TryGetFromJsonPathPointer( "$.x", out _ ) );

        Assert.IsTrue( element.TryGetFromJsonPathPointer( "$.n", out var fromElement ) );
        Assert.IsTrue( document.TryGetFromJsonPathPointer( "$.n", out var fromDocument ) );
        Assert.IsTrue( node.TryGetFromJsonPathPointer( "$.n", out var fromNode ) );

        Assert.AreEqual( JsonValueKind.Null, fromElement.ValueKind );
        Assert.AreEqual( JsonValueKind.Null, fromDocument.ValueKind );
        Assert.IsNull( fromNode );
    }

    [TestMethod]
    [DataRow( "$.*" )]
    [DataRow( "$..a" )]
    [DataRow( "$.a[0,1]" )]
    [DataRow( "$.a[" )]
    [DataRow( "/a/0" )]
    [DataRow( "" )]
    public void Extensions_reject_unsupported_paths( string path )
    {
        const string json = """{"a":[1,2]}""";
        using var document = JsonDocument.Parse( json );
        var element = document.RootElement;
        var node = JsonNode.Parse( json );

        Assert.IsFalse( element.TryGetFromJsonPathPointer( path, out _ ) );
        Assert.IsFalse( document.TryGetFromJsonPathPointer( path, out _ ) );
        Assert.IsFalse( node.TryGetFromJsonPathPointer( path, out _ ) );

        Assert.ThrowsExactly<NotSupportedException>( () => element.FromJsonPathPointer( path ) );
        Assert.ThrowsExactly<NotSupportedException>( () => document.FromJsonPathPointer( path ) );
        Assert.ThrowsExactly<NotSupportedException>( () => node.FromJsonPathPointer( path ) );
    }

    [TestMethod]
    public void Extensions_reject_a_null_path()
    {
        using var document = JsonDocument.Parse( "{}" );
        var element = document.RootElement;
        var node = JsonNode.Parse( "{}" );

        Assert.ThrowsExactly<ArgumentNullException>( () => element.FromJsonPathPointer( null ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => document.FromJsonPathPointer( null ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => node.FromJsonPathPointer( null ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => element.TryGetFromJsonPathPointer( null, out _ ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => document.TryGetFromJsonPathPointer( null, out _ ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => node.TryGetFromJsonPathPointer( null, out _ ) );
    }
}
