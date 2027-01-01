using System.Diagnostics;

namespace Hyperbee.Json.Path.Filters.Values;

/// <summary>A string, a number or a boolean in a filter.</summary>
/// <typeparam name="TType">The type of the value: string, bool, int or float.</typeparam>
[DebuggerDisplay( "{ValueKind}, Value = {Value}" )]
public readonly struct ScalarValue<TType> : IValueType where TType : IConvertible
{
    /// <inheritdoc/>
    public ValueKind ValueKind { get; }

    /// <summary>The value.</summary>
    public TType Value { get; }

    // A float literal in a filter also keeps the number as it was written, as a long or a double. Extension
    // functions still receive the float, and comparisons use the literal.
    internal IConvertible Literal { get; }

    /// <summary>Creates the value.</summary>
    /// <param name="value">The value.</param>
    public ScalarValue( TType value )
    {
        ValueKind = ValueKind.Scalar;
        Value = value;
        Literal = null;
    }

    internal ScalarValue( TType value, IConvertible literal )
    {
        ValueKind = ValueKind.Scalar;
        Value = value;
        Literal = literal;
    }

    private ScalarValue( Nothing _ )
    {
        ValueKind = ValueKind.Nothing;
        Value = default;
        Literal = null;
    }

    private ScalarValue( Null _ )
    {
        ValueKind = ValueKind.Null;
        Value = default;
        Literal = null;
    }

    /// <summary>Converts a boolean.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator ScalarValue<TType>( bool value ) => new( (TType) (IConvertible) value );
    /// <summary>Converts a string.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator ScalarValue<TType>( string value ) => new( (TType) (IConvertible) value );
    /// <summary>Converts an integer.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator ScalarValue<TType>( int value ) => new( (TType) (IConvertible) value );
    /// <summary>Converts a number.</summary>
    /// <param name="value">The value.</param>
    public static implicit operator ScalarValue<TType>( float value ) => new( (TType) (IConvertible) value );

    /// <summary>Converts the absence of a value.</summary>
    /// <param name="nothing">The value.</param>
    public static implicit operator ScalarValue<TType>( Nothing nothing ) => new( nothing );
    /// <summary>Converts a JSON null.</summary>
    /// <param name="nul">The value.</param>
    public static implicit operator ScalarValue<TType>( Null nul ) => new( nul );
}


/// <summary>Creates the values that filter functions return.</summary>
public static class Scalar
{
    /// <summary>Creates a scalar value.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The scalar value.</returns>
    public static ScalarValue<T> Value<T>( T value ) where T : IConvertible => new( value );

    /// <summary>The value true.</summary>
    public static ScalarValue<bool> True { get; } = new( true );
    /// <summary>The value false.</summary>
    public static ScalarValue<bool> False { get; } = new( false );

    /// <summary>The JSON value <c>null</c>.</summary>
    public static Null Null { get; } = new();
    /// <summary>The absence of a value.</summary>
    public static Nothing Nothing { get; } = new();
}
