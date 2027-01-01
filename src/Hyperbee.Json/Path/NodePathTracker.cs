using System.Buffers;
using System.Text.Json.Nodes;
using Hyperbee.Json.Core;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Path;

// Keeps the path of the node that a query is at. It works for a null in the document too, which has no JsonNode
// that could give its parent.
//
// A query visits a node after the container that holds it, and is done with everything in a container before it
// moves on to the next one. So the containers that the current node is in are always on a stack.

internal sealed class NodePathTracker : IDisposable
{
    private (JsonNode Node, int PathLength)[] _levels = ArrayPool<(JsonNode, int)>.Shared.Rent( 16 );
    private int _count;
    private NormalizedPathWriter _path = new( pooled: true ); // do not make this readonly; it is a mutable struct

    public NodePathTracker( JsonNode root )
    {
        _levels[_count++] = (root, _path.Length);
    }

    public string Path => _path.ToString();

    // This is a NodeProcessorDelegate

    public void Visit( in JsonNode parent, in JsonNode value, string key, in JsonSegment segment )
    {
        while ( _count > 1 && !ReferenceEquals( _levels[_count - 1].Node, parent ) )
            _levels[--_count] = default;

        _path.Truncate( _levels[_count - 1].PathLength );

        if ( parent is JsonArray array )
            _path.AppendIndex( ResolveIndex( array, key ) );
        else
            _path.AppendName( ResolveName( (JsonObject) parent, key ).AsSpan() );

        if ( value is JsonValue or null )
            return;

        if ( _count == _levels.Length )
            Grow();

        _levels[_count++] = (value, _path.Length);
    }

    // A negative index counts from the end

    public static int ResolveIndex( JsonArray array, string key )
    {
        var index = IndexHelper.ParseIndex( key );
        return index < 0 ? array.Count + index : index;
    }

    // A document that ignores case can have another spelling of the name than the query

    public static string ResolveName( JsonObject parent, string key )
    {
        if ( parent.Options is not { PropertyNameCaseInsensitive: true } )
            return key;

        foreach ( var (name, _) in parent )
        {
            if ( string.Equals( name, key, StringComparison.OrdinalIgnoreCase ) )
                return name;
        }

        return key;
    }

    private void Grow()
    {
        var levels = ArrayPool<(JsonNode, int)>.Shared.Rent( _levels.Length * 2 );
        _levels.AsSpan( 0, _count ).CopyTo( levels );

        Return();
        _levels = levels;
    }

    private void Return()
    {
        _levels.AsSpan( 0, _count ).Clear(); // don't hold on to documents
        ArrayPool<(JsonNode, int)>.Shared.Return( _levels );
    }

    public void Dispose()
    {
        if ( _levels == null )
            return;

        Return();
        _levels = null;
        _path.Dispose();
    }

    // The path of a node from the top of its document

    public static string GetPath( JsonNode node )
    {
        var path = new NormalizedPathWriter( pooled: true );

        try
        {
            Append( node, ref path );
            return path.ToString();
        }
        finally
        {
            path.Dispose();
        }

        static void Append( JsonNode node, ref NormalizedPathWriter path )
        {
            if ( node.Parent == null )
                return;

            Append( node.Parent, ref path );

            if ( node.Parent is JsonArray )
                path.AppendIndex( node.GetElementIndex() );
            else
                path.AppendName( node.GetPropertyName().AsSpan() );
        }
    }
}
