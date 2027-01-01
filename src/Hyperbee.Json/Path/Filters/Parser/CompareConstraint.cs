namespace Hyperbee.Json.Path.Filters.Parser;

/// <summary>Says where a filter can use a function.</summary>
[Flags]
public enum CompareConstraint
{
    /// <summary>No constraint.</summary>
    None = 0x00,
    /// <summary>The result has to be compared, as in <c>count(@.a) &gt; 1</c>.</summary>
    MustCompare = 0x01,
    /// <summary>The result is a test of its own, as in <c>match(@.a, 'x')</c>, and can't be compared.</summary>
    MustNotCompare = 0x02,
    /// <summary>The argument has to select at most one node.</summary>
    ExpectNormalized = 0x10,

    // Scope

    /// <summary>The operand is a function.</summary>
    Function = 0x100,
    /// <summary>The operand is a literal.</summary>
    Literal = 0x200
}
