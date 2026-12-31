using Hyperbee.Json.Path;
using Hyperbee.Json.Query;

namespace Hyperbee.Json.Descriptors;

// Optional companion to INodeActions. Node actions that implement it put the children of a node straight on
// the stack of the path engine, without a list in between. Other node actions are read through
// INodeActions.GetChildrenWithName.
//
// The children go on the stack in reverse, so that they come off in document order. The parent and the key
// are only set when `keys` is true, because a key can be a new string for every child.

internal interface IChildReader<TNode>
{
    void PushChildren( ref NodeStack<TNode> stack, in TNode value, JsonSegment segment, NodeFlags flags, bool complexTypesOnly, bool keys );

    // Pushes `count` items, from the item at `start`. A negative step goes back through the array.
    void PushItems( ref NodeStack<TNode> stack, in TNode value, JsonSegment segment, int start, int step, int count, bool keys );
}
