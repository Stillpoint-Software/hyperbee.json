using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Hyperbee.Json.Tests.TestSupport;

// Makes small documents that are the same for the same seed, with names that need escapes, repeated values and nulls

internal sealed class RandomJson( int seed )
{
    private static readonly string[] Names = ["a", "b", "c", "a b", "it's", "back\\slash", "\"", "\u000b", "é", "😀", "", "0", "line\n"];
    private static readonly string[] Scalars = ["null", "true", "false", "0", "-0", "1", "1.0", "10e-1", "1.5", "\"x\"", "\"\\u0078\"", "\"it's\"", "\"\""];

    private readonly Random _random = new( seed );

    public int Next( int max ) => _random.Next( max );
    public T Pick<T>( IReadOnlyList<T> items ) => items[_random.Next( items.Count )];

    public string Document( int depth = 4 )
    {
        var isObject = _random.Next( 2 ) == 0;
        var children = Enumerable.Range( 0, _random.Next( depth == 4 ? 2 : 0, 5 ) )
            .Select( _ => depth > 0 && _random.Next( 3 ) > 0 ? Document( depth - 1 ) : Pick( Scalars ) )
            .ToArray();

        if ( !isObject )
            return $"[{string.Join( ',', children )}]";

        var names = Names.OrderBy( _ => _random.Next() ).ToArray();
        return $"{{{string.Join( ',', children.Select( ( child, i ) => $"{Quote( names[i] )}:{child}" ) )}}}";
    }

    // The same content, with the members of its objects in another order

    public string Shuffle( JsonElement element ) => element.ValueKind switch
    {
        JsonValueKind.Object => $"{{{string.Join( ',', element.EnumerateObject().OrderBy( _ => _random.Next() ).Select( x => $"{Quote( x.Name )}:{Shuffle( x.Value )}" ) )}}}",
        JsonValueKind.Array => $"[{string.Join( ',', element.EnumerateArray().Select( Shuffle ) )}]",
        _ => element.GetRawText()
    };

    private string Quote( string name ) =>
        JsonSerializer.Serialize( name, new JsonSerializerOptions { Encoder = _random.Next( 2 ) == 0 ? JavaScriptEncoder.Default : JavaScriptEncoder.UnsafeRelaxedJsonEscaping } );
}
