using System.Buffers;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
#if !NETSTANDARD
using System.Runtime.InteropServices;
using System.Text;
#endif

namespace Hyperbee.Json.Core;

// Writes an RFC 9535 normalized path, such as $['store']['book'][0], one segment at a time. The path can be cut
// back to an earlier length, so that the paths of neighbors share the work for their common start.
//
// https://www.rfc-editor.org/rfc/rfc9535.html#section-2.7
//
// This is a mutable struct. Keep it in a field that is not readonly, and pass it by reference.

internal struct NormalizedPathWriter
{
    private const int InitialCapacity = 64;

    private readonly bool _pooled;
    private char[] _buffer;
    private int _length;

    // A pooled writer needs a call to Dispose

    public NormalizedPathWriter( bool pooled )
    {
        _pooled = pooled;
        _buffer = pooled ? ArrayPool<char>.Shared.Rent( InitialCapacity ) : new char[InitialCapacity];
        _buffer[0] = '$';
        _length = 1;
    }

    public readonly int Length => _length;

    public readonly string ToString( int length ) => new( _buffer, 0, length );
    public override readonly string ToString() => ToString( _length );

    public void Truncate( int length ) => _length = length;

    public void AppendIndex( int index )
    {
        Reserve( 12 ); // the longest int, and the brackets

        _buffer[_length++] = '[';
        index.TryFormat( _buffer.AsSpan( _length ), out var written, default, CultureInfo.InvariantCulture );
        _length += written;
        _buffer[_length++] = ']';
    }

    public void AppendName( ReadOnlySpan<char> name )
    {
        Reserve( name.Length * 6 + 4 ); // the longest escape is 6 characters

        var buffer = _buffer;
        var length = _length;

        buffer[length++] = '[';
        buffer[length++] = '\'';

        foreach ( var value in name )
        {
            if ( value >= ' ' && value != '\'' && value != '\\' )
            {
                buffer[length++] = value;
                continue;
            }

            buffer[length++] = '\\';

            switch ( value )
            {
                case '\b':
                    buffer[length++] = 'b';
                    break;
                case '\t':
                    buffer[length++] = 't';
                    break;
                case '\n':
                    buffer[length++] = 'n';
                    break;
                case '\f':
                    buffer[length++] = 'f';
                    break;
                case '\r':
                    buffer[length++] = 'r';
                    break;
                case '\'':
                case '\\':
                    buffer[length++] = value;
                    break;
                default:
                    "u00".AsSpan().CopyTo( buffer.AsSpan( length ) );
                    buffer[length + 3] = value < 0x10 ? '0' : '1';
                    buffer[length + 4] = "0123456789abcdef"[value & 0xF];
                    length += 5;
                    break;
            }
        }

        buffer[length++] = '\'';
        buffer[length++] = ']';

        _length = length;
    }

    public void AppendName( in JsonProperty property )
    {
#if !NETSTANDARD
        // Most names can be copied straight from the document, without a string for the name

        var name = JsonMarshal.GetRawUtf8PropertyName( property );

        if ( name.IndexOfAny( (byte) '\'', (byte) '\\' ) < 0 )
        {
            Reserve( name.Length + 4 );

            _buffer[_length++] = '[';
            _buffer[_length++] = '\'';
            _length += Encoding.UTF8.GetChars( name, _buffer.AsSpan( _length ) );
            _buffer[_length++] = '\'';
            _buffer[_length++] = ']';
            return;
        }
#endif
        AppendName( property.Name.AsSpan() );
    }

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private void Reserve( int count )
    {
        if ( _buffer.Length - _length < count )
            Grow( count );
    }

    [MethodImpl( MethodImplOptions.NoInlining )]
    private void Grow( int count )
    {
        var capacity = Math.Max( _buffer.Length * 2, _length + count );
        var buffer = _pooled ? ArrayPool<char>.Shared.Rent( capacity ) : new char[capacity];

        _buffer.AsSpan( 0, _length ).CopyTo( buffer );

        if ( _pooled )
            ArrayPool<char>.Shared.Return( _buffer );

        _buffer = buffer;
    }

    public void Dispose()
    {
        var buffer = _buffer;
        _buffer = null;

        if ( _pooled && buffer != null )
            ArrayPool<char>.Shared.Return( buffer );
    }
}
