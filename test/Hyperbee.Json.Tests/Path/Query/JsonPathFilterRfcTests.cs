using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AssertExtensions = Hyperbee.Json.Tests.TestSupport.AssertExtensions;

namespace Hyperbee.Json.Tests.Path.Query;

// Rules of RFC 9535 that the compliance suite doesn't cover. Our own additions to the RFC are in JsonPathFilterExtensionTests.
//
// https://www.rfc-editor.org/rfc/rfc9535.html

[TestClass]
public class JsonPathFilterRfcTests
{
    [TestMethod]
    // numbers have no tolerance, and compare by value whatever their notation
    [DataRow( "$[?@ == 0]", "[0,0.0,-0,1e-7,-1e-7]", "[0,0.0,-0]" )]
    [DataRow( "$[?@ == 100]", "[100,1e2,100.0,1.0E+2,100.0000001]", "[100,1e2,100.0,1.0E+2]" )]
    [DataRow( "$[?@ == 1e2]", "[100,100.5]", "[100]" )]
    [DataRow( "$[?@ > 1]", "[1,1.0000001]", "[1.0000001]" )]
    [DataRow( "$[?@ == -0]", "[0,1]", "[0]" )]
    [DataRow( "$[?@ == 9007199254740993]", "[9007199254740992,9007199254740993]", "[9007199254740993]" )]
    [DataRow( "$[?@ > 2147483648]", "[2147483647,2147483648,2147483649]", "[2147483649]" )]
    // only numbers and strings have an order
    [DataRow( "$[?@[0] < @[1]]", "[[false,true],[null,1],[[],[1]],[{},{\"a\":1}]]", "[]" )]
    [DataRow( "$[?@[0] > @[1]]", "[[true,false],[1,null]]", "[]" )]
    [DataRow( "$[?@[0] <= @[1]]", "[[false,true],[true,true],[null,null],[[1],[1]]]", "[[true,true],[null,null],[[1],[1]]]" )]
    // strings are ordered by Unicode scalar value
    [DataRow( "$[?@[0] < @[1]]", "[[\"\uFF61\",\"\U0001F600\"],[\"\U0001F600\",\"\uFF61\"],[\"a\",\"ab\"],[\"Z\",\"a\"]]", "[[\"\uFF61\",\"\U0001F600\"],[\"a\",\"ab\"],[\"Z\",\"a\"]]" )]
    [DataRow( "$[?@ == 'a\\u0062']", "[\"ab\",\"\\u0061b\",\"a\"]", "[\"ab\",\"\\u0061b\"]" )]
    // arrays and objects are equal when their members are equal
    [DataRow( "$[?@[0] == @[1]]", "[[[1],[1.0]],[[1],[2]],[{\"a\":1,\"b\":2},{\"b\":2,\"a\":1e0}],[{\"a\":1},{\"a\":1,\"b\":1}]]", "[[[1],[1.0]],[{\"a\":1,\"b\":2},{\"b\":2,\"a\":1e0}]]" )]
    // a missing member equals only another missing member
    [DataRow( "$[?@.a == @.b]", "[{},{\"a\":1},{\"a\":null},{\"a\":1,\"b\":1}]", "[{},{\"a\":1,\"b\":1}]" )]
    [DataRow( "$[?@.a <= @.b]", "[{},{\"a\":1}]", "[{}]" )]
    [DataRow( "$[?@.a < @.b]", "[{},{\"a\":1}]", "[]" )]
    [DataRow( "$[?@.a == null]", "[{},{\"a\":null}]", "[{\"a\":null}]" )]
    // a query on its own tests that a node exists, whatever its value
    [DataRow( "$[?@.a]", "[{\"a\":false},{\"a\":null},{\"a\":0},{\"a\":\"\"},{}]", "[{\"a\":false},{\"a\":null},{\"a\":0},{\"a\":\"\"}]" )]
    [DataRow( "$[?!@.a]", "[{\"a\":false},{}]", "[{}]" )]
    [DataRow( "$[?@.*]", "[{\"a\":false},{},[],[0],1]", "[{\"a\":false},[0]]" )]
    [DataRow( "$[?@[?@ > 1]]", "[[1],[1,2],2]", "[[1,2]]" )]
    // `!` binds tightest, then the comparisons, `&&` and `||`
    [DataRow( "$[?!@.a && @.b]", "[{\"b\":1},{\"a\":1,\"b\":1},{}]", "[{\"b\":1}]" )]
    [DataRow( "$[?@.a || @.b && @.c]", "[{\"a\":1},{\"b\":1},{\"b\":1,\"c\":1}]", "[{\"a\":1},{\"b\":1,\"c\":1}]" )]
    [DataRow( "$[?(@.a || @.b) && @.c]", "[{\"a\":1},{\"a\":1,\"c\":1},{\"c\":1}]", "[{\"a\":1,\"c\":1}]" )]
    [DataRow( "$[?!(@.a == 1 || @.a == 2)]", "[{\"a\":1},{\"a\":2},{\"a\":3}]", "[{\"a\":3}]" )]
    // the index and the root
    [DataRow( "$[?@[-1] == 3]", "[[1,3],[3,1],[],{\"-1\":3}]", "[[1,3]]" )]
    [DataRow( "$[*][-5]", "[[1,2],[1,2,3,4,5]]", "[1]" )]
    [DataRow( "$[?@.a == $[0].a]", "[{\"a\":1},{\"a\":2},{\"a\":1}]", "[{\"a\":1},{\"a\":1}]" )]
    [DataRow( "$[2147483648:]", "[1,2]", "[]" )]
    [DataRow( "$[-2147483649:1]", "[1,2]", "[1]" )]
    [DataRow( "$[:2147483648]", "[1,2]", "[1,2]" )]
    // a name selects nothing from an array, and a value has no children
    [DataRow( "$['a','b']", "[{\"a\":1,\"b\":2}]", "[]" )]
    [DataRow( "$..['a','b']", "[{\"a\":1,\"b\":2}]", "[1,2]" )]
    [DataRow( "$..*", "1", "[]" )]
    [DataRow( "$[0]..*", "[1]", "[]" )]
    // whitespace between the segments
    [DataRow( "$ [0] .a", "[{\"a\":1}]", "[1]" )]
    [DataRow( "$[?@ .a\n[0] == 1]", "[{\"a\":[1]}]", "[{\"a\":[1]}]" )]
    public void Select_ShouldFollowRfc( string query, string source, string expected ) =>
        FilterAssert.AreSelected( query, source, expected );

