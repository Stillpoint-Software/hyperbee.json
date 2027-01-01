namespace Hyperbee.Json.Descriptors;

/// <summary>The kind of a node.</summary>
public enum NodeKind
{
    /// <summary>An object.</summary>
    Object,
    /// <summary>An array.</summary>
    Array,
    /// <summary>A string, a number, a boolean or null.</summary>
    Value
}
