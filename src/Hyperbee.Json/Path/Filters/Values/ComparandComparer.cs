using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Internal;

namespace Hyperbee.Json.Path.Filters.Values;

// The relation between two comparands. Unordered means that neither is less than the other, and that
// they are not equal: the values have different types, or a type that has no order.

internal enum Relation : byte
{
    Unordered,
    Equal,
    Less,
    Greater
}

// Compares two values by the rules of RFC 9535. Values of different types are not equal. Only numbers and
// strings have an order, and numbers have no tolerance.
//
// https://www.rfc-editor.org/rfc/rfc9535.html#section-2.3.5.2.2

internal static class ComparandComparer<TNode>
{
    private static readonly IValueAccessor<TNode> Accessor = JsonTypeDescriptorRegistry.GetDescriptor<TNode>().ValueAccessor;
    private static readonly IComparandReader<TNode> Reader = ComparandReader<TNode>.Instance;

    public static bool AreEqual( in Comparand<TNode> left, in Comparand<TNode> right )
    {
        if ( left.IsNumeric && right.IsNumeric )
            return AreNumbersEqual( left, right );

        if ( left.Kind != right.Kind )
            return false;

        return left.Kind switch
        {
            ComparandKind.Boolean => left.Boolean == right.Boolean,
            ComparandKind.String => AreStringsEqual( left, right ),
            ComparandKind.Node => AreNodesEqual( left.Node, right.Node ),
            _ => true // Null or Nothing
        };
    }

    public static Relation Relate( in Comparand<TNode> left, in Comparand<TNode> right )
    {
        if ( left.IsNumeric && right.IsNumeric )
        {
            if ( AreNumbersEqual( left, right ) )
                return Relation.Equal;

            if ( left.Kind == ComparandKind.Integer && right.Kind == ComparandKind.Integer )
                return left.Integer < right.Integer ? Relation.Less : Relation.Greater;

            if ( left.Number < right.Number )
                return Relation.Less;

            return left.Number > right.Number ? Relation.Greater : Relation.Unordered; // NaN has no order
        }

        if ( left.Kind == ComparandKind.String && right.Kind == ComparandKind.String )
        {
            return StringEx.CompareScalars( GetText( left ), GetText( right ) ) switch
            {
                0 => Relation.Equal,
                < 0 => Relation.Less,
                _ => Relation.Greater
            };
        }

        return AreEqual( left, right ) ? Relation.Equal : Relation.Unordered;
    }

    public static string GetText( in Comparand<TNode> value ) => value.Text ?? Reader.GetText( value.Node );

    private static bool AreNumbersEqual( in Comparand<TNode> left, in Comparand<TNode> right )
    {
        return left.Kind == ComparandKind.Integer && right.Kind == ComparandKind.Integer
            ? left.Integer == right.Integer
            : left.Number == right.Number;
    }

    private static bool AreStringsEqual( in Comparand<TNode> left, in Comparand<TNode> right )
    {
        if ( left.Text == null && right.Text != null )
            return Reader.TextEquals( left.Node, right.Text );

        return right.Text == null && left.Text != null
            ? Reader.TextEquals( right.Node, left.Text )
            : GetText( left ) == GetText( right );
    }

    private static bool AreNodesEqual( in TNode left, in TNode right )
    {
        var kind = Accessor.GetNodeKind( left );

        if ( kind != Accessor.GetNodeKind( right ) )
            return false;

        return kind == NodeKind.Array
            ? AreArraysEqual( left, right )
            : AreObjectsEqual( left, right );
    }

    private static bool AreArraysEqual( in TNode left, in TNode right )
    {
        if ( Accessor.GetArrayLength( left ) != Accessor.GetArrayLength( right ) )
            return false;

        using var rightItems = Accessor.EnumerateArray( right ).GetEnumerator();

        foreach ( var leftItem in Accessor.EnumerateArray( left ) )
        {
            if ( !rightItems.MoveNext() || !AreEqual( Reader.ReadComparand( leftItem ), Reader.ReadComparand( rightItems.Current ) ) )
                return false;
        }

        return true;
    }

    private static bool AreObjectsEqual( in TNode left, in TNode right )
    {
        var count = 0;

        foreach ( var (leftValue, name) in Accessor.EnumerateObject( left ) )
        {
            if ( !Accessor.TryGetProperty( right, name, out var rightValue ) )
                return false;

            if ( !AreEqual( Reader.ReadComparand( leftValue ), Reader.ReadComparand( rightValue ) ) )
                return false;

            count++;
        }

        return count == Accessor.EnumerateObject( right ).Count();
    }
}
