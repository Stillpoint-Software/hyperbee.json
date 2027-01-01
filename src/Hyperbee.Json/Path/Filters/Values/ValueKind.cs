namespace Hyperbee.Json.Path.Filters.Values;

/// <summary>The kind of a value in a filter.</summary>
public enum ValueKind
{
    /// <summary>The JSON value <c>null</c>.</summary>
    Null,
    /// <summary>No value.</summary>
    Nothing,
    /// <summary>A string, a number or a boolean.</summary>
    Scalar,
    /// <summary>The nodes of a query.</summary>
    NodeList
}
