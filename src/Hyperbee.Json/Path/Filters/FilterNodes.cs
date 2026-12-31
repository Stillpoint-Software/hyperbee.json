using System.Globalization;
using System.Text.RegularExpressions;
using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Internal;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Path.Filters;

internal sealed class ConstantNode<TNode>( Comparand<TNode> value ) : FilterNode<TNode>
{
    public override Comparand<TNode> Evaluate( in TNode current, in TNode root ) => value;
}

// Queries

internal sealed class SingularQueryNode<TNode> : FilterQueryNode<TNode>
{
    private readonly bool _fromRoot;
    private readonly (string Name, int Index)[] _steps; // the name is null when the step is an index

    public SingularQueryNode( JsonQuery query, bool fromRoot )
    {
        _fromRoot = fromRoot;
        _steps = query.Segments
            .Skip( 1 ) // the root
            .Select( segment => segment.Selectors[0] )
            .Select( selector => selector.SelectorKind == SelectorKind.Index
                ? (null, IndexHelper.ParseIndex( selector.Value ))
                : (selector.Value, 0) )
            .ToArray();
    }

    public override bool IsSingular => true;

    public override Comparand<TNode> Evaluate( in TNode current, in TNode root ) =>
        TryFind( current, root, out var node ) ? Reader.ReadComparand( node ) : Comparand<TNode>.Nothing;

    public override bool Test( in TNode current, in TNode root ) => TryFind( current, root, out _ ); // the node exists

    public override IEnumerable<TNode> Select( TNode current, TNode root ) =>
        TryFind( current, root, out var node ) ? [node] : [];

    private bool TryFind( in TNode current, in TNode root, out TNode node )
    {
        node = _fromRoot ? root : current;

        foreach ( var (name, index) in _steps )
        {
            TNode child;

            if ( name != null )
            {
                if ( !Accessor.TryGetProperty( node, name, out child ) )
                    return false;
            }
            else
            {
                if ( Accessor.GetNodeKind( node ) != NodeKind.Array || !Accessor.TryGetIndexAt( node, index, out child ) )
                    return false;
            }

            node = child;
        }

        return true;
    }
}

internal sealed class NodesQueryNode<TNode>( JsonQuery query, bool fromRoot ) : FilterQueryNode<TNode>
{
    public override bool IsSingular => false;

    // the parser allows this query only as a test, or as the argument of a function

    public override Comparand<TNode> Evaluate( in TNode current, in TNode root ) =>
        Comparand<TNode>.FromBoolean( Test( current, root ) );

    public override bool Test( in TNode current, in TNode root ) => Select( current, root ).Any();

    public override IEnumerable<TNode> Select( TNode current, TNode root ) =>
        JsonPath<TNode>.SelectInternal( fromRoot ? root : current, root, query );
}

// Operators

internal sealed class NotNode<TNode>( FilterNode<TNode> operand ) : FilterTestNode<TNode>
{
    public override bool Test( in TNode current, in TNode root ) => !operand.Test( current, root );
}

internal sealed class AndNode<TNode>( FilterNode<TNode>[] operands ) : FilterTestNode<TNode>
{
    public override bool Test( in TNode current, in TNode root )
    {
        foreach ( var operand in operands )
        {
            if ( !operand.Test( current, root ) )
                return false;
        }

        return true;
    }
}

internal sealed class OrNode<TNode>( FilterNode<TNode>[] operands ) : FilterTestNode<TNode>
{
    public override bool Test( in TNode current, in TNode root )
    {
        foreach ( var operand in operands )
        {
            if ( operand.Test( current, root ) )
                return true;
        }

        return false;
    }
}

