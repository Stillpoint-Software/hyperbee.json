using System.Linq.Expressions;
using System.Reflection;
using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Path.Filters.Values;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Path.Filters.Parser.Expressions;

internal class SelectExpressionFactory : IExpressionFactory
{
    public static bool TryGetExpression<TNode>( ref ParserState state, out Expression expression, out CompareConstraint compareConstraint, ITypeDescriptor<TNode> _ = null )
    {
        compareConstraint = CompareConstraint.None;
        var item = state.Item;

        if ( item.IsEmpty || item[0] != '$' && item[0] != '@' )
        {
            expression = null!;
            return false;
        }

        expression = ExpressionHelper<TNode>.GetExpression( state.Item, state.IsArgument );
        return true;
    }

    // Gets the constant arguments of an expression that this factory created

    public static bool IsSelect<TNode>( Expression expression, out Expression query, out Expression fromRoot )
    {
        if ( expression is MethodCallExpression call && call.Method == ExpressionHelper<TNode>.SelectMethod )
        {
            (query, fromRoot) = (call.Arguments[0], call.Arguments[1]);
            return true;
        }

        (query, fromRoot) = (null, null);
        return false;
    }

    private static class ExpressionHelper<TNode>
    {
        public static readonly MethodInfo SelectMethod =
            typeof( ExpressionHelper<TNode> )
                .GetMethod( nameof( Select ), BindingFlags.NonPublic | BindingFlags.Static );

        public static MethodCallExpression GetExpression( ReadOnlySpan<char> item, bool allowDotWhitespace )
        {
            // Pre-parse the embedded JSONPath query at compile time so the runtime
            // call avoids per-evaluation dictionary lookups against JsonQueryParser.
            var query = item.ToString();
            var options = allowDotWhitespace
                ? JsonQueryParserOptions.Rfc9535AllowDotWhitespace
                : JsonQueryParserOptions.Rfc9535;
            var compiledQuery = JsonQueryParser.Parse( query, options );
            var fromRoot = query.Length > 0 && query[0] == '$';

            return Expression.Call(
                SelectMethod,
                Expression.Constant( compiledQuery ),
                Expression.Constant( fromRoot ),
                FilterParser<TNode>.RuntimeContextExpression );
        }

        private static IValueType Select( JsonQuery compiledQuery, bool fromRoot, FilterRuntimeContext<TNode> runtimeContext )
        {
            var value = fromRoot
                ? runtimeContext.Root
                : runtimeContext.Current; // @

            var nodes = JsonPath<TNode>.SelectInternal( value, runtimeContext.Root, compiledQuery );

            return new NodeList<TNode>( nodes, compiledQuery.Normalized );
        }
    }
}
