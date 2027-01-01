using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Path.Query;

[TestClass]
public class JsonPathDescentTests : JsonTestBase
{
    [TestMethod]
    [DataRow( "$..", typeof( JsonDocument ) )]
    [DataRow( "$..", typeof( JsonNode ) )]
    public void Descent( string query, Type sourceType )
    {
        // consensus: none

        const string json = """
        [
            {"a": {"b": "c"}},
            [0, 1]
        ]
        """;

        var source = GetDocumentAdapter( sourceType, json );

        Assert.ThrowsExactly<NotSupportedException>( () => _ = source.Select( query ).ToList() );
    }

    [TestMethod]
    [DataRow( "$..*", typeof( JsonDocument ) )]
    [DataRow( "$..*", typeof( JsonNode ) )]
    public void DescentOnNestedArrays( string query, Type sourceType )
    {
        const string json = """
        [
            [0],
            [1]
        ]
        """;

        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query ).ToList();
        var expected = new[]
        {
            source.FromJsonPathPointer( "$[0]" ),
            source.FromJsonPathPointer( "$[1]" ),
            source.FromJsonPathPointer( "$[0][0]" ),
            source.FromJsonPathPointer( "$[1][0]" )
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$.key..", typeof( JsonDocument ) )]
    [DataRow( "$.key..", typeof( JsonNode ) )]
    public void DescentAfterDotNotation( string query, Type sourceType )
    {
        // consensus: NOT_SUPPORTED

        const string json = """
        {
            "some key": "value",
            "key": {
                "complex": "string",
                "primitives": [0, 1]
            }
        }
        """;

        var source = GetDocumentAdapter( sourceType, json );

        Assert.ThrowsExactly<NotSupportedException>( () => _ = source.Select( query ).ToList() );
    }

    [TestMethod]
    [DataRow( "$..[1].key", typeof( JsonDocument ) )]
    [DataRow( "$..[1].key", typeof( JsonNode ) )]
    public void DotNotationAfterBracketNotationAfterDescent( string query, Type sourceType )
    {
        // consensus: [200, 42, 500]

        const string json = """
        {
          "k": [
            {
              "key": "some value"
            },
            {
              "key": 42
            }
          ],
          "kk": [
            [
              {
                "key": 100
              },
              {
                "key": 200
              },
              {
                "key": 300
              }
            ],
            [
              {
                "key": 400
              },
              {
                "key": 500
              },
              {
                "key": 600
              }
            ]
          ],
          "key": [
            0,
            1
          ]
        }
        """;

        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query ).ToList();
        var expected = new[]
        {
            source.FromJsonPathPointer( "$.k[1].key" ),
            source.FromJsonPathPointer( "$.kk[0][1].key" ),
            source.FromJsonPathPointer( "$.kk[1][1].key" ),
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }
}
