using System.Text.Json;

namespace Hyperbee.Json.Canonicalization;

/// <summary>
/// The exception that is thrown when a JSON value has no canonical form under RFC 8785.
/// </summary>
/// <remarks>
/// It derives from <see cref="JsonException"/>, which is what malformed JSON text throws, so one
/// <c>catch ( JsonException )</c> handles both.
/// </remarks>
public class JsonCanonicalizationException : JsonException
{
    /// <summary>Creates an exception with a message.</summary>
    /// <param name="message">What made the value impossible to canonicalize.</param>
    public JsonCanonicalizationException( string message )
        : base( message )
    {
    }

    /// <summary>Creates an exception with a message and the exception that caused it.</summary>
    /// <param name="message">What made the value impossible to canonicalize.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public JsonCanonicalizationException( string message, Exception innerException )
        : base( message, innerException )
    {
    }
}
