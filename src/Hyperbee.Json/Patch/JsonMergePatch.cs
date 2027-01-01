using System.Text.Json;
using System.Text.Json.Nodes;

namespace Hyperbee.Json.Patch;

// https://www.rfc-editor.org/rfc/rfc7396.html

/// <summary>
/// Applies and creates JSON Merge Patch documents, as defined in RFC 7396.
/// </summary>
/// <remarks>
/// <para>
/// A merge patch is a partial document. Each property in it replaces the same property of the target, an object is
/// merged into the object it matches, and a property with the value null is removed. Every other value, arrays
/// included, is replaced as a whole.
/// </para>
/// <para>
/// When an object repeats a property name, the last value is used. All members are safe to call from several threads,
/// as long as no thread changes a <see cref="JsonNode"/> that another one is reading.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// var target = JsonNode.Parse( """{ "title": "Goodbye!", "draft": true }""" );
/// var patch = JsonNode.Parse( """{ "title": "Hello!", "draft": null }""" );
///
/// target = JsonMergePatch.Apply( target, patch ); // {"title":"Hello!"}
/// </code>
/// </example>
public static partial class JsonMergePatch
{
    /// <summary>
    /// Applies a merge patch to an element, and returns the result as a new element.
    /// </summary>
    /// <param name="target">
    /// The document to patch. It is not changed. An element with the kind <see cref="JsonValueKind.Undefined"/> counts
    /// as a document that does not exist yet.
    /// </param>
    /// <param name="patch">The merge patch.</param>
    /// <returns>
    /// The patched document. It does not depend on the documents of <paramref name="target"/> and
    /// <paramref name="patch"/>, so it stays valid after they are disposed, and does not need to be disposed itself.
    /// </returns>
    /// <remarks>
    /// Values that the patch does not touch keep their original text, such as the number <c>1.0</c>.
    /// </remarks>
    /// <exception cref="ArgumentException"><paramref name="patch"/> is undefined.</exception>
    public static JsonElement Apply( JsonElement target, JsonElement patch )
    {
        ThrowIfUndefined( patch, nameof( patch ) );

        return ApplyElement( target, patch );
    }

    /// <summary>
    /// Applies a merge patch to an element, and writes the result to a writer.
    /// </summary>
    /// <param name="target">
    /// The document to patch. It is not changed. An element with the kind <see cref="JsonValueKind.Undefined"/> counts
    /// as a document that does not exist yet.
    /// </param>
    /// <param name="patch">The merge patch.</param>
    /// <param name="writer">The writer that gets the patched document. It is not flushed.</param>
    /// <remarks>
    /// Use this to send the result to a response or a file. It doesn't build the patched document in memory.
    /// </remarks>
    /// <exception cref="ArgumentException"><paramref name="patch"/> is undefined.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="writer"/> is null.</exception>
    public static void Apply( JsonElement target, JsonElement patch, Utf8JsonWriter writer )
    {
        Internal.ThrowIf.Null( writer );
        ThrowIfUndefined( patch, nameof( patch ) );

        WriteChange( writer, target, patch, raw: false );
    }

    /// <summary>
    /// Applies a merge patch to a node, and returns the patched document.
    /// </summary>
    /// <param name="target">
    /// The document to patch. When it and the patch are both objects, it is changed in place. C# null is the JSON
    /// value null.
    /// </param>
    /// <param name="patch">The merge patch. It is not changed, and the result does not share nodes with it.</param>
    /// <returns>
    /// <paramref name="target"/> when it and the patch are both objects, and otherwise a new node. Always use the
    /// returned value, because a patch can replace the whole document.
    /// </returns>
    /// <remarks>
    /// Existing properties keep their place, and new ones are added at the end. A <see cref="JsonObject"/> that was
    /// parsed from text with repeated names throws <see cref="ArgumentException"/> when it is first read. If that
    /// happens inside a nested object, earlier properties may already be patched.
    /// </remarks>
    public static JsonNode Apply( JsonNode target, JsonNode patch )
    {
        return ApplyNode( target, patch );
    }

    /// <summary>
    /// Applies a merge patch, read as an element, to a node, and returns the patched document.
    /// </summary>
    /// <param name="target">
    /// The document to patch. When it and the patch are both objects, it is changed in place. C# null is the JSON
    /// value null.
    /// </param>
    /// <param name="patch">The merge patch. Its document can be disposed after the call.</param>
    /// <returns>
    /// <paramref name="target"/> when it and the patch are both objects, and otherwise a new node. Always use the
    /// returned value, because a patch can replace the whole document.
    /// </returns>
    /// <inheritdoc cref="Apply(JsonNode, JsonNode)" path="/remarks"/>
    /// <exception cref="ArgumentException"><paramref name="patch"/> is undefined.</exception>
    public static JsonNode Apply( JsonNode target, JsonElement patch )
    {
        ThrowIfUndefined( patch, nameof( patch ) );

        return ApplyNode( target, patch );
    }

