using System.Reflection;
using Hyperbee.Json.Path.Filters;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors.Element.Functions;

/// <summary>The JSONPath function <c>match()</c> for <see cref="System.Text.Json.JsonElement"/>.</summary>
public class MatchElementFunction() : ExtensionFunction( MatchMethod, CompareConstraint.MustNotCompare, BuiltInFunction.Match )
{
    /// <summary>The name that filters use.</summary>
    public const string Name = "match";
    private static readonly MethodInfo MatchMethod = GetMethod<MatchElementFunction>( nameof( Match ) );

    /// <summary>Tests whether a whole string matches a pattern.</summary>
    /// <param name="argValue">The string.</param>
    /// <param name="argPattern">The I-Regexp pattern.</param>
    /// <returns>True when the whole string matches.</returns>
    public static ScalarValue<bool> Match( IValueType argValue, IValueType argPattern )
    {
        if ( !argValue.TryGetValue<string>( out var value ) || value == null )
            return false;

        if ( !argPattern.TryGetValue<string>( out var pattern ) || pattern == null )
            return false;

        return IRegexp.IsMatch( value, pattern, entire: true );
    }
}
