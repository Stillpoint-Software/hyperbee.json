using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
#if !NETSTANDARD
using System.Runtime.InteropServices;
#endif

namespace Hyperbee.Json.Core;

// Compares elements by content, and gives equal elements the same hash code:
//
// - Numbers are equal when their values are, at full precision, so 1 equals 1.0 and 10e-1.
// - Strings and names are equal when they are the same after their escapes are decoded.
// - The order of the members of an object doesn't matter. When a name repeats, its values are compared in order.

internal static class JsonElementEquality
{
    public static bool DeepEquals( in JsonElement left, in JsonElement right )
    {
#if !NETSTANDARD
        if ( left.ValueKind != right.ValueKind )
            return false;

        if ( left.ValueKind == JsonValueKind.Undefined )
            return true;

        try
        {
            return JsonElement.DeepEquals( left, right );
        }
        catch ( ArgumentOutOfRangeException )
        {
            // .NET can't compare a number with a very large exponent, such as 1e9999999999
        }
#endif
        return PortableDeepEquals( left, right );
    }

    // Uses only what System.Text.Json 8 has

    internal static bool PortableDeepEquals( in JsonElement left, in JsonElement right )
    {
        var kind = left.ValueKind;

        if ( kind != right.ValueKind )
            return false;

        switch ( kind )
        {
            case JsonValueKind.Object:
                RuntimeHelpers.EnsureSufficientExecutionStack();
                return ObjectEquals( left, right );

            case JsonValueKind.Array:
                RuntimeHelpers.EnsureSufficientExecutionStack();
                return ArrayEquals( left, right );

            case JsonValueKind.String:
                return left.ValueEquals( right.GetString() );

            case JsonValueKind.Number:
                return NumberEquals( left, right );

            default:
                return true; // the kind is the value
        }
    }

    private static bool ArrayEquals( in JsonElement left, in JsonElement right )
    {
        if ( left.GetArrayLength() != right.GetArrayLength() )
            return false;

        var rightItems = right.EnumerateArray();

        foreach ( var item in left.EnumerateArray() )
        {
            rightItems.MoveNext();

            if ( !PortableDeepEquals( item, rightItems.Current ) )
                return false;
        }

        return true;
    }

    private static bool ObjectEquals( in JsonElement left, in JsonElement right )
    {
        var leftMembers = left.EnumerateObject();
        var rightMembers = right.EnumerateObject();

        // objects that are equal usually have their members in the same order, and then no lookup is needed

        while ( leftMembers.MoveNext() )
        {
            if ( !rightMembers.MoveNext() )
                return false;

            var leftMember = leftMembers.Current;
            var rightMember = rightMembers.Current;

            if ( !leftMember.NameEquals( rightMember.Name ) )
                return UnorderedEquals( leftMembers, rightMembers );

            if ( !PortableDeepEquals( leftMember.Value, rightMember.Value ) )
                return false;
        }

        return !rightMembers.MoveNext();
    }

    // Compares the members from the current one of each side

    private static bool UnorderedEquals( JsonElement.ObjectEnumerator left, JsonElement.ObjectEnumerator right )
    {
        var members = new List<(string Name, JsonElement Value, int Next)>();

        do
        {
            members.Add( (right.Current.Name, right.Current.Value, -1) );
        } while ( right.MoveNext() );

        // the first member of each name, which links to the next one with that name

        var lookup = new Dictionary<string, int>( members.Count );

        for ( var i = members.Count - 1; i >= 0; i-- )
        {
            var (name, value, _) = members[i];

            if ( lookup.TryGetValue( name, out var next ) )
                members[i] = (name, value, next);

            lookup[name] = i;
        }

        var remaining = members.Count;

        do
        {
            var member = left.Current;
            var name = member.Name;

            if ( !lookup.TryGetValue( name, out var index ) || index < 0 )
                return false;

            if ( !PortableDeepEquals( member.Value, members[index].Value ) )
                return false;

            lookup[name] = members[index].Next;
            remaining--;
        } while ( left.MoveNext() );

        return remaining == 0;
    }

    private static bool NumberEquals( in JsonElement left, in JsonElement right )
    {
        if ( left.TryGetInt64( out var leftValue ) && right.TryGetInt64( out var rightValue ) )
            return leftValue == rightValue;

        return new JsonNumberText( GetNumberText( left ) ).Equals( new JsonNumberText( GetNumberText( right ) ) );
    }

    private static ReadOnlySpan<byte> GetNumberText( in JsonElement element )
    {
#if NETSTANDARD
        return Encoding.ASCII.GetBytes( element.GetRawText() );
#else
        return JsonMarshal.GetRawUtf8Value( element );
#endif
    }

    // Contents that are nested deeper than `depth` are left out. A negative depth has no limit.

    public static int GetHashCode( in JsonElement element, int depth )
    {
        var kind = element.ValueKind;

        switch ( kind )
        {
            case JsonValueKind.Number:
                return HashCode.Combine( kind, new JsonNumberText( GetNumberText( element ) ).GetHashCode() );

            case JsonValueKind.String:
                return HashCode.Combine( kind, GetStringHashCode( element ) );

            case JsonValueKind.Array:
                {
                    RuntimeHelpers.EnsureSufficientExecutionStack();

                    var hash = new HashCode();
                    hash.Add( kind );
                    hash.Add( element.GetArrayLength() );

                    if ( depth != 0 )
                    {
                        foreach ( var item in element.EnumerateArray() )
                            hash.Add( GetHashCode( item, depth - 1 ) );
                    }

                    return hash.ToHashCode();
                }

            case JsonValueKind.Object:
                {
                    RuntimeHelpers.EnsureSufficientExecutionStack();

                    var sum = 0; // the order of the members doesn't matter

                    foreach ( var member in element.EnumerateObject() )
                    {
                        var value = depth != 0 ? GetHashCode( member.Value, depth - 1 ) : 0;
                        sum = unchecked(sum + HashCode.Combine( GetNameHashCode( member ), value ));
                    }

                    return HashCode.Combine( kind, sum );
                }

            default:
                return HashCode.Combine( kind );
        }
    }

#if NETSTANDARD
    private static int GetStringHashCode( in JsonElement element ) => element.GetString()!.GetHashCode();

    private static int GetNameHashCode( in JsonProperty member ) => member.Name.GetHashCode();
#else
    private static int GetStringHashCode( in JsonElement element )
    {
        var text = JsonMarshal.GetRawUtf8Value( element )[1..^1]; // without the quotes

        return text.Contains( (byte) '\\' )
            ? GetTextHashCode( Encoding.UTF8.GetBytes( element.GetString()! ) )
            : GetTextHashCode( text );
    }

    private static int GetNameHashCode( in JsonProperty member )
    {
        var name = JsonMarshal.GetRawUtf8PropertyName( member );

        return name.Contains( (byte) '\\' )
            ? GetTextHashCode( Encoding.UTF8.GetBytes( member.Name ) )
            : GetTextHashCode( name );
    }

    private static int GetTextHashCode( ReadOnlySpan<byte> text )
    {
        var hash = new HashCode();
        hash.AddBytes( text );
        return hash.ToHashCode();
    }
#endif
}
