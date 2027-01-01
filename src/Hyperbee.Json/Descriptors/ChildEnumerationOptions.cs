namespace Hyperbee.Json.Descriptors;

/// <summary>Says which children to enumerate, and in which order.</summary>
[Flags]
public enum ChildEnumerationOptions
{
    /// <summary>Every child, in document order.</summary>
    None = 0,
    /// <summary>Only objects and arrays.</summary>
    ComplexTypesOnly = 1,
    /// <summary>In reverse order.</summary>
    Reverse = 2,
}
