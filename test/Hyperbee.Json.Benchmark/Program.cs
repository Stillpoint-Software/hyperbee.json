//NOTE: Should be run with `dotnet run -c release` in the project folder
using BenchmarkDotNet.Running;
using Hyperbee.Json.Benchmark;
using Hyperbee.Json.Benchmark.Helpers;

// `verify-outside` compares the matches of every library in OutsideBenchmark, without timing them
if ( args is ["verify-outside"] )
{
    OutsideBenchmark.Verify();
    return;
}

// OutsideBenchmark has its own job, because it runs in process
var addJob = !args.Any( x => x.Contains( nameof( OutsideBenchmark ), StringComparison.OrdinalIgnoreCase ) );

BenchmarkSwitcher.FromAssembly( typeof( Program ).Assembly ).Run( args, new Config( addJob ) );
