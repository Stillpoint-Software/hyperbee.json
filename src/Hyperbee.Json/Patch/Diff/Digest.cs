using System.Buffers;
using System.Buffers.Binary;
using System.Buffers.Text;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Hyperbee.Json.Patch.Diff;

/// <summary>
/// The hash of a value, and about how many characters it takes as JSON.
/// </summary>
/// <remarks>
/// Equal values have equal hashes. The hashes only choose which items of two arrays to compare, and the differ
/// compares those for real, so two different values with the same hash can't give a wrong patch.
/// </remarks>
internal readonly record struct Digest( ulong Hash, int Size );

internal static class DigestHash
{
    private const ulong Prime1 = 0x9E3779B97F4A7C15;
    private const ulong Prime2 = 0xC2B2AE3D27D4EB4F;

    public const ulong Null = 0x6E756C6C;
    public const ulong True = 0x74727565;
    public const ulong False = 0x66616C73;
    public const ulong Object = 0x6F626A65;
    public const ulong Array = 0x61727261;

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public static ulong Mix( ulong hash, ulong value )
    {
        hash = (hash ^ value) * Prime1;
        return hash ^ (hash >> 32);
    }

    /// <summary>
    /// The hash of a JSON number, which is the same for 1, 1.0, and 10e-1.
    /// </summary>
    public static ulong FromNumber( ReadOnlySpan<byte> text )
    {
        // read the digits as an integer without the zeros at its end, and a power of ten

        var (digits, power, zeros, decimals) = (0UL, 0, 0, 0);
        var negative = false;
        var fraction = false;

        for ( var index = 0; index < text.Length; index++ )
        {
            var value = text[index];

            switch ( value )
            {
                case (byte) '-':
                    negative = true;
                    break;

                case (byte) '.':
                    fraction = true;
                    break;

                case (byte) 'e' or (byte) 'E':
                    index++;

                    if ( text[index] == '+' )
                        index++;

                    if ( !Utf8Parser.TryParse( text[index..], out power, out _ ) )
                        return 0; // the exponent is too large

                    index = text.Length;
                    break;

                case (byte) '0':
                    zeros++;
                    decimals += fraction ? 1 : 0;
                    break;

                default:
                    for ( ; zeros > 0; zeros-- )
                        digits *= 10;

                    digits = digits * 10 + value - '0'; // it wraps when there are many digits, which is fine for a hash
                    decimals += fraction ? 1 : 0;
                    break;
            }
        }

        if ( digits == 0 )
            return Prime2;

        return Mix( negative ? ~digits : digits, (ulong) ((long) power - decimals + zeros) );
    }

    public static Digest ReadNumber( long value )
    {
        Span<byte> text = stackalloc byte[32];
        Utf8Formatter.TryFormat( value, text, out var length );

        return new Digest( FromNumber( text[..length] ), length );
    }

    public static Digest ReadNumber( double value )
    {
        Span<byte> text = stackalloc byte[64];

        return Utf8Formatter.TryFormat( value, text, out var length )
            ? new Digest( FromNumber( text[..length] ), length )
            : new Digest( 0, 8 );
    }

    public static ulong FromBytes( ReadOnlySpan<byte> text )
    {
        var hash = (ulong) text.Length;

        for ( ; text.Length >= 8; text = text[8..] )
            hash = Mix( hash, BinaryPrimitives.ReadUInt64LittleEndian( text ) );

        var tail = 0UL;

        foreach ( var value in text )
            tail = (tail << 8) | value;

        return Mix( hash, tail );
    }

    /// <summary>
    /// The hash of a name, for a node type that has all names as strings.
    /// </summary>
    public static ulong FromName( string name ) => FromBytes( MemoryMarshal.AsBytes( name.AsSpan() ) );

    public static ulong FromText( string text )
    {
        // the same hash as the UTF-8 text of a JsonElement

        var size = Encoding.UTF8.GetMaxByteCount( text.Length );
        byte[] pooled = null;

        var buffer = size <= 256
            ? stackalloc byte[256]
            : pooled = ArrayPool<byte>.Shared.Rent( size );

        var hash = FromBytes( buffer[..Encoding.UTF8.GetBytes( text, buffer )] );

        if ( pooled != null )
            ArrayPool<byte>.Shared.Return( pooled );

        return hash;
    }
}
