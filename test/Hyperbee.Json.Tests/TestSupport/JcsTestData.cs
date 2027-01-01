using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Canonicalization;

namespace Hyperbee.Json.Tests.TestSupport;

/// <summary>The types JSON can be canonicalized from.</summary>
public enum JcsSource
{
    Element,
    Node,
    Utf8Text,
    Text
}

internal static class JcsTestData
{
    private const string Prefix = "Hyperbee.Json.Tests.TestSupport.Jcs.";

    public static byte[] ReadInput( string name ) => ReadResource( $"input.{name}.json" );

    public static byte[] ReadOutput( string name )
    {
        var hex = Encoding.ASCII.GetString( ReadResource( $"outhex.{name}.txt" ) );
        return Convert.FromHexString( string.Concat( hex.Split( (char[]) null, StringSplitOptions.RemoveEmptyEntries ) ) );
    }

    public static long[] ReadNumbers()
    {
        var lines = Encoding.ASCII.GetString( ReadResource( "numbers.txt" ) ).Split( (char[]) null, StringSplitOptions.RemoveEmptyEntries );
        return Array.ConvertAll( lines, line => Convert.ToInt64( line, 16 ) );
    }

    private static byte[] ReadResource( string name )
    {
        using var stream = typeof( JcsTestData ).Assembly.GetManifestResourceStream( Prefix + name )
                           ?? throw new FileNotFoundException( name );

        using var memory = new MemoryStream();
        stream.CopyTo( memory );
        return memory.ToArray();
    }

    public static string Canonicalize( JcsSource source, string json, JsonCanonicalizerOptions options = default )
    {
        return Encoding.UTF8.GetString( Canonicalize( source, Encoding.UTF8.GetBytes( json ), options ) );
    }

    public static byte[] Canonicalize( JcsSource source, byte[] utf8Json, JsonCanonicalizerOptions options = default )
    {
        switch ( source )
        {
            case JcsSource.Element:
                using ( var document = JsonDocument.Parse( utf8Json ) )
                    return JsonCanonicalizer.Canonicalize( document.RootElement, options );
            case JcsSource.Node:
                return JsonCanonicalizer.Canonicalize( JsonNode.Parse( utf8Json ), options );
            case JcsSource.Utf8Text:
                return JsonCanonicalizer.Canonicalize( utf8Json, options );
            case JcsSource.Text:
                return JsonCanonicalizer.Canonicalize( Encoding.UTF8.GetString( utf8Json ), options );
            default:
                throw new ArgumentOutOfRangeException( nameof( source ) );
        }
    }
}
