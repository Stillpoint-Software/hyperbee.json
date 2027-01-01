using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Internal;
using Hyperbee.Json.Path;

namespace Hyperbee.Json.Pointer;

/// <summary>
/// A parsed JSON Pointer (RFC 6901), which identifies one value in a JSON document.
/// </summary>
/// <remarks>
/// <para>
/// Parse a pointer once and use it on any number of documents. An instance never changes, so it is safe to
/// share between threads.
/// </para>
/// <para>
/// A segment such as <c>0</c> is an index in an array, and a name in an object. The document decides which.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// var pointer = JsonPointer.Parse( "/store/book/0/title" );
///
/// if ( pointer.TryGetValue( document.RootElement, out var title ) )
///     Console.WriteLine( title.GetString() );
/// </code>
/// </example>
public sealed class JsonPointer : IEquatable<JsonPointer>
{
    /// <summary>
    /// The empty pointer, which identifies the whole document.
    /// </summary>
    public static JsonPointer Root { get; } = new( [], 0, string.Empty );

    private readonly string[] _segments; // may be shared with a longer pointer, so use _count
    private readonly int _count;

    private string _text;
    private byte[][] _names; // the segments in UTF-8, which is how a JsonElement stores its names

    private JsonPointer( string[] segments, int count, string text = null )
    {
        _segments = segments;
        _count = count;
        _text = text;
    }

    /// <summary>
    /// The segments of the pointer, without their escapes.
    /// </summary>
    public ReadOnlySpan<string> Segments => _segments.AsSpan( 0, _count );

    /// <summary>
    /// True when the pointer is empty, and identifies the whole document.
    /// </summary>
    public bool IsRoot => _count == 0;

    /// <summary>
    /// The pointer without its last segment, or null when this is the root.
    /// </summary>
    public JsonPointer Parent => _count switch
    {
        0 => null,
        1 => Root,
        _ => new JsonPointer( _segments, _count - 1 )
    };

    // Parse

    /// <summary>
    /// Parses a pointer, such as <c>/store/book/0</c>, or its URI fragment form, such as <c>#/store/book/0</c>.
    /// </summary>
    /// <param name="pointer">The text. An empty string and <c>#</c> both identify the whole document.</param>
    /// <exception cref="ArgumentNullException">The text is null.</exception>
    /// <exception cref="FormatException">The text is not a valid pointer.</exception>
    public static JsonPointer Parse( string pointer )
    {
        ThrowIf.Null( pointer );
        return TryParse( pointer, out var result ) ? result : throw InvalidFormat( pointer );
    }

    /// <inheritdoc cref="Parse(string)" />
    public static JsonPointer Parse( ReadOnlySpan<char> pointer )
    {
        return TryParse( pointer, out var result ) ? result : throw InvalidFormat( pointer.ToString() );
    }

    /// <summary>
    /// Parses a pointer, and returns false when the text is null or not a valid pointer.
    /// </summary>
    /// <param name="pointer">The text, in either form that <see cref="Parse(string)"/> accepts.</param>
    /// <param name="result">The pointer, or null when the text is not valid.</param>
    public static bool TryParse( string pointer, out JsonPointer result )
    {
        result = null;
        return pointer != null && TryParse( pointer.AsSpan(), pointer, out result );
    }

    /// <inheritdoc cref="TryParse(string,out JsonPointer)" />
    public static bool TryParse( ReadOnlySpan<char> pointer, out JsonPointer result )
    {
        return TryParse( pointer, null, out result );
    }

    private static bool TryParse( ReadOnlySpan<char> pointer, string text, out JsonPointer result )
    {
        result = null;

        if ( !pointer.IsEmpty && pointer[0] == '#' )
        {
            var buffer = pointer.Length <= PointerText.StackLength
                ? stackalloc char[PointerText.StackLength]
                : new char[pointer.Length];

            return PointerText.TryDecodeFragment( pointer[1..], buffer, out var written )
                && TryCreate( buffer[..written], null, out result );
        }

        return TryCreate( pointer, text, out result );
    }

    private static bool TryCreate( ReadOnlySpan<char> pointer, string text, out JsonPointer result )
    {
        result = null;

        if ( !PointerText.IsValid( pointer ) )
            return false;

        if ( pointer.IsEmpty )
        {
            result = Root;
            return true;
        }

        var count = 0;

        foreach ( var c in pointer )
        {
            if ( c == '/' )
                count++;
        }

        var segments = new string[count];

        for ( var i = 0; i < count; i++ )
            segments[i] = PointerText.Unescape( PointerText.TakeSegment( ref pointer ) );

        result = new JsonPointer( segments, count, text ); // text has one valid form, so it can be kept as it is
        return true;
    }

    private static FormatException InvalidFormat( string pointer ) =>
        new( $"'{pointer}' is not a valid JSON Pointer." );

    // Build

    /// <summary>
    /// Adds a property name to the end of the pointer.
    /// </summary>
    /// <param name="name">The name as it is in the document. Characters such as <c>/</c> are escaped for you.</param>
    /// <exception cref="ArgumentException">The name has a surrogate that is not a part of a pair.</exception>
    public JsonPointer Append( string name )
    {
        ThrowIf.Null( name );

        if ( !StringEx.IsWellFormed( name ) )
            throw new ArgumentException( "The name is not valid Unicode text.", nameof( name ) );

        return Append( [name] );
    }

