using Hyperbee.Json.Internal;

namespace Hyperbee.Json.Extensions;

/// <summary>Extensions for sequences.</summary>
public static class EnumerableExtensions
{
    /// <summary>Returns the only item of a sequence.</summary>
    /// <typeparam name="T">The type of the items.</typeparam>
    /// <param name="source">The sequence.</param>
    /// <returns>The item, or the default value when the sequence is empty or has more than one item.</returns>
    public static T OneOrDefault<T>( this IEnumerable<T> source )
    {
        ThrowIf.Null( source, nameof( source ) );

        using var iterator = source.GetEnumerator();

        if ( !iterator.MoveNext() ) // No elements
            return default;

        var singleItem = iterator.Current;
        return iterator.MoveNext() ? default : singleItem; // More than one element returns default
    }
}
