using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Core;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Core;

[TestClass]
public class JsonElementEqualityTests
{
    private static readonly JsonElementDeepEqualityComparer Comparer = new();

    [TestMethod]
    [DataRow( "1", "1.0", true )]
    [DataRow( "1", "10e-1", true )]
    [DataRow( "100", "1E+2", true )]
    [DataRow( "0", "-0", true )]
    [DataRow( "-0.0", "0e5", true )]
    [DataRow( "0.05", "5e-2", true )]
    [DataRow( "0.50", "0.5", true )]
    [DataRow( "1234.5", "12.345e2", true )]
    [DataRow( "1e007", "10000000", true )]
    [DataRow( "1", "-1", false )]
    [DataRow( "1", "10", false )]
    [DataRow( "1.01", "1.1", false )]
    [DataRow( "101", "1.1", false )]
    [DataRow( "12", "1.2", false )]
    [DataRow( "0.1", "0.10000000000000000001", false )]
    [DataRow( "9007199254740993", "9007199254740992", false )]
    [DataRow( "18446744073709551616", "18446744073709551616.0", true )]
    [DataRow( "1e400", "10e399", true )]
    [DataRow( "1e400", "1e401", false )]
    [DataRow( "1e99999999999", "10e99999999998", true )]
    [DataRow( "1e99999999999999999999", "10e99999999999999999998", true )]
    [DataRow( "1e100000000000000000000", "10e99999999999999999999", true )]
    [DataRow( "0.1e-99999999999999999999", "1e-100000000000000000000", true )]
    [DataRow( "1e1000000000000000000", "10e999999999999999999", true )]
    [DataRow( "1e99999999999999999999", "1e-99999999999999999999", false )]
    [DataRow( "1e99999999999999999999", "1e99999999999999999998", false )]
    [DataRow( "1e99999999999999999999", "1e9999999999999999999", false )]
    [DataRow( "1e99999999999999999999", "2e99999999999999999999", false )]
    [DataRow( "1e99999999999999999999", "1", false )]
    [DataRow( "0e99999999999999999999", "0", true )]
    [DataRow( "null", "null", true )]
    [DataRow( "null", "false", false )]
    [DataRow( "true", "false", false )]
    [DataRow( "\"1\"", "1", false )]
    [DataRow( "\"\\u0061\"", "\"a\"", true )]
    [DataRow( "\"a\"", "\"A\"", false )]
    [DataRow( "\"\"", "\"\"", true )]
    [DataRow( "[]", "{}", false )]
    [DataRow( "[1,2]", "[1,2]", true )]
    [DataRow( "[1,2]", "[2,1]", false )]
    [DataRow( "[1,2]", "[1]", false )]
    [DataRow( "{}", "{}", true )]
    [DataRow( "{\"a\":1}", "{}", false )]
    [DataRow( "{}", "{\"a\":1}", false )]
    [DataRow( "{\"a\":1}", "{\"b\":1}", false )]
    [DataRow( "{\"a\":1}", "{\"a\":2}", false )]
    [DataRow( "{\"\\u0061\":1}", "{\"a\":1}", true )]
    [DataRow( "{\"a\":1,\"b\":[{\"c\":null}]}", "{\"b\":[{\"c\":null}],\"a\":1.0}", true )]
    [DataRow( "{\"a\":1,\"b\":2,\"c\":3}", "{\"a\":1,\"c\":3,\"d\":2}", false )]
    [DataRow( "{\"b\":1,\"a\":2,\"c\":3}", "{\"a\":2,\"b\":1}", false )]
    [DataRow( "{\"a\":2,\"b\":1}", "{\"b\":1,\"a\":2,\"c\":3}", false )]
    [DataRow( "{\"a\":1,\"a\":2}", "{\"a\":1,\"a\":2}", true )]
    [DataRow( "{\"a\":1,\"a\":2}", "{\"a\":2,\"a\":1}", false )]
    [DataRow( "{\"a\":1,\"a\":2}", "{\"a\":2}", false )]
    [DataRow( "{\"a\":1,\"a\":2,\"b\":3}", "{\"b\":3,\"a\":1,\"a\":2}", true )]
    [DataRow( "{\"a\":1,\"a\":2,\"b\":3}", "{\"b\":3,\"a\":2,\"a\":1}", false )]
    [DataRow( "{\"a\":1,\"a\":1,\"b\":3}", "{\"b\":3,\"a\":1,\"c\":1}", false )]
    public void DeepEquals_ShouldCompareContent( string left, string right, bool expected )
    {
        using var leftDocument = JsonDocument.Parse( left );
        using var rightDocument = JsonDocument.Parse( right );
        var (x, y) = (leftDocument.RootElement, rightDocument.RootElement);

        Assert.AreEqual( expected, x.DeepEquals( y ) );
        Assert.AreEqual( expected, y.DeepEquals( x ) );
        Assert.AreEqual( expected, Comparer.Equals( x, y ) );
        Assert.AreEqual( expected, JsonElementEquality.PortableDeepEquals( x, y ) );
        Assert.AreEqual( expected, JsonElementEquality.PortableDeepEquals( y, x ) );

        if ( !HasRepeatedName( x ) && !HasRepeatedName( y ) ) // a JsonObject can't hold one
        {
            Assert.AreEqual( expected, JsonNodeEquality.DeepEquals( JsonNode.Parse( left ), JsonNode.Parse( right ) ) );
            Assert.AreEqual( expected, JsonNodeEquality.PortableDeepEquals( JsonNode.Parse( left ), JsonNode.Parse( right ) ) );
        }

        if ( expected )
        {
            foreach ( var depth in new[] { -1, 0, 1, 2 } )
                Assert.AreEqual( new JsonElementDeepEqualityComparer( depth ).GetHashCode( x ), new JsonElementDeepEqualityComparer( depth ).GetHashCode( y ) );
        }
    }

