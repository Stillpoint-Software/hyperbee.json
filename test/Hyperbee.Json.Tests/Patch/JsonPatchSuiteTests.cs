using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Patch;

[TestClass]
public class JsonPatchSuiteTests
{
    private const int CaseCount = 95; // 91 enabled and 4 disabled. Guards against cases that silently go missing.

    [TestMethod]
    public void Suite_HasEveryCase()
    {
        Assert.AreEqual( CaseCount, Cases().Count() );
    }

    [TestMethod]
    [DynamicData( nameof( Cases ) )]
    public void Suite_WhenJsonNode( string name, string json )
    {
        var (source, patchJson, expected) = Read( json );

        if ( expected is null )
        {
            var unchanged = source.GetRawText();
            var node = JsonNode.Parse( unchanged );

            Assert.IsFalse( TryPatch( patchJson, patch => patch.ApplyTo( node ), out _ ), name );
            Assert.AreEqual( JsonNode.Parse( unchanged )!.ToJsonString(), node!.ToJsonString(), "A failed patch must not change the document." );
            return;
        }

        Assert.IsTrue( TryPatch( patchJson, patch => patch.ApplyTo( JsonNode.Parse( source.GetRawText() ) ), out var result ), name );
        Assert.IsTrue( JsonNode.DeepEquals( expected, result ), $"{name}: {result?.ToJsonString()}" );
    }

    [TestMethod]
    [DynamicData( nameof( Cases ) )]
    public void Suite_WhenJsonElement( string name, string json )
    {
        var (source, patchJson, expected) = Read( json );

        var applied = TryPatch( patchJson, patch => patch.Apply( source ), out var result );

        Assert.AreEqual( expected is not null, applied, name );

        if ( applied )
            Assert.IsTrue( JsonNode.DeepEquals( expected, result ), $"{name}: {result?.ToJsonString()}" );
    }

    public static IEnumerable<object[]> Cases()
    {
        foreach ( var file in new[] { "tests.json", "spec_tests.json" } )
        {
            using var stream = typeof( JsonPatchSuiteTests ).Assembly.GetManifestResourceStream( $"Hyperbee.Json.Tests.Patch.Suite.{file}" );
            using var document = JsonDocument.Parse( stream! );

            var index = 0;

            foreach ( var record in document.RootElement.EnumerateArray() )
            {
                var comment = record.TryGetProperty( "comment", out var text ) ? text.GetString() : record.GetProperty( "patch" ).GetRawText();
                yield return [$"{file} {index++}: {comment}", record.GetRawText()];
            }
        }
    }

    private static (JsonElement Source, string Patch, JsonNode Expected) Read( string json )
    {
        var record = JsonDocument.Parse( json ).RootElement;
        var source = record.GetProperty( "doc" );
        var patch = record.GetProperty( "patch" ).GetRawText();

        if ( record.TryGetProperty( "error", out _ ) )
            return (source, patch, null);

        // A case with neither 'expected' nor 'error' passes when the patch applies and changes nothing.
        var expected = record.TryGetProperty( "expected", out var value ) ? value : source;
        return (source, patch, JsonNode.Parse( expected.GetRawText() ));
    }

    private static bool TryPatch( string patchJson, Func<JsonPatch, JsonNode> apply, out JsonNode result )
    {
        try
        {
            result = apply( JsonSerializer.Deserialize<JsonPatch>( patchJson ) );
            return true;
        }
        catch ( Exception ex ) when ( ex is JsonException or JsonPatchException )
        {
            result = null;
            return false;
        }
    }
}