    /// <summary>
    /// Creates the merge patch that turns one element into another.
    /// </summary>
    /// <param name="source">
    /// The original document. An element with the kind <see cref="JsonValueKind.Undefined"/> counts as a document that
    /// does not exist yet.
    /// </param>
    /// <param name="target">The document that the patch should produce.</param>
    /// <param name="nullHandling">What to do with a null in <paramref name="target"/> that a merge patch can't set.</param>
    /// <returns>
    /// The merge patch, which is <c>{}</c> when two objects are equal. It stays valid after the documents of
    /// <paramref name="source"/> and <paramref name="target"/> are disposed.
    /// </returns>
    /// <remarks>
    /// A merge patch uses null to remove a property, so it can't set one to null. This matters only for a property
    /// that is null in <paramref name="target"/> and is not already null in <paramref name="source"/>. Nulls inside
    /// arrays, and a document that is null as a whole, always work.
    /// </remarks>
    /// <exception cref="ArgumentException"><paramref name="target"/> is undefined.</exception>
    /// <exception cref="JsonPatchException">
    /// <paramref name="target"/> sets a property to null, and <paramref name="nullHandling"/> is
    /// <see cref="MergePatchNullHandling.Throw"/>.
    /// </exception>
    public static JsonElement Create( JsonElement source, JsonElement target, MergePatchNullHandling nullHandling = MergePatchNullHandling.Throw )
    {
        ThrowIfUndefined( target, nameof( target ) );

        CreateElement( source, target, ToNullMode( nullHandling ), out var patch );
        return patch;
    }

    /// <summary>
    /// Creates the merge patch that turns one node into another.
    /// </summary>
    /// <param name="source">The original document. C# null is the JSON value null.</param>
    /// <param name="target">The document that the patch should produce. C# null is the JSON value null.</param>
    /// <param name="nullHandling">What to do with a null in <paramref name="target"/> that a merge patch can't set.</param>
    /// <returns>
    /// The merge patch, which is <c>{}</c> when two objects are equal, and C# null when <paramref name="target"/> is
    /// null. It does not share nodes with the two documents.
    /// </returns>
    /// <inheritdoc cref="Create(JsonElement, JsonElement, MergePatchNullHandling)" path="/remarks"/>
    /// <exception cref="JsonPatchException">
    /// <paramref name="target"/> sets a property to null, and <paramref name="nullHandling"/> is
    /// <see cref="MergePatchNullHandling.Throw"/>.
    /// </exception>
    public static JsonNode Create( JsonNode source, JsonNode target, MergePatchNullHandling nullHandling = MergePatchNullHandling.Throw )
    {
        CreateNode( source, target, ToNullMode( nullHandling ), out var patch );
        return patch;
    }

    /// <summary>
    /// Creates the merge patch that turns one element into another, if there is one.
    /// </summary>
    /// <param name="source">
    /// The original document. An element with the kind <see cref="JsonValueKind.Undefined"/> counts as a document that
    /// does not exist yet.
    /// </param>
    /// <param name="target">The document that the patch should produce.</param>
    /// <param name="patch">The merge patch, or an undefined element when the result is false.</param>
    /// <returns>False when <paramref name="target"/> sets a property to null, which a merge patch can't do.</returns>
    /// <inheritdoc cref="Create(JsonElement, JsonElement, MergePatchNullHandling)" path="/remarks"/>
    /// <exception cref="ArgumentException"><paramref name="target"/> is undefined.</exception>
    public static bool TryCreate( JsonElement source, JsonElement target, out JsonElement patch )
    {
        ThrowIfUndefined( target, nameof( target ) );

        return CreateElement( source, target, NullMode.Fail, out patch );
    }

    /// <summary>
    /// Creates the merge patch that turns one node into another, if there is one.
    /// </summary>
    /// <param name="source">The original document. C# null is the JSON value null.</param>
    /// <param name="target">The document that the patch should produce. C# null is the JSON value null.</param>
    /// <param name="patch">
    /// The merge patch. It is also null when <paramref name="target"/> is null, so check the return value.
    /// </param>
    /// <returns>False when <paramref name="target"/> sets a property to null, which a merge patch can't do.</returns>
    /// <inheritdoc cref="Create(JsonElement, JsonElement, MergePatchNullHandling)" path="/remarks"/>
    public static bool TryCreate( JsonNode source, JsonNode target, out JsonNode patch )
    {
        return CreateNode( source, target, NullMode.Fail, out patch );
    }

    private enum NullMode
    {
        Throw, // throw a JsonPatchException
        Omit,  // leave the property out of the result
        Fail   // return false
    }

    private static NullMode ToNullMode( MergePatchNullHandling nullHandling )
    {
        return nullHandling switch
        {
            MergePatchNullHandling.Throw => NullMode.Throw,
            MergePatchNullHandling.Omit => NullMode.Omit,
            _ => throw new ArgumentOutOfRangeException( nameof( nullHandling ), nullHandling, null )
        };
    }

    private static void ThrowIfUndefined( JsonElement element, string paramName )
    {
        if ( element.ValueKind == JsonValueKind.Undefined )
            throw new ArgumentException( "The element is undefined. It was not read from a JSON document.", paramName );
    }

    private static JsonPatchException NullNotSupported( string path )
    {
        return new JsonPatchException( $"A merge patch cannot set '{path}' to null, because null removes a property." );
    }

    // A name as a segment of a JSON Pointer
    private static string ToSegment( string name ) => "/" + name.Replace( "~", "~0" ).Replace( "/", "~1" );
}
