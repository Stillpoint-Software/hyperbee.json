using System.Linq.Expressions;
using System.Reflection;
using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Path.Filters.Values;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Path.Filters.Parser.Expressions;

// Direct evaluation of the operands that have at most one value: a literal, or a singular query such as
// `@.price`. They are read in to a comparand without a NodeList, and without boxing.
//
// The factories return null for any other operand, and the caller uses the general IValueType form.

internal static class SingularExpression<TNode>
{
    private const BindingFlags BindingAttr = BindingFlags.Static | BindingFlags.NonPublic;

    private static readonly ITypeDescriptor<TNode> Descriptor = JsonTypeDescriptorRegistry.GetDescriptor<TNode>();

    private static readonly MethodInfo ReadMethod = typeof( SingularExpression<TNode> ).GetMethod( nameof( Read ), BindingAttr );
    private static readonly MethodInfo ExistsMethod = typeof( SingularExpression<TNode> ).GetMethod( nameof( Exists ), BindingAttr );
    private static readonly MethodInfo EqualsTextMethod = typeof( SingularExpression<TNode> ).GetMethod( nameof( EqualsText ), BindingAttr );
    private static readonly MethodInfo CompareMethod = typeof( SingularExpression<TNode> ).GetMethod( nameof( Compare ), BindingAttr );

    // Expressions

    public static Expression TryCompare( Operator operation, Expression left, Expression right )
    {
        if ( operation is Operator.Equals or Operator.NotEquals )
        {
            // compare the text in place, so that a string is not created for every node

            var equals = TryEqualsText( left, right ) ?? TryEqualsText( right, left );

            if ( equals != null )
                return operation == Operator.Equals ? equals : Expression.Not( equals );
        }

        var leftComparand = TryRead( left );
        var rightComparand = TryRead( right );

        return leftComparand != null && rightComparand != null
            ? Expression.Call( CompareMethod, Expression.Constant( operation ), leftComparand, rightComparand )
            : null;
    }

    public static Expression TryExists( Expression expression ) =>
        TryGetQuery( expression, out var query, out var fromRoot )
            ? Expression.Call( ExistsMethod, query, fromRoot, FilterParser<TNode>.RuntimeContextExpression )
            : null;

    private static Expression TryRead( Expression expression )
    {
        if ( expression is ConstantExpression { Value: IValueType value } && ValueTypeComparer<TNode>.TryGetComparand( value, out var comparand ) )
            return Expression.Constant( comparand );

        return TryGetQuery( expression, out var query, out var fromRoot )
            ? Expression.Call( ReadMethod, query, fromRoot, FilterParser<TNode>.RuntimeContextExpression )
            : null;
    }

    private static Expression TryEqualsText( Expression operand, Expression literal )
    {
        return literal is ConstantExpression { Value: ScalarValue<string> { Value: not null } text } && TryGetQuery( operand, out var query, out var fromRoot )
            ? Expression.Call( EqualsTextMethod, query, fromRoot, FilterParser<TNode>.RuntimeContextExpression, Expression.Constant( text.Value ) )
            : null;
    }

    private static bool TryGetQuery( Expression expression, out Expression query, out Expression fromRoot )
    {
        if ( SelectExpressionFactory.IsSelect<TNode>( expression, out query, out fromRoot ) && ((JsonQuery) ((ConstantExpression) query).Value)!.Normalized )
            return true;

        (query, fromRoot) = (null, null);
        return false;
    }

    // Methods

    private static bool TryGetNode( JsonQuery query, bool fromRoot, FilterRuntimeContext<TNode> context, out TNode node ) =>
        Descriptor.NodeActions.TryGetFromPointer( fromRoot ? context.Root : context.Current, query.Segments.Next, out node );

    private static bool Exists( JsonQuery query, bool fromRoot, FilterRuntimeContext<TNode> context ) =>
        TryGetNode( query, fromRoot, context, out _ );

    private static Comparand<TNode> Read( JsonQuery query, bool fromRoot, FilterRuntimeContext<TNode> context ) =>
        TryGetNode( query, fromRoot, context, out var node )
            ? ValueTypeComparer<TNode>.ReadNode( node )
            : Comparand<TNode>.Nothing;

    private static bool EqualsText( JsonQuery query, bool fromRoot, FilterRuntimeContext<TNode> context, string text )
    {
        if ( !TryGetNode( query, fromRoot, context, out var node ) )
            return false;

        if ( Descriptor.ValueAccessor is IComparandReader<TNode> reader )
            return reader.EqualsText( node, text );

        var comparand = ValueTypeComparer<TNode>.ReadNode( node );
        return comparand.Kind == ComparandKind.String && comparand.Text == text;
    }

    private static bool Compare( Operator operation, Comparand<TNode> left, Comparand<TNode> right )
    {
        var relation = ValueTypeComparer<TNode>.Relate( left, right );

        return operation switch
        {
            Operator.Equals => relation == Relation.Equal,
            Operator.NotEquals => relation != Relation.Equal,
            Operator.LessThan => relation == Relation.Less,
            Operator.LessThanOrEqual => relation is Relation.Less or Relation.Equal,
            Operator.GreaterThan => relation == Relation.Greater,
            Operator.GreaterThanOrEqual => relation is Relation.Greater or Relation.Equal,
            _ => throw new InvalidOperationException( $"Invalid operator {operation}." )
        };
    }
}
