using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using AssertExtensions = Hyperbee.Json.Tests.TestSupport.AssertExtensions;

namespace Hyperbee.Json.Tests.Path.Query;

// What our filters accept in addition to RFC 9535: math, `in`, and JSON literals. An RFC query never uses these.

[TestClass]
public class JsonPathFilterExtensionTests
{
    [TestMethod]
    [DataRow( "$[?@ + 1 == 3]", "[1,2]", "[2]" )]
    [DataRow( "$[?@ - 1 == 1]", "[1,2]", "[2]" )]
    [DataRow( "$[?@-1 == 1]", "[1,2]", "[2]" )]
    [DataRow( "$[?@.a-1 == 1]", "[{\"a\":2},{\"a-1\":1}]", "[{\"a\":2}]" )]
    [DataRow( "$[?@ - -1 == 3]", "[1,2]", "[2]" )]
    [DataRow( "$[?@*2 == 4]", "[1,2]", "[2]" )]
    [DataRow( "$[?@ / 2 == 0.5]", "[1,2]", "[1]" )]
    [DataRow( "$[?@ % 2 == 1]", "[1,2,3]", "[1,3]" )]
    [DataRow( "$[?length(@) * 2 == 4]", "[\"ab\",\"a\"]", "[\"ab\"]" )]
    [DataRow( "$[?@[0] < @[1] * 2]", "[[3,2],[4,2]]", "[[3,2]]" )]
    // precedence
    [DataRow( "$[?@ + 2 * 3 == 7]", "[1,3]", "[1]" )]
    [DataRow( "$[?(@ + 2) * 3 == 9]", "[1,3]", "[1]" )]
    [DataRow( "$[?10 - @ - 3 == 5]", "[2,3]", "[2]" )]
    [DataRow( "$[?8 / @ / 2 == 2]", "[2,8]", "[2]" )]
    [DataRow( "$[?@ + 1 == 2 && @ * 2 == 2]", "[1,2]", "[1]" )]
    [DataRow( "$[?(@.a) + 1 == 2]", "[{\"a\":1}]", "[{\"a\":1}]" )]
    // decimals give the result that they give on paper, because the comparison has no tolerance
    [DataRow( "$[?@[0] + @[1] == 0.3]", "[[0.1,0.2]]", "[[0.1,0.2]]" )]
    [DataRow( "$[?@ * 3 == 59.85]", "[19.95]", "[19.95]" )]
    [DataRow( "$[?@ - 19.9 == 0.05]", "[19.95]", "[19.95]" )]
    [DataRow( "$[?@ + 0.1 == 1234567890.223456]", "[1234567890.123456]", "[1234567890.123456]" )]
    [DataRow( "$[?@ * 10 == 0.000012]", "[0.0000012]", "[0.0000012]" )]
    [DataRow( "$[?-0.3 + @ == -0.1]", "[0.2]", "[0.2]" )]
    // large and small numbers
    [DataRow( "$[?@ + 1 == 3000000001]", "[3000000000]", "[3000000000]" )]
    [DataRow( "$[?@ * 2 > 1e30]", "[1e30,1]", "[1e30]" )]
    [DataRow( "$[?@ * 2 == 2e-30]", "[1e-30,1]", "[1e-30]" )]
    // no result: not a number, a missing member, or a zero divisor for `%`
    [DataRow( "$[?@.a + 1 > 0]", "[{\"a\":\"1\"},{\"a\":null},{\"a\":true},{},{\"a\":1}]", "[{\"a\":1}]" )]
    [DataRow( "$[?@ % 0 >= 0]", "[1,1.5,0]", "[]" )]
    [DataRow( "$[?@ / 0 == 0]", "[1,0]", "[]" )]
    public void Math_ShouldCalculate( string query, string source, string expected ) =>
        FilterAssert.AreSelected( query, source, expected );

    [TestMethod]
    [DataRow( "$[?@ in [1,'b',null]]", "[1,2,\"b\",null,1.0]", "[1,\"b\",null,1.0]" )]
    [DataRow( "$[?@.a in $[0].list]", "[{\"list\":[1,2]},{\"a\":1},{\"a\":3}]", "[{\"a\":1}]" )]
    [DataRow( "$[?'x' in @]", "[[\"x\"],[\"y\"],\"x\",{\"x\":1},[]]", "[[\"x\"]]" )]
    [DataRow( "$[?@ in [[1],{\"a\":1}]]", "[[1],{\"a\":1},[2]]", "[[1],{\"a\":1}]" )]
    [DataRow( "$[?!(@ in [1])]", "[1,2]", "[2]" )]
    [DataRow( "$[?@.a in [1] && @.b]", "[{\"a\":1},{\"a\":1,\"b\":1}]", "[{\"a\":1,\"b\":1}]" )]
    [DataRow( "$[?@.a in []]", "[{\"a\":1},{}]", "[]" )]
    public void In_ShouldFindValueInArray( string query, string source, string expected ) =>
        FilterAssert.AreSelected( query, source, expected );

    [TestMethod]
    [DataRow( "$[?@ == [1,2]]", "[[1,2],[1],[2,1]]", "[[1,2]]" )]
    [DataRow( "$[?@ == {\"a\":1}]", "[{\"a\":1},{\"a\":2}]", "[{\"a\":1}]" )]
    [DataRow( "$[?@ == {'a':'b]'}]", "[{\"a\":\"b]\"}]", "[{\"a\":\"b]\"}]" )]
    [DataRow( "$[?[] == @]", "[[],[1],{}]", "[[]]" )]
    [DataRow( "$[?@ == ['it\\'s','say \"x\"']]", "[[\"it's\",\"say \\\"x\\\"\"]]", "[[\"it's\",\"say \\\"x\\\"\"]]" )]
    public void JsonLiteral_ShouldCompare( string query, string source, string expected ) =>
        FilterAssert.AreSelected( query, source, expected );

    [TestMethod]
    [DataRow( "$[?@ in 1]" )]
    [DataRow( "$[?@ in 'a']" )]
    [DataRow( "$[?@.* in [1]]" )]
    [DataRow( "$[?@ in]" )]
    [DataRow( "$[?@ == [1]" )]
    [DataRow( "$[?@ == [1,]]" )]
    [DataRow( "$[?@ == {a:1}]" )]
    [DataRow( "$[?[1]]" )]
    [DataRow( "$[?@ +]" )]
    [DataRow( "$[?@.* + 1 == 1]" )]
    [DataRow( "$[?(@ == 1) + 1 == 1]" )]
    public void Select_ShouldRejectInvalidExtension( string query )
    {
        using var document = JsonDocument.Parse( "[]" );

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => document.RootElement.Select( query ).ToArray() );
        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => JsonNode.Parse( "[]" ).Select( query ).ToArray() );
    }

    [TestMethod]
    public void Select_ShouldAcceptCurrentNodeAtTheStart() // the RFC allows only `$`
    {
        FilterAssert.AreSelected( "@[0]", "[1,2]", "[1]" );
    }
}
