using System.Text.Json;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors.Element;

/// <summary>Reads the arguments of a filter function for <see cref="System.Text.Json.JsonElement"/>.</summary>
public static class ValueTypeExtensions
{
    /// <summary>Reads an argument as a string, an int, a float or a boolean.</summary>
    /// <typeparam name="T">The type to read.</typeparam>
    /// <param name="input">The argument.</param>
    /// <param name="value">The value.</param>
    /// <returns>True when the argument has a value of that type.</returns>
    public static bool TryGetValue<T>( this IValueType input, out T value ) where T : IConvertible
    {
        switch ( input )
        {
            case ScalarValue<T> valueType:
                value = valueType.Value;
                return true;

            case NodeList<JsonElement> nodesType:
                var element = nodesType.FirstOrDefault();
                if ( element.TryConvertTo( out value ) )
                    return true;
                break;
        }

        value = default;
        return false;
    }

    /// <summary>Reads an argument as a node.</summary>
    /// <typeparam name="T">The node type.</typeparam>
    /// <param name="input">The argument.</param>
    /// <param name="value">The node, or the default value when the query did not select exactly one.</param>
    /// <returns>True when the argument is the result of a query.</returns>
    public static bool TryGetNode<T>( this IValueType input, out T value )
    {
        if ( input is NodeList<T> nodes )
        {
            value = nodes.OneOrDefault();
            return true;
        }

        value = default;
        return false;
    }

    private static bool TryConvertTo<T>( this JsonElement element, out T value ) where T : IConvertible
    {
        value = default;

        try
        {
            var type = typeof( T );

            switch ( element.ValueKind )
            {
                case JsonValueKind.String when type == typeof( string ):
                    value = (T) (IConvertible) element.GetString();
                    return true;

                case JsonValueKind.Number when type == typeof( int ) && element.TryGetInt32( out var intValue ):
                    value = (T) (IConvertible) intValue;
                    return true;

                case JsonValueKind.Number when type == typeof( float ) && element.TryGetSingle( out var floatValue ):
                    value = (T) (IConvertible) floatValue;
                    return true;

                case JsonValueKind.True when type == typeof( bool ):
                    value = (T) (IConvertible) true;
                    return true;

                case JsonValueKind.False when type == typeof( bool ):
                    value = (T) (IConvertible) false;
                    return true;
            }
        }
        catch
        {
            // Ignore conversion errors
        }

        return false;
    }
}
