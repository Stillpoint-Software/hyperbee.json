using System.Buffers;
using System.Buffers.Binary;
using System.Buffers.Text;
using System.Text;

namespace Hyperbee.Json.Canonicalization;

/// <summary>
/// Writes RFC 8785 canonical JSON to a pooled buffer. Use in a try finally with an explicit Dispose.
/// </summary>
/// <remarks>
/// Values are written in the order they arrive. The writer records where each property starts and ends, and when an
/// object closes with its names out of order, it moves the finished properties into place. A document whose names are
/// already in order is written in one pass.
/// </remarks>
internal ref struct CanonicalWriter
{
    private const int InsertionSortLength = 16;

    private static readonly UTF8Encoding StrictUtf8 = new( encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true );

#if !NETSTANDARD
    private static readonly SearchValues<char> EscapedChars = SearchValues.Create(
        "\0\u0001\u0002\u0003\u0004\u0005\u0006\u0007\b\t\n\u000b\f\r\u000e\u000f" +
        "\u0010\u0011\u0012\u0013\u0014\u0015\u0016\u0017\u0018\u0019\u001a\u001b\u001c\u001d\u001e\u001f\"\\" );
#endif

    private readonly bool _rejectNegativeZero;

    private byte[] _buffer;
    private int _length;
    private byte[] _scratch;

    // The properties of every open object. Each object starts with a marker entry, and _object is the index of the
    // innermost one.
    private Member[] _members;
    private int _memberCount;
    private int _object;

    public CanonicalWriter( JsonCanonicalizerOptions options )
    {
        _rejectNegativeZero = options.RejectNegativeZero;
        _buffer = [];
        _length = 0;
        _scratch = [];
        _members = [];
        _memberCount = 0;
        _object = -1;
    }

    public readonly ReadOnlySpan<byte> WrittenSpan => _buffer.AsSpan( 0, _length );

    public void Dispose()
    {
        // What gets signed can be confidential, so leave nothing behind in the shared pool.
        ArrayPool<byte>.Shared.Return( _buffer, clearArray: true );
        ArrayPool<byte>.Shared.Return( _scratch, clearArray: true );
        ArrayPool<Member>.Shared.Return( _members );

        this = default;
    }

    // Structure

    public void StartArray()
    {
        StartValue( 1 );
        _buffer[_length++] = (byte) '[';
    }

    public void EndArray()
    {
        Ensure( 1 );
        _buffer[_length++] = (byte) ']';
    }

    public void StartObject()
    {
        StartValue( 1 );
        _buffer[_length++] = (byte) '{';

        EnsureMembers( 1 );
        _members[_memberCount] = new Member { Start = _length, End = _object };
        _object = _memberCount++;
    }

    public void EndObject()
    {
        EndMember();

        if ( _members[_object].Flags == MemberFlags.Unsorted )
            SortMembers();

        _memberCount = _object;
        _object = _members[_object].End;

        Ensure( 1 );
        _buffer[_length++] = (byte) '}';
    }

    // Names

    /// <summary>Writes a name from the text between the quotes of a valid JSON string.</summary>
    public void WriteName( ReadOnlySpan<byte> name, bool escaped )
    {
        var start = StartName();

        if ( escaped )
            WriteEscaped( name );
        else
            Append( name );

        EndName( start, escaped );
    }

    public void WriteName( string name )
    {
        var start = StartName();
        var escaped = WriteChars( name );

        EndName( start, escaped );
    }

    private int StartName()
    {
        EndMember();
        Ensure( 2 );

        if ( _memberCount - 1 > _object )
            _buffer[_length++] = (byte) ',';

        _buffer[_length++] = (byte) '"';
        return _length;
    }

    private void EndName( int start, bool escaped )
    {
        var length = _length - start;

        Ensure( 2 );
        _buffer[_length++] = (byte) '"';
        _buffer[_length++] = (byte) ':';

        var member = Member.Create( _buffer.AsSpan( start, length ), start, escaped );
        EnsureMembers( 1 );

        ref var marker = ref _members[_object];

        if ( marker.Flags == MemberFlags.None && _memberCount - 1 > _object )
        {
            var comparison = Compare( _members[_memberCount - 1], member );

            if ( comparison == 0 )
                throw DuplicateName( member );

            if ( comparison > 0 )
                marker.Flags = MemberFlags.Unsorted;
        }

        _members[_memberCount++] = member;
    }

    private readonly void EndMember()
    {
        if ( _memberCount - 1 > _object )
            _members[_memberCount - 1].End = _length;
    }

    // Values

    public void WriteNull() => WriteLiteral( "null"u8 );

    public void WriteBoolean( bool value ) => WriteLiteral( value ? "true"u8 : "false"u8 );

    private void WriteLiteral( ReadOnlySpan<byte> value )
    {
        StartValue( value.Length );
        Append( value );
    }

    /// <summary>Writes a string from the text between the quotes of a valid JSON string.</summary>
    public void WriteString( ReadOnlySpan<byte> value, bool escaped )
    {
        StartValue( value.Length + 2 );
        _buffer[_length++] = (byte) '"';

        if ( escaped )
            WriteEscaped( value );
        else
            Append( value );

        Ensure( 1 );
        _buffer[_length++] = (byte) '"';
    }

    public void WriteString( ReadOnlySpan<char> value )
    {
        StartValue( 1 );
        _buffer[_length++] = (byte) '"';

        WriteChars( value );

        Ensure( 1 );
        _buffer[_length++] = (byte) '"';
    }

    /// <summary>Writes a number from valid JSON text.</summary>
    public void WriteNumber( ReadOnlySpan<byte> value )
    {
        if ( EcmaScriptNumber.IsCanonical( value ) )
        {
            StartValue( value.Length );
            Append( value );
            return;
        }

        if ( !EcmaScriptNumber.TryParse( value, out var number ) )
            throw new JsonCanonicalizationException( $"The number '{Abbreviate( value )}' is out of range for an IEEE 754 double." );

        WriteNumber( number );
    }

    public void WriteNumber( double value )
    {
        if ( !double.IsFinite( value ) )
            throw new JsonCanonicalizationException( "NaN and Infinity have no JSON representation." );

        if ( _rejectNegativeZero && value == 0 && double.IsNegative( value ) )
            throw new JsonCanonicalizationException( "The value contains negative zero." );

        StartValue( EcmaScriptNumber.MaxLength );
        _length += EcmaScriptNumber.Format( value, _buffer.AsSpan( _length ) );
    }

    public void WriteNumber( long value )
    {
        // Above 2^53 a long can fall between two doubles, and RFC 8785 numbers are doubles
        if ( value is < -(1L << 53) or > 1L << 53 )
        {
            WriteNumber( (double) value );
            return;
        }

        StartValue( EcmaScriptNumber.MaxLength );
        Utf8Formatter.TryFormat( value, _buffer.AsSpan( _length ), out var written );
        _length += written;
    }

    // Makes room for a value, and separates it from the one before. The last byte says what came before: no value ends
    // with an opening bracket or a colon, because strings end with a quote.
    private void StartValue( int size )
    {
        Ensure( size + 1 );

        if ( _length > 0 && _buffer[_length - 1] is not ((byte) '[' or (byte) ':') )
            _buffer[_length++] = (byte) ',';
    }

    // Strings

    // Copies JSON string text, replacing each escape sequence with the form RFC 8785 section 3.2.2.2 gives it.
    private void WriteEscaped( ReadOnlySpan<byte> value )
    {
        // No escape sequence has a canonical form longer than itself
        Ensure( value.Length );

        while ( true )
        {
            var index = value.IndexOf( (byte) '\\' );

            if ( index < 0 )
            {
                Append( value );
                return;
            }

            Append( value[..index] );

            var escape = value[index + 1];
            value = value[(index + 2)..];

            if ( escape != 'u' )
            {
                if ( escape != '/' )
                    _buffer[_length++] = (byte) '\\';

                _buffer[_length++] = escape;
                continue;
            }

            int codePoint = ReadHex( value );
            value = value[4..];

            if ( char.IsSurrogate( (char) codePoint ) )
            {
                if ( !char.IsHighSurrogate( (char) codePoint ) || value.Length < 6 || value[0] != '\\' || value[1] != 'u' )
                    throw LoneSurrogate();

                var low = (char) ReadHex( value[2..] );

                if ( !char.IsLowSurrogate( low ) )
                    throw LoneSurrogate();

                codePoint = char.ConvertToUtf32( (char) codePoint, low );
                value = value[6..];
            }

            if ( codePoint < 0x80 )
                WriteAscii( (byte) codePoint );
            else
                WriteMultibyte( codePoint );
        }
    }

    // Returns whether anything was escaped.
    private bool WriteChars( ReadOnlySpan<char> value )
    {
        var escaped = false;

        while ( true )
        {
            var index = IndexOfEscaped( value );
            var run = index < 0 ? value : value[..index];

            try
            {
                if ( _buffer.Length - _length < run.Length * 3L )
                    Ensure( StrictUtf8.GetByteCount( run ) );

                _length += StrictUtf8.GetBytes( run, _buffer.AsSpan( _length ) );
            }
            catch ( EncoderFallbackException ex )
            {
                throw LoneSurrogate( ex );
            }

            if ( index < 0 )
                return escaped;

            Ensure( 6 );
            WriteAscii( (byte) value[index] );

            escaped = true;
            value = value[(index + 1)..];
        }
    }

    private static int IndexOfEscaped( ReadOnlySpan<char> value )
    {
#if NETSTANDARD
        for ( var index = 0; index < value.Length; index++ )
        {
            if ( value[index] is < ' ' or '"' or '\\' )
                return index;
        }

        return -1;
#else
        return value.IndexOfAny( EscapedChars );
#endif
    }

    // Writes one ASCII character, escaped if it has to be. The caller makes room for 6 bytes.
    private void WriteAscii( byte value )
    {
        var escape = value switch
        {
            (byte) '"' => (byte) '"',
            (byte) '\\' => (byte) '\\',
            (byte) '\b' => (byte) 'b',
            (byte) '\t' => (byte) 't',
            (byte) '\n' => (byte) 'n',
            (byte) '\f' => (byte) 'f',
            (byte) '\r' => (byte) 'r',
            < 0x20 => (byte) 'u',
            _ => (byte) 0
        };

        if ( escape == 0 )
        {
            _buffer[_length++] = value;
            return;
        }

        _buffer[_length++] = (byte) '\\';
        _buffer[_length++] = escape;

        if ( escape != 'u' )
            return;

        _buffer[_length++] = (byte) '0';
        _buffer[_length++] = (byte) '0';
        _buffer[_length++] = (byte) (value < 0x10 ? '0' : '1');
        _buffer[_length++] = "0123456789abcdef"u8[value & 0xF];
    }

    // Writes a character outside ASCII as UTF-8. Rune does this, but netstandard2.1 lacks it.
    private void WriteMultibyte( int codePoint )
    {
        if ( codePoint < 0x800 )
        {
            _buffer[_length++] = (byte) (0xC0 | (codePoint >> 6));
        }
        else
        {
            if ( codePoint < 0x10000 )
            {
                _buffer[_length++] = (byte) (0xE0 | (codePoint >> 12));
            }
            else
            {
                _buffer[_length++] = (byte) (0xF0 | (codePoint >> 18));
                _buffer[_length++] = (byte) (0x80 | ((codePoint >> 12) & 0x3F));
            }

            _buffer[_length++] = (byte) (0x80 | ((codePoint >> 6) & 0x3F));
        }

        _buffer[_length++] = (byte) (0x80 | (codePoint & 0x3F));
    }

    private static int ReadHex( ReadOnlySpan<byte> value )
    {
        var result = 0;

        for ( var index = 0; index < 4; index++ )
        {
            int digit = value[index];
            result = (result << 4) | (digit <= '9' ? digit - '0' : (digit | 0x20) - 'a' + 10);
        }

        return result;
    }

    // Sorting

    private void SortMembers()
    {
        var first = _object + 1;
        var count = _memberCount - first;

        EnsureMembers( count ); // the free end of the array is the merge buffer

        var members = Sort( _members.AsSpan( first, count ), _members.AsSpan( _memberCount, count ) );

        for ( var index = 1; index < count; index++ )
        {
            if ( Compare( members[index - 1], members[index] ) == 0 )
                throw DuplicateName( members[index] );
        }

        // Leading properties that are already in place stay there
        var position = _members[_object].Start;

        while ( members[0].Quote == position )
        {
            position = members[0].End + 1;
            members = members[1..];
        }

        var size = _length - position;
        EnsureScratch( size );

        var source = _scratch.AsSpan( 0, size );
        _buffer.AsSpan( position, size ).CopyTo( source );

        var destination = _buffer.AsSpan( position, size );
        var offset = 0;

        foreach ( ref readonly var member in members )
        {
            if ( offset > 0 )
                destination[offset++] = (byte) ',';

            var property = source[(member.Quote - position)..(member.End - position)];
            property.CopyTo( destination[offset..] );
            offset += property.Length;
        }
    }

    // A merge sort, so that no order of names takes more than n log n comparisons. Returns whichever span holds the
    // result.
    private readonly Span<Member> Sort( Span<Member> members, Span<Member> buffer )
    {
        for ( var start = 0; start < members.Length; start += InsertionSortLength )
            InsertionSort( members[start..Math.Min( start + InsertionSortLength, members.Length )] );

        for ( long width = InsertionSortLength; width < members.Length; width *= 2 )
        {
            for ( long start = 0; start < members.Length; start += width * 2 )
            {
                var middle = (int) Math.Min( start + width, members.Length );
                var end = (int) Math.Min( start + width * 2, members.Length );

                Merge( members[(int) start..middle], members[middle..end], buffer[(int) start..end] );
            }

            var result = buffer;
            buffer = members;
            members = result;
        }

        return members;
    }

    private readonly void InsertionSort( Span<Member> members )
    {
        for ( var index = 1; index < members.Length; index++ )
        {
            var member = members[index];
            var position = index;

            while ( position > 0 && Compare( members[position - 1], member ) > 0 )
            {
                members[position] = members[position - 1];
                position--;
            }

            members[position] = member;
        }
    }

    private readonly void Merge( ReadOnlySpan<Member> left, ReadOnlySpan<Member> right, Span<Member> result )
    {
        var index = 0;

        while ( left.Length > 0 && right.Length > 0 )
        {
            if ( Compare( left[0], right[0] ) <= 0 )
            {
                result[index++] = left[0];
                left = left[1..];
            }
            else
            {
                result[index++] = right[0];
                right = right[1..];
            }
        }

        left.CopyTo( result[index..] );
        right.CopyTo( result[index..] );
    }

    // Compares two names by their UTF-16 code units.
    private readonly int Compare( in Member left, in Member right )
    {
        if ( left.Prefix != right.Prefix )
            return left.Prefix < right.Prefix ? -1 : 1;

        var leftName = NameOf( left );
        var rightName = NameOf( right );

        if ( ((left.Flags | right.Flags) & MemberFlags.NeedsDecoding) == 0 )
            return leftName.SequenceCompareTo( rightName );

        var leftIndex = 0;
        var rightIndex = 0;

        while ( leftIndex < leftName.Length && rightIndex < rightName.Length )
        {
            var comparison = ReadSortByte( leftName, ref leftIndex ) - ReadSortByte( rightName, ref rightIndex );

            if ( comparison != 0 )
                return comparison;
        }

        return (leftName.Length - leftIndex) - (rightName.Length - rightIndex);
    }

    // Reads the next byte of a name, without its escaping, as a value that sorts like UTF-16.
    //
    // UTF-8 bytes sort by code point. UTF-16 differs in one place: U+E000 to U+FFFF sort after the surrogates that
    // spell U+10000 and above. Those characters start with the bytes EE and EF, and U+10000 and above start with F0 to
    // F4, so raising EE and EF to F5 and F6, which UTF-8 never uses, gives the order of UTF-16.
    private static int ReadSortByte( ReadOnlySpan<byte> name, ref int index )
    {
        var value = name[index++];

        if ( value is 0xEE or 0xEF )
            return value + 7;

        if ( value != '\\' )
            return value;

        var escape = name[index++];

        switch ( escape )
        {
            case (byte) 'b':
                return '\b';
            case (byte) 't':
                return '\t';
            case (byte) 'n':
                return '\n';
            case (byte) 'f':
                return '\f';
            case (byte) 'r':
                return '\r';
            case (byte) 'u':
                value = (byte) ReadHex( name[index..] );
                index += 4;
                return value;
            default:
                return escape;
        }
    }

    private readonly ReadOnlySpan<byte> NameOf( in Member member ) => _buffer.AsSpan( member.Start, member.NameLength );

    // Buffers

    /// <summary>Makes room for this many more bytes, to save growing the buffer step by step.</summary>
    public void Reserve( int size ) => Ensure( size );

    private void Append( ReadOnlySpan<byte> value )
    {
        Ensure( value.Length );
        value.CopyTo( _buffer.AsSpan( _length ) );
        _length += value.Length;
    }

    private void Ensure( int size )
    {
        if ( _buffer.Length - _length < size )
            Grow( ref _buffer, _length, size, clear: true );
    }

    private void EnsureMembers( int count )
    {
        if ( _members.Length - _memberCount < count )
            Grow( ref _members, _memberCount, count, clear: false );
    }

    private void EnsureScratch( int size )
    {
        if ( _scratch.Length < size )
            Grow( ref _scratch, 0, size, clear: true );
    }

    private static void Grow<T>( ref T[] array, int used, int size, bool clear )
    {
        const long maximumLength = 0x7FFFFFC7; // Array.MaxLength, which netstandard2.1 lacks
        const long minimumLength = 256;

        var required = (long) used + size;

        if ( required > maximumLength )
            throw new OutOfMemoryException( "The canonical form is larger than an array can hold." );

        var length = Math.Max( Math.Max( required, array.Length * 2L ), minimumLength );
        var larger = ArrayPool<T>.Shared.Rent( (int) Math.Min( length, maximumLength ) );
        array.AsSpan( 0, used ).CopyTo( larger );

        ArrayPool<T>.Shared.Return( array, clear );
        array = larger;
    }

    // Errors

    private readonly JsonCanonicalizationException DuplicateName( in Member member ) =>
        new( $"The object has more than one property named \"{Abbreviate( NameOf( member ) )}\"." );

    private static JsonCanonicalizationException LoneSurrogate( Exception innerException = null ) =>
        new( "A string contains a surrogate without its pair, so it is not valid Unicode.", innerException );

    private static string Abbreviate( ReadOnlySpan<byte> text )
    {
        const int maximumLength = 64;

        return text.Length <= maximumLength
            ? Encoding.UTF8.GetString( text )
            : Encoding.UTF8.GetString( text[..maximumLength] ) + "...";
    }

    [Flags]
    private enum MemberFlags
    {
        None = 0,
        NeedsDecoding = 1, // the name has escapes or characters outside ASCII
        Unsorted = 2 // on a marker: the names arrived out of order
    }

    private struct Member
    {
        /// <summary>The first 8 bytes of the name as sort bytes, padded with zeros.</summary>
        public ulong Prefix;

        /// <summary>The position of the name, after its quote. On a marker, the position after the brace.</summary>
        public int Start;

        public int NameLength;

        /// <summary>The position after the value. On a marker, the index of the enclosing object's marker.</summary>
        public int End;

        public MemberFlags Flags;

        public readonly int Quote => Start - 1;

        public static Member Create( ReadOnlySpan<byte> name, int start, bool escaped )
        {
            var member = new Member { Start = start, NameLength = name.Length };

            if ( !escaped && IsAscii( name ) )
            {
                if ( name.Length >= sizeof( ulong ) )
                {
                    member.Prefix = BinaryPrimitives.ReadUInt64BigEndian( name );
                    return member;
                }

                foreach ( var value in name )
                    member.Prefix = (member.Prefix << 8) | value;

                // Shifting by 64 would shift by 0, which leaves the prefix of an empty name at 0
                member.Prefix <<= 8 * (sizeof( ulong ) - name.Length);
                return member;
            }

            member.Flags = MemberFlags.NeedsDecoding;

            var index = 0;

            for ( var shift = 56; shift >= 0 && index < name.Length; shift -= 8 )
                member.Prefix |= (ulong) ReadSortByte( name, ref index ) << shift;

            return member;
        }

        private static bool IsAscii( ReadOnlySpan<byte> value )
        {
            const ulong highBits = 0x8080808080808080;

            while ( value.Length >= sizeof( ulong ) )
            {
                if ( (BinaryPrimitives.ReadUInt64LittleEndian( value ) & highBits) != 0 )
                    return false;

                value = value[sizeof( ulong )..];
            }

            foreach ( var item in value )
            {
                if ( item >= 0x80 )
                    return false;
            }

            return true;
        }
    }
}
