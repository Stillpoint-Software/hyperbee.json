using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Path;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Pointer;

/// <summary>
/// Finds the value of a JSONPath query that can only match one.
/// </summary>
public static class SegmentPointer<TNode>
{
    private static readonly ITypeDescriptor<TNode> Descriptor = JsonTypeDescriptorRegistry.GetDescriptor<TNode>();

    internal static bool TryGetFromPointer( TNode root, JsonSegment segment, out TNode value )
    {
        if ( !segment.IsNormalized )
            throw new NotSupportedException( "Unsupported pointer query format." );

        if ( !segment.IsFinal && segment.Selectors[0].SelectorKind == SelectorKind.Root )
            segment = segment.Next; // skip the root segment

        var accessor = Descriptor.ValueAccessor;

        var current = root;

        while ( !segment.IsFinal )
        {
            var (selectorValue, selectorKind) = segment.Selectors[0];

            switch ( selectorKind )
            {
                case SelectorKind.Name:
                    {
                        if ( accessor.GetNodeKind( current ) != NodeKind.Object )
                            goto NotFound;

                        if ( !accessor.TryGetProperty( current, selectorValue, out current ) )
                            goto NotFound;
                        break;
                    }

                case SelectorKind.Index:
                    {
                        if ( accessor.GetNodeKind( current ) != NodeKind.Array )
                            goto NotFound;

                        var length = accessor.GetArrayLength( current );

                        var index = IndexHelper.ParseIndex( selectorValue );

                        if ( index < 0 )
                            index = length + index;

                        if ( index < 0 || index >= length ) // out of bounds
                            goto NotFound;

                        current = accessor.IndexAt( current, index );
                        break;
                    }

                default:
                    throw new NotSupportedException( $"Unsupported {nameof( SelectorKind )}." );
            }

            segment = segment.Next;
        }

        value = current;
        return true;

NotFound:
        value = default;
        return false;
    }
}
