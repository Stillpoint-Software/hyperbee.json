using System.Diagnostics;
using System.Globalization;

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

// The value of a filter operand. It stays on the stack, so that testing an item doesn't allocate.
//
// An integer is held as a long, so that large ids do not collapse in to each other. A string from a document
// keeps its node, and is decoded only when an operation needs the text.

[DebuggerDisplay( "{Kind}, Number = {Number}, Text = {Text}" )]
internal readonly struct Comparand<TNode>
{
    private readonly long _bits; // a boolean, an integer, or the bits of a double

    public ComparandKind Kind { get; }
    public string Text { get; } // null when the string is still in the node
    public TNode Node { get; }

    private Comparand( ComparandKind kind, long bits = 0, string text = null, TNode node = default )
    {
        Kind = kind;
        _bits = bits;
        Text = text;
        Node = node;
    }

    public static Comparand<TNode> Nothing => default;
    public static Comparand<TNode> Null => new( ComparandKind.Null );
    public static Comparand<TNode> FromBoolean( bool value ) => new( ComparandKind.Boolean, value ? 1 : 0 );
    public static Comparand<TNode> FromInteger( long value ) => new( ComparandKind.Integer, value );
    public static Comparand<TNode> FromDouble( double value ) => new( ComparandKind.Number, BitConverter.DoubleToInt64Bits( value ) );
    public static Comparand<TNode> FromString( string value ) => value == null ? Null : new Comparand<TNode>( ComparandKind.String, text: value );
    public static Comparand<TNode> FromStringNode( in TNode node ) => new( ComparandKind.String, node: node );
    public static Comparand<TNode> FromNode( in TNode node ) => new( ComparandKind.Node, node: node );

    // 19.95F is the number 19.95, and not the 19.950000762939453 that a cast gives

    public static Comparand<TNode> FromSingle( float value ) =>
        FromDouble( double.Parse( value.ToString( "R", CultureInfo.InvariantCulture ), CultureInfo.InvariantCulture ) );

    public bool Boolean => _bits != 0;
    public long Integer => _bits;
    public double Number => Kind == ComparandKind.Integer ? _bits : BitConverter.Int64BitsToDouble( _bits );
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
}