internal sealed class CompareNode<TNode>( FilterOperator op, FilterNode<TNode> left, FilterNode<TNode> right ) : FilterTestNode<TNode>
{
    public override bool Test( in TNode current, in TNode root )
    {
        var leftValue = left.Evaluate( current, root );
        var rightValue = right.Evaluate( current, root );

        switch ( op )
        {
            case FilterOperator.Equal:
                return ComparandComparer<TNode>.AreEqual( leftValue, rightValue );
            case FilterOperator.NotEqual:
                return !ComparandComparer<TNode>.AreEqual( leftValue, rightValue );
        }

        var relation = ComparandComparer<TNode>.Relate( leftValue, rightValue );

        return op switch
        {
            FilterOperator.LessThan => relation is Relation.Less,
            FilterOperator.LessThanOrEqual => relation is Relation.Less or Relation.Equal,
            FilterOperator.GreaterThan => relation is Relation.Greater,
            _ => relation is Relation.Greater or Relation.Equal
        };
    }
}

// `in` extends the RFC

internal sealed class InNode<TNode>( FilterNode<TNode> left, FilterNode<TNode> right ) : FilterTestNode<TNode>
{
    public override bool Test( in TNode current, in TNode root )
    {
        var array = right.Evaluate( current, root );

        if ( array.Kind != ComparandKind.Node || Accessor.GetNodeKind( array.Node ) != NodeKind.Array )
            return false;

        var value = left.Evaluate( current, root );

        foreach ( var item in Accessor.EnumerateArray( array.Node ) )
        {
            if ( ComparandComparer<TNode>.AreEqual( value, Reader.ReadComparand( item ) ) )
                return true;
        }

        return false;
    }
}

// Math extends the RFC. The result is Nothing when an operand is not a number, or when there is no result.

internal sealed class MathNode<TNode>( FilterOperator op, FilterNode<TNode> left, FilterNode<TNode> right ) : FilterNode<TNode>
{
    public override Comparand<TNode> Evaluate( in TNode current, in TNode root )
    {
        var leftValue = left.Evaluate( current, root );
        var rightValue = right.Evaluate( current, root );

        if ( !leftValue.IsNumeric || !rightValue.IsNumeric )
            return Comparand<TNode>.Nothing;

        var result = Calculate( leftValue.Number, rightValue.Number );

        if ( double.IsNaN( result ) )
            return Comparand<TNode>.Nothing;

        var isInteger = leftValue.Kind == ComparandKind.Integer && rightValue.Kind == ComparandKind.Integer
            && Math.Abs( result ) < long.MaxValue && result == Math.Truncate( result );

        return isInteger
            ? Comparand<TNode>.FromInteger( (long) result )
            : Comparand<TNode>.FromDouble( result );
    }

    private double Calculate( double x, double y )
    {
        // A comparison has no tolerance, and 0.1 + 0.2 is not 0.3 in a double, but it is in a decimal

        if ( IsDecimal( x ) && IsDecimal( y ) && y != 0 )
        {
            var (a, b) = (ToDecimal( x ), ToDecimal( y ));

            return (double) (op switch
            {
                FilterOperator.Add => a + b,
                FilterOperator.Subtract => a - b,
                FilterOperator.Multiply => a * b,
                FilterOperator.Divide => a / b,
                _ => a % b
            });
        }

        return op switch
        {
            FilterOperator.Add => x + y,
            FilterOperator.Subtract => x - y,
            FilterOperator.Multiply => x * y,
            FilterOperator.Divide => x / y,
            _ => x % y
        };
    }

    // the range where a decimal keeps the digits of both operands, and of the result

    private static bool IsDecimal( double value ) => value == 0 || Math.Abs( value ) is >= 1e-6 and < 1e12;

    // A cast gives 0.1000000000000000055511151231 for 0.1 as of .NET 11, so read the number as it is written

    private static decimal ToDecimal( double value )
    {
        if ( value == Math.Truncate( value ) )
            return (long) value;

        Span<char> buffer = stackalloc char[32];
        value.TryFormat( buffer, out var length, "R", CultureInfo.InvariantCulture );

        return decimal.Parse( buffer[..length], NumberStyles.Float, CultureInfo.InvariantCulture );
    }
}

// Functions

