// ReSharper disable FieldCanBeMadeReadOnly.Local

using System.Buffers;
using System.ComponentModel;

namespace Hyperbee.Json.Patch;

/// <summary>
/// A table of numbers on the stack, or on a pooled array when it is large.
/// </summary>
[Obsolete( "JsonDiff no longer uses this type." )]
[EditorBrowsable( EditorBrowsableState.Never )]
public ref struct Matrix
{
    // dispose will reset values, so don't use readonly
    private Span<byte> _stackAllocated;
    private int[] _pooledArray;
    private int _rows;
    private int _cols;

    /// <summary>Creates a table on a buffer of bytes, for at most 64 values that are each at most 255.</summary>
    /// <param name="arrayBuffer">The buffer, with one byte for each value.</param>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    public Matrix( Span<byte> arrayBuffer, int rows, int columns )
    {
        var totalElements = rows * columns;

        if ( totalElements > 64 )
            throw new ArgumentException( $"{nameof( rows )}.Length + {nameof( columns )}.Length exceeds the stack allocation limit of 64." );

        if ( arrayBuffer.Length != totalElements )
            throw new ArgumentException( $"Length of {nameof( columns )} does not match the {nameof( rows )}.Length + {nameof( columns )}.Length." );

        _stackAllocated = arrayBuffer;
        _pooledArray = null;

        _rows = rows;
        _cols = columns;
    }

    /// <summary>Creates a table on a pooled array, which <see cref="Dispose"/> returns.</summary>
    /// <param name="rows">The number of rows.</param>
    /// <param name="columns">The number of columns.</param>
    public Matrix( int rows, int columns )
    {
        _rows = rows;
        _cols = columns;

        _stackAllocated = [];
        _pooledArray = ArrayPool<int>.Shared.Rent( rows * columns );
    }

    /// <summary>Gets or sets one value.</summary>
    /// <param name="row">The row, from zero.</param>
    /// <param name="column">The column, from zero.</param>
    public int this[int row, int column]
    {
        readonly get
        {
            ThrowIfArgumentOutOfBounds( row, column );

            return _pooledArray != null
                ? _pooledArray[row * _cols + column]
                : _stackAllocated[row * _cols + column];
        }
        set
        {
            ThrowIfArgumentOutOfBounds( row, column );

            switch ( _pooledArray )
            {
                case null:
                    _stackAllocated[row * _cols + column] = (byte) value;
                    break;
                default:
                    _pooledArray[row * _cols + column] = value;
                    break;
            }
        }
    }

    private readonly void ThrowIfArgumentOutOfBounds( int row, int column )
    {
        if ( row < 0 || row >= _rows )
            throw new ArgumentOutOfRangeException( nameof( row ), $"Index {nameof( row )} is out of bounds." );

        if ( column < 0 || column >= _cols )
            throw new ArgumentOutOfRangeException( nameof( column ), $"Index {nameof( column )} is out of bounds." );
    }

    /// <summary>Returns the pooled array. Don't use the table afterwards.</summary>
    public void Dispose()
    {
        var pooledArray = _pooledArray;
        this = default; // for safety, to avoid using pooled array if this instance is erroneously appended to again

        if ( pooledArray != null )
            ArrayPool<int>.Shared.Return( pooledArray );
    }
}
