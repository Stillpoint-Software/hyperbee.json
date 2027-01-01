using System.Buffers;
using System.Text.Json;
using System.Text.Json.Nodes;
using BenchmarkDotNet.Attributes;
using Hyperbee.Json.Patch;
using JsonConsUtilities = JsonCons.Utilities;

namespace Hyperbee.Json.Benchmark;

public class JsonMergePatchBenchmark
{
    public enum Document
    {
        Small,  // the example in section 3 of RFC 7396
        Nested, // an object with nested objects and a list, where three nested values change
        Large   // 1,000 properties, where 100 change, 10 are removed, and 10 are new
    }

    [Params( Document.Small, Document.Nested, Document.Large )]
    public Document Size;

    private JsonElement _source;
    private JsonElement _target;
    private JsonElement _patch;

    private JsonNode _sourceNode;
    private JsonNode _targetNode;
    private JsonNode _patchNode;

    private ArrayBufferWriter<byte> _buffer;
    private Utf8JsonWriter _writer;

    [GlobalSetup]
    public void Setup()
    {
        var (source, target) = GetDocuments( Size );

        _source = JsonDocument.Parse( source ).RootElement;
        _target = JsonDocument.Parse( target ).RootElement;
        _patch = JsonMergePatch.Create( _source, _target );

        _sourceNode = JsonNode.Parse( source );
        _targetNode = JsonNode.Parse( target );
        _patchNode = JsonNode.Parse( _patch.GetRawText() );

        _buffer = new ArrayBufferWriter<byte>( 1024 * 1024 );
        _writer = new Utf8JsonWriter( _buffer );

        // every library must give the same documents
        using var applied = JsonConsUtilities.JsonMergePatch.ApplyMergePatch( _source, _patch );
        using var created = JsonConsUtilities.JsonMergePatch.FromDiff( _source, _target );

        if ( !JsonElement.DeepEquals( _target, JsonMergePatch.Apply( _source, _patch ) ) ||
             !JsonElement.DeepEquals( _target, applied.RootElement ) ||
             !JsonElement.DeepEquals( _patch, created.RootElement ) )
        {
            throw new InvalidOperationException( "The libraries do not agree." );
        }

        // lazy nodes are filled in before the timings
        _ = _sourceNode!.ToJsonString() + _targetNode!.ToJsonString() + _patchNode!.ToJsonString();
        _ = JsonMergePatch.Create( _sourceNode, _targetNode );
    }

    [Benchmark]
    public JsonElement Apply_Hyperbee_JsonElement() => JsonMergePatch.Apply( _source, _patch );

    [Benchmark]
    public void Apply_Hyperbee_Writer()
    {
        _buffer.ResetWrittenCount();
        _writer.Reset();

        JsonMergePatch.Apply( _source, _patch, _writer );
        _writer.Flush();
    }

    [Benchmark]
    public void Apply_JsonCons_JsonElement()
    {
        using var result = JsonConsUtilities.JsonMergePatch.ApplyMergePatch( _source, _patch );
    }

    // Applying changes the node, and applying the same patch again does the same work, except for the removals
    [Benchmark]
    public JsonNode Apply_Hyperbee_JsonNode() => JsonMergePatch.Apply( _sourceNode, _patchNode );

    [Benchmark]
    public JsonElement Create_Hyperbee_JsonElement() => JsonMergePatch.Create( _source, _target );

    [Benchmark]
    public void Create_JsonCons_JsonElement()
    {
        using var result = JsonConsUtilities.JsonMergePatch.FromDiff( _source, _target );
    }

    [Benchmark]
    public JsonNode Create_Hyperbee_JsonNode() => JsonMergePatch.Create( _sourceNode, _targetNode );

    private static (string Source, string Target) GetDocuments( Document size )
    {
        switch ( size )
        {
            case Document.Small:
                return (
                    """{"title":"Goodbye!","author":{"givenName":"John","familyName":"Doe"},"tags":["example","sample"],"content":"This will be unchanged"}""",
                    """{"title":"Hello!","author":{"givenName":"John"},"tags":["example"],"content":"This will be unchanged","phoneNumber":"+01-123-456-7890"}"""
                );

            case Document.Nested:
                var order = new JsonObject
                {
                    ["id"] = 1001,
                    ["status"] = "open",
                    ["customer"] = new JsonObject
                    {
                        ["name"] = "Ann Smith",
                        ["email"] = "ann@example.com",
                        ["address"] = new JsonObject { ["street"] = "1 Main Street", ["city"] = "Oslo", ["zip"] = "0150", ["country"] = "NO" }
                    },
                    ["items"] = new JsonArray( Enumerable.Range( 1, 20 )
                        .Select( i => (JsonNode) new JsonObject { ["sku"] = $"SKU-{i:000}", ["quantity"] = i, ["price"] = i * 9.99m } )
                        .ToArray() ),
                    ["shipping"] = new JsonObject { ["method"] = "post", ["cost"] = 12.5, ["tracking"] = new JsonObject { ["carrier"] = "Posten", ["code"] = "A1" } }
                };

                var source = order.ToJsonString();

                order["status"] = "shipped";
                order["customer"]!["address"]!["city"] = "Bergen";
                order["shipping"]!["tracking"]!["code"] = "B2";

                return (source, order.ToJsonString());

            default:
                var large = new JsonObject();

                for ( var i = 0; i < 1000; i++ )
                    large[$"property{i}"] = i % 2 == 0 ? i : $"value {i}";

                var before = large.ToJsonString();

                for ( var i = 0; i < 1000; i += 10 )
                    large[$"property{i}"] = -1;

                for ( var i = 5; i < 1000; i += 100 )
                    large.Remove( $"property{i}" );

                for ( var i = 0; i < 10; i++ )
                    large[$"new{i}"] = i;

                return (before, large.ToJsonString());
        }
    }
}
