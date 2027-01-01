using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Core;
using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Internal;

namespace Hyperbee.Json.Pointer;

/// <summary>
/// Finds one value by its JSON Pointer (RFC 6901).
/// </summary>
/// <typeparam name="TNode"><see cref="JsonElement"/>, <see cref="JsonNode"/>, or a type with a registered descriptor.</typeparam>
/// <remarks>
/// The methods that take text accept a pointer, such as <c>/store/book/0</c>, and its URI fragment form, such as
/// <c>#/store/book/0</c>. Use a <see cref="JsonPointer"/> to parse the text only once.
/// </remarks>
public static class JsonPointer<TNode>
{
    private static readonly ITypeDescriptor<TNode> Descriptor = JsonTypeDescriptorRegistry.GetDescriptor<TNode>();

    // Names must be strings to search a node, so keep the pointers that were parsed. An element is searched with
    // the text itself, and does not use this.

    private static readonly BoundedCache<JsonPointer> Pointers = new( static text => JsonPointer.TryParse( text, out var pointer ) ? pointer : null );

    /// <summary>
    /// Finds the value, and returns the default of <typeparamref name="TNode"/> when the location does not exist.
    /// </summary>
    /// <param name="root">The value to search.</param>
    /// <param name="pointer">The text of the pointer.</param>
    /// <param name="rfc6902">Has no effect. The <c>-</c> of JSON Patch never identifies an existing array item.</param>
    /// <exception cref="ArgumentException">The text is not a valid pointer.</exception>
    public static TNode FromPointer( TNode root, ReadOnlySpan<char> pointer, bool rfc6902 = false )
    {
        if ( TryGetFromPointer( root, pointer, out var value ) )
            return value;

        if ( !JsonPointer.TryParse( pointer, out _ ) )
            throw new ArgumentException( $"'{pointer.ToString()}' is not a valid JSON Pointer.", nameof( pointer ) );

        return default;
    }

    /// <summary>
    /// Finds the value, and returns the default of <typeparamref name="TNode"/> when the location does not exist.
    /// </summary>
    /// <param name="root">The value to search.</param>
    /// <param name="pointer">The pointer.</param>
    public static TNode FromPointer( TNode root, JsonPointer pointer ) =>
        TryGetFromPointer( root, pointer, out var value ) ? value : default;

    /// <summary>
    /// Finds the value, and returns false when the location does not exist or the text is not a valid pointer.
    /// </summary>
    /// <param name="root">The value to search.</param>
    /// <param name="pointer">The text of the pointer.</param>
    /// <param name="value">The value that was found.</param>
    /// <param name="rfc6902">Has no effect. The <c>-</c> of JSON Patch never identifies an existing array item.</param>
    public static bool TryGetFromPointer( TNode root, ReadOnlySpan<char> pointer, out TNode value, bool rfc6902 = false )
    {
        if ( typeof( TNode ) == typeof( JsonElement ) )
        {
            var found = ElementPointer.TryGetValue( Unsafe.As<TNode, JsonElement>( ref root ), pointer, out var element );
            value = Unsafe.As<JsonElement, TNode>( ref element );
            return found;
        }

        var parsed = Pointers.GetOrAdd( pointer );

        if ( parsed != null )
            return TryGetFromPointer( root, parsed, out value );

        value = default;
        return false;
    }

    /// <summary>
    /// Finds the value, and returns false when the location does not exist.
    /// </summary>
    /// <param name="root">The value to search.</param>
    /// <param name="pointer">The pointer.</param>
    /// <param name="value">The value that was found.</param>
    public static bool TryGetFromPointer( TNode root, JsonPointer pointer, out TNode value )
    {
        ThrowIf.Null( pointer );

        bool found;

        if ( typeof( TNode ) == typeof( JsonElement ) )
        {
            found = pointer.TryGetValue( Unsafe.As<TNode, JsonElement>( ref root ), out var element );
            value = Unsafe.As<JsonElement, TNode>( ref element );
            return found;
        }

        if ( typeof( TNode ) == typeof( JsonNode ) )
        {
            found = pointer.TryGetValue( Unsafe.As<TNode, JsonNode>( ref root ), out var node );
            value = Unsafe.As<JsonNode, TNode>( ref node );
            return found;
        }

        return TryGetFromAccessor( root, pointer, out value );
    }

    private static bool TryGetFromAccessor( TNode root, JsonPointer pointer, out TNode value )
    {
        var accessor = Descriptor.ValueAccessor;
        value = root;

        foreach ( var segment in pointer.Segments )
        {
            TNode child;

            switch ( accessor.GetNodeKind( value ) )
            {
                case NodeKind.Object when accessor.TryGetProperty( value, segment, out child ):
                case NodeKind.Array when PointerText.TryParseIndex( segment.AsSpan(), out var index ) && accessor.TryGetIndexAt( value, index, out child ):
                    value = child;
                    break;

                default:
                    value = default;
                    return false;
            }
        }

        return true;
    }
}
