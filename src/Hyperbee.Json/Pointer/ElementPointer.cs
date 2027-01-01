using System.Buffers;
using System.Text.Json;

namespace Hyperbee.Json.Pointer;

/// <summary>
/// Evaluates the text of a pointer on an element, without parsing it first and without allocating.
/// </summary>
internal static class ElementPointer
{
    public static bool TryGetValue( in JsonElement root, ReadOnlySpan<char> pointer, out JsonElement value )
    {
        if ( !pointer.IsEmpty && pointer[0] == '#' )
            return TryGetFromFragment( root, pointer[1..], out value );

        value = root;

        if ( !PointerText.IsValid( pointer ) )
        {
            value = default;
            return false;
        }

        while ( !pointer.IsEmpty )
        {
            var segment = PointerText.TakeSegment( ref pointer );

            switch ( value.ValueKind )
            {
                case JsonValueKind.Object when TryGetProperty( value, segment, out var property ):
                    value = property;
                    break;

                case JsonValueKind.Array when PointerText.TryParseIndex( segment, out var index ) && index < value.GetArrayLength():
                    value = value[index];
                    break;

                default:
                    value = default;
                    return false;
            }
        }

        return true;
    }

    private static bool TryGetProperty( in JsonElement value, ReadOnlySpan<char> segment, out JsonElement property )
    {
        return segment.IndexOf( '~' ) < 0
            ? value.TryGetProperty( segment, out property )
            : TryGetEscapedProperty( value, segment, out property );
    }

    // These are separate methods, so that only the pointers that need a buffer pay for it

    private static bool TryGetEscapedProperty( in JsonElement value, ReadOnlySpan<char> segment, out JsonElement property )
    {
        char[] rented = null;

        var buffer = segment.Length <= PointerText.StackLength
            ? stackalloc char[PointerText.StackLength]
            : rented = ArrayPool<char>.Shared.Rent( segment.Length );

        try
        {
            var written = PointerText.Unescape( segment, buffer );
            return value.TryGetProperty( buffer[..written], out property );
        }
        finally
        {
            if ( rented != null )
                ArrayPool<char>.Shared.Return( rented );
        }
    }

    private static bool TryGetFromFragment( in JsonElement root, ReadOnlySpan<char> fragment, out JsonElement value )
    {
        char[] rented = null;

        var buffer = fragment.Length <= PointerText.StackLength
            ? stackalloc char[PointerText.StackLength]
            : rented = ArrayPool<char>.Shared.Rent( fragment.Length );

        try
        {
            value = default;

            return PointerText.TryDecodeFragment( fragment, buffer, out var written )
                && (written == 0 || buffer[0] == '/') // a decoded `#` does not start another fragment
                && TryGetValue( root, buffer[..written], out value );
        }
        finally
        {
            if ( rented != null )
                ArrayPool<char>.Shared.Return( rented );
        }
    }
}
