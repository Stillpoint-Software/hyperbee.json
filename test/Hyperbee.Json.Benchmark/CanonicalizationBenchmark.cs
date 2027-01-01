using System.Buffers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using Hyperbee.Json.Canonicalization;
using MackySoft.Json.Canonicalization;
using Perfolizer.Horology;
using JcsNet = Jcs.Net;

namespace Hyperbee.Json.Benchmark;

// Canonicalizes documents with every RFC 8785 package on NuGet:
//
//   dotnet run -c Release -f net10.0 -- --filter *CanonicalizationBenchmark*
//
// The JsonElement and JsonNode rows start from a document that is already parsed. The other packages don't take a
// JsonNode, so their rows include writing it as text. The Text rows start from text, and include reading it. Every
// library returns a new UTF-8 array, except in the Reused row, which writes to a buffer that the caller keeps.
//
// Everything runs in one process, so that the numbers of one document are from the same few seconds.

[Config( typeof( InProcessConfig ) )]
public class CanonicalizationBenchmark
{
    private class InProcessConfig : ManualConfig
    {
        public InProcessConfig()
        {
            AddJob( Job.Default
                .WithToolchain( InProcessEmitToolchain.Instance )
                .WithIterationTime( TimeInterval.FromMilliseconds( 60 ) )
                .WithWarmupCount( 8 )
                .WithIterationCount( 15 )
                .WithId( "Canonicalization" ) );
        }
    }

    public enum Document
    {
        Order, // 0.7 KB: one order, with names out of order
        Orders, // 160 KB: 500 of those orders
        Coordinates // 190 KB: 5,000 numbers with 15 to 17 digits
    }

    [Params( Document.Order, Document.Orders, Document.Coordinates )]
    public Document Input;

    private readonly ArrayBufferWriter<byte> _destination = new();

    private string _text;
    private byte[] _utf8;
    private JsonElement _element;
    private JsonNode _node;

    [GlobalSetup]
    public void Setup()
    {
        _text = Create( Input );
        _utf8 = Encoding.UTF8.GetBytes( _text );
        _element = JsonDocument.Parse( _text ).RootElement;
        _node = JsonNode.Parse( _text );

        byte[][] results =
        [
            Hyperbee_JsonElement(), Hyperbee_JsonNode(), Hyperbee_Text(), JcsNet_JsonElement(), JcsNet_JsonNode(), JcsNet_Text(),
            MackySoft_JsonElement(), MackySoft_JsonNode(), MackySoft_Text()
        ];

        if ( results.Any( x => !x.AsSpan().SequenceEqual( results[0] ) ) )
            throw new InvalidOperationException( "The libraries disagree." );
    }

    [Benchmark( Description = "Hyperbee.JsonElement" )]
    public byte[] Hyperbee_JsonElement() => JsonCanonicalizer.Canonicalize( _element );

    [Benchmark( Description = "Hyperbee.JsonElement (Reused)" )]
    public int Hyperbee_JsonElement_Reused()
    {
        _destination.ResetWrittenCount();
        JsonCanonicalizer.Canonicalize( _element, _destination );
        return _destination.WrittenCount;
    }

    [Benchmark( Description = "Hyperbee.JsonNode" )]
    public byte[] Hyperbee_JsonNode() => JsonCanonicalizer.Canonicalize( _node );

    [Benchmark( Description = "Hyperbee.Text" )]
    public byte[] Hyperbee_Text() => JsonCanonicalizer.Canonicalize( _utf8 );

    [Benchmark( Description = "JcsNet.JsonElement" )]
    public byte[] JcsNet_JsonElement() => JcsNet.JsonCanonicalizer.CanonicalizeToUtf8( _element );

    [Benchmark( Description = "JcsNet.JsonNode" )]
    public byte[] JcsNet_JsonNode() => JcsNet.JsonCanonicalizer.CanonicalizeToUtf8( _node.ToJsonString() );

    [Benchmark( Description = "JcsNet.Text" )]
    public byte[] JcsNet_Text() => JcsNet.JsonCanonicalizer.CanonicalizeToUtf8( _text );

    [Benchmark( Description = "MackySoft.JsonElement" )]
    public byte[] MackySoft_JsonElement() => Rfc8785JsonCanonicalizer.Canonicalize( _element );

    [Benchmark( Description = "MackySoft.JsonNode" )]
    public byte[] MackySoft_JsonNode() => Rfc8785JsonCanonicalizer.Canonicalize( JsonSerializer.SerializeToUtf8Bytes( _node ) );

    [Benchmark( Description = "MackySoft.Text" )]
    public byte[] MackySoft_Text() => Rfc8785JsonCanonicalizer.Canonicalize( _utf8 );

    private static string Create( Document document )
    {
        var random = new Random( 8785 );
        var options = new JsonSerializerOptions { WriteIndented = true };

        switch ( document )
        {
            case Document.Order:
                return JsonSerializer.Serialize( Order( 1 ), options );
            case Document.Orders:
                return JsonSerializer.Serialize( Enumerable.Range( 1, 500 ).Select( Order ), options );
            default:
                var points = Enumerable.Range( 0, 2500 ).Select( _ => new[] { random.NextDouble() * 360 - 180, random.NextDouble() * 180 - 90 } );
                return JsonSerializer.Serialize( new { type = "LineString", coordinates = points }, options );
        }

        object Order( int id ) => new
        {
            orderId = id,
            customer = new { name = "Zoë Martin", email = $"zoe{id}@example.com", address = new { street = "12 Rue de l'Église", city = "Paris", zip = "75001" } },
            status = id % 2 == 0 ? "shipped" : "open",
            lines = new[] { new { sku = "A-1", quantity = id % 9, price = 12.50 }, new { sku = "B-2", quantity = 1, price = 8.99 } },
            total = Math.Round( id * 12.5 + 8.99, 2 ),
            createdAt = "2027-01-01T12:00:00Z",
            note = id % 5 == 0 ? "Leave at \"door\"\nRing twice" : null
        };
    }
}
