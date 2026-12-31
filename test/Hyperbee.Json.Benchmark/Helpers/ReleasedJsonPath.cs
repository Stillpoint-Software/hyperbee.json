using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Hyperbee.Json.Benchmark.Helpers;

// Calls the Select extensions of a released version of Hyperbee.Json, next to the current source.
// System.Text.Json is shared, so every version selects from the same document.

public sealed class ReleasedJsonPath
{
    public Func<JsonElement, string, IEnumerable<JsonElement>> SelectElement { get; }
    public Func<JsonNode, string, IEnumerable<JsonNode>> SelectNode { get; }

    public ReleasedJsonPath( string version )
    {
        var folder = System.IO.Path.Combine( AppContext.BaseDirectory, "releases", version );
        var assembly = new ReleaseLoadContext( folder ).LoadFromAssemblyPath( System.IO.Path.Combine( folder, "Hyperbee.Json.dll" ) );
        var extensions = assembly.GetType( "Hyperbee.Json.Extensions.JsonPathSelectExtensions", throwOnError: true )!;

        SelectElement = Bind<JsonElement>( extensions );
        SelectNode = Bind<JsonNode>( extensions );
    }

    private static Func<TNode, string, IEnumerable<TNode>> Bind<TNode>( Type extensions ) =>
        extensions.GetMethod( "Select", [typeof( TNode ), typeof( string )] )!.CreateDelegate<Func<TNode, string, IEnumerable<TNode>>>();

    private sealed class ReleaseLoadContext( string folder ) : AssemblyLoadContext
    {
        protected override Assembly Load( AssemblyName name )
        {
            var path = System.IO.Path.Combine( folder, $"{name.Name}.dll" );
            return File.Exists( path ) ? LoadFromAssemblyPath( path ) : null;
        }
    }
}
