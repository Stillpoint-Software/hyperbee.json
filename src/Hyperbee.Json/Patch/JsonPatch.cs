using System.Collections;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Hyperbee.Json.Core;

namespace Hyperbee.Json.Patch;

/// <summary>
/// A JSON Patch: a list of operations that change a JSON document, as defined by
/// <see href="https://www.rfc-editor.org/rfc/rfc6902.html">RFC 6902</see>.
/// </summary>
/// <remarks>
/// <para>
/// Deserialize a patch from JSON, or build one in code with <see cref="Add(string, object)"/>,
/// <see cref="Remove"/>, <see cref="Replace(string, object)"/>, <see cref="Move"/>, <see cref="Copy"/>
/// and <see cref="Test(string, object)"/>.
/// </para>
/// <para>
/// A patch applies completely or not at all. When an operation fails, the operations before it are undone.
/// </para>
/// <para>
/// A patch can be applied any number of times, and by several threads at once, as long as no thread is adding
/// operations to it. The documents it is applied to must not be shared between threads.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// var patch = new JsonPatch()
///     .Replace( "/price", 7.50 )
///     .Add( "/tags/-", "classic" )
///     .Remove( "/draft" );
///
/// patch.Apply( node );
/// </code>
/// </example>
[JsonConverter( typeof( JsonPatchConverter ) )]
public class JsonPatch : IEnumerable<PatchOperation>
{
    private readonly List<PatchOperation> _operations;
    private PreparedOperation[] _prepared;
    private long _maxCopySize = DefaultMaxCopySize;

    /// <summary>The value of <see cref="MaxCopySize"/> unless you change it: 4,194,304 bytes (4 MB).</summary>
    public const long DefaultMaxCopySize = 4 * 1024 * 1024;

    /// <summary>Creates a patch from operations.</summary>
    /// <param name="operations">The operations, in the order they apply. Leave empty to add them later.</param>
    public JsonPatch( params PatchOperation[] operations )
    {
        _operations = [.. operations];
    }

    /// <summary>Creates a patch from operations, such as the result of a diff.</summary>
    /// <param name="operations">The operations, in the order they apply.</param>
    public JsonPatch( IEnumerable<PatchOperation> operations )
    {
        _operations = [.. operations];
    }

    private JsonPatch( List<PatchOperation> operations, bool _ )
    {
        _operations = operations;
    }

    /// <summary>
    /// The most that the <c>copy</c> operations can copy each time the patch is applied, in bytes of JSON text.
    /// </summary>
    /// <value>The default is <see cref="DefaultMaxCopySize"/>. Zero refuses every <c>copy</c>.</value>
    /// <remarks>
    /// <para>
    /// A patch that copies a document into itself doubles it each time, so a short patch could otherwise use all
    /// the memory of the process. The limit covers all <c>copy</c> operations of the patch together. The size of a
    /// value is the length of its JSON text in UTF-8, without spaces. Other operations do not count, because they add
    /// no more than the patch itself holds.
    /// </para>
    /// <para>
    /// The limit is not part of the patch document, so it is not written or read as JSON.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is negative.</exception>
    public long MaxCopySize
    {
        get => _maxCopySize;
        set => _maxCopySize = value >= 0 ? value : throw new ArgumentOutOfRangeException( nameof( value ) );
    }

    // Takes ownership of the list, so the converter does not copy it.
    internal static JsonPatch FromList( List<PatchOperation> operations ) => new( operations, true );

    /// <summary>
    /// Adds an <c>add</c> operation, which sets a property or inserts an array item.
    /// </summary>
    /// <param name="path">
    /// A JSON Pointer to the new value. An existing property is replaced. An array index inserts before the item
    /// at that index, and <c>-</c> adds to the end of the array.
    /// </param>
    /// <param name="value">
    /// The value: null, a string, a number, a boolean, a <see cref="JsonNode"/>, a <see cref="JsonElement"/>,
    /// or an object to serialize.
    /// </param>
    /// <returns>This patch.</returns>
    /// <remarks>
    /// An object that is not already JSON is serialized with reflection and the default options. In a trimmed or
    /// AOT compiled app, use <see cref="Add{T}(string, T, JsonTypeInfo{T})"/> for those.
    /// </remarks>
    public JsonPatch Add( string path, object value ) => Append( PatchOperationType.Add, path, null, value );

    /// <summary>
    /// Adds an <c>add</c> operation, which sets a property or inserts an array item.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="path">A JSON Pointer to the new value. See <see cref="Add(string, object)"/> for how it applies.</param>
    /// <param name="value">The value to serialize.</param>
    /// <param name="jsonTypeInfo">Describes how to serialize the value, without reflection.</param>
    /// <returns>This patch.</returns>
    public JsonPatch Add<T>( string path, T value, JsonTypeInfo<T> jsonTypeInfo ) => AppendSerialized( PatchOperationType.Add, path, value, jsonTypeInfo );

