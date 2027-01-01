namespace Hyperbee.Json.Patch;

/// <summary>
/// The reason a JSON Patch could not be applied.
/// </summary>
public enum JsonPatchErrorKind
{
    /// <summary>No error.</summary>
    None = 0,

    /// <summary>The operation type is not one that RFC 6902 defines.</summary>
    InvalidOperation,

    /// <summary>The <c>path</c> or <c>from</c> member is missing, or is not a valid JSON Pointer.</summary>
    InvalidPointer,

    /// <summary>The operation has no usable <c>value</c>.</summary>
    InvalidValue,

    /// <summary>The <c>path</c> or <c>from</c> location does not exist in the document.</summary>
    LocationNotFound,

    /// <summary>The location is in an array, and its last part is not an array index.</summary>
    InvalidIndex,

    /// <summary>The location is in an array, and its index is past the end.</summary>
    IndexOutOfRange,

    /// <summary>A <c>move</c> operation tried to move a value into one of its own children.</summary>
    MoveIntoChild,

    /// <summary>A <c>test</c> operation found a different value.</summary>
    TestFailed,

    /// <summary>
    /// The patch replaced the whole document with a different type of value, which
    /// <see cref="JsonPatch.Apply(System.Text.Json.Nodes.JsonNode)"/> cannot do in place.
    /// </summary>
    RootTypeChanged,

    /// <summary>An object in the document or the patch has two properties with the same name.</summary>
    DuplicateProperty,

    /// <summary>
    /// The <c>copy</c> operations of the patch copied more than <see cref="JsonPatch.MaxCopySize"/> allows.
    /// </summary>
    CopyTooLarge,

    /// <summary>A <c>copy</c> operation tried to copy a value that is nested more than 1,000 levels deep.</summary>
    CopyTooDeep
}

/// <summary>
/// Describes why a JSON Patch could not be applied, and which operation failed.
/// </summary>
public readonly record struct JsonPatchError
{
    internal JsonPatchError( JsonPatchErrorKind kind, int operationIndex, in PatchOperation operation, string path )
    {
        Kind = kind;
        OperationIndex = operationIndex;
        Operation = operation;
        Path = path;
    }

    /// <summary>The reason the patch failed.</summary>
    public JsonPatchErrorKind Kind { get; }

    /// <summary>The zero-based position in the patch of the operation that failed.</summary>
    public int OperationIndex { get; }

    /// <summary>The operation that failed.</summary>
    public PatchOperation Operation { get; }

    /// <summary>The location that caused the failure. This is the operation's <c>path</c> or its <c>from</c>.</summary>
    public string Path { get; }

    /// <summary>A description of the failure.</summary>
    public string Message => Kind switch
    {
        JsonPatchErrorKind.None => string.Empty,
        JsonPatchErrorKind.InvalidOperation => $"'{Operation.Operation}' is an invalid operation.",
        JsonPatchErrorKind.InvalidPointer when Path is null => "The 'path' or 'from' property was missing.",
        JsonPatchErrorKind.InvalidPointer => $"'{Path}' is not a valid JSON Pointer.",
        JsonPatchErrorKind.InvalidValue => $"The 'value' property for '{Path}' was missing.",
        JsonPatchErrorKind.LocationNotFound => $"The target location '{Path}' did not exist.",
        JsonPatchErrorKind.InvalidIndex => $"The target location '{Path}' was an invalid index.",
        JsonPatchErrorKind.IndexOutOfRange => $"The target location '{Path}' was out of range.",
        JsonPatchErrorKind.MoveIntoChild => $"Cannot move '{Operation.From}' into its own child '{Path}'.",
        JsonPatchErrorKind.TestFailed => $"The value at '{Path}' is not equal to the test value.",
        JsonPatchErrorKind.RootTypeChanged => "The patch changes the type of the whole document. Use ApplyTo or TryApply, which return the new document.",
        JsonPatchErrorKind.DuplicateProperty => $"An object has two properties with the same name, at or below the location '{Path}'.",
        JsonPatchErrorKind.CopyTooLarge => $"Copying '{Path}' goes over the MaxCopySize limit of the patch.",
        JsonPatchErrorKind.CopyTooDeep => $"The value at '{Path}' is nested too deeply to copy.",
        _ => "The patch could not be applied."
    };

    /// <inheritdoc />
    public override string ToString() => Message;
}
