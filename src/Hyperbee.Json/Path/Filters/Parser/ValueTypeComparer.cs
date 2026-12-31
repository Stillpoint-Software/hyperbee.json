using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Path.Filters.Parser;

public interface IValueTypeComparer
{
    public int Compare( IValueType left, IValueType right, Operator operation );

    public bool Exists( IValueType node );

    public bool In( IValueType left, IValueType right );
}

public class ValueTypeComparer<TNode> : IValueTypeComparer
{
    private static readonly ITypeDescriptor<TNode> Descriptor =
        JsonTypeDescriptorRegistry.GetDescriptor<TNode>();

    /*
     * Comparison Rules (according to JSONPath RFC 9535):
     *
     * 1. Compare Value to Value:
     *    - Two values are equal if they are of the same type and have the same value.
     *    - Integers are compared exactly. Other numbers use a tolerance to handle precision issues.
     *    - Numbers and strings have an order. As an extension to the RFC, false is less than true.
     *    - Values of different types are unordered.
     *
     * 2. Compare Node to Node, or Node to Value:
     *    - A singular query yields a list with one node, or an empty list. One node is compared by its value.
     *    - An empty list has no value (Nothing). Nothing is equal to Nothing, and is unordered with any value.
     *    - Two objects, or two arrays, are equal if they are deeply equal. They are never less or greater.
     *
     * 3. Compare a NodeList that has more than one node:
     *    - Two NodeLists are equal if they are sequence equal.
     *    - A NodeList is equal to a value if any node in the NodeList matches the value.
     *    - They are never less or greater.
     *
     * 4. Unordered:
     *    - `==`, `<`, `<=`, `>` and `>=` are false, and `!=` is true, on whichever side the operands are.
     *
     * 5. Truthiness Rules:
     *    - Falsy values: null, false, 0, "", NaN.
     *    - Truthy values: Anything not falsy, including non-empty strings, non-zero numbers, true, arrays, and objects.
     *    - Truthiness is generally not used for comparison operators (==, <) in filter expressions.
     */
    public int Compare( IValueType left, IValueType right, Operator operation )
    {
        return Relate( left, right ) switch
        {
            Relation.Equal => 0,
            Relation.Less => -1,
            Relation.Greater => 1,

            // Unordered must fail both `<` and `>`, so the sign depends on the operation

            _ => operation is Operator.LessThan or Operator.LessThanOrEqual ? 1 : -1
        };
    }

    internal static Relation Relate( IValueType left, IValueType right )
    {
        ThrowIfNotNormalized( left );
        ThrowIfNotNormalized( right );

        var leftSingle = TryGetComparand( left, out var leftComparand );
        var rightSingle = TryGetComparand( right, out var rightComparand );

        if ( leftSingle && rightSingle )
            return Relate( leftComparand, rightComparand );

        // at least one side is a list of more than one node

        var equal = (left, right) switch
        {
            (NodeList<TNode> leftNodes, NodeList<TNode> rightNodes ) => SequenceEqual( leftNodes, rightNodes ),
            (NodeList<TNode> leftNodes, _ ) => ContainsValue( leftNodes, rightComparand ),
            (_, NodeList<TNode> rightNodes ) => ContainsValue( rightNodes, leftComparand ),
            _ => false
        };

        return equal ? Relation.Equal : Relation.Unordered;
    }

    internal static Relation Relate( in Comparand<TNode> left, in Comparand<TNode> right )
    {
        if ( left.IsNumeric && right.IsNumeric )
            return Comparand<TNode>.CompareNumbers( left, right );

        if ( left.Kind != right.Kind )
            return Relation.Unordered;

        return left.Kind switch
        {
            ComparandKind.String => Comparand<TNode>.ToRelation( string.CompareOrdinal( left.Text, right.Text ) ),
            ComparandKind.Boolean => Comparand<TNode>.ToRelation( left.Integer.CompareTo( right.Integer ) ), // extends the RFC: false < true
            ComparandKind.Node => Descriptor.NodeActions.DeepEquals( left.Node, right.Node ) ? Relation.Equal : Relation.Unordered,
            _ => Relation.Equal // Null or Nothing
        };
    }

    public bool In( IValueType left, IValueType right )
    {
        if ( right is not NodeList<TNode> rightList )
            throw new NotSupportedException( "The right side of `in` must be a node list." );

        var rightNode = rightList.OneOrDefault();
        var accessor = Descriptor.ValueAccessor;

        if ( rightNode == null || accessor.GetNodeKind( rightNode ) != NodeKind.Array )
            return false;

        foreach ( var rightChild in accessor.EnumerateArray( rightNode ) )
        {
            ThrowIfNotNormalized( left );

            if ( TryGetComparand( left, out var comparand ) && Relate( comparand, ReadNode( rightChild ) ) == Relation.Equal )
                return true;
        }

        return false;
    }

