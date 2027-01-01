using Hyperbee.Json.Core;

namespace Hyperbee.Json.Query;

[Flags]
public enum JsonQueryParserOptions
{
    Rfc9535 = 1,

    [Obsolete( "JSON Pointers are parsed by Hyperbee.Json.Pointer.JsonPointer." )]
    Rfc6901 = 2,

    [Obsolete( "JSON Pointers are parsed by Hyperbee.Json.Pointer.JsonPointer." )]
    Rfc6902 = 4,

    Rfc9535AllowDotWhitespace = Rfc9535 | 8
}

public record JsonQuery( string Query, JsonSegment Segments, bool Normalized );

internal static class JsonQueryParser
{
    private static readonly BoundedCache<JsonQuery> Queries = new( static query => Rfc9535QueryParser.Parse( query.AsSpan() ) );

    internal static void Clear() => Queries.Clear();

    internal static JsonQuery Parse( ReadOnlySpan<char> query ) => Queries.GetOrAdd( query );

    internal static JsonQuery Parse( string query ) => Queries.GetOrAdd( query );
}
