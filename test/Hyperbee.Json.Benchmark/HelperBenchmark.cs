using System.Text.Json;
using System.Text.Json.Nodes;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using Hyperbee.Json.Core;
using Hyperbee.Json.Dynamic;
using Hyperbee.Json.Extensions;
using JsonCons.JsonPath;
using Newtonsoft.Json.Linq;
using Perfolizer.Horology;
using JsonEverything = Json.Path;

namespace Hyperbee.Json.Benchmark;

// The helper classes: paths, comparison, changes by query, and dynamic objects.
//
//   dotnet run -c Release -f net10.0 -- --filter *HelperBenchmark*
//
// RELEASE_4_0 leaves out what 4.0.0 doesn't have, so that the same file can measure that release.

[GroupBenchmarksBy( BenchmarkLogicalGroupRule.ByCategory )]
[Config( typeof( HelperConfig ) )]
public class HelperBenchmark
{
    public class HelperConfig : ManualConfig
    {
        public HelperConfig()
        {
            AddJob( Job.Default
                .WithToolchain( InProcessEmitToolchain.Instance )
                .WithIterationTime( TimeInterval.FromMilliseconds( 60 ) )
                .WithWarmupCount( 8 )
                .WithIterationCount( 15 )
                .WithId( "Helper" ) );
        }
    }

    private const string Store =
        """
        {"store":{"book":[
        {"category":"reference","author":"Nigel Rees","title":"Sayings of the Century","price":8.95},
        {"category":"fiction","author":"Evelyn Waugh","title":"Sword of Honour","price":12.99},
        {"category":"fiction","author":"Herman Melville","title":"Moby Dick","isbn":"0-553-21311-3","price":8.99},
        {"category":"fiction","author":"J. R. R. Tolkien","title":"The Lord of the Rings","isbn":"0-395-19395-8","price":22.99}],
        "bicycle":{"color":"red","price":19.95}}}
        """;

    private const string Query = "$..price";
    private const int LargeCount = 20_000;

