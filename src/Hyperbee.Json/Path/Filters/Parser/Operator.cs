namespace Hyperbee.Json.Path.Filters.Parser;

/// <summary>The operators of a filter.</summary>
[Flags]
public enum Operator
{
    /// <summary>No operator.</summary>
    None = 0x0,

    // Flags
    /// <summary>A flag for text that is not an operator.</summary>
    NonOperator = 0x0001,
    /// <summary>A flag for the comparison operators.</summary>
    Comparison = 0x0002,
    /// <summary>A flag for the logical operators.</summary>
    Logical = 0x0004,
    /// <summary>A flag for the math operators.</summary>
    Math = 0x0008,
    /// <summary>A flag for parentheses.</summary>
    Grouping = 0x0010,

    // Grouping Operators
    /// <summary><c>(</c></summary>
    OpenParen = 0x0100 | Grouping,
    /// <summary><c>)</c></summary>
    ClosedParen = 0x0200 | Grouping,

    // Logical Operators
    /// <summary><c>!</c></summary>
    Not = 0x0300 | Logical,
    /// <summary><c>||</c></summary>
    Or = 0x0400 | Logical,
    /// <summary><c>&amp;&amp;</c></summary>
    And = 0x0500 | Logical,
    /// <summary><c>in</c></summary>
    In = 0x0600 | Logical,

    // Comparison Operators
    /// <summary><c>==</c></summary>
    Equals = 0x0700 | Comparison,
    /// <summary><c>!=</c></summary>
    NotEquals = 0x0800 | Comparison,
    /// <summary><c>&lt;</c></summary>
    LessThan = 0x0900 | Comparison,
    /// <summary><c>&lt;=</c></summary>
    LessThanOrEqual = 0x0A00 | Comparison,
    /// <summary><c>&gt;</c></summary>
    GreaterThan = 0x0B00 | Comparison,
    /// <summary><c>&gt;=</c></summary>
    GreaterThanOrEqual = 0x0C00 | Comparison,

    // Math Operators
    /// <summary><c>+</c></summary>
    Add = 0x0D00 | Math,
    /// <summary><c>-</c></summary>
    Subtract = 0x0E00 | Math,
    /// <summary><c>*</c></summary>
    Multiply = 0x0F00 | Math,
    /// <summary><c>/</c></summary>
    Divide = 0x1000 | Math,
    /// <summary><c>%</c></summary>
    Modulus = 0x1100 | Math,

    // Specific non-operators
    /// <summary>Whitespace.</summary>
    Whitespace = 0x2000 | NonOperator,
    /// <summary>Quoted text.</summary>
    Quotes = 0x2100 | NonOperator,
    /// <summary>A name or a number.</summary>
    Token = 0x2200 | NonOperator,
    /// <summary>A bracket.</summary>
    Bracket = 0x2300 | NonOperator,
}
