using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Path.Filters.Parser;

/// <summary>Compares the values of a filter.</summary>
public interface IValueTypeComparer
{
    /// <summary>Compares two values.</summary>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <param name="operation">The operator of the comparison. It decides the result for values that have no order.</param>
    /// <returns>Zero when the values are equal, a negative number when <paramref name="left"/> is less, or else a positive number. Values with no order give a result that fails <paramref name="operation"/>.</returns>
    public int Compare( IValueType left, IValueType right, Operator operation );

    /// <summary>Tests a value that stands on its own in a filter.</summary>
    /// <param name="node">The value.</param>
    /// <returns>True for a list with any node, and for a value that is not false, zero or empty.</returns>
    public bool Exists( IValueType node );

    /// <summary>Tests whether an array contains a value.</summary>
    /// <param name="left">The value to find.</param>
    /// <param name="right">A query that selects the array.</param>
    /// <returns>True when the array contains the value.</returns>
    public bool In( IValueType left, IValueType right );
}

/// <summary>Compares the values of a filter by the rules of RFC 9535.</summary>
/// <typeparam name="TNode">The node type, <see cref="System.Text.Json.JsonElement"/> or <see cref="System.Text.Json.Nodes.JsonNode"/>.</typeparam>
public class ValueTypeComparer<TNode> : IValueTypeComparer
{
    private static readonly ITypeDescriptor<TNode> Descriptor =
        JsonTypeDescriptorRegistry.GetDescriptor<TNode>();

    /*
     * Comparison Rules (according to JSONPath RFC 9535):
     *
     * 1. Compare Value to Value:
     *    - Two values are equal if they are of the same type and have the same value.
     *    - Numbers are compared exactly.
     *    - Only numbers and strings have an order.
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
    /// <inheritdoc/>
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
            return ComparandComparer<TNode>.Relate( leftComparand, rightComparand );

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

    /// <inheritdoc/>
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

            if ( TryGetComparand( left, out var comparand ) && ComparandComparer<TNode>.AreEqual( comparand, ReadNode( rightChild ) ) )
                return true;
        }

        return false;
    }

    /// <inheritdoc/>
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

    private static bool TryGetComparand( IValueType value, out Comparand<TNode> comparand )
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

    internal static Comparand<TNode> ReadNode( in TNode node ) => ComparandReader<TNode>.Instance.ReadComparand( node );

    // A list of more than one node has no value

    internal static Comparand<TNode> ToComparand( IValueType value )
    {
        ThrowIfNotNormalized( value );
        return TryGetComparand( value, out var comparand ) ? comparand : Comparand<TNode>.Nothing;
    }

    private static bool ContainsValue( IEnumerable<TNode> nodes, Comparand<TNode> value )
    {
        foreach ( var node in nodes )
        {
            if ( ComparandComparer<TNode>.AreEqual( ReadNode( node ), value ) )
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

            if ( !ComparandComparer<TNode>.AreEqual( ReadNode( leftEnumerator.Current ), ReadNode( rightEnumerator.Current ) ) )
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
