using System.Text.Json;
using System.Text.Json.Nodes;
using BenchmarkDotNet.Attributes;
using Hyperbee.Json.Pointer;
using ConsPointer = JsonCons.Utilities.JsonPointer;
using EverythingPointer = Json.Pointer.JsonPointer;

namespace Hyperbee.Json.Benchmark;

// `Text` gives the library the text of the pointer on each call, and `Parsed` reuses a parsed pointer

public class JsonPointerBenchmark
{
    private const string Document =
        """
        {
          "store": {
            "book": [
              { "category": "reference", "author": "Nigel Rees", "title": "Sayings of the Century", "price": 8.95 },
              { "category": "fiction", "author": "Evelyn Waugh", "title": "Sword of Honour", "price": 12.99 },
              { "category": "fiction", "author": "Herman Melville", "title": "Moby Dick", "isbn": "0-553-21311-3", "price": 8.99 },
              { "category": "fiction", "author": "J. R. R. Tolkien", "title": "The Lord of the Rings", "isbn": "0-395-19395-8", "price": 22.99 }
            ],
            "bicycle": { "color": "red", "price": 19.95 }
          }
        }
        """;

    [Params( "/store", "/store/bicycle/color", "/store/book/0/title", "/store/book/2/isbn", "/store/book/3/price" )]
    public string Pointer;

    private JsonElement _element;
    private JsonNode _node;

    private JsonPointer _pointer;
    private EverythingPointer _everythingPointer;
    private ConsPointer _consPointer;

    [GlobalSetup]
    public void Setup()
    {
        _element = JsonDocument.Parse( Document ).RootElement;
        _node = JsonNode.Parse( Document );

        _pointer = JsonPointer.Parse( Pointer );
        _everythingPointer = EverythingPointer.Parse( Pointer );
        _consPointer = ConsPointer.Parse( Pointer );
    }

    [Benchmark]
    public JsonElement Hyperbee_JsonElement_Text() => JsonPointer<JsonElement>.FromPointer( _element, Pointer );

    [Benchmark]
    public JsonElement Hyperbee_JsonElement_Parsed()
    {
        _pointer.TryGetValue( _element, out var value );
        return value;
    }

    [Benchmark]
    public JsonNode Hyperbee_JsonNode_Text() => JsonPointer<JsonNode>.FromPointer( _node, Pointer );

    [Benchmark]
    public JsonNode Hyperbee_JsonNode_Parsed()
    {
        _pointer.TryGetValue( _node, out var value );
        return value;
    }

    [Benchmark]
    public JsonElement? JsonEverything_JsonElement_Text() => EverythingPointer.Parse( Pointer ).Evaluate( _element );

    [Benchmark]
    public JsonElement? JsonEverything_JsonElement_Parsed() => _everythingPointer.Evaluate( _element );

    [Benchmark]
    public JsonNode JsonEverything_JsonNode_Text()
    {
        EverythingPointer.Parse( Pointer ).TryEvaluate( _node, out var value );
        return value;
    }

    [Benchmark]
    public JsonNode JsonEverything_JsonNode_Parsed()
    {
        _everythingPointer.TryEvaluate( _node, out var value );
        return value;
    }

    [Benchmark]
    public JsonElement JsonCons_JsonElement_Text()
    {
        ConsPointer.TryGetValue( _element, Pointer, out var value );
        return value;
    }

    [Benchmark]
    public JsonElement JsonCons_JsonElement_Parsed()
    {
        _consPointer.TryGetValue( _element, out var value );
        return value;
    }
}