    /// <summary>
    /// Adds a <c>remove</c> operation, which removes a property or an array item.
    /// </summary>
    /// <param name="path">A JSON Pointer to the value, which must exist.</param>
    /// <returns>This patch.</returns>
    public JsonPatch Remove( string path ) => Append( PatchOperationType.Remove, path, null, null );

    /// <summary>
    /// Adds a <c>replace</c> operation, which replaces a value that exists.
    /// </summary>
    /// <param name="path">A JSON Pointer to the value, which must exist.</param>
    /// <param name="value">The new value. See <see cref="Add(string, object)"/> for the types it can be.</param>
    /// <returns>This patch.</returns>
    public JsonPatch Replace( string path, object value ) => Append( PatchOperationType.Replace, path, null, value );

    /// <summary>
    /// Adds a <c>replace</c> operation, which replaces a value that exists.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="path">A JSON Pointer to the value, which must exist.</param>
    /// <param name="value">The value to serialize.</param>
    /// <param name="jsonTypeInfo">Describes how to serialize the value, without reflection.</param>
    /// <returns>This patch.</returns>
    public JsonPatch Replace<T>( string path, T value, JsonTypeInfo<T> jsonTypeInfo ) => AppendSerialized( PatchOperationType.Replace, path, value, jsonTypeInfo );

    /// <summary>
    /// Adds a <c>move</c> operation, which removes a value and adds it at another location.
    /// </summary>
    /// <param name="from">A JSON Pointer to the value, which must exist.</param>
    /// <param name="path">A JSON Pointer to the new location, read after the value is removed.</param>
    /// <returns>This patch.</returns>
    public JsonPatch Move( string from, string path ) => Append( PatchOperationType.Move, path, from ?? throw new ArgumentNullException( nameof( from ) ), null );

    /// <summary>
    /// Adds a <c>copy</c> operation, which copies a value to another location.
    /// </summary>
    /// <param name="from">A JSON Pointer to the value, which must exist.</param>
    /// <param name="path">A JSON Pointer to the new location.</param>
    /// <returns>This patch.</returns>
    /// <remarks><see cref="MaxCopySize"/> limits how much a patch can copy.</remarks>
    public JsonPatch Copy( string from, string path ) => Append( PatchOperationType.Copy, path, from ?? throw new ArgumentNullException( nameof( from ) ), null );

    /// <summary>
    /// Adds a <c>test</c> operation, which fails the patch unless a location holds the given value.
    /// </summary>
    /// <param name="path">A JSON Pointer to the value, which must exist.</param>
    /// <param name="value">The expected value. See <see cref="Add(string, object)"/> for the types it can be.</param>
    /// <returns>This patch.</returns>
    public JsonPatch Test( string path, object value ) => Append( PatchOperationType.Test, path, null, value );

    /// <summary>
    /// Adds a <c>test</c> operation, which fails the patch unless a location holds the given value.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="path">A JSON Pointer to the value, which must exist.</param>
    /// <param name="value">The value to serialize.</param>
    /// <param name="jsonTypeInfo">Describes how to serialize the value, without reflection.</param>
    /// <returns>This patch.</returns>
    public JsonPatch Test<T>( string path, T value, JsonTypeInfo<T> jsonTypeInfo ) => AppendSerialized( PatchOperationType.Test, path, value, jsonTypeInfo );

    /// <summary>
    /// Applies the patch to a node in place.
    /// </summary>
    /// <param name="node">The document to change. It is unchanged when the patch fails.</param>
    /// <exception cref="JsonPatchException">
    /// An operation failed, or the patch replaced the whole document with a different type of value. An object
    /// cannot become an array in place, so use <see cref="ApplyTo"/> for such a patch.
    /// </exception>
    public void Apply( JsonNode node )
    {
        if ( !TryRun( ref node, RootMode.InPlace, out var error, out var exception ) )
            throw new JsonPatchException( error, exception );
    }

    /// <summary>
    /// Applies the patch to an element, and returns the result as a new document.
    /// </summary>
    /// <param name="element">The document to read. It does not change.</param>
    /// <returns>The patched document, or null when it is a JSON null.</returns>
    /// <remarks>
    /// The result reads unchanged parts from <paramref name="element"/>, so keep its <see cref="JsonDocument"/>
    /// open while you use the result, or pass <see cref="JsonElement.Clone"/>.
    /// </remarks>
    /// <exception cref="JsonPatchException">An operation failed.</exception>
    public JsonNode Apply( JsonElement element )
    {
        var node = JsonNodeFactory.Create( element );

        if ( !TryRun( ref node, RootMode.Discard, out var error, out var exception ) )
            throw new JsonPatchException( error, exception );

        return node;
    }

    /// <summary>
    /// Applies operations to a node in place.
    /// </summary>
    /// <param name="node">The document to change. It is unchanged when an operation fails.</param>
    /// <param name="patches">The operations, in the order they apply.</param>
    /// <remarks>
    /// The <c>copy</c> operations can copy up to <see cref="DefaultMaxCopySize"/>. To change that, create a
    /// <see cref="JsonPatch"/> from the operations and set its <see cref="MaxCopySize"/>.
    /// </remarks>
    /// <exception cref="JsonPatchException">An operation failed. See <see cref="Apply(JsonNode)"/>.</exception>
    public static void Apply( JsonNode node, List<PatchOperation> patches )
    {
        Exception exception = null;

        if ( !PatchExecutor.TryPrepare( patches, out var prepared, out var error ) ||
             !PatchExecutor.TryExecute( ref node, patches, prepared, RootMode.InPlace, DefaultMaxCopySize, out error, out exception ) )
            throw new JsonPatchException( error, exception );
    }

