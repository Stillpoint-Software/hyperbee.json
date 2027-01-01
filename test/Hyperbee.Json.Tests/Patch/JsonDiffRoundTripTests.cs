using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Patch;

// Applying the diff of two documents to the first one must give the second one.
//
// The documents are random, and the seeds are fixed, so that a failure can be repeated. The patch is applied by
// JsonPatchReference, which reads it as JSON, so that these tests depend on JsonDiff and not on JsonPatch.Apply.

[TestClass]
public class JsonDiffRoundTripTests
{
    [TestMethod]
    [DataRow( typeof( JsonElement ) )]
    [DataRow( typeof( JsonNode ) )]
    public void Diff_ShouldRoundTrip_SmallArraysOfNumbers( Type nodeType )
    {
        for ( var seed = 0; seed < 4000; seed++ )
        {
            var random = new JsonRandom( seed );

            AssertRoundTrip( nodeType, random.NumberArray( 5, 4 ), random.NumberArray( 5, 4 ), seed );
        }
    }

    [TestMethod]
    [DataRow( typeof( JsonElement ) )]
    [DataRow( typeof( JsonNode ) )]
    public void Diff_ShouldRoundTrip_EverySizeOfArray( Type nodeType )
    {
        for ( var sourceLength = 0; sourceLength <= 34; sourceLength++ )
        {
            for ( var targetLength = 0; targetLength <= 34; targetLength++ )
            {
                var seed = sourceLength * 100 + targetLength;
                var random = new JsonRandom( seed );

                var source = random.NumberArrayOfLength( sourceLength, 6 );
                var target = random.NumberArrayOfLength( targetLength, 6 );

                AssertRoundTrip( nodeType, source, target, seed );
            }
        }
    }

    [TestMethod]
    [DataRow( typeof( JsonElement ) )]
    [DataRow( typeof( JsonNode ) )]
    public void Diff_ShouldRoundTrip_UnrelatedDocuments( Type nodeType )
    {
        for ( var seed = 0; seed < 3000; seed++ )
        {
            var random = new JsonRandom( seed );

            AssertRoundTrip( nodeType, random.Value( 4 ), random.Value( 4 ), seed );
        }
    }

    [TestMethod]
    [DataRow( typeof( JsonElement ) )]
    [DataRow( typeof( JsonNode ) )]
    public void Diff_ShouldRoundTrip_EditedDocuments( Type nodeType )
    {
        for ( var seed = 0; seed < 3000; seed++ )
        {
            var random = new JsonRandom( seed );

            var source = random.Value( 5 );
            var target = random.Edit( source, 1 + seed % 8 );

            AssertRoundTrip( nodeType, source, target, seed );
        }
    }

    [TestMethod]
    [DataRow( typeof( JsonElement ), 60 )]
    [DataRow( typeof( JsonNode ), 60 )]
    [DataRow( typeof( JsonElement ), 700 )]
    [DataRow( typeof( JsonNode ), 700 )]
    public void Diff_ShouldRoundTrip_EditedRecords( Type nodeType, int count )
    {
        for ( var seed = 0; seed < 60; seed++ )
        {
            var random = new JsonRandom( seed );

            var source = random.Records( count );
            var target = random.EditRecords( source, changeEvery: seed % 3 == 0, shuffle: seed % 5 == 0 );

            AssertRoundTrip( nodeType, source, target, seed );
        }
    }

    [TestMethod]
    [DataRow( typeof( JsonElement ), 2 )]
    [DataRow( typeof( JsonNode ), 2 )]
    [DataRow( typeof( JsonElement ), 50 )]
    [DataRow( typeof( JsonNode ), 50 )]
    [DataRow( typeof( JsonElement ), 100_000 )]
    [DataRow( typeof( JsonNode ), 100_000 )]
    public void Diff_ShouldRoundTrip_LongArraysOfNumbers( Type nodeType, int distinct )
    {
        for ( var seed = 0; seed < 20; seed++ )
        {
            var random = new JsonRandom( seed );

            AssertRoundTrip( nodeType, random.NumberArray( 2000, distinct ), random.NumberArray( 2000, distinct ), seed );
        }
    }

    [TestMethod]
    public void JsonPatch_ShouldApplyDiff()
    {
        for ( var seed = 0; seed < 3000; seed++ )
        {
            var random = new JsonRandom( seed );

            var source = random.Value( 4 );
            var target = random.Edit( source, 1 + seed % 8 );

            var sourceText = source?.ToJsonString() ?? "null";
            var targetText = target?.ToJsonString() ?? "null";

            var result = new JsonPatch( JsonDiff<JsonNode>.Diff( source, target ) ).ApplyTo( source );

            Assert.AreEqual( targetText, target?.ToJsonString() ?? "null", $"Seed {seed} changed the target." );
            AssertSame( targetText, result?.ToJsonString() ?? "null", () => $"Seed {seed}: {sourceText} to {targetText}." );
        }
    }

    private static void AssertRoundTrip( Type nodeType, JsonNode source, JsonNode target, int seed )
    {
        var sourceText = source?.ToJsonString() ?? "null";
        var targetText = target?.ToJsonString() ?? "null";

        string patch = null;
        string result;

        try
        {
            patch = Diff( nodeType, sourceText, targetText );
            result = JsonPatchReference.Apply( sourceText, patch );
        }
        catch ( Exception ex )
        {
            throw new AssertFailedException( $"Seed {seed}: {sourceText} to {targetText} gave {patch}.", ex );
        }

        AssertSame( targetText, result, () => $"Seed {seed}: {sourceText} to {targetText} gave {patch}." );
    }

