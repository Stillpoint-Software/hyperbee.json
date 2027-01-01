using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Patch.Diff;
#if !NETSTANDARD
using System.Diagnostics.CodeAnalysis;
#endif

namespace Hyperbee.Json.Patch;

/// <summary>
/// Compares two JSON documents, and returns the JSON Patch (RFC 6902) operations that turn the first into the second.
/// </summary>
/// <typeparam name="TNode">The node type: <see cref="JsonElement"/>, <see cref="JsonNode"/>, or a type that is
/// registered with <see cref="JsonTypeDescriptorRegistry"/>.</typeparam>
/// <remarks>
/// <para>
/// The operations are <c>add</c>, <c>remove</c>, and <c>replace</c>. Apply them in order, because the index in the
/// path of an array item depends on the operations before it.
/// </para>
/// <para>
/// Items that were inserted into an array, or removed from it, don't affect the operations for the other items.
/// Objects in an array are matched by their content, so there is no need to name an identifier property.
/// </para>
/// <para>
/// The names in an object are expected to be unique.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// var source = JsonNode.Parse( """{ "first": "John" }""" );
/// var target = JsonNode.Parse( """{ "first": "John", "last": "Doe" }""" );
///
/// var patch = new JsonPatch( JsonDiff&lt;JsonNode&gt;.Diff( source, target ).ToArray() );
/// patch.Apply( source );
/// </code>
/// </example>
public static class JsonDiff<TNode>
{
    /// <summary>
    /// Compares two documents.
    /// </summary>
    /// <param name="source">The document to start from.</param>
    /// <param name="target">The document to end with.</param>
    /// <returns>The operations that turn <paramref name="source"/> into <paramref name="target"/>, in the order to
    /// apply them. It is empty when the documents are equal.</returns>
    /// <remarks>
    /// The whole comparison is done when the method returns, so either document can be changed afterwards. A
    /// <see cref="PatchOperation.Value"/> is the node from <paramref name="target"/> and not a copy of it.
    /// </remarks>
    public static IEnumerable<PatchOperation> Diff( TNode source, TNode target )
    {
        // the JIT removes the boxing, and the branches that don't apply

        if ( typeof( TNode ) == typeof( JsonElement ) )
            return DiffElements( (JsonElement) (object) source, (JsonElement) (object) target );

        if ( typeof( TNode ) == typeof( JsonNode ) )
            return DiffNodes( (JsonNode) (object) source, (JsonNode) (object) target );

        var reader = new DescriptorDiffReader<TNode>( JsonTypeDescriptorRegistry.GetDescriptor<TNode>() );

        return DiffBuilder<TNode, (TNode, string), DescriptorDiffReader<TNode>>.Diff( reader, source, target );
    }

    /// <summary>
    /// Compares two objects by their JSON.
    /// </summary>
    /// <param name="source">The object to start from. Any object that <see cref="JsonSerializer"/> can write.</param>
    /// <param name="target">The object to end with.</param>
    /// <returns>The operations that turn the JSON of <paramref name="source"/> into the JSON of
    /// <paramref name="target"/>, in the order to apply them.</returns>
    /// <remarks>
    /// The objects are written with the default options. An app that is trimmed, or compiled ahead of time, needs
    /// <see cref="Diff{TValue}(TValue, TValue, JsonTypeInfo{TValue})"/>.
    /// </remarks>
    /// <exception cref="NotSupportedException"><typeparamref name="TNode"/> is not <see cref="JsonElement"/> or
    /// <see cref="JsonNode"/>.</exception>
#if !NETSTANDARD
    [RequiresUnreferencedCode( "Serializing an object can require types that are trimmed. Use the overload that takes a JsonTypeInfo." )]
    [RequiresDynamicCode( "Serializing an object can require code that is generated at run time. Use the overload that takes a JsonTypeInfo." )]
#endif
    public static IEnumerable<PatchOperation> Diff( object source, object target )
    {
        if ( source is TNode sourceNode && target is TNode targetNode )
            return Diff( sourceNode, targetNode );

        if ( typeof( TNode ) == typeof( JsonElement ) )
            return DiffElements( JsonSerializer.SerializeToElement( source ), JsonSerializer.SerializeToElement( target ) );

        if ( typeof( TNode ) == typeof( JsonNode ) )
            return DiffNodes( JsonSerializer.SerializeToNode( source ), JsonSerializer.SerializeToNode( target ) );

        throw new NotSupportedException( $"Type {typeof( TNode )} is not supported." );
    }

    /// <summary>
    /// Compares two objects by their JSON, with the metadata from a source generated <c>JsonSerializerContext</c>.
    /// </summary>
    /// <typeparam name="TValue">The type of the objects.</typeparam>
    /// <param name="source">The object to start from.</param>
    /// <param name="target">The object to end with.</param>
    /// <param name="jsonTypeInfo">How to write the objects as JSON, which includes the options of its context.</param>
    /// <returns>The operations that turn the JSON of <paramref name="source"/> into the JSON of
    /// <paramref name="target"/>, in the order to apply them.</returns>
    /// <remarks>
    /// This works in an app that is trimmed, or compiled ahead of time.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="jsonTypeInfo"/> is null.</exception>
    /// <exception cref="NotSupportedException"><typeparamref name="TNode"/> is not <see cref="JsonElement"/> or
    /// <see cref="JsonNode"/>.</exception>
    public static IEnumerable<PatchOperation> Diff<TValue>( TValue source, TValue target, JsonTypeInfo<TValue> jsonTypeInfo )
    {
        if ( jsonTypeInfo == null )
            throw new ArgumentNullException( nameof( jsonTypeInfo ) );

        if ( typeof( TNode ) == typeof( JsonElement ) )
            return DiffElements( JsonSerializer.SerializeToElement( source, jsonTypeInfo ), JsonSerializer.SerializeToElement( target, jsonTypeInfo ) );

        if ( typeof( TNode ) == typeof( JsonNode ) )
            return DiffNodes( JsonSerializer.SerializeToNode( source, jsonTypeInfo ), JsonSerializer.SerializeToNode( target, jsonTypeInfo ) );

        throw new NotSupportedException( $"Type {typeof( TNode )} is not supported." );
    }

    private static PatchOperation[] DiffElements( JsonElement source, JsonElement target ) =>
        DiffBuilder<JsonElement, JsonProperty, ElementDiffReader>.Diff( default, source, target );

    private static PatchOperation[] DiffNodes( JsonNode source, JsonNode target ) =>
        DiffBuilder<NodeRef, NodeProperty, NodeDiffReader>.Diff( default, new NodeRef( source ), new NodeRef( target ) );
}
