using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using Hyperbee.Json.Benchmark.Helpers;
using Hyperbee.Json.Extensions;
using JsonCons.JsonPath;
using JsonCraft.JsonPath;
using Newtonsoft.Json.Linq;
using Perfolizer.Horology;
using JsonEverything = Json.Path;

namespace Hyperbee.Json.Benchmark;

// Runs the queries of public benchmarks against this source, earlier releases, and other libraries.
//
// Every benchmark selects from a document that is already parsed, and enumerates all of the matches. The
// libraries that have a parsed query reuse it. JsonCraft and Newtonsoft take the query text on every call,
// and Hyperbee.Json looks the text up in its query cache.
//
// Everything runs in one process, so that the numbers of one case are from the same few seconds:
//
//   dotnet run -c Release -f net10.0 -- --filter *OutsideBenchmark*

[Config( typeof( OutsideConfig ) )]
public class OutsideBenchmark
{
    private class OutsideConfig : ManualConfig
    {
        public OutsideConfig()
        {
            AddJob( Job.Default
                .WithToolchain( InProcessEmitToolchain.Instance )
                .WithIterationTime( TimeInterval.FromMilliseconds( 60 ) )
                .WithWarmupCount( 8 )
                .WithIterationCount( 15 )
                .WithId( "Outside" ) );
        }
    }

    [ParamsSource( nameof( Cases ) )]
    public OutsideCase Case;

    public static IEnumerable<OutsideCase> Cases => OutsideCase.All;

    private static readonly ReleasedJsonPath Release332 = new( "3.3.2" );
    private static readonly ReleasedJsonPath Release351 = new( "3.5.1" );

    private string _query;
    private JsonElement _element;
    private JsonNode _node;
    private JToken _token;
    private Func<JsonSelector> _jsonCons;
    private Func<JsonEverything.JsonPath> _jsonEverything;

    [GlobalSetup]
    public void Setup()
    {
        var json = Case.GetJson();

        _query = Case.Query;
        _element = JsonDocument.Parse( json ).RootElement;
        _node = JsonNode.Parse( json );
        _token = JToken.Parse( json );

        // a library that can't parse the query must fail in its own benchmark, and not here

        _jsonCons = Prepare( () => JsonSelector.Parse( _query ) );
        _jsonEverything = Prepare( () => JsonEverything.JsonPath.Parse( _query ) );
    }

    // Prints the cases where a library fails, or finds a different number of matches. The timings of
    // those cases can't be compared.

    public static void Verify()
    {
        foreach ( var item in Cases )
        {
            var benchmark = new OutsideBenchmark { Case = item };
            benchmark.Setup();

            var expected = benchmark.Hyperbee_JsonElement();

            Check( "Hyperbee.JsonNode", benchmark.Hyperbee_JsonNode );
            Check( "Hyperbee.JsonElement 3.5.1", benchmark.Hyperbee351_JsonElement );
            Check( "Hyperbee.JsonNode 3.5.1", benchmark.Hyperbee351_JsonNode );
            Check( "Hyperbee.JsonElement 3.3.2", benchmark.Hyperbee332_JsonElement );
            Check( "Hyperbee.JsonNode 3.3.2", benchmark.Hyperbee332_JsonNode );
            Check( "JsonCraft.JsonElement", benchmark.JsonCraft_JsonElement );
            Check( "JsonCons.JsonElement", benchmark.JsonCons_JsonElement );
            Check( "JsonPath.Net.JsonNode", benchmark.JsonEverything_JsonNode );
            Check( "Newtonsoft.JToken", benchmark.Newtonsoft_JToken );

            continue;

            void Check( string name, Func<int> select )
            {
                try
                {
                    var count = select();

                    if ( count != expected )
                        Console.WriteLine( $"{item}: {name} has {count} matches, not {expected}" );
                }
                catch ( Exception ex )
                {
                    Console.WriteLine( $"{item}: {name} failed: {ex.Message}" );
                }
            }
        }
    }

    private static Func<T> Prepare<T>( Func<T> parse )
    {
        try
        {
            var value = parse();
            return () => value;
        }
        catch
        {
            return parse;
        }
    }

    // Every library is read through the same loop. The attributes stop the JIT from tuning the loop to the
    // enumerator it sees most, which would favor one library.

    [MethodImpl( MethodImplOptions.NoInlining | MethodImplOptions.AggressiveOptimization )]
    private static int Count<T>( IEnumerable<T> matches )
    {
        var count = 0;

        foreach ( var _ in matches )
            count++;

        return count;
    }

    [Benchmark( Description = "Hyperbee.JsonElement" )]
    public int Hyperbee_JsonElement() => Count( _element.Select( _query ) );

    [Benchmark( Description = "Hyperbee.JsonNode" )]
    public int Hyperbee_JsonNode() => Count( _node.Select( _query ) );

    [Benchmark( Description = "Hyperbee.JsonElement 3.5.1" )]
    public int Hyperbee351_JsonElement() => Count( Release351.SelectElement( _element, _query ) );

    [Benchmark( Description = "Hyperbee.JsonNode 3.5.1" )]
    public int Hyperbee351_JsonNode() => Count( Release351.SelectNode( _node, _query ) );

    [Benchmark( Description = "Hyperbee.JsonElement 3.3.2" )]
    public int Hyperbee332_JsonElement() => Count( Release332.SelectElement( _element, _query ) );

    [Benchmark( Description = "Hyperbee.JsonNode 3.3.2" )]
    public int Hyperbee332_JsonNode() => Count( Release332.SelectNode( _node, _query ) );

    [Benchmark( Description = "JsonCraft.JsonElement" )]
    public int JsonCraft_JsonElement() => Count( _element.SelectElements( _query ) );

    [Benchmark( Description = "JsonCons.JsonElement" )]
    public int JsonCons_JsonElement() => Count( _jsonCons().Select( _element ) );

    [Benchmark( Description = "JsonPath.Net.JsonNode" )]
    public int JsonEverything_JsonNode() => Count( _jsonEverything().Evaluate( _node ).Matches! );

    [Benchmark( Description = "Newtonsoft.JToken" )]
    public int Newtonsoft_JToken() => Count( _token.SelectTokens( _query ) );
}