internal sealed class CountNode<TNode>( FilterQueryNode<TNode> query ) : FilterNode<TNode>
{
    public override Comparand<TNode> Evaluate( in TNode current, in TNode root ) =>
        Comparand<TNode>.FromInteger( query.Select( current, root ).Count() );
}

internal sealed class LengthNode<TNode>( FilterNode<TNode> argument ) : FilterNode<TNode>
{
    public override Comparand<TNode> Evaluate( in TNode current, in TNode root )
    {
        var value = argument.Evaluate( current, root );

        return value.Kind switch
        {
            ComparandKind.String => Comparand<TNode>.FromInteger( StringEx.CountScalars( ComparandComparer<TNode>.GetText( value ) ) ),
            ComparandKind.Node when Accessor.GetNodeKind( value.Node ) == NodeKind.Array => Comparand<TNode>.FromInteger( Accessor.GetArrayLength( value.Node ) ),
            ComparandKind.Node => Comparand<TNode>.FromInteger( Accessor.EnumerateObject( value.Node ).Count() ),
            _ => Comparand<TNode>.Nothing
        };
    }
}

internal sealed class ValueNode<TNode>( FilterQueryNode<TNode> query ) : FilterNode<TNode>
{
    public override Comparand<TNode> Evaluate( in TNode current, in TNode root )
    {
        using var nodes = query.Select( current, root ).GetEnumerator();

        if ( !nodes.MoveNext() )
            return Comparand<TNode>.Nothing;

        var node = nodes.Current;

        return nodes.MoveNext() // only a single node has a value
            ? Comparand<TNode>.Nothing
            : Reader.ReadComparand( node );
    }
}

internal sealed class RegexNode<TNode>( FilterNode<TNode> argument, FilterNode<TNode> pattern, bool entire ) : FilterTestNode<TNode>
{
    private CachedRegex _cached; // the pattern is nearly always a literal, so keep the last one

    public override bool Test( in TNode current, in TNode root )
    {
        var value = argument.Evaluate( current, root );
        var patternValue = pattern.Evaluate( current, root );

        if ( value.Kind != ComparandKind.String || patternValue.Kind != ComparandKind.String )
            return false;

        var patternText = ComparandComparer<TNode>.GetText( patternValue );
        var cached = _cached;

        if ( cached?.Pattern != patternText )
        {
            cached = new CachedRegex( patternText, IRegexp.Create( patternText, entire ) );
            _cached = cached;
        }

        return cached!.Regex != null && cached.Regex.IsMatch( ComparandComparer<TNode>.GetText( value ) );
    }

    private sealed record CachedRegex( string Pattern, Regex Regex );
}

// A function that the application registered

internal sealed class ExtensionFunctionNode<TNode>( ExtensionFunction function, FilterNode<TNode>[] arguments ) : FilterNode<TNode>
{
    private static readonly ValueTypeComparer<TNode> Comparer = new();

    public override Comparand<TNode> Evaluate( in TNode current, in TNode root ) =>
        ValueTypeComparer<TNode>.ToComparand( Invoke( current, root ) );

    public override bool Test( in TNode current, in TNode root ) => Comparer.Exists( Invoke( current, root ) );

    private IValueType Invoke( in TNode current, in TNode root )
    {
        var values = new object[arguments.Length];

        for ( var i = 0; i < values.Length; i++ )
        {
            values[i] = arguments[i] is FilterQueryNode<TNode> query
                ? new NodeList<TNode>( query.Select( current, root ), query.IsSingular )
                : GetValueType( arguments[i].Evaluate( current, root ) );
        }

        return function.Invoke( values );
    }

    private static IValueType GetValueType( in Comparand<TNode> value )
    {
        return value.Kind switch
        {
            ComparandKind.Null => Scalar.Null,
            ComparandKind.Boolean => Scalar.Value( value.Boolean ),
            ComparandKind.String => Scalar.Value( ComparandComparer<TNode>.GetText( value ) ),
            ComparandKind.Node => new NodeList<TNode>( [value.Node], isNormalized: true ),
            _ => value.ToNumericScalar()
        };
    }
}
