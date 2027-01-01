using System.Reflection;
using Hyperbee.Json.Path.Filters;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors.Element.Functions;

/// <summary>The JSONPath function <c>search()</c> for <see cref="System.Text.Json.JsonElement"/>.</summary>
public class SearchElementFunction() : ExtensionFunction( SearchMethod, CompareConstraint.MustNotCompare, BuiltInFunction.Search )
{
    /// <summary>The name that filters use.</summary>
    public const string Name = "search";
    private static readonly MethodInfo SearchMethod = GetMethod<SearchElementFunction>( nameof( Search ) );

    /// <summary>Tests whether any part of a string matches a pattern.</summary>
    /// <param name="argValue">The string.</param>
    /// <param name="argPattern">The I-Regexp pattern.</param>
    /// <returns>True when a part of the string matches.</returns>
    public static ScalarValue<bool> Search( IValueType argValue, IValueType argPattern )
    {
        if ( !argValue.TryGetValue<string>( out var value ) || value == null )
            return false;

        if ( !argPattern.TryGetValue<string>( out var pattern ) || pattern == null )
            return false;

        return IRegexp.IsMatch( value, pattern, entire: false );
    }
}
