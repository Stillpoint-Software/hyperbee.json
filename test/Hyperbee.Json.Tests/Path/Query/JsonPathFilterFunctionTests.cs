using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Path.Query;

[TestClass]
public class JsonPathFilterFunctionTests
{
    [TestMethod]
    [DataRow( """[2.5, 1, 4]""", "$[?@ * 2 > 4]", "2.5|4" )] // a decimal and a whole number
    [DataRow( """[2.5, 1, 4]""", "$[?2 * @ > 4]", "2.5|4" )]
    [DataRow( """[2.5, 1, 4]""", "$[?@ + 1 == 3.5]", "2.5" )]
    [DataRow( """[2.5, 1, 4]""", "$[?@ - 1 == 1.5]", "2.5" )]
    [DataRow( """[2.5, 1, 4]""", "$[?@ % 2 == 0.5]", "2.5" )]
    [DataRow( """[2.5, 1, 4]""", "$[?@ / 2 == 1.25]", "2.5" )]
    [DataRow( """[{"a":7,"b":0},{"a":7,"b":4}]""", "$[?@.a % @.b == 3]", """{"a":7,"b":4}""" )] // no result for a zero divisor
    [DataRow( """["a","ab","b","xb"]""", "$[?match(@, 'a|b')]", "\"a\"|\"b\"" )] // the whole string has to match
    [DataRow( """["a\n","a"]""", "$[?match(@, 'a')]", "\"a\"" )]
    [DataRow( """["a","ab","c"]""", "$[?search(@, 'b|c')]", "\"ab\"|\"c\"" )]
    [DataRow( """["a","["]""", "$[?match(@, '[')]", "" )] // an invalid pattern matches nothing
    [DataRow( """["a","["]""", "$[?search(@, '[')]", "" )]
    [DataRow( """[{"a":1},{"b":1}]""", "$[?count(@.a) == 0]", """{"b":1}""" )]
    [DataRow( """[{"a":1},{"b":1}]""", "$[?count(@.a) == 1]", """{"a":1}""" )]
    [DataRow( """["é😀","ab","abc"]""", "$[?length(@) == 2]", "\"é😀\"|\"ab\"" )] // Unicode scalar values
    public void ReturnExpectedItems( string json, string query, string expected )
    {
        using var document = JsonDocument.Parse( json );

        var elements = document.RootElement.Select( query ).Select( x => x.GetRawText() );
        Assert.AreEqual( expected, string.Join( "|", elements ) );

        var array = JsonNode.Parse( json )!.AsArray();
        var expectedIndexes = document.RootElement.EnumerateArray().Select( ( x, i ) => (Text: x.GetRawText(), i) )
            .Where( x => expected.Split( '|' ).Contains( x.Text ) ).Select( x => x.i );

        CollectionAssert.AreEqual( expectedIndexes.ToArray(), array.Select( query ).Select( x => x.GetElementIndex() ).ToArray() );
    }
}