    private static readonly string Large = $"[{string.Join( ',', Enumerable.Range( 0, LargeCount ).Select( i => $$"""{"id":{{i}},"price":{{i % 50}}.5}""" ) )}]";
    private static readonly JsonSerializerOptions DynamicOptions = new() { Converters = { new DynamicJsonConverter() } };
    private static readonly JsonElementDeepEqualityComparer Comparer = new();

    private readonly JsonElement _element = JsonDocument.Parse( Store ).RootElement;
    private readonly JsonElement _same = JsonDocument.Parse( Store ).RootElement;
    private readonly JsonElement _reordered = JsonDocument.Parse( Reverse( JsonNode.Parse( Store ) ).ToJsonString() ).RootElement;
    private readonly JsonElement _large = JsonDocument.Parse( Large ).RootElement;
    private readonly JsonNode _node = JsonNode.Parse( Store );
    private readonly JsonNode _largeNode = JsonNode.Parse( Large );
    private readonly JToken _token = JToken.Parse( Store );
    private readonly JsonSelector _jsonCons = JsonSelector.Parse( Query );
    private readonly JsonEverything.JsonPath _jsonEverything = JsonEverything.JsonPath.Parse( Query );
    private readonly object _dynamic = JsonSerializer.Deserialize<dynamic>( Store, DynamicOptions );

    private JsonElement _deep;


    [GlobalSetup]
    public void Setup() => _deep = _element.GetProperty( "store" ).GetProperty( "book" )[3].GetProperty( "price" );

    private static JsonNode Reverse( JsonNode node ) => node switch
    {
        JsonObject value => new JsonObject( value.Reverse().Select( x => KeyValuePair.Create( x.Key, Reverse( x.Value ) ) ) ),
        JsonArray value => new JsonArray( value.Select( Reverse ).ToArray() ),
        _ => node?.DeepClone()
    };

    private static int Sum<T>( IEnumerable<(T Node, string Path)> matches )
    {
        var sum = 0;

        foreach ( var (_, path) in matches )
            sum += path.Length;

        return sum;
    }

    // Compare

    [Benchmark, BenchmarkCategory( "DeepEquals" )]
    public bool DeepEquals() => _element.DeepEquals( _same );

    [Benchmark, BenchmarkCategory( "DeepEquals" )]
    public bool DeepEquals_DotNet() => JsonElement.DeepEquals( _element, _same );

    [Benchmark, BenchmarkCategory( "DeepEquals" )]
    public bool DeepEquals_Reordered() => _element.DeepEquals( _reordered );

    [Benchmark, BenchmarkCategory( "DeepEquals" )]
    public int HashCode() => Comparer.GetHashCode( _element );

#if !RELEASE_4_0
    [Benchmark, BenchmarkCategory( "DeepEquals" )]
    public bool DeepEquals_Portable() => JsonElementEquality.PortableDeepEquals( _element, _same );
#endif

    // Paths

    [Benchmark, BenchmarkCategory( "GetPath" )]
    public string GetPath() => new JsonPathBuilder( _element ).GetPath( _deep );

    [Benchmark, BenchmarkCategory( "SelectPath" )]
    public int SelectPath_Element() => Sum( _element.SelectPath( Query ) );

    [Benchmark, BenchmarkCategory( "SelectPath" )]
    public int SelectPath_JsonCons() => _jsonCons.SelectNodes( _element ).Sum( x => x.Path.ToString().Length );

    [Benchmark, BenchmarkCategory( "SelectPath" )]
    public int SelectPath_JsonPathNet() => _jsonEverything.Evaluate( _node ).Matches.Sum( x => x.Location!.ToString().Length );

    [Benchmark, BenchmarkCategory( "SelectPath" )]
    public int SelectPath_Newtonsoft() => _token.SelectTokens( Query ).Sum( x => x.Path.Length );

    [Benchmark, BenchmarkCategory( "SelectPath_Large" )]
    public int SelectPath_Large_Element() => Sum( _large.SelectPath( Query ) );

    [Benchmark, BenchmarkCategory( "SelectPath_Large" )]
    public int SelectPath_Large_JsonCons() => _jsonCons.SelectNodes( _large ).Sum( x => x.Path.ToString().Length );

    [Benchmark, BenchmarkCategory( "SelectPath_Large" )]
    public int SelectPath_Large_JsonPathNet() => _jsonEverything.Evaluate( _largeNode ).Matches.Sum( x => x.Location!.ToString().Length );

    [Benchmark, BenchmarkCategory( "SelectPath_Large" )]
    public int Select_Large_Element() => _large.Select( Query ).Count();

#if !RELEASE_4_0
    [Benchmark, BenchmarkCategory( "SelectPath" )]
    public int SelectPath_Node() => Sum( _node.SelectPath( Query ) );

    [Benchmark, BenchmarkCategory( "SelectPath_Large" )]
    public int SelectPath_Large_Node() => Sum( _largeNode.SelectPath( Query ) );

    // Change

    [Benchmark, BenchmarkCategory( "Change" )]
    public int SetMatches() => _node.SetMatches( Query, 1 );

    [Benchmark, BenchmarkCategory( "Change" )]
    public int ParseAndRemove_Large() => JsonNode.Parse( Large ).RemoveMatches( Query );

    [Benchmark, BenchmarkCategory( "Change" )]
    public int ParseAndSelect_Large() => JsonNode.Parse( Large ).Select( Query ).Count();
#endif

    // Dynamic

    [Benchmark, BenchmarkCategory( "Dynamic" )]
    public object Dynamic_Read() => JsonSerializer.Deserialize<dynamic>( Store, DynamicOptions );

#if !RELEASE_4_0
    [Benchmark, BenchmarkCategory( "Dynamic" )]
    public string Dynamic_Write() => JsonSerializer.Serialize( _dynamic, DynamicOptions );
#endif
}
