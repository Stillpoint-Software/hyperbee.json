using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Path.Query;

// https://www.rfc-editor.org/rfc/rfc9535.html#section-2.3.5.2.2

[TestClass]
public class JsonPathFilterComparisonTests
{
    [TestMethod]
    // integers and decimals in one array
    [DataRow( "$[?@ < 10.7]", "[5,10.5,20]", "[5,10.5]" )]
    [DataRow( "$[?@ <= 10.5]", "[5,10.5,20]", "[5,10.5]" )]
    [DataRow( "$[?@ > 10.7]", "[5,10.5,20]", "[20]" )]
    [DataRow( "$[?@ >= 20.0]", "[5,10.5,20]", "[20]" )]
    [DataRow( "$[?@ < 11]", "[5,10.5,20]", "[5,10.5]" )]
    [DataRow( "$[?@ == 5.0]", "[5,10.5,20]", "[5]" )]
    // the literal on the left
    [DataRow( "$[?10 > @]", "[5,10.5,20]", "[5]" )]
    [DataRow( "$[?10 < @]", "[5,10.5,20]", "[10.5,20]" )]
    [DataRow( "$[?10.7 >= @]", "[5,10.5,20]", "[5,10.5]" )]
    [DataRow( "$[?10.7 <= @]", "[5,10.5,20]", "[20]" )]
    [DataRow( "$[?'b' > @]", "['a','b','c']", "['a']" )]
    [DataRow( "$[?'b' <= @]", "['a','b','c']", "['b','c']" )]
    // both sides are queries
    [DataRow( "$[?@[0] < @[1]]", "[[5,10.5],[10.5,5],[20,20]]", "[[5,10.5]]" )]
    [DataRow( "$[?@[0] > @[1]]", "[[5,10.5],[10.5,5],[20,20]]", "[[10.5,5]]" )]
    [DataRow( "$[?@[0] >= @[1]]", "[[5,10.5],[10.5,5],[20,20]]", "[[10.5,5],[20,20]]" )]
    // functions
    [DataRow( "$[?length(@) < 2.5]", "['a','abc']", "['a']" )]
    [DataRow( "$[?2 < length(@)]", "['a','abc']", "['abc']" )]
    // integers that a float can't hold
    [DataRow( "$[?@ == 3000000001]", "[3000000001,3000000002]", "[3000000001]" )]
    [DataRow( "$[?@ < 3000000002]", "[3000000001,3000000002]", "[3000000001]" )]
    [DataRow( "$[?@ == 9007199254740991]", "[9007199254740990,9007199254740991]", "[9007199254740991]" )]
    [DataRow( "$[?@ == 16777216.0]", "[16777216,16777217]", "[16777216]" )]
    [DataRow( "$[?value(@) == 3000000001]", "[3000000001,3000000002]", "[3000000001]" )]
    // decimals that a float can't hold
    [DataRow( "$[?@ > 1735660800.5]", "[1735660800.25,1735660800.75]", "[1735660800.75]" )]
    [DataRow( "$[?@ == 123456789.12]", "[123456789.12,123456789.25]", "[123456789.12]" )]
    [DataRow( "$[?@ == 8.95]", "[8.95,8.96]", "[8.95]" )]
    public void Compare_ShouldOrderValues( string query, string source, string expected ) =>
        AssertSelect( query, source, expected );

    [TestMethod]
    // values of different types are not equal, and have no order
    [DataRow( "$[?@[0] < @[1]]", "[['s',1],[1,'s'],[null,1]]", "[]" )]
    [DataRow( "$[?@[0] <= @[1]]", "[['s',1],[1,'s'],[null,1]]", "[]" )]
    [DataRow( "$[?@[0] > @[1]]", "[['s',1],[1,'s'],[null,1]]", "[]" )]
    [DataRow( "$[?@[0] >= @[1]]", "[['s',1],[1,'s'],[null,1]]", "[]" )]
    [DataRow( "$[?@[0] != @[1]]", "[['s',1],[1,'s'],[null,1]]", "[['s',1],[1,'s'],[null,1]]" )]
    [DataRow( "$[?length(@) < 'x']", "['a']", "[]" )]
    [DataRow( "$[?'x' > length(@)]", "['a']", "[]" )]
    // objects and arrays are equal or not, and have no order
    [DataRow( "$[?@ < true]", "[true,{'x':1}]", "[]" )]
    [DataRow( "$[?@ <= true]", "[true,{'x':1}]", "[true]" )]
    [DataRow( "$[?false < @]", "[false,{'x':1}]", "[]" )]
    [DataRow( "$[?@[0] < @[1]]", "[[{'x':1},{'x':2}],[[1],[2]]]", "[]" )]
    [DataRow( "$[?@[0] <= @[1]]", "[[{'x':1},{'x':1}],[[1],[2]]]", "[[{'x':1},{'x':1}]]" )]
    // a missing member has no value
    [DataRow( "$[?@.a < @.b]", "[{'b':3},{'a':3},{}]", "[]" )]
    [DataRow( "$[?@.a > @.b]", "[{'b':3},{'a':3},{}]", "[]" )]
    [DataRow( "$[?@.a <= @.b]", "[{'b':3},{'a':3},{}]", "[{}]" )]
    [DataRow( "$[?@.a == null]", "[{'a':null},{}]", "[{'a':null}]" )]
    [DataRow( "$[?null == @.a]", "[{'a':null},{}]", "[{'a':null}]" )]
    [DataRow( "$[?1 < @.a]", "[{'a':2},{}]", "[{'a':2}]" )]
    // a function result that has no value
    [DataRow( "$[?length(@.a) < 3]", "[{'a':'xy'},{'a':5},{}]", "[{'a':'xy'}]" )]
    [DataRow( "$[?length(@.a) == 0]", "[{'a':''},{'a':5},{}]", "[{'a':''}]" )]
    [DataRow( "$[?3 > length(@.a)]", "[{'a':'xy'},{'a':5},{}]", "[{'a':'xy'}]" )]
    public void Compare_ShouldNotOrderUnrelatedValues( string query, string source, string expected ) =>
        AssertSelect( query, source, expected );

