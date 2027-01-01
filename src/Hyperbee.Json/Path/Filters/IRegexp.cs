using System.Text.RegularExpressions;
using Hyperbee.Json.Core;

namespace Hyperbee.Json.Path.Filters;

/// <summary>Support for I-Regexp patterns, RFC 9485, which <c>match()</c> and <c>search()</c> use.</summary>
public static class IRegexp
{
    // Returns null when the pattern is not valid, because RFC 9535 says that it then matches nothing

    internal static Regex Create( string pattern, bool entire )
    {
        try
        {
            return new Regex( GetPattern( pattern, entire ) );
        }
        catch ( ArgumentException )
        {
            return null;
        }
    }

    internal static bool IsMatch( string value, string pattern, bool entire )
    {
        try
        {
            return Regex.IsMatch( value, GetPattern( pattern, entire ) );
        }
        catch ( ArgumentException )
        {
            return false;
        }
    }

    private static string GetPattern( string pattern, bool entire )
    {
        var converted = ConvertToIRegexp( pattern );

        // the group makes the anchors apply to every alternative, and `$` would accept a trailing newline
        return entire ? $@"\A(?:{converted})\z" : converted;
    }

    /// <summary>Converts an I-Regexp pattern to the equivalent .NET pattern.</summary>
    /// <param name="pattern">The I-Regexp pattern.</param>
    /// <returns>The .NET pattern. It is not anchored.</returns>
    public static string ConvertToIRegexp( ReadOnlySpan<char> pattern )
    {
        // RFC-9535 States that regular expressions must conform to the I-Regexp format (RFC-9485).
        //
        // A dot matches a whole Unicode character, but not a line break. I-Regexp has no anchors, so `^` and `$`
        // are ordinary characters. None of them is special inside a character class, except for a leading `^`.

        if ( pattern.IndexOfAny( '.', '^', '$' ) < 0 )
            return pattern.ToString();

        var builder = new ValueStringBuilder( stackalloc char[256] );
        var inCharacterClass = false;

        for ( var i = 0; i < pattern.Length; i++ )
        {
            var current = pattern[i];

            switch ( current )
            {
                case '\\' when i + 1 < pattern.Length:
                    builder.Append( current );
                    builder.Append( pattern[++i] ); // an escaped character is already ordinary
                    continue;

                case '[':
                    inCharacterClass = true;
                    break;

                case ']':
                    inCharacterClass = false;
                    break;

                case '.' when !inCharacterClass:
                    builder.Append( @"(?:[^\r\n]|\p{Cs}\p{Cs})" );
                    continue;

                case '^' when !inCharacterClass:
                case '$' when !inCharacterClass:
                    builder.Append( '\\' );
                    break;
            }

            builder.Append( current );
        }

        return builder.ToString();
    }
}
