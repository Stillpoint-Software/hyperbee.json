using Hyperbee.Json.Path.Filters.Values;

namespace Hyperbee.Json.Descriptors;

// Optional companion to IValueAccessor. A value accessor that implements it reads a node for a filter
// comparison at full numeric precision. Other accessors are read through IValueAccessor.TryGetValue.

internal interface IComparandReader<TNode>
{
    Comparand<TNode> ReadComparand( in TNode node );

    // True when the node is a string with this text. The string is not created.
    bool EqualsText( in TNode node, string text );
}
