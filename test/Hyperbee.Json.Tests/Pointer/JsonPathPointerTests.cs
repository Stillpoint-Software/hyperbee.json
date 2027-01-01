using System;
using System.Text.Json;
using System.Text.Json.Nodes;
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
}
