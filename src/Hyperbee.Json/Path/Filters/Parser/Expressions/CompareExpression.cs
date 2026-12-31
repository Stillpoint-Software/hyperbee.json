using System.Linq.Expressions;
using System.Reflection;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Path.Filters.Parser.Expressions;

internal static class CompareExpression<TNode>
{
    private static readonly ValueTypeComparer<TNode> Comparer = new();

    // Expressions

    public static Expression Equal( Expression left, Expression right ) => Compare( Operator.Equals, AreEqualMethod, left, right );
    public static Expression NotEqual( Expression left, Expression right ) => Compare( Operator.NotEquals, AreNotEqualMethod, left, right );
    public static Expression LessThan( Expression left, Expression right ) => Compare( Operator.LessThan, IsLessThanMethod, left, right );
    public static Expression LessThanOrEqual( Expression left, Expression right ) => Compare( Operator.LessThanOrEqual, IsLessThanOrEqualMethod, left, right );
    public static Expression GreaterThan( Expression left, Expression right ) => Compare( Operator.GreaterThan, IsGreaterThanMethod, left, right );
    public static Expression GreaterThanOrEqual( Expression left, Expression right ) => Compare( Operator.GreaterThanOrEqual, IsGreaterThanOrEqualMethod, left, right );
    public static Expression In( Expression left, Expression right ) => Expression.Call( InMethod, ToValue( left ), ToValue( right ) );

    public static Expression And( Expression left, Expression right )
    {
        return TryToBoolean( left ) is { } leftBoolean && TryToBoolean( right ) is { } rightBoolean
            ? Expression.AndAlso( leftBoolean, rightBoolean )
            : Expression.Call( AndAlsoMethod, ToValue( left ), ToValue( right ) );
    }

    public static Expression Or( Expression left, Expression right )
    {
        return TryToBoolean( left ) is { } leftBoolean && TryToBoolean( right ) is { } rightBoolean
            ? Expression.OrElse( leftBoolean, rightBoolean )
            : Expression.Call( OrElseMethod, ToValue( left ), ToValue( right ) );
    }

    public static Expression Not( Expression expression )
    {
        return TryToBoolean( expression ) is { } boolean
            ? Expression.Not( boolean )
            : Expression.Call( NotMethod, ToValue( expression ) );
    }

    private static Expression Compare( Operator operation, MethodInfo method, Expression left, Expression right )
    {
        return SingularExpression<TNode>.TryCompare( operation, left, right )
            ?? Expression.Call( method, ToValue( left ), ToValue( right ) );
    }

    // A logical operand that can be evaluated as a bool. These operands don't throw, so it is safe for the
    // logical operators to skip them. Others return null, and are always evaluated, because an operand that
    // is not supported must be reported even when the other operand decides the result.

    public static Expression TryToBoolean( Expression expression )
    {
        return expression.Type == typeof( bool )
            ? expression
            : SingularExpression<TNode>.TryExists( expression );
    }

    // The general form of an operand

    public static Expression ToValue( Expression expression )
    {
        if ( expression == null )
            return null;

        if ( expression is ConstantExpression constant ) // box it once, and not for every node
            return Expression.Constant( constant.Value, typeof( IValueType ) );

        if ( expression.Type == typeof( bool ) )
            expression = Expression.Convert( expression, typeof( ScalarValue<bool> ) );

        return Expression.Convert( expression, typeof( IValueType ) );
    }

    // MethodInfo

    private const BindingFlags BindingAttr = BindingFlags.Static | BindingFlags.NonPublic;

    private static readonly MethodInfo AreEqualMethod = typeof( CompareExpression<TNode> ).GetMethod( nameof( AreEqual ), BindingAttr );
    private static readonly MethodInfo AreNotEqualMethod = typeof( CompareExpression<TNode> ).GetMethod( nameof( AreNotEqual ), BindingAttr );
    private static readonly MethodInfo IsLessThanMethod = typeof( CompareExpression<TNode> ).GetMethod( nameof( IsLessThan ), BindingAttr );
    private static readonly MethodInfo IsLessThanOrEqualMethod = typeof( CompareExpression<TNode> ).GetMethod( nameof( IsLessThanOrEqual ), BindingAttr );
    private static readonly MethodInfo IsGreaterThanMethod = typeof( CompareExpression<TNode> ).GetMethod( nameof( IsGreaterThan ), BindingAttr );
    private static readonly MethodInfo IsGreaterThanOrEqualMethod = typeof( CompareExpression<TNode> ).GetMethod( nameof( IsGreaterThanOrEqual ), BindingAttr );
    private static readonly MethodInfo InMethod = typeof( CompareExpression<TNode> ).GetMethod( nameof( In ), BindingAttr );
    private static readonly MethodInfo AndAlsoMethod = typeof( CompareExpression<TNode> ).GetMethod( nameof( AndAlso ), BindingAttr );
    private static readonly MethodInfo OrElseMethod = typeof( CompareExpression<TNode> ).GetMethod( nameof( OrElse ), BindingAttr );
    private static readonly MethodInfo NotMethod = typeof( CompareExpression<TNode> ).GetMethod( nameof( NotBoolean ), BindingAttr );

    // Methods

    private static ScalarValue<bool> AreEqual( IValueType left, IValueType right )
    {
        return Comparer.Compare( left, right, Operator.Equals ) == 0;
    }

    private static ScalarValue<bool> AreNotEqual( IValueType left, IValueType right )
    {
        return Comparer.Compare( left, right, Operator.NotEquals ) != 0;
    }

    private static ScalarValue<bool> IsLessThan( IValueType left, IValueType right )
    {
        return Comparer.Compare( left, right, Operator.LessThan ) < 0;
    }

    private static ScalarValue<bool> IsLessThanOrEqual( IValueType left, IValueType right )
    {
        return Comparer.Compare( left, right, Operator.LessThanOrEqual ) <= 0;
    }

    private static ScalarValue<bool> IsGreaterThan( IValueType left, IValueType right )
    {
        return Comparer.Compare( left, right, Operator.GreaterThan ) > 0;
    }

    private static ScalarValue<bool> IsGreaterThanOrEqual( IValueType left, IValueType right )
    {
        return Comparer.Compare( left, right, Operator.GreaterThanOrEqual ) >= 0;
    }

    private static ScalarValue<bool> AndAlso( IValueType left, IValueType right )
    {
        if ( left is ScalarValue<bool> leftBoolValue && right is ScalarValue<bool> rightBoolValue )
            return leftBoolValue.Value && rightBoolValue.Value;

        return Comparer.Exists( left ) && Comparer.Exists( right );
    }

    private static ScalarValue<bool> OrElse( IValueType left, IValueType right )
    {
        if ( left is ScalarValue<bool> leftBoolValue && right is ScalarValue<bool> rightBoolValue )
            return leftBoolValue.Value || rightBoolValue.Value;

        return Comparer.Exists( left ) || Comparer.Exists( right );
    }

    private static ScalarValue<bool> In( IValueType left, IValueType right )
    {
        return Comparer.In( left, right );
    }

    private static ScalarValue<bool> NotBoolean( IValueType value )
    {
        if ( value is ScalarValue<bool> { Value: false } )
            return true;

        return !Comparer.Exists( value );
    }
}
