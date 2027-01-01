using System.Collections;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Hyperbee.Json.Core;

namespace Hyperbee.Json.Patch;

/// <summary>
/// A JSON Patch: a list of operations that change a JSON document, as defined by
/// <see href="https://www.rfc-editor.org/rfc/rfc6902.html">RFC 6902</see>.
/// </summary>
/// <remarks>
/// <para>
/// Deserialize a patch from JSON, or create one from <see cref="PatchOperation"/> values.
/// </para>
/// <para>
/// A patch applies completely or not at all. When an operation fails, the operations before it are undone.
/// </para>
/// <para>
/// A patch can be applied any number of times, and by several threads at once.
/// The documents it is applied to must not be shared between threads.
/// </para>
/// </remarks>
[JsonConverter( typeof( JsonPatchConverter ) )]
public class JsonPatch : IEnumerable<PatchOperation>
{
    private readonly List<PatchOperation> _operations;
    private PreparedOperation[] _prepared;

    /// <summary>Creates a patch from operations.</summary>
    /// <param name="operations">The operations, in the order they apply.</param>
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

    // Takes ownership of the list, so the converter does not copy it.
    internal static JsonPatch FromList( List<PatchOperation> operations ) => new( operations, true );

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
    /// <exception cref="JsonPatchException">An operation failed. See <see cref="Apply(JsonNode)"/>.</exception>
    public static void Apply( JsonNode node, List<PatchOperation> patches )
    {
        Exception exception = null;

        if ( !PatchExecutor.TryPrepare( patches, out var prepared, out var error ) ||
             !PatchExecutor.TryExecute( ref node, patches, prepared, RootMode.InPlace, out error, out exception ) )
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

        return PatchExecutor.TryExecute( ref node, _operations, prepared, mode, out error, out exception );
    }
}
