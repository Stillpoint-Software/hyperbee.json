using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Hyperbee.Json.Tests.TestSupport;

/// <summary>
/// Applies the add, remove, and replace operations of RFC 6902 to JSON text, one rule at a time.
/// </summary>
/// <remarks>
/// It is strict, and it shares no code with the library, so that it can judge the patches that JsonDiff creates.
/// </remarks>
internal static class JsonPatchReference
{
    public static string Apply( string documentText, string patchText )
    {
        // the document is the only child of an object, so that it has a parent like every other value

        var holder = new JsonObject { ["root"] = JsonNode.Parse( documentText ) };

        using var patch = JsonDocument.Parse( patchText );

        foreach ( var operation in patch.RootElement.EnumerateArray() )
        {
            var path = operation.GetProperty( "path" ).GetString()!;

            if ( path != "" && path[0] != '/' )
                throw new InvalidOperationException( $"'{path}' is not a JSON Pointer." );

            var tokens = ("/root" + path).Split( '/' )[1..];

            for ( var i = 0; i < tokens.Length; i++ )
                tokens[i] = tokens[i].Replace( "~1", "/" ).Replace( "~0", "~" );

            JsonNode parent = holder;

            foreach ( var token in tokens[..^1] )
            {
                parent = parent switch
                {
                    JsonObject node when node.TryGetPropertyValue( token, out var child ) => child,
                    JsonArray array => array[ReadIndex( token, array.Count - 1 )],
                    _ => throw new InvalidOperationException( $"'{path}' does not exist." )
                };
            }

            Apply( operation, path, parent, tokens[^1] );
        }

        return holder["root"]?.ToJsonString() ?? "null";
    }

    private static void Apply( JsonElement operation, string path, JsonNode parent, string name )
    {
        var kind = operation.GetProperty( "op" ).GetString();
        var value = kind == "remove" ? null : JsonNode.Parse( operation.GetProperty( "value" ).GetRawText() );

        switch ( parent )
        {
            case JsonObject node:
                if ( kind != "add" && !node.ContainsKey( name ) )
                    throw new InvalidOperationException( $"'{path}' does not exist." );

                if ( kind == "remove" )
                    node.Remove( name );
                else
                    node[name] = value;
                break;

            case JsonArray array when kind == "add":
                array.Insert( ReadIndex( name, array.Count ), value );
                break;

            case JsonArray array when kind == "remove":
                array.RemoveAt( ReadIndex( name, array.Count - 1 ) );
                break;

            case JsonArray array:
                array[ReadIndex( name, array.Count - 1 )] = value;
                break;

            default:
                throw new InvalidOperationException( $"'{path}' has no parent." );
        }
    }

    private static int ReadIndex( string token, int max )
    {
        if ( !int.TryParse( token, NumberStyles.None, CultureInfo.InvariantCulture, out var index ) || index > max || token != index.ToString( CultureInfo.InvariantCulture ) )
            throw new InvalidOperationException( $"'{token}' is not an index from 0 to {max}." );

        return index;
    }
}
