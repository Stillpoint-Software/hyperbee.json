using System.Text;
using System.Text.Json;
using Hyperbee.Json.Core;
using Hyperbee.Json.Descriptors;
#if NETSTANDARD
using Hyperbee.Json.Extensions;
#else
using System.Runtime.InteropServices;
#endif

namespace Hyperbee.Json.Patch.Diff;

internal readonly struct ElementDiffReader : IDiffReader<JsonElement, JsonProperty>
{
    public NodeKind GetKind( JsonElement node ) => node.ValueKind switch
    {
        JsonValueKind.Object => NodeKind.Object,
        JsonValueKind.Array => NodeKind.Array,
        _ => NodeKind.Value
    };

    public bool DeepEquals( JsonElement left, JsonElement right ) => AreEqual( left, right );

    internal static bool AreEqual( JsonElement left, JsonElement right )
    {
        var kind = left.ValueKind;

        if ( kind != right.ValueKind )
            return false;

        if ( kind is JsonValueKind.True or JsonValueKind.False or JsonValueKind.Null or JsonValueKind.Undefined )
            return true;

#if !NETSTANDARD
        // most values that are equal have the same text, which is far quicker to compare

        if ( JsonMarshal.GetRawUtf8Value( left ).SequenceEqual( JsonMarshal.GetRawUtf8Value( right ) ) )
            return true;
#endif
        return AreEqualValues( left, right );
    }

    private static bool AreEqualValues( JsonElement left, JsonElement right )
    {
        try
        {
            return JsonElementEquality.DeepEquals( left, right );
        }
        catch ( InvalidOperationException )
        {
            return false; // the text has an escaped surrogate that is not a part of a pair, so it can't be read
        }
    }

    public void AddItems( JsonElement node, ref PooledBuffer<JsonElement> items )
    {
        var span = items.AddSpan( node.GetArrayLength() );
        var index = 0;

        foreach ( var item in node.EnumerateArray() )
            span[index++] = item;
    }

    public void AddProperties( JsonElement node, ref PooledBuffer<JsonProperty> properties )
    {
        foreach ( var property in node.EnumerateObject() )
            properties.Add( property );
    }

    public object GetObject( JsonElement node ) => node;

    public JsonElement GetValue( in JsonProperty property ) => property.Value;

    public string GetName( in JsonProperty property ) => property.Name;

    public bool NameEquals( in JsonProperty left, in JsonProperty right )
    {
#if NETSTANDARD
        return left.NameEquals( right.Name );
#else
        var leftName = JsonMarshal.GetRawUtf8PropertyName( left );
        var rightName = JsonMarshal.GetRawUtf8PropertyName( right );

        if ( leftName.SequenceEqual( rightName ) )
            return true;

        // the same name can be written with and without escapes

        return (leftName.Contains( (byte) '\\' ) || rightName.Contains( (byte) '\\' )) && left.NameEquals( right.Name );
#endif
    }

    public void AppendName( in JsonProperty property, ref PooledBuffer<char> path )
    {
#if !NETSTANDARD
        var name = JsonMarshal.GetRawUtf8PropertyName( property );

        if ( !name.Contains( (byte) '\\' ) )
        {
            var start = path.Count;
            var length = Encoding.UTF8.GetChars( name, path.AddSpan( name.Length ) );

            path.Truncate( start + length );
            return;
        }
#endif
        var text = property.Name;
        text.AsSpan().CopyTo( path.AddSpan( text.Length ) );
    }

    public Digest GetNameDigest( in JsonProperty property )
    {
#if !NETSTANDARD
        var name = JsonMarshal.GetRawUtf8PropertyName( property );

        if ( !name.Contains( (byte) '\\' ) )
            return new Digest( DigestHash.FromBytes( name ), name.Length + 4 );
#endif
        var text = property.Name;
        return new Digest( DigestHash.FromText( text ), text.Length + 4 );
    }

    public Digest GetValueDigest( JsonElement node ) => Read( node );

    internal static Digest Read( JsonElement node )
    {
        switch ( node.ValueKind )
        {
            case JsonValueKind.String:
                {
#if !NETSTANDARD
                    var raw = JsonMarshal.GetRawUtf8Value( node );

                    if ( !raw.Contains( (byte) '\\' ) )
                        return new Digest( DigestHash.FromBytes( raw[1..^1] ), raw.Length );
#endif
                    return ReadText( node );
                }

            case JsonValueKind.Number:
                {
#if NETSTANDARD
                    var text = node.GetRawText();
                    Span<byte> raw = text.Length <= 64 ? stackalloc byte[64] : new byte[text.Length];
                    raw = raw[..Encoding.UTF8.GetBytes( text, raw )];
#else
                    var raw = JsonMarshal.GetRawUtf8Value( node );
#endif
                    return new Digest( DigestHash.FromNumber( raw ), raw.Length );
                }

            case JsonValueKind.True:
                return new Digest( DigestHash.True, 4 );

            case JsonValueKind.False:
                return new Digest( DigestHash.False, 5 );

            default:
                return new Digest( DigestHash.Null, 4 );
        }
    }

    private static Digest ReadText( JsonElement node )
    {
        try
        {
            var text = node.GetString()!;
            return new Digest( DigestHash.FromText( text ), text.Length + 2 );
        }
        catch ( InvalidOperationException )
        {
            return new Digest( 0, 8 ); // an escaped surrogate that is not a part of a pair
        }
    }
}
