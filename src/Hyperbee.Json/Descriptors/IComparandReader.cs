using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors;

// Optional companion to IValueAccessor. A value accessor that implements it reads a node for a filter at full
// numeric precision, and compares a string without decoding it. Other accessors are read through
// IValueAccessor.TryGetValue.

internal interface IComparandReader<TNode>
{
    Comparand<TNode> ReadComparand( in TNode node );
    string GetText( in TNode node );
    bool TextEquals( in TNode node, string text );
}

internal static class ComparandReader<TNode>
{
    public static readonly IComparandReader<TNode> Instance = Create( JsonTypeDescriptorRegistry.GetDescriptor<TNode>().ValueAccessor );

    private static IComparandReader<TNode> Create( IValueAccessor<TNode> accessor ) =>
        accessor as IComparandReader<TNode> ?? new ValueAccessorReader( accessor );

    private sealed class ValueAccessorReader( IValueAccessor<TNode> accessor ) : IComparandReader<TNode>
    {
        public Comparand<TNode> ReadComparand( in TNode node )
        {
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

        public string GetText( in TNode node ) =>
            accessor.TryGetValue( node, out var value ) && value is string text ? text : null;

        public bool TextEquals( in TNode node, string text ) => GetText( node ) == text;
    }
}
