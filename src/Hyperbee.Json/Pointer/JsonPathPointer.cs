using Hyperbee.Json.Query;

namespace Hyperbee.Json.Pointer;

/// <summary>
/// Finds one value by its location, as JSON Pointer does, but in JSONPath notation.
/// </summary>
/// <typeparam name="TNode">The type of the document, such as <see cref="System.Text.Json.JsonElement"/>.</typeparam>
/// <remarks>
/// The path must identify one location, such as <c>$.store.book[0]</c> or <c>$['store']['book'][0]</c>. Selectors
/// that can match several values, such as <c>*</c>, <c>..</c> and <c>[0,1]</c>, are not supported.
/// </remarks>
public static class JsonPathPointer<TNode>
{
    /// <summary>
    /// Finds the value, and returns the default of <typeparamref name="TNode"/> when the location does not exist.
    /// </summary>
    /// <param name="root">The value to search.</param>
    /// <param name="pointer">The path.</param>
    /// <exception cref="NotSupportedException">The path is not valid, or can match several values.</exception>
    public static TNode FromPointer( TNode root, ReadOnlySpan<char> pointer )
    {
        var query = JsonQueryParser.Parse( pointer );
        return SegmentPointer<TNode>.TryGetFromPointer( root, query.Segments, out var value ) ? value : default;
    }

    /// <summary>
    /// Finds the value, and returns false when the location does not exist, or the path is not valid or can match
    /// several values.
    /// </summary>
    /// <param name="root">The value to search.</param>
    /// <param name="pointer">The path.</param>
    /// <param name="value">The value that was found.</param>
    public static bool TryGetFromPointer( TNode root, ReadOnlySpan<char> pointer, out TNode value )
    {
        value = default;

        try
        {
            var query = JsonQueryParser.Parse( pointer );
            return query.Normalized && SegmentPointer<TNode>.TryGetFromPointer( root, query.Segments, out value );
        }
        catch ( NotSupportedException ) // the parser has no other way to report a path that is not valid
        {
            return false;
        }
    }
}
