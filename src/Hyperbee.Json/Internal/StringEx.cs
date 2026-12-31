namespace Hyperbee.Json.Internal;

/// <summary>
/// String helpers that <see cref="string"/> does not carry on every target.
/// </summary>
/// <remarks>
/// <c>string.Concat</c> gained its span overloads in .NET Core 3.0 but they are not part
/// of the netstandard2.1 contract. On net10.0 and net11.0 this forwards to the framework
/// overload, which writes straight into the new string; under NETSTANDARD it does the
/// same thing by hand with one <c>string.Create</c>, so neither path builds an
/// intermediate string.
/// </remarks>
internal static class StringEx
{
    public static string Concat( ReadOnlySpan<char> first, ReadOnlySpan<char> second, ReadOnlySpan<char> third )
    {
#if NETSTANDARD
        var length = first.Length + second.Length + third.Length;

        if ( length == 0 )
            return string.Empty;

        var buffer = new char[length];
        var target = buffer.AsSpan();

        first.CopyTo( target );
        second.CopyTo( target[first.Length..] );
        third.CopyTo( target[(first.Length + second.Length)..] );

        return new string( buffer );
#else
        return string.Concat( first, second, third );
#endif
    }

    /// <summary>
    /// The number of Unicode scalar values, which is how RFC 9535 measures a string.
    /// </summary>
    public static int CountScalars( string value )
    {
        var count = value.Length;

        for ( var i = 1; i < value.Length; i++ )
        {
            if ( char.IsSurrogatePair( value[i - 1], value[i] ) )
                count--;
        }

        return count;
    }

    /// <summary>
    /// False when the string has a surrogate that is not a part of a pair.
    /// </summary>
    public static bool IsWellFormed( string value )
    {
        for ( var i = 0; i < value.Length; i++ )
        {
            if ( !char.IsSurrogate( value[i] ) )
                continue;

            if ( i + 1 == value.Length || !char.IsSurrogatePair( value[i], value[i + 1] ) )
                return false;

            i++;
        }

        return true;
    }

    /// <summary>
    /// Orders two strings by their Unicode scalar values, as RFC 9535 does.
    /// </summary>
    /// <remarks>
    /// An ordinal comparison orders by UTF-16 unit, which puts the characters outside the basic plane before
    /// U+E000 to U+FFFF.
    /// </remarks>
    public static int CompareScalars( string left, string right )
    {
        var length = Math.Min( left.Length, right.Length );

        for ( var i = 0; i < length; i++ )
        {
            var (leftChar, rightChar) = (left[i], right[i]);

            if ( leftChar == rightChar )
                continue;

            var leftSurrogate = char.IsSurrogate( leftChar );

            return leftSurrogate == char.IsSurrogate( rightChar )
                ? leftChar.CompareTo( rightChar )
                : leftSurrogate ? 1 : -1;
        }

        return left.Length.CompareTo( right.Length );
    }
}
