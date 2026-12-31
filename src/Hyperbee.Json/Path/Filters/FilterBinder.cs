using System.Text;
using System.Text.Json;
using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Path.Filters;

// Turns the syntax tree of a filter in to an evaluator for a node type

internal static class FilterBinder<TNode>
{
    private static readonly INodeActions<TNode> Actions = JsonTypeDescriptorRegistry.GetDescriptor<TNode>().NodeActions;

    public static void Bind( JsonQuery query )
    {
        foreach ( var segment in query.Segments )
        {
            foreach ( var selector in segment.Selectors )
            {
                if ( selector.Filter != null )
                    selector.Evaluator = Bind( selector.Filter );
            }
        }
    }

    public static FilterNode<TNode> Bind( FilterExpression expression )
    {
        return expression switch
        {
            LiteralExpression literal => new ConstantNode<TNode>( GetLiteral( literal.Value ) ),
            JsonLiteralExpression literal => new ConstantNode<TNode>( Comparand<TNode>.FromNode( ParseJson( literal.Json ) ) ),
            QueryExpression query => BindQuery( query ),
            GroupExpression group => Bind( group.Operand ),
            NotExpression not => new NotNode<TNode>( Bind( not.Operand ) ),
            LogicalExpression { Operator: FilterOperator.And } logical => new AndNode<TNode>( BindAll( logical.Operands ) ),
            LogicalExpression logical => new OrNode<TNode>( BindAll( logical.Operands ) ),
            CompareExpression { Operator: FilterOperator.In } compare => new InNode<TNode>( Bind( compare.Left ), Bind( compare.Right ) ),
            CompareExpression compare => new CompareNode<TNode>( compare.Operator, Bind( compare.Left ), Bind( compare.Right ) ),
            MathExpression math => new MathNode<TNode>( math.Operator, Bind( math.Left ), Bind( math.Right ) ),
            CallExpression call => BindCall( call.Function, BindAll( call.Arguments ) ),
            _ => throw new NotSupportedException( $"Unsupported filter expression `{expression.GetType().Name}`." )
        };
    }

    private static FilterNode<TNode>[] BindAll( FilterExpression[] expressions ) => Array.ConvertAll( expressions, Bind );

    private static FilterQueryNode<TNode> BindQuery( QueryExpression expression )
    {
        Bind( expression.Query ); // the query can have filters of its own

        return expression.Query.Normalized
            ? new SingularQueryNode<TNode>( expression.Query, expression.FromRoot )
            : new NodesQueryNode<TNode>( expression.Query, expression.FromRoot );
    }

    private static FilterNode<TNode> BindCall( ExtensionFunction function, FilterNode<TNode>[] arguments )
    {
        return function.BuiltIn switch
        {
            BuiltInFunction.Count => new CountNode<TNode>( (FilterQueryNode<TNode>) arguments[0] ),
            BuiltInFunction.Length => new LengthNode<TNode>( arguments[0] ),
            BuiltInFunction.Match => new RegexNode<TNode>( arguments[0], arguments[1], entire: true ),
            BuiltInFunction.Search => new RegexNode<TNode>( arguments[0], arguments[1], entire: false ),
            BuiltInFunction.Value => new ValueNode<TNode>( (FilterQueryNode<TNode>) arguments[0] ),
            _ => new ExtensionFunctionNode<TNode>( function, arguments )
        };
    }

    private static Comparand<TNode> GetLiteral( object value )
    {
        return value switch
        {
            bool boolValue => Comparand<TNode>.FromBoolean( boolValue ),
            long longValue => Comparand<TNode>.FromInteger( longValue ),
            double doubleValue => Comparand<TNode>.FromDouble( doubleValue ),
            string stringValue => Comparand<TNode>.FromString( stringValue ),
            _ => Comparand<TNode>.Null
        };
    }

    private static TNode ParseJson( string json )
    {
        var reader = new Utf8JsonReader( Encoding.UTF8.GetBytes( json ) );

        return Actions.TryParse( ref reader, out var node )
            ? node
            : throw new NotSupportedException( $"Invalid JSON literal `{json}`." );
    }
}
