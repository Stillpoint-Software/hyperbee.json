
namespace Hyperbee.Json.Path.Filters.Values;

/// <summary>A value that a filter function takes or returns.</summary>
public interface IValueType
{
    /// <summary>The kind of the value.</summary>
    public ValueKind ValueKind { get; }
}

/// <summary>The JSON value <c>null</c>.</summary>
public readonly struct Null : IValueType
{
    /// <inheritdoc/>
    public ValueKind ValueKind => ValueKind.Null;
}

/// <summary>The absence of a value, such as the result of a query that selects no node.</summary>
public readonly struct Nothing : IValueType
{
    /// <inheritdoc/>
    public ValueKind ValueKind => ValueKind.Nothing;
}
