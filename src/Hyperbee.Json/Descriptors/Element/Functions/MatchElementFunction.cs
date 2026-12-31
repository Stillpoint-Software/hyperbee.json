using System.Reflection;
using Hyperbee.Json.Path.Filters;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors.Element.Functions;

public class MatchElementFunction() : ExtensionFunction( MatchMethod, CompareConstraint.MustNotCompare, BuiltInFunction.Match )
{
    public const string Name = "match";
    private static readonly MethodInfo MatchMethod = GetMethod<MatchElementFunction>( nameof( Match ) );

    public static ScalarValue<bool> Match( IValueType argValue, IValueType argPattern )
    {
        if ( !argValue.TryGetValue<string>( out var value ) || value == null )
            return false;

        if ( !argPattern.TryGetValue<string>( out var pattern ) || pattern == null )
            return false;

        return IRegexp.IsMatch( value, pattern, entire: true );
    }
}
