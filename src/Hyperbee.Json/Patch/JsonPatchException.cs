namespace Hyperbee.Json.Patch;

/// <summary>
/// The exception thrown when a JSON Patch cannot be applied.
/// </summary>
public class JsonPatchException : Exception
{
    /// <summary>Creates an exception with a message.</summary>
    /// <param name="message">A description of the failure.</param>
    public JsonPatchException( string message )
        : base( message )
    {
    }

    /// <summary>Creates an exception from an error.</summary>
    /// <param name="error">The reason the patch failed.</param>
    /// <param name="innerException">The exception that caused the failure, or null.</param>
    public JsonPatchException( JsonPatchError error, Exception innerException = null )
        : base( error.Message, innerException )
    {
        Error = error;
    }

    /// <summary>
    /// The reason the patch failed, and the operation that failed.
    /// </summary>
    public JsonPatchError Error { get; }
}