    [TestMethod]
    public void DeepEquals_ShouldHandleAMissingElement()
    {
        using var document = JsonDocument.Parse( "null" );

        Assert.IsTrue( default( JsonElement ).DeepEquals( default ) );
        Assert.IsFalse( default( JsonElement ).DeepEquals( document.RootElement ) );
        Assert.IsFalse( document.RootElement.DeepEquals( default ) );
        Assert.AreEqual( Comparer.GetHashCode( default ), Comparer.GetHashCode( default ) );
    }

    [TestMethod]
    public void DeepEquals_ShouldAgreeWithDotNet()
    {
        int equal = 0, different = 0;

        for ( var seed = 0; seed < 3_000; seed++ )
        {
            var random = new RandomJson( seed );
            using var left = JsonDocument.Parse( random.Document( 2 ) );
            using var shuffled = JsonDocument.Parse( random.Shuffle( left.RootElement ) );
            using var other = JsonDocument.Parse( random.Document( 2 ) );

            foreach ( var right in new[] { shuffled.RootElement, other.RootElement } )
            {
                var expected = JsonElement.DeepEquals( left.RootElement, right );
                var because = $"{left.RootElement} and {right}";

                Assert.AreEqual( expected, JsonElementEquality.PortableDeepEquals( left.RootElement, right ), because );
                Assert.AreEqual( expected, left.RootElement.DeepEquals( right ), because );
                Assert.AreEqual( expected, JsonNodeEquality.PortableDeepEquals( JsonNode.Parse( left.RootElement.GetRawText() ), JsonNode.Parse( right.GetRawText() ) ), because );

                if ( expected )
                    Assert.AreEqual( Comparer.GetHashCode( left.RootElement ), Comparer.GetHashCode( right ), because );

                _ = expected ? equal++ : different++;
            }
        }

        Assert.IsGreaterThan( 2_999, equal );
        Assert.IsGreaterThan( 2_000, different );
    }