    [TestMethod]
    [DataRow( "$[?length(@) == 1]", "[\"\U0001F600\",\"ab\",[1],{\"a\":1},1,null,true]", "[\"\U0001F600\",[1],{\"a\":1}]" )]
    [DataRow( "$[?length(@.a) == length(@.b)]", "[{},{\"a\":1},{\"a\":\"x\"}]", "[{},{\"a\":1}]" )] // no result equals no result
    [DataRow( "$[?length('ab') == @]", "[2,3]", "[2]" )]
    [DataRow( "$[?count(@.*) == 2]", "[[1,2],{\"a\":1,\"b\":1},[1],3]", "[[1,2],{\"a\":1,\"b\":1}]" )]
    [DataRow( "$[?count(@..a) == 2]", "[{\"a\":{\"a\":1}},{\"a\":1}]", "[{\"a\":{\"a\":1}}]" )]
    [DataRow( "$[?count(@['a','a']) == 2]", "[{\"a\":1},{\"b\":1}]", "[{\"a\":1}]" )] // duplicates count
    [DataRow( "$[?value(@..a) == 1]", "[{\"a\":1},{\"b\":{\"a\":1}},{\"a\":1,\"b\":{\"a\":1}}]", "[{\"a\":1},{\"b\":{\"a\":1}}]" )]
    [DataRow( "$[?value(@.a) == @.b]", "[{\"a\":[1],\"b\":[1]},{\"a\":null,\"b\":null},{},{\"a\":1}]", "[{\"a\":[1],\"b\":[1]},{\"a\":null,\"b\":null},{}]" )]
    [DataRow( "$[?length(value(@..a)) == 2]", "[{\"a\":\"xy\"},{\"a\":\"x\"}]", "[{\"a\":\"xy\"}]" )]
    [DataRow( "$[?match(@, 'a|b')]", "[\"a\",\"ab\",\"b\",\"b\\n\",1]", "[\"a\",\"b\"]" )]
    [DataRow( "$[?search(@, 'a.b')]", "[\"xa-bx\",\"a\\nb\",\"a\U0001F600b\"]", "[\"xa-bx\",\"a\U0001F600b\"]" )]
    [DataRow( "$[?match(@.a, @.b)]", "[{\"a\":\"x\",\"b\":\"[xy]\"},{\"a\":\"x\",\"b\":\"y\"},{\"a\":\"x\",\"b\":1}]", "[{\"a\":\"x\",\"b\":\"[xy]\"}]" )]
    [DataRow( "$[?match(@, '[')]", "[\"[\"]", "[]" )] // an invalid pattern is false
    [DataRow( "$[?match(@, '^a$')]", "[\"a\",\"^a$\"]", "[\"^a$\"]" )] // not anchors
    [DataRow( "$[?match(@, '[^a$]')]", "[\"a\",\"$\",\"b\",\"^\"]", "[\"b\",\"^\"]" )] // `^` still negates a class
    [DataRow( "$[?search(@, 'a\\\\$')]", "[\"a$\",\"a\"]", "[\"a$\"]" )] // escaped already
    [DataRow( "$[?!match(@, 'a')]", "[\"a\",\"b\"]", "[\"b\"]" )]
    public void Functions_ShouldFollowRfc( string query, string source, string expected ) =>
        FilterAssert.AreSelected( query, source, expected );