    private static string Diff( Type nodeType, string sourceText, string targetText )
    {
        if ( nodeType == typeof( JsonNode ) )
            return JsonSerializer.Serialize( JsonDiff<JsonNode>.Diff( JsonNode.Parse( sourceText ), JsonNode.Parse( targetText ) ) );

        using var source = JsonDocument.Parse( sourceText );
        using var target = JsonDocument.Parse( targetText );

        return JsonSerializer.Serialize( JsonDiff<JsonElement>.Diff( source.RootElement, target.RootElement ) );
    }

    private static void AssertSame( string expected, string actual, Func<string> getMessage )
    {
        using var expectedDocument = JsonDocument.Parse( expected );
        using var actualDocument = JsonDocument.Parse( actual );

        if ( !JsonElement.DeepEquals( expectedDocument.RootElement, actualDocument.RootElement ) )
            Assert.Fail( $"{getMessage()} The result was {actual}." );
    }

    private sealed class JsonRandom( int seed )
    {
        // names and text that need escapes in a pointer or in JSON, and a name that is also an index

        private static readonly string[] Names = ["a", "b", "c", "id", "a/b", "m~n", "~1", "a b", "é", "\"q\"", "", "0"];
        private static readonly string[] Texts = ["", "x", "y", "\n", "\"", "\\", "é", "😀", "1", "null"];

        private readonly Random _random = new( seed );

        private string Name() => Names[_random.Next( Names.Length )];

        public JsonArray NumberArray( int maxLength, int distinct ) =>
            NumberArrayOfLength( _random.Next( maxLength + 1 ), distinct );

        public JsonArray NumberArrayOfLength( int length, int distinct )
        {
            var array = new JsonArray();

            for ( var i = 0; i < length; i++ )
                array.Add( (JsonNode) _random.Next( distinct ) );

            return array;
        }

        public JsonNode Value( int depth )
        {
            switch ( _random.Next( depth > 0 ? 9 : 5 ) )
            {
                case 0:
                    return _random.Next( 4 );
                case 1:
                    return Texts[_random.Next( Texts.Length )];
                case 2:
                    return _random.Next( 2 ) == 0;
                case 3:
                    return null;
                case 4:
                    return _random.Next( 4 ) / 4.0;
                case 5:
                case 6:
                    {
                        var array = new JsonArray();

                        for ( var count = _random.Next( 7 ); count > 0; count-- )
                            array.Add( Value( depth - 1 ) );

                        return array;
                    }
                default:
                    {
                        var node = new JsonObject();

                        for ( var count = _random.Next( 7 ); count > 0; count-- )
                            node[Name()] = Value( depth - 1 );

                        return node;
                    }
            }
        }

        public JsonNode Edit( JsonNode source, int edits )
        {
            var root = new JsonArray( source?.DeepClone() );

            for ( ; edits > 0; edits-- )
            {
                var containers = new List<JsonNode>();
                FindContainers( root, containers );

                switch ( containers[_random.Next( containers.Count )] )
                {
                    case JsonArray array when array == root:
                        if ( _random.Next( 10 ) == 0 )
                            root[0] = Value( 3 );
                        break;

                    case JsonArray array:
                        EditArray( array );
                        break;

                    case JsonObject node:
                        var name = Name();

                        if ( !node.Remove( name ) || _random.Next( 2 ) == 0 )
                            node[name] = Value( 2 );
                        break;
                }
            }

            return root[0]?.DeepClone();
        }

        private void EditArray( JsonArray array )
        {
            var index = _random.Next( array.Count + 1 );

            if ( index == array.Count )
            {
                array.Add( Value( 2 ) );
                return;
            }

            switch ( _random.Next( 4 ) )
            {
                case 0:
                    array.Insert( index, Value( 2 ) );
                    break;
                case 1:
                    array.RemoveAt( index );
                    break;
                case 2:
                    array[index] = Value( 2 );
                    break;
                default:
                    var item = array[index];
                    array.RemoveAt( index );
                    array.Insert( _random.Next( array.Count + 1 ), item );
                    break;
            }
        }

        private static void FindContainers( JsonNode node, List<JsonNode> containers )
        {
            switch ( node )
            {
                case JsonArray array:
                    containers.Add( array );

                    foreach ( var child in array )
                        FindContainers( child, containers );
                    break;

                case JsonObject jsonObject:
                    containers.Add( jsonObject );

                    foreach ( var (_, child) in jsonObject )
                        FindContainers( child, containers );
                    break;
            }
        }

        public JsonArray Records( int count )
        {
            var records = new JsonArray();

            for ( var i = 0; i < count; i++ )
                records.Add( Record( i ) );

            return records;
        }

        private JsonObject Record( int id ) => new()
        {
            ["id"] = id,
            ["name"] = "name " + _random.Next( 50 ),
            ["active"] = _random.Next( 2 ) == 0,
            ["tags"] = NumberArray( 4, 3 )
        };

        public JsonArray EditRecords( JsonArray source, bool changeEvery, bool shuffle )
        {
            var records = source.Select( x => x.DeepClone().AsObject() ).ToList();

            for ( var edits = _random.Next( 10 ); edits > 0; edits-- )
            {
                var index = _random.Next( records.Count );

                switch ( _random.Next( 4 ) )
                {
                    case 0:
                        records.Insert( index, Record( 10_000 + edits ) );
                        break;
                    case 1:
                        records.RemoveRange( index, _random.Next( 1, Math.Min( 20, records.Count - index + 1 ) ) );
                        break;
                    case 2:
                        records[index]["name"] = "changed";
                        break;
                    default:
                        records[index]["tags"]!.AsArray().Add( (JsonNode) 9 );
                        break;
                }
            }

            if ( changeEvery )
                records.ForEach( x => x["version"] = 2 );

            if ( shuffle )
                records = [.. records.OrderBy( _ => _random.Next() )];

            return new JsonArray( [.. records] );
        }
    }
}