    [TestMethod]
    public void Numbers_ShouldAgreeWithDotNet()
    {
        var random = new Random( 1 );
        var equal = 0;

        for ( var i = 0; i < 200_000; i++ )
        {
            using var left = JsonDocument.Parse( Number() );
            using var right = JsonDocument.Parse( Number() );
            var expected = JsonElement.DeepEquals( left.RootElement, right.RootElement );

            if ( expected != JsonElementEquality.PortableDeepEquals( left.RootElement, right.RootElement ) )
                Assert.Fail( $"{left.RootElement.GetRawText()} and {right.RootElement.GetRawText()} should be {(expected ? "equal" : "different")}" );

            if ( expected && Comparer.GetHashCode( left.RootElement ) != Comparer.GetHashCode( right.RootElement ) )
                Assert.Fail( $"{left.RootElement.GetRawText()} and {right.RootElement.GetRawText()} should have the same hash code" );

            equal += expected ? 1 : 0;
        }

        Assert.IsGreaterThan( 5_000, equal );

        string Number() // few digits, so that many pairs are equal
        {
            var whole = random.Next( 3 ) switch { 0 => "0", 1 => "1", _ => random.Next( 1, 3 ) + new string( '0', random.Next( 3 ) ) };
            var fraction = random.Next( 2 ) == 0 ? "" : "." + new string( '0', random.Next( 3 ) ) + random.Next( 3 );
            var exponent = random.Next( 2 ) == 0 ? "" : "e" + new[] { "", "+", "-" }[random.Next( 3 )] + random.Next( 4 );
            return (random.Next( 4 ) == 0 ? "-" : "") + whole + fraction + exponent;
        }
    }

    [TestMethod]
    public void Comparer_ShouldWorkInASet()
    {
        using var document = JsonDocument.Parse( """[{"id":1,"n":"a"},{"n":"\u0061","id":1.0},{"id":2},[1],[1.0],null]""" );

        Assert.AreEqual( 4, document.RootElement.EnumerateArray().Distinct( Comparer ).Count() );
        Assert.Contains( document.RootElement[4], new HashSet<JsonElement>( document.RootElement.EnumerateArray(), Comparer ) );
    }

    [TestMethod]
    public void HashCode_ShouldStopAtTheDepth()
    {
        using var document = JsonDocument.Parse( """[{"a":{"b":1}},{"a":{"b":2}}]""" );
        var (x, y) = (document.RootElement[0], document.RootElement[1]);

        Assert.AreEqual( new JsonElementDeepEqualityComparer( 1 ).GetHashCode( x ), new JsonElementDeepEqualityComparer( 1 ).GetHashCode( y ) );
        Assert.AreNotEqual( new JsonElementDeepEqualityComparer( 2 ).GetHashCode( x ), new JsonElementDeepEqualityComparer( 2 ).GetHashCode( y ) );
        Assert.IsFalse( new JsonElementDeepEqualityComparer( 1 ).Equals( x, y ) );
    }

    [TestMethod]
    public void Nodes_ShouldBeComparedByContent_WhenTheyAreMadeInCode()
    {
        var parsed = JsonNode.Parse( """{"i":1.0,"s":"x","d":"2024-01-02T03:04:05Z","o":{"X":1},"n":null}""" );
        var made = new JsonObject
        {
            ["n"] = null,
            ["o"] = JsonValue.Create( new { X = 1 } ),
            ["d"] = new DateTime( 2024, 1, 2, 3, 4, 5, DateTimeKind.Utc ),
            ["s"] = "x",
            ["i"] = 1
        };

        foreach ( var equals in new Func<JsonNode, JsonNode, bool>[] { JsonNodeEquality.DeepEquals, JsonNodeEquality.PortableDeepEquals } )
        {
            Assert.IsTrue( equals( parsed, made ) );
            Assert.IsTrue( equals( made, parsed ) );
            Assert.IsTrue( equals( null, null ) );
            Assert.IsFalse( equals( null, 1 ) );
            Assert.IsFalse( equals( 1, null ) );
            Assert.IsFalse( equals( made["i"], made["s"] ) );
        }

        made["i"] = 2;
        Assert.IsFalse( JsonNodeEquality.PortableDeepEquals( parsed, made ) );
    }

    private static bool HasRepeatedName( JsonElement element ) =>
        element.ValueKind == JsonValueKind.Object && element.EnumerateObject().GroupBy( x => x.Name ).Any( x => x.Count() > 1 );
}
