using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.TestSupport;

internal static class FilterAssert
{
    // Runs the query on a JsonElement and on a JsonNode, and compares the text of the results

    public static void AreSelected( string query, string source, string expected )
    {
        using var document = JsonDocument.Parse( source );
        using var expectedDocument = JsonDocument.Parse( expected );

        var expectedItems = string.Join( ",", expectedDocument.RootElement.EnumerateArray().Select( x => x.GetRawText() ) );

        var elements = document.RootElement.Select( query ).Select( x => x.GetRawText() );
        Assert.AreEqual( expectedItems, string.Join( ",", elements ), $"JsonElement: {query}" );

        var nodes = JsonNode.Parse( source ).Select( query ).ToArray();
        var actual = JsonSerializer.SerializeToElement( new JsonArray( nodes.Select( x => x?.DeepClone() ).ToArray() ) );

        Assert.HasCount( expectedDocument.RootElement.GetArrayLength(), nodes, $"JsonNode: {query}" );
        Assert.IsTrue( JsonElement.DeepEquals( expectedDocument.RootElement, actual ), $"JsonNode: {query}" );
    }
}