    public bool Exists( IValueType node )
    {
        return node switch
        {
            ScalarValue<bool> boolValue => boolValue.Value,
            ScalarValue<int> intValue => intValue.Value != 0,
            ScalarValue<float> floatValue => floatValue.Value != 0,
            ScalarValue<string> stringValue => !string.IsNullOrEmpty( stringValue.Value ),
            NodeList<TNode> nodes => nodes.Any(),
            _ => false
        };
    }

    // Unwraps a value, or a list that has at most one node. Returns false for a list of more than one node.

    internal static bool TryGetComparand( IValueType value, out Comparand<TNode> comparand )
    {
        if ( value is NodeList<TNode> nodes )
        {
            using var enumerator = nodes.GetEnumerator();

            if ( !enumerator.MoveNext() )
            {
                comparand = Comparand<TNode>.Nothing;
                return true;
            }

            var node = enumerator.Current;

            if ( enumerator.MoveNext() )
            {
                comparand = default;
                return false;
            }

            comparand = ReadNode( node );
            return true;
        }

        comparand = value.ValueKind switch
        {
            ValueKind.Nothing => Comparand<TNode>.Nothing,
            ValueKind.Null => Comparand<TNode>.Null,
            _ => value switch
            {
                ScalarValue<string> stringValue => Comparand<TNode>.FromString( stringValue.Value ),
                ScalarValue<bool> boolValue => Comparand<TNode>.FromBoolean( boolValue.Value ),
                ScalarValue<int> intValue => Comparand<TNode>.FromInteger( intValue.Value ),
                ScalarValue<float> { Literal: { } literal } => ReadLiteral( literal ),
                ScalarValue<float> floatValue => Comparand<TNode>.FromSingle( floatValue.Value ),
                ScalarValue<long> longValue => Comparand<TNode>.FromInteger( longValue.Value ),
                ScalarValue<double> doubleValue => Comparand<TNode>.FromDouble( doubleValue.Value ),
                _ => throw new NotSupportedException( "Unsupported value type." )
            }
        };

        return true;

        static Comparand<TNode> ReadLiteral( IConvertible literal ) =>
            literal is long longLiteral
                ? Comparand<TNode>.FromInteger( longLiteral )
                : Comparand<TNode>.FromDouble( (double) literal );
    }

    internal static Comparand<TNode> ReadNode( in TNode node )
    {
        var accessor = Descriptor.ValueAccessor;

        if ( accessor is IComparandReader<TNode> reader )
            return reader.ReadComparand( node );

        if ( accessor.GetNodeKind( node ) != NodeKind.Value )
            return Comparand<TNode>.FromNode( node );

        if ( !accessor.TryGetValue( node, out var value ) )
            throw new NotSupportedException( "Unsupported value type." );

        return value switch
        {
            null => Comparand<TNode>.Null,
            string stringValue => Comparand<TNode>.FromString( stringValue ),
            bool boolValue => Comparand<TNode>.FromBoolean( boolValue ),
            int intValue => Comparand<TNode>.FromInteger( intValue ),
            long longValue => Comparand<TNode>.FromInteger( longValue ),
            float floatValue => Comparand<TNode>.FromSingle( floatValue ),
            double doubleValue => Comparand<TNode>.FromDouble( doubleValue ),
            _ => throw new NotSupportedException( "Unsupported value type." )
        };
    }

    private static bool ContainsValue( IEnumerable<TNode> nodes, Comparand<TNode> value )
    {
        foreach ( var node in nodes )
        {
            if ( Relate( ReadNode( node ), value ) == Relation.Equal )
                return true;
        }

        return false;
    }

    private static bool SequenceEqual( IEnumerable<TNode> left, IEnumerable<TNode> right )
    {
        using var leftEnumerator = left.GetEnumerator();
        using var rightEnumerator = right.GetEnumerator();

        while ( leftEnumerator.MoveNext() )
        {
            if ( !rightEnumerator.MoveNext() )
                return false;

            if ( Relate( ReadNode( leftEnumerator.Current ), ReadNode( rightEnumerator.Current ) ) != Relation.Equal )
                return false;
        }

        return !rightEnumerator.MoveNext();
    }

    private static void ThrowIfNotNormalized( IValueType nodeType )
    {
        if ( nodeType is NodeList<TNode> { IsNormalized: false } )
            throw new NotSupportedException( "Unsupported non-single query." );
    }
}
