using System.Diagnostics;

namespace Hyperbee.Json.Path.Filters.Values;

internal enum ComparandKind : byte
{
    Nothing, // no value: a missing member, or a function result with no value
    Null,
    Boolean,
    Integer,
    Number,
    String,
    Node     // an object or an array
}

// The relation between two comparands. Unordered means that neither is less than the other, and that
// they are not equal: the values have different types, or a type that has no order.
//
// https://www.rfc-editor.org/rfc/rfc9535.html#section-2.3.5.2.2

internal enum Relation : byte
{
    Unordered,
    Equal,
    Less,
    Greater
}

// One side of a filter comparison, unwrapped from its IValueType or read from a node.
//
// Numbers keep the precision that they were written with. An integer is held as a long, so that large ids do
// not collapse in to each other. A number that came from a float is compared as a float.

[DebuggerDisplay( "{Kind}, Integer = {Integer}, Number = {Number}, Text = {Text}" )]
internal readonly struct Comparand<TNode>
{
    private const double Tolerance = 1e-6; // Define a tolerance for floating-point comparisons

    public ComparandKind Kind { get; }
    public bool IsSingle { get; }
    public long Integer { get; }
    public double Number { get; }
    public string Text { get; }
    public TNode Node { get; }

    private Comparand( ComparandKind kind, long integer = 0, double number = 0, bool isSingle = false, string text = null, TNode node = default )
    {
        Kind = kind;
        Integer = integer;
        Number = number;
        IsSingle = isSingle;
        Text = text;
        Node = node;
    }

    public static Comparand<TNode> Nothing => default;
    public static Comparand<TNode> Null => new( ComparandKind.Null );
    public static Comparand<TNode> FromBoolean( bool value ) => new( ComparandKind.Boolean, integer: value ? 1 : 0 );
    public static Comparand<TNode> FromInteger( long value ) => new( ComparandKind.Integer, integer: value, number: value );
    public static Comparand<TNode> FromDouble( double value ) => new( ComparandKind.Number, number: value );
    public static Comparand<TNode> FromSingle( float value ) => new( ComparandKind.Number, number: value, isSingle: true );
    public static Comparand<TNode> FromString( string value ) => value == null ? Null : new Comparand<TNode>( ComparandKind.String, text: value );
    public static Comparand<TNode> FromNode( in TNode node ) => new( ComparandKind.Node, node: node );

    public bool IsNumeric => Kind is ComparandKind.Integer or ComparandKind.Number;

    // Extension functions receive numbers as an int or a float. The float also carries the full number.

    public IValueType ToNumericScalar()
    {
        return Kind switch
        {
            ComparandKind.Integer when Integer is >= int.MinValue and <= int.MaxValue => new ScalarValue<int>( (int) Integer ),
            ComparandKind.Integer => new ScalarValue<float>( Integer, Integer ),
            ComparandKind.Number => new ScalarValue<float>( (float) Number, Number ),
            _ => Scalar.Nothing
        };
    }

    public static Relation CompareNumbers( in Comparand<TNode> left, in Comparand<TNode> right )
    {
        if ( left.Kind == ComparandKind.Integer && right.Kind == ComparandKind.Integer )
            return ToRelation( left.Integer.CompareTo( right.Integer ) );

        var (leftNumber, rightNumber) = (left.Number, right.Number);

        if ( left.IsSingle || right.IsSingle )
            (leftNumber, rightNumber) = ((float) leftNumber, (float) rightNumber);

        return Math.Abs( leftNumber - rightNumber ) < Tolerance
            ? Relation.Equal
            : ToRelation( leftNumber.CompareTo( rightNumber ) );
    }

    public static Relation ToRelation( int compare )
    {
        return compare switch
        {
            0 => Relation.Equal,
            < 0 => Relation.Less,
            _ => Relation.Greater
        };
    }
}
