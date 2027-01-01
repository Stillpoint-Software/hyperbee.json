using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Hyperbee.Json.Tests.TestSupport;

/// <summary>
/// A plain version of the RFC 8785 rules for strings, names, and structure, to compare the real one with.
/// </summary>
/// <remarks>
/// A document is made of dictionaries, lists, strings, booleans, null, and numbers as canonical text in a
/// <see cref="StringBuilder"/>.
/// </remarks>
internal static class JcsReference
{
    public static string Canonicalize( object value )
    {
        return value switch
        {
            null => "null",
            bool boolean => boolean ? "true" : "false",
            StringBuilder number => number.ToString(),
            string text => $"\"{string.Concat( text.Select( Escape ) )}\"",
            List<object> list => $"[{string.Join( ',', list.Select( Canonicalize ) )}]",
            Dictionary<string, object> properties =>
                $"{{{string.Join( ',', properties.OrderBy( x => x.Key, StringComparer.Ordinal ).Select( x => $"{Canonicalize( x.Key )}:{Canonicalize( x.Value )}" ) )}}}",
            _ => throw new ArgumentException( value.GetType().Name )
        };
    }

    private static string Escape( char value )
    {
        return value switch
        {
            '"' => "\\\"",
            '\\' => @"\\",
            '\b' => "\\b",
            '\t' => "\\t",
            '\n' => "\\n",
            '\f' => "\\f",
            '\r' => "\\r",
            < ' ' => $"\\u{(int) value:x4}",
            _ => value.ToString()
        };
    }
}
