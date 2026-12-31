using System.Globalization;
using System.Text;

namespace Hyperbee.Json.Benchmark;

// The documents and queries of public benchmarks that include Hyperbee.Json.
//
// tlio       https://github.com/SQUORA-NL/TLio/blob/HEAD/TLio.JsonPath.Benchmarks/PathBenchmarks.cs
// jsoncraft  https://github.com/Vijay-Nirmal/JsonCraft/blob/HEAD/JsonCraft.Benchmark/BenchmarkJsonPath.cs
//            https://github.com/Vijay-Nirmal/JsonBenchmark/blob/HEAD/JsonBenchmark/BenchmarkJsonPath.cs

public sealed record OutsideCase( string Document, string Query )
{
    public override string ToString() => $"{Document} {Query}";

    public string GetJson() => Document switch
    {
        "tlio-small" => TlioSmall,
        "tlio-large" => GetTlioLarge( 20_000 ),
        "jsoncraft" => JsonCraft,
        _ => throw new ArgumentOutOfRangeException( nameof( Document ), Document, null )
    };

    public static IEnumerable<OutsideCase> All =>
    [
        new( "tlio-small", "$.store.bicycle.color" ),
        new( "tlio-small", "$.store.book[2].title" ),
        new( "tlio-small", "$.store.book[*].author" ),
        new( "tlio-small", "$.store.book[?(@.price < 10)].title" ),
        new( "tlio-small", "$..price" ),
        new( "tlio-large", "$[0].owner.name" ),
        new( "tlio-large", "$[15000].name" ),
        new( "tlio-large", "$[*].owner.name" ),
        new( "tlio-large", "$[?(@.price < 10)].id" ),
        new( "tlio-large", "$..id" ),

        new( "jsoncraft", "$.store.book[0].title" ),
        new( "jsoncraft", "$.store.bicycle.color" ),
        new( "jsoncraft", "$.store.*" ),
        new( "jsoncraft", "$.store.book[*]" ),
        new( "jsoncraft", "$.store.book[*].author" ),
        new( "jsoncraft", "$.store.book[-1:]" ),
        new( "jsoncraft", "$.store.book[:2]" ),
        new( "jsoncraft", "$..*" ),
        new( "jsoncraft", "$..author" ),
        new( "jsoncraft", "$.store..price" ),
        new( "jsoncraft", "$..book[0,1]" ),
        new( "jsoncraft", "$..['bicycle','price']" ),
        new( "jsoncraft", "$..[?(@.price < 10)]" ),
        new( "jsoncraft", "$.store.book[?(@.price < 10)].title" ),
        new( "jsoncraft", "$.store.book[?(@.price > 10 && @.price < 20)]" ),
        new( "jsoncraft", "$.store.book[?(@.category == 'fiction')]" ),
        new( "jsoncraft", "$.store.book[?(@.author && @.title)]" ),
        new( "jsoncraft", "$.store.book[?(!@.isbn)]" ),
        new( "jsoncraft", "$.store.book[?(length(@.author) > 5)]" ),
        new( "jsoncraft", "$.store.book[?(@.price in [8.95, 12.99])]" ),
        new( "jsoncraft", "$.store.book[?(@.category in ['fiction','reference'])]" )

        // $.store.book[?(@.author =~ /.*Waugh/)] is left out: `=~` is not RFC 9535
    ];

    private const string TlioSmall =
        """
        {
          "store": {
            "book": [
              { "category": "reference", "author": "Nigel Rees", "title": "Sayings of the Century", "price": 8.95 },
              { "category": "fiction", "author": "Evelyn Waugh", "title": "Sword of Honour", "price": 12.99 },
              { "category": "fiction", "author": "Herman Melville", "title": "Moby Dick", "isbn": "0-553-21311-3", "price": 8.99 },
              { "category": "fiction", "author": "J. R. R. Tolkien", "title": "The Lord of the Rings", "isbn": "0-395-19395-8", "price": 22.99 }
            ],
            "bicycle": { "color": "red", "price": 19.95 }
          },
          "expensive": 10
        }
        """;

    private const string JsonCraft =
        """
        {
          "store": {
            "book": [
              { "category": "reference", "author": "Nigel Rees", "title": "Sayings of the Century", "price": 8.95 },
              { "category": "fiction", "author": "Evelyn Waugh", "title": "Sword of Honour", "price": 12.99 }
            ],
            "bicycle": { "color": "red", "price": 19.95 }
          }
        }
        """;

    private static string GetTlioLarge( int count )
    {
        var builder = new StringBuilder( "[" );

        for ( var i = 0; i < count; i++ )
        {
            if ( i > 0 )
                builder.Append( ',' );

            var price = (i % 40 + 0.5).ToString( CultureInfo.InvariantCulture );

            builder
                .Append( "{\"id\":" ).Append( i )
                .Append( ",\"name\":\"item-" ).Append( i )
                .Append( "\",\"price\":" ).Append( price )
                .Append( ",\"tags\":[\"a\",\"b\",\"c\"],\"owner\":{\"name\":\"owner-" ).Append( i % 100 )
                .Append( "\",\"age\":" ).Append( 20 + i % 50 ).Append( "}}" );
        }

        return builder.Append( ']' ).ToString();
    }
}