    [TestMethod]
    [DataRow( "$[?!@.a && @.b]", "[{'b':1}]" )]
    [DataRow( "$[?!@.a || @.b]", "[{'a':1,'b':1},{'b':1},{}]" )]
    [DataRow( "$[?@.b && !@.a]", "[{'b':1}]" )]
    [DataRow( "$[?!(@.a) && @.b]", "[{'b':1}]" )]
    [DataRow( "$[?!@.a && !@.b]", "[{}]" )]
    [DataRow( "$[?!@.a && @.b || @.a]", "[{'a':1,'b':1},{'a':1},{'b':1}]" )]
    [DataRow( "$[?!(@.a && @.b)]", "[{'a':1},{'b':1},{}]" )]
    [DataRow( "$[?!@.a == 1 && @.b]", "[{'b':1}]" )]
    public void Not_ShouldBindTighterThanAndOr( string query, string expected ) =>
        AssertSelect( query, "[{'a':1,'b':1},{'a':1},{'b':1},{}]", expected );

    [TestMethod]
    // a group ends at its own closing paren, and not at the paren of a function or an inner group
    [DataRow( "$[?((@.a || @.b) && @.c)]", "[{'b':1,'c':1}]" )]
    [DataRow( "$[?(@.c && (@.a || @.b))]", "[{'b':1,'c':1}]" )]
    [DataRow( "$[?((@.a)) && @.b]", "[{'a':1,'b':1}]" )]
    [DataRow( "$[?!((@.a)) && @.b]", "[{'b':1,'c':1}]" )]
    [DataRow( "$[?!( ( @.a ) ) && @.b]", "[{'b':1,'c':1}]" )]
    [DataRow( "$[?!('b' == length(@.a)) && @.c]", "[{'b':1,'c':1},{'c':'x'}]" )]
    [DataRow( "$[?(1 == length(@.c)) || @.a]", "[{'a':1,'b':1},{'a':1},{'c':'x'}]" )]
    [DataRow( "$[?(1 == length(value(@.c))) || @.a]", "[{'a':1,'b':1},{'a':1},{'c':'x'}]" )]
    [DataRow( "$[?(length(@.c) == 1) || @.a]", "[{'a':1,'b':1},{'a':1},{'c':'x'}]" )]
    public void Group_ShouldEndAtItsClosingParen( string query, string expected ) =>
        AssertSelect( query, "[{'a':1,'b':1},{'a':1},{'b':1,'c':1},{'c':'x'}]", expected );

    [TestMethod]
    // value() gives the value of the node, whatever its type
    [DataRow( "$[?value(@.a) == null]", "[{'a':null}]" )]
    [DataRow( "$[?value(@.a) == @.a]", "[{'a':null},{'a':[1]},{'a':{'x':1}},{'a':true},{}]" )]
    [DataRow( "$[?value(@.a) == true]", "[{'a':true}]" )]
    [DataRow( "$[?length(value(@.a)) == 1]", "[{'a':[1]},{'a':{'x':1}}]" )]
    [DataRow( "$[?value(@.*) == @.b]", "[{}]" )]
    public void Value_ShouldReturnTheNodeValue( string query, string expected ) =>
        AssertSelect( query, "[{'a':null},{'a':[1]},{'a':{'x':1}},{'a':true},{}]", expected );

    [TestMethod]
    public void Compare_ShouldReadNodesThatWereCreatedInCode()
    {
        var array = new JsonArray( 5, 5L, 5.5, 5.5F, 5.5M, (short) 5, 'x', "x", new DateTime( 2026, 1, 2, 0, 0, 0, DateTimeKind.Utc ) );

        Assert.AreEqual( 6, array.Select( "$[?@ >= 5]" ).Count() );
        Assert.AreEqual( 3, array.Select( "$[?@ == 5.5]" ).Count() );
        Assert.AreEqual( 2, array.Select( "$[?@ == 'x']" ).Count() );
        Assert.AreEqual( 1, array.Select( "$[?@ == '2026-01-02T00:00:00Z']" ).Count() );
    }

    [TestMethod]
    [DataRow( "$.store.book[?(length(@.author) > 5)]", 2 )]
    [DataRow( "$.store.book[?(length(@.author) > 10)]", 1 )]
    [DataRow( "$.store.book[?length(@.author) > 10]", 1 )]
    public void Length_ShouldCompare_WhenFilterIsInParentheses( string query, int expected )
    {
        const string source = """{ "store": { "book": [ { "author": "Nigel Rees" }, { "author": "Evelyn Waugh" } ] } }""";

        Assert.AreEqual( expected, JsonDocument.Parse( source ).Select( query ).Count() );
        Assert.AreEqual( expected, JsonNode.Parse( source ).Select( query ).Count() );
    }

    private static void AssertSelect( string query, string source, string expected )
    {
        source = source.Replace( '\'', '"' );
        expected = JsonNode.Parse( expected.Replace( '\'', '"' ) )!.ToJsonString();

        var elements = JsonDocument.Parse( source ).Select( query ).Select( x => x.GetRawText() );
        var nodes = JsonNode.Parse( source ).Select( query ).Select( x => x?.ToJsonString() ?? "null" );

        Assert.AreEqual( expected, $"[{string.Join( ",", elements )}]", "JsonElement" );
        Assert.AreEqual( expected, $"[{string.Join( ",", nodes )}]", "JsonNode" );
    }
}
