using System.Text.Json;

namespace Hyperbee.Json.Core;

/// <summary>
/// Compares <see cref="JsonElement"/> values by content. Use it where a comparer is expected, such as with
/// <c>Distinct</c>, a <see cref="HashSet{T}"/>, or a <see cref="Dictionary{TKey,TValue}"/>.
/// </summary>
/// <remarks>
/// <para>
/// Numbers are compared by value, so <c>1</c> equals <c>1.0</c>. The order of the members of an object doesn't
/// matter, and the order of the items of an array does.
/// </para>
/// <para>A comparer has no state that changes, so several threads can share one.</para>
/// </remarks>
public class JsonElementDeepEqualityComparer : IEqualityComparer<JsonElement>
{
    private readonly int _maxHashDepth;

    /// <summary>
    /// Creates a comparer whose hash codes cover the whole element.
    /// </summary>
    public JsonElementDeepEqualityComparer()
        : this( -1 )
    {
    }

    /// <summary>
    /// Creates a comparer whose hash codes cover an element down to a depth. This makes hash codes faster for deeply
    /// nested elements that already differ near the top. It doesn't change which elements are equal.
    /// </summary>
    /// <param name="maxHashDepth">How many levels of nested values to cover, or -1 for all of them.</param>
    public JsonElementDeepEqualityComparer( int maxHashDepth ) => _maxHashDepth = maxHashDepth;

    /// <summary>
    /// Returns whether two elements have the same content.
    /// </summary>
    /// <param name="x">The first element.</param>
    /// <param name="y">The second element.</param>
    public bool Equals( JsonElement x, JsonElement y ) => JsonElementEquality.DeepEquals( x, y );

    /// <summary>
    /// Returns a hash code that is the same for elements that are equal.
    /// </summary>
    /// <param name="obj">The element.</param>
    public int GetHashCode( JsonElement obj ) => JsonElementEquality.GetHashCode( obj, _maxHashDepth );
}
