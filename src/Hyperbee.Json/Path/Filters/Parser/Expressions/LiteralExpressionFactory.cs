using System.Linq.Expressions;
using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Path.Filters.Parser.Expressions;

internal class LiteralExpressionFactory : IExpressionFactory
{
    public static bool TryGetExpression<TNode>( ref ParserState state, out Expression expression, out CompareConstraint compareConstraint, ITypeDescriptor<TNode> _ = null )
    {
        compareConstraint = CompareConstraint.Literal | CompareConstraint.MustCompare;
        expression = GetLiteralExpression( state.Item );

        return expression != null;
    }

    private static ConstantExpression GetLiteralExpression( ReadOnlySpan<char> item )
    {
        // Check for known literals (true, false, null) first

        if ( item.Equals( "true", StringComparison.OrdinalIgnoreCase ) )
            return Expression.Constant( Scalar.True );

        if ( item.Equals( "false", StringComparison.OrdinalIgnoreCase ) )
            return Expression.Constant( Scalar.False );

        if ( item.Equals( "null", StringComparison.OrdinalIgnoreCase ) )
            return Expression.Constant( Scalar.Null );

        // Check for quoted strings

        if ( item.Length >= 2 && (item[0] == '"' && item[^1] == '"' || item[0] == '\'' && item[^1] == '\'') )
            return Expression.Constant( Scalar.Value( item[1..^1].ToString() ) ); // remove quotes

        // Check for numbers

        if ( int.TryParse( item, out int intResult ) )
            return Expression.Constant( Scalar.Value( intResult ) );

        if ( item.Length > 0 && item[^1] == '.' ) // incomplete floating-point number. we can parse it but the RFC doesn't like it.
            throw new NotSupportedException( $"Incomplete floating-point number `{item.ToString()}`" );

        if ( !float.TryParse( item, out float result ) )
            return null;

        // keep the number as it was written, because a float can't hold every integer or decimal

        if ( long.TryParse( item, out var longResult ) )
            return Expression.Constant( new ScalarValue<float>( result, longResult ) );

        return double.TryParse( item, out var doubleResult )
            ? Expression.Constant( new ScalarValue<float>( result, doubleResult ) )
            : Expression.Constant( Scalar.Value( result ) );
    }
}
