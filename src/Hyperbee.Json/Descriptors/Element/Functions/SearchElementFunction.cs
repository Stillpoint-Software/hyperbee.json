using System.Reflection;
using Hyperbee.Json.Path.Filters;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors.Element.Functions;

public class SearchElementFunction() : ExtensionFunction( SearchMethod, CompareConstraint.MustNotCompare, BuiltInFunction.Search )
{
    public const string Name = "search";
    private static readonly MethodInfo SearchMethod = GetMethod<SearchElementFunction>( nameof( Search ) );

    public static ScalarValue<bool> Search( IValueType argValue, IValueType argPattern )
    {
        if ( !argValue.TryGetValue<string>( out var value ) || value == null )
            return false;

        if ( !argPattern.TryGetValue<string>( out var pattern ) || pattern == null )
            return false;

        return IRegexp.IsMatch( value, pattern, entire: false );
    }
}
