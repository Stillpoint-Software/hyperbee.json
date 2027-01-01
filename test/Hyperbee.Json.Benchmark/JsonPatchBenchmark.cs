using System.Text.Json;
using System.Text.Json.Nodes;
using BenchmarkDotNet.Attributes;
using Hyperbee.Json.Patch;
using Microsoft.AspNetCore.JsonPatch;
using Newtonsoft.Json.Linq;
using JsonConsPatcher = JsonCons.Utilities.JsonPatch;
using JsonEverythingPatch = Json.Patch.JsonPatch;

namespace Hyperbee.Json.Benchmark;

// The operations put the document back as it was, so every run starts from the same document even though
// Hyperbee.Json changes a JsonNode in place. JsonPatch.Net returns a new document, and JsonCons reads and
// returns JsonElement only. Microsoft.AspNetCore.JsonPatch changes a Newtonsoft JObject in place.

public class JsonPatchBenchmark
{
    private const string Source =
        """{"id":42,"title":"Moby Dick","price":8.99,"author":{"first":"Herman","last":"Melville"},"tags":["classic","whale","sea"]}""";

    private static readonly Dictionary<string, string> Patches = new()
    {
        ["test"] = """[{"op":"test","path":"/author","value":{"first":"Herman","last":"Melville"}}]""",
        ["replace"] = """[{"op":"replace","path":"/author/last","value":"Melville"}]""",
        ["add, remove"] = """[{"op":"add","path":"/tags/0","value":"new"},{"op":"remove","path":"/tags/0"}]""",
        ["copy, remove"] = """[{"op":"copy","from":"/author","path":"/editor"},{"op":"remove","path":"/editor"}]""",
        ["move, move"] = """[{"op":"move","from":"/author/last","path":"/name"},{"op":"move","from":"/name","path":"/author/last"}]""",
        ["6 operations"] =
            """
            [
                {"op":"test","path":"/id","value":42},
                {"op":"replace","path":"/price","value":8.99},
                {"op":"add","path":"/tags/0","value":"new"},
                {"op":"remove","path":"/tags/0"},
                {"op":"move","from":"/author/last","path":"/name"},
                {"op":"move","from":"/name","path":"/author/last"}
            ]
            """
    };

    public static IEnumerable<string> PatchNames => Patches.Keys;

    [ParamsSource( nameof( PatchNames ) )]
    public string Patch;

    private string _patchJson;
    private byte[] _patchUtf8;
    private JsonNode _node;
    private JsonElement _element;
    private JsonElement _patchElement;
    private JsonPatch _patch;
    private JsonEverythingPatch _everythingPatch;
    private JObject _jObject;
    private JsonPatchDocument _aspNetCorePatch;

    [GlobalSetup]
    public void Setup()
    {
        _patchJson = Patches[Patch];
        _patchUtf8 = System.Text.Encoding.UTF8.GetBytes( _patchJson );
        _node = JsonNode.Parse( Source );
        _element = JsonDocument.Parse( Source ).RootElement;
        _patchElement = JsonDocument.Parse( _patchJson ).RootElement;
        _patch = JsonSerializer.Deserialize<JsonPatch>( _patchJson );
        _everythingPatch = JsonSerializer.Deserialize<JsonEverythingPatch>( _patchJson );

        _jObject = JObject.Parse( Source );
        _aspNetCorePatch = Newtonsoft.Json.JsonConvert.DeserializeObject<JsonPatchDocument>( _patchJson );

        // Read every property once, so that no library pays for the first read of the document.
        _ = _node!.ToJsonString();
        JsonNode.DeepEquals( _node, JsonNode.Parse( Source ) );
    }

    // Apply a patch that is already in memory

    [Benchmark]
    public JsonNode Hyperbee_JsonNode() => _patch.ApplyTo( _node );

    [Benchmark]
    public object JsonEverything_JsonNode() => _everythingPatch.Apply( _node );

    [Benchmark]
    public JsonNode Hyperbee_JsonElement() => _patch.Apply( _element );

    [Benchmark]
    public void JsonCons_JsonElement()
    {
        using var result = JsonConsPatcher.ApplyPatch( _element, _patchElement );
    }

    [Benchmark]
    public void AspNetCore_JObject() => _aspNetCorePatch.ApplyTo( _jObject );

    // Read a patch and apply it once, as an HTTP PATCH request does

    [Benchmark]
    public JsonNode Hyperbee_ReadAndApply() => JsonSerializer.Deserialize<JsonPatch>( _patchUtf8 )!.ApplyTo( _node );

    [Benchmark]
    public object JsonEverything_ReadAndApply() => JsonSerializer.Deserialize<JsonEverythingPatch>( _patchUtf8 )!.Apply( _node );

    [Benchmark]
    public void JsonCons_ReadAndApply()
    {
        using var patch = JsonDocument.Parse( _patchUtf8 );
        using var result = JsonConsPatcher.ApplyPatch( _element, patch.RootElement );
    }
}