    [TestMethod]
    // the document has no items to test, because an invalid query is an error whatever the document holds
    [DataRow( "$[?@.a ==]" )]
    [DataRow( "$[?@.a = 1]" )]
    [DataRow( "$[?@.a === 1]" )]
    [DataRow( "$[?@.a =~ 'x']" )]
    [DataRow( "$[?@.a &&]" )]
    [DataRow( "$[?&& @.a]" )]
    [DataRow( "$[?@.a & @.b]" )]
    [DataRow( "$[?(@.a]" )]
    [DataRow( "$[?@.a)]" )]
    [DataRow( "$[?]" )]
    [DataRow( "$[?()]" )]
    [DataRow( "$[?@.a @.b]" )]
    [DataRow( "$[?1 == 1 == true]" )]
    [DataRow( "$[?1 < 2 < 3]" )]
    // operands
    [DataRow( "$[?1]" )]
    [DataRow( "$[?'a']" )]
    [DataRow( "$[?!1]" )]
    [DataRow( "$[?@.* == 1]" )]
    [DataRow( "$[?@..a == 1]" )]
    [DataRow( "$[?@[0,1] == 1]" )]
    [DataRow( "$[?@[0:1] == 1]" )]
    [DataRow( "$[?@[?@.a] == 1]" )]
    [DataRow( "$[?(@.a) == 1]" )]
    [DataRow( "$[?(1) == 1]" )]
    [DataRow( "$[?(@.a == 1) == true]" )]
    [DataRow( "$[?!@.a == 1]" )]
    [DataRow( "$[?!!@.a]" )]
    // functions
    [DataRow( "$[?nope(@.a)]" )]
    [DataRow( "$[?Length(@.a) == 1]" )]
    [DataRow( "$[?length(@.a)]" )]
    [DataRow( "$[?length(@.*) == 1]" )]
    [DataRow( "$[?length(@.a == 1) == 1]" )]
    [DataRow( "$[?length(match(@.a, 'a')) == 1]" )]
    [DataRow( "$[?length(@[ 0 ]) == 1]" )]
    [DataRow( "$[?length() == 1]" )]
    [DataRow( "$[?length(@.a, @.b) == 1]" )]
    [DataRow( "$[?length(@.a == 1]" )]
    [DataRow( "$[?length (@.a) == 1]" )]
    [DataRow( "$[?count(1) == 1]" )]
    [DataRow( "$[?count(length(@.a)) == 1]" )]
    [DataRow( "$[?count(@.a)]" )]
    [DataRow( "$[?value('a') == 1]" )]
    [DataRow( "$[?match(@.a, 'a') == true]" )]
    [DataRow( "$[?match(@.*, 'a')]" )]
    [DataRow( "$[?match(@.a)]" )]
    [DataRow( "$[?search(@.a, @.b, @.c)]" )]
    // literals
    [DataRow( "$[?@ == True]" )]
    [DataRow( "$[?@ == nul]" )]
    [DataRow( "$[?@ == .1]" )]
    [DataRow( "$[?@ == +1]" )]
    [DataRow( "$[?@ == 01]" )]
    [DataRow( "$[?@ == 1.]" )]
    [DataRow( "$[?@ == 1e]" )]
    [DataRow( "$[?@ == - 1]" )]
    [DataRow( "$[?@ == NaN]" )]
    [DataRow( "$[?@ == 'a]" )]
    [DataRow( "$[?@ == 'a\\x']" )]
    [DataRow( "$[?@ == '\\\"']" )]
    [DataRow( "$[?@ == '\\u12']" )]
    [DataRow( "$[?@ == '\\uDC00']" )]
    // paths
    [DataRow( "" )]
    [DataRow( "$.a-b" )]
    [DataRow( "$.1a" )]
    [DataRow( "$. a" )]
    [DataRow( "$.. a" )]
    [DataRow( "$." )]
    [DataRow( "$.." )]
    [DataRow( "$a" )]
    [DataRow( "$[" )]
    [DataRow( "$[]" )]
    [DataRow( "$[a]" )]
    [DataRow( "$[0,]" )]
    [DataRow( "$[,0]" )]
    [DataRow( "$[0 1]" )]
    [DataRow( "$[01]" )]
    [DataRow( "$[-0]" )]
    [DataRow( "$[1.0]" )]
    [DataRow( "$[9007199254740992]" )]
    [DataRow( "$[1:2:3:4]" )]
    [DataRow( "$['a]" )]
    [DataRow( "$[\"a']" )]
    public void Select_ShouldRejectInvalidQuery( string query )
    {
        using var document = JsonDocument.Parse( "[]" );

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => document.RootElement.Select( query ).ToArray() );
        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => JsonNode.Parse( "[]" ).Select( query ).ToArray() );
    }

    [TestMethod]
    public void Select_ShouldRejectDeepNesting()
    {
        // an error, because a stack overflow would end the process

        var parentheses = $"$[?{new string( '(', 100_000 )}@.a{new string( ')', 100_000 )}]";
        var filters = $"$[?{string.Concat( Enumerable.Repeat( "@[?", 100_000 ) )}@.a{new string( ']', 100_000 )}]";

        Assert.ThrowsExactly<NotSupportedException>( () => JsonNode.Parse( "[]" ).Select( parentheses ).ToArray() );
        Assert.ThrowsExactly<NotSupportedException>( () => JsonNode.Parse( "[]" ).Select( filters ).ToArray() );
    }

    [TestMethod]
    public void Select_ShouldAcceptManyTerms()
    {
        var terms = string.Join( " || ", Enumerable.Range( 0, 20_000 ).Select( x => $"@ == {x}" ) );

        FilterAssert.AreSelected( $"$[?{terms}]", "[-1,0,19999,20000]", "[0,19999]" );
    }
}
