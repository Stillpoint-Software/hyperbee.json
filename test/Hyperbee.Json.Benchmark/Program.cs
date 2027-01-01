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

// These have their own job, because they run in process
string[] inProcess = [nameof( OutsideBenchmark ), nameof( HelperBenchmark ), nameof( CanonicalizationBenchmark )];
var addJob = !args.Any( x => inProcess.Any( name => x.Contains( name, StringComparison.OrdinalIgnoreCase ) ) );

// `diff-sizes` writes the size of the patches in JsonDiffArrayBenchmark, without timing them
if ( args is ["diff-sizes"] )
{
    JsonDiffArrayBenchmark.WriteSizes();
    return;
}

BenchmarkSwitcher.FromAssembly( typeof( Program ).Assembly ).Run( args, new Config( addJob ) );