    /// <summary>
    /// Applies the patch to a node, and returns the root of the patched document.
    /// </summary>
    /// <param name="node">The document to change. It is unchanged when the patch fails.</param>
    /// <returns>
    /// <paramref name="node"/> itself, changed in place, unless the patch replaced the whole document. Then it is
    /// the new root, or null when the new root is a JSON null or was removed.
    /// </returns>
    /// <exception cref="JsonPatchException">An operation failed.</exception>
    /// <example>
    /// <code>
    /// node = patch.ApplyTo( node );
    /// </code>
    /// </example>
    public JsonNode ApplyTo( JsonNode node )
    {
        if ( !TryRun( ref node, RootMode.Return, out var error, out var exception ) )
            throw new JsonPatchException( error, exception );

        return node;
    }

    /// <summary>
    /// Applies the patch to a node, without throwing when an operation fails.
    /// </summary>
    /// <param name="node">The document to change. It is unchanged when the patch fails.</param>
    /// <param name="result">The root of the patched document, as <see cref="ApplyTo"/> returns it. Null when the patch fails.</param>
    /// <returns>True when the whole patch applied.</returns>
    public bool TryApply( JsonNode node, out JsonNode result ) => TryApply( node, out result, out _ );

    /// <summary>
    /// Applies the patch to a node, and reports the reason when an operation fails.
    /// </summary>
    /// <param name="node">The document to change. It is unchanged when the patch fails.</param>
    /// <param name="result">The root of the patched document, as <see cref="ApplyTo"/> returns it. Null when the patch fails.</param>
    /// <param name="error">Why the patch failed, and which operation failed.</param>
    /// <returns>True when the whole patch applied.</returns>
    public bool TryApply( JsonNode node, out JsonNode result, out JsonPatchError error )
    {
        var applied = TryRun( ref node, RootMode.Return, out error, out _ );
        result = applied ? node : null;
        return applied;
    }

    /// <summary>
    /// Applies the patch to an element, without throwing when an operation fails.
    /// </summary>
    /// <param name="element">The document to read. It does not change.</param>
    /// <param name="result">The patched document, as <see cref="Apply(JsonElement)"/> returns it. Null when the patch fails.</param>
    /// <returns>True when the whole patch applied.</returns>
    public bool TryApply( JsonElement element, out JsonNode result ) => TryApply( element, out result, out _ );

    /// <summary>
    /// Applies the patch to an element, and reports the reason when an operation fails.
    /// </summary>
    /// <param name="element">The document to read. It does not change.</param>
    /// <param name="result">The patched document, as <see cref="Apply(JsonElement)"/> returns it. Null when the patch fails.</param>
    /// <param name="error">Why the patch failed, and which operation failed.</param>
    /// <returns>True when the whole patch applied.</returns>
    public bool TryApply( JsonElement element, out JsonNode result, out JsonPatchError error )
    {
        var node = JsonNodeFactory.Create( element );
        var applied = TryRun( ref node, RootMode.Discard, out error, out _ );
        result = applied ? node : null;
        return applied;
    }

    /// <summary>Returns the operations, in the order they apply.</summary>
    public IEnumerator<PatchOperation> GetEnumerator()
    {
        return _operations.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    internal List<PatchOperation> Operations => _operations;

    private bool TryRun( ref JsonNode node, RootMode mode, out JsonPatchError error, out Exception exception )
    {
        // Parsing the pointers is most of the cost of a small patch, so keep the result for the next run.
        // Two threads may both do the work the first time. Either result is good.

        var prepared = Volatile.Read( ref _prepared );

        if ( prepared is null )
        {
            if ( !PatchExecutor.TryPrepare( _operations, out prepared, out error ) )
            {
                exception = null;
                return false;
            }

            Volatile.Write( ref _prepared, prepared );
        }

        return PatchExecutor.TryExecute( ref node, _operations, prepared, mode, _maxCopySize, out error, out exception );
    }

    private JsonPatch AppendSerialized<T>( PatchOperationType operation, string path, T value, JsonTypeInfo<T> jsonTypeInfo )
    {
        if ( jsonTypeInfo is null )
            throw new ArgumentNullException( nameof( jsonTypeInfo ) );

        return Append( operation, path, null, JsonSerializer.SerializeToElement( value, jsonTypeInfo ) );
    }

    private JsonPatch Append( PatchOperationType operation, string path, string from, object value )
    {
        if ( path is null )
            throw new ArgumentNullException( nameof( path ) );

        _operations.Add( new PatchOperation( operation, path, from, value ) );
        _prepared = null;

        return this;
    }
}
