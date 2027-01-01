namespace Hyperbee.Json.Path.Filters;

/// <summary>The error for a filter that is not valid.</summary>
[Serializable]
public class FilterCompilerException : Exception
{
    /// <summary>Creates the error with a default message.</summary>
    public FilterCompilerException()
        : base( "JsonPath filter evaluator exception." )
    {
    }

    /// <summary>Creates the error with a message.</summary>
    /// <param name="message">What is wrong with the filter.</param>
    public FilterCompilerException( string message )
        : base( message )
    {
    }

    /// <summary>Creates the error with a message and a cause.</summary>
    /// <param name="message">What is wrong with the filter.</param>
    /// <param name="innerException">The cause.</param>
    public FilterCompilerException( string message, Exception innerException )
        : base( message, innerException )
    {
    }
}
