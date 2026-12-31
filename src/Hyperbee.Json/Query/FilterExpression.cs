using Hyperbee.Json.Path.Filters.Parser;

namespace Hyperbee.Json.Query;

// The syntax tree of a filter. It doesn't depend on the node type: the parser builds it once, and
// FilterBinder<TNode> turns it in to an evaluator.

internal enum FilterOperator
{
    Or,
    And,
    Not,
    Equal,
    NotEqual,
    LessThan,
    LessThanOrEqual,
    GreaterThan,
    GreaterThanOrEqual,
    In,
    Add,
    Subtract,
    Multiply,
    Divide,
    Modulus
}

internal abstract record FilterExpression;

// null, bool, long, double or string
internal sealed record LiteralExpression( object Value ) : FilterExpression;

// an array or an object, such as [1,2] or {"a":1}
internal sealed record JsonLiteralExpression( string Json ) : FilterExpression;

// the RFC doesn't allow whitespace inside the brackets of a query that is used as a value
internal sealed record QueryExpression( JsonQuery Query, bool FromRoot, bool HasBracketWhitespace ) : FilterExpression;

internal sealed record CallExpression( ExtensionFunction Function, FilterExpression[] Arguments ) : FilterExpression;

// parentheses around a query, a literal or a function call. The RFC allows them around a test, but not around a value.
internal sealed record GroupExpression( FilterExpression Operand ) : FilterExpression;

internal sealed record NotExpression( FilterExpression Operand ) : FilterExpression;

// holds every operand of a chain, so that a long filter doesn't become a deep tree
internal sealed record LogicalExpression( FilterOperator Operator, FilterExpression[] Operands ) : FilterExpression;

internal sealed record CompareExpression( FilterOperator Operator, FilterExpression Left, FilterExpression Right ) : FilterExpression;

internal sealed record MathExpression( FilterOperator Operator, FilterExpression Left, FilterExpression Right ) : FilterExpression;