    /// <summary>
    /// Adds an array index to the end of the pointer.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The index is negative.</exception>
    public JsonPointer Append( int index )
    {
        if ( index < 0 )
            throw new ArgumentOutOfRangeException( nameof( index ), index, "An array index cannot be negative." );

        return Append( [IndexHelper.GetIndexString( index )] );
    }

    /// <summary>
    /// Adds the segments of another pointer to the end of this one.
    /// </summary>
    public JsonPointer Combine( JsonPointer pointer )
    {
        ThrowIf.Null( pointer );

        if ( pointer.IsRoot )
            return this;

        return IsRoot ? pointer : Append( pointer.Segments );
    }

    private JsonPointer Append( ReadOnlySpan<string> segments )
    {
        var result = new string[_count + segments.Length];

        Segments.CopyTo( result );
        segments.CopyTo( result.AsSpan( _count ) );

        return new JsonPointer( result, result.Length );
    }

    /// <summary>
    /// True when this pointer identifies the same location as <paramref name="pointer"/>, or one inside it.
    /// </summary>
    public bool StartsWith( JsonPointer pointer )
    {
        ThrowIf.Null( pointer );
        return _count >= pointer._count && Segments[..pointer._count].SequenceEqual( pointer.Segments );
    }

    // Evaluate

    /// <summary>
    /// Finds the value in an element.
    /// </summary>
    /// <returns>False when the location does not exist.</returns>
    public bool TryGetValue( JsonElement root, out JsonElement value )
    {
        var segments = Segments;
        var names = _names ??= GetNames( segments );

        value = root;

        for ( var i = 0; i < names.Length; i++ )
        {
            switch ( value.ValueKind )
            {
                case JsonValueKind.Object when value.TryGetProperty( names[i], out var property ):
                    value = property;
                    break;

                case JsonValueKind.Array when PointerText.TryParseIndex( segments[i].AsSpan(), out var index ) && index < value.GetArrayLength():
                    value = value[index];
                    break;

                default:
                    value = default;
                    return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Finds the value in a node.
    /// </summary>
    /// <param name="root">The node to search.</param>
    /// <param name="value">The value, which is null when the document holds a JSON null there.</param>
    /// <returns>False when the location does not exist.</returns>
    public bool TryGetValue( JsonNode root, out JsonNode value ) => TryGetValue( root, _count, out value );

    // The object or array that holds the value. JSON Patch adds to it, so the value itself need not exist.

    internal bool TryGetParentValue( JsonNode root, out JsonNode parent )
    {
        parent = null;
        return _count > 0 && TryGetValue( root, _count - 1, out parent );
    }

    private bool TryGetValue( JsonNode root, int count, out JsonNode value )
    {
        value = root;

        foreach ( var segment in _segments.AsSpan( 0, count ) )
        {
            switch ( value )
            {
                case JsonObject jsonObject when jsonObject.TryGetPropertyValue( segment, out var property ):
                    value = property;
                    break;

                case JsonArray jsonArray when PointerText.TryParseIndex( segment.AsSpan(), out var index ) && index < jsonArray.Count:
                    value = jsonArray[index];
                    break;

                default:
                    value = null;
                    return false;
            }
        }

        return true;
    }

    private static byte[][] GetNames( ReadOnlySpan<string> segments )
    {
        var names = new byte[segments.Length][];

        for ( var i = 0; i < names.Length; i++ )
            names[i] = Encoding.UTF8.GetBytes( segments[i] );

        return names;
    }

    /// <summary>
    /// Reads a segment as an array index: <c>0</c>, or digits that do not start with <c>0</c>.
    /// </summary>
    /// <returns>False for any other text, including <c>-1</c>, <c>01</c> and <c>-</c>.</returns>
    public static bool TryParseIndex( ReadOnlySpan<char> segment, out int index ) =>
        PointerText.TryParseIndex( segment, out index );

    // Text

    /// <summary>
    /// The pointer as text, such as <c>/store/book/0</c>.
    /// </summary>
    public override string ToString()
    {
        return _text ??= Format( Segments );

        static string Format( ReadOnlySpan<string> segments )
        {
            var builder = new StringBuilder( 64 );

            foreach ( var segment in segments )
                PointerText.AppendEscaped( builder, segment.AsSpan() );

            return builder.ToString();
        }
    }

    /// <summary>
    /// The pointer as a URI fragment, such as <c>#/store/book/0</c>. Other characters are percent-encoded.
    /// </summary>
    public string ToFragment() => PointerText.EncodeFragment( ToString().AsSpan() );

    // Equality

    /// <summary>
    /// True when both pointers have the same segments.
    /// </summary>
    public bool Equals( JsonPointer other ) =>
        other is not null && (ReferenceEquals( this, other ) || Segments.SequenceEqual( other.Segments ));

    /// <inheritdoc />
    public override bool Equals( object obj ) => Equals( obj as JsonPointer );

    /// <inheritdoc />
    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach ( var segment in Segments )
            hash.Add( segment );

        return hash.ToHashCode();
    }

    /// <summary>
    /// True when both pointers have the same segments, or both are null.
    /// </summary>
    public static bool operator ==( JsonPointer left, JsonPointer right ) => left?.Equals( right ) ?? right is null;

    /// <summary>
    /// True when the pointers have different segments.
    /// </summary>
    public static bool operator !=( JsonPointer left, JsonPointer right ) => !(left == right);
}
