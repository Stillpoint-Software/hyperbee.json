using Hyperbee.Json.Core;

namespace Hyperbee.Json.Query;

/// <summary>The standard that the text of a query follows.</summary>
[Flags]
public enum JsonQueryParserOptions
{
    /// <summary>JSONPath, RFC 9535.</summary>
    Rfc9535 = 1,

    /// <summary>JSON Pointer, RFC 6901.</summary>
    [Obsolete( "JSON Pointers are parsed by Hyperbee.Json.Pointer.JsonPointer." )]
    Rfc6901 = 2,

    /// <summary>JSON Pointer as JSON Patch uses it, RFC 6902, where <c>-</c> is the end of an array.</summary>
    [Obsolete( "JSON Pointers are parsed by Hyperbee.Json.Pointer.JsonPointer." )]
    Rfc6902 = 4,

    /// <summary>JSONPath, and accepts whitespace after a dot.</summary>
    Rfc9535AllowDotWhitespace = Rfc9535 | 8
}

/// <summary>A parsed query.</summary>
/// <param name="Query">The text of the query.</param>
/// <param name="Segments">The first segment of the query, which is the root.</param>
/// <param name="Normalized">True when every segment selects at most one node by a name or an index.</param>
public record JsonQuery( string Query, JsonSegment Segments, bool Normalized );

internal static class JsonQueryParser
{
    private static readonly BoundedCache<JsonQuery> Queries = new( static query => Rfc9535QueryParser.Parse( query.AsSpan() ) );

    internal static void Clear() => Queries.Clear();

    internal static JsonQuery Parse( ReadOnlySpan<char> query ) => Queries.GetOrAdd( query );

    internal static JsonQuery Parse( string query ) => Queries.GetOrAdd( query );
}
