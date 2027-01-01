using System.Text.Json;
using System.Text.Json.Nodes;
using BenchmarkDotNet.Attributes;
using Hyperbee.Json.Patch;
using JsonConsUtilities = JsonCons.Utilities;
using JsonEverything = Json.Patch;

namespace Hyperbee.Json.Benchmark;

/// <summary>
/// Diffs of an array of 300 records, and of 300 numbers, after different edits.
/// </summary>
public class JsonDiffArrayBenchmark
{
    private const int Count = 300;

    [Params( "InsertFirst", "ChangeTen", "ChangeAllInsertFirst", "Shuffle", "Unrelated", "Numbers" )]
    public string Edit;

    private JsonNode _nodeSource;
    private JsonNode _nodeTarget;
    private JsonElement _elementSource;
    private JsonElement _elementTarget;

    [GlobalSetup]
    public void Setup()
    {
        (_nodeSource, _nodeTarget) = Create( Edit );
        _elementSource = JsonDocument.Parse( _nodeSource.ToJsonString() ).RootElement;
        _elementTarget = JsonDocument.Parse( _nodeTarget.ToJsonString() ).RootElement;
    }

    [Benchmark]
    public object Hyperbee_JsonElement() => JsonDiff<JsonElement>.Diff( _elementSource, _elementTarget );

    [Benchmark]
    public object Hyperbee_JsonNode() => JsonDiff<JsonNode>.Diff( _nodeSource, _nodeTarget );

    [Benchmark]
    public object JsonCons_JsonElement()
    {
        using var patch = JsonConsUtilities.JsonPatch.FromDiff( _elementSource, _elementTarget );
        return patch.RootElement.ValueKind;
    }

    [Benchmark]
    public object JsonEverything_JsonNode() => JsonEverything.PatchExtensions.CreatePatch( _nodeSource, _nodeTarget );

    /// <summary>
    /// Writes how many operations each library creates, and how large the patch is as JSON.
    /// </summary>
    public static void WriteSizes()
    {
        Console.WriteLine( "| Edit | Hyperbee operations | Characters | JsonPatch.Net operations | Characters | JsonCons operations | Characters |" );
        Console.WriteLine( "|---|---|---|---|---|---|---|" );

        foreach ( var edit in new[] { "InsertFirst", "ChangeTen", "ChangeAllInsertFirst", "Shuffle", "Unrelated", "Numbers" } )
        {
            var (source, target) = Create( edit );

            var operations = JsonDiff<JsonNode>.Diff( source, target ).ToArray();
            var outside = JsonEverything.PatchExtensions.CreatePatch( source, target );

            using var cons = JsonConsUtilities.JsonPatch.FromDiff( JsonSerializer.SerializeToElement( source ), JsonSerializer.SerializeToElement( target ) );

            Console.WriteLine( $"| {edit} | {operations.Length} | {JsonSerializer.Serialize( operations ).Length} | {outside.Operations.Count} | {JsonSerializer.Serialize( outside ).Length} | {cons.RootElement.GetArrayLength()} | {JsonSerializer.Serialize( cons ).Length} |" );
        }
    }

    private static (JsonNode Source, JsonNode Target) Create( string edit )
    {
        var random = new Random( 1 );

        if ( edit == "Numbers" )
        {
            return (new JsonArray( [.. Enumerable.Range( 0, Count ).Select( _ => (JsonNode) random.Next( 100 ) )] ),
                new JsonArray( [.. Enumerable.Range( 0, Count ).Select( _ => (JsonNode) random.Next( 100 ) )] ));
        }

        var source = Enumerable.Range( 0, Count ).Select( x => Record( x, random ) ).ToList();
        var target = source.Select( x => (JsonObject) x.DeepClone() ).ToList();

        switch ( edit )
        {
            case "InsertFirst":
                target.Insert( 0, Record( Count, random ) );
                break;
            case "ChangeTen":
                for ( var index = 5; index < Count; index += Count / 10 )
                    target[index]["price"] = 0.5;
                break;
            case "ChangeAllInsertFirst":
                target.ForEach( x => x["version"] = 2 );
                target.Insert( 0, Record( Count, random ) );
                break;
            case "Shuffle":
                target = [.. target.OrderBy( _ => random.Next() )];
                break;
            case "Unrelated":
                target = [.. Enumerable.Range( Count, Count ).Select( x => Record( x, random ) )];
                break;
        }

        // parse the text, because that is how most documents are read

        return (JsonNode.Parse( new JsonArray( [.. source] ).ToJsonString() ), JsonNode.Parse( new JsonArray( [.. target] ).ToJsonString() ));
    }

    private static JsonObject Record( int id, Random random ) => new()
    {
        ["id"] = id,
        ["title"] = "Title " + random.Next( 1000 ),
        ["category"] = "category " + random.Next( 5 ),
        ["price"] = random.Next( 100, 5000 ) / 100.0,
        ["version"] = 1
    };
}
