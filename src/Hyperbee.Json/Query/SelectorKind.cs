namespace Hyperbee.Json.Query;

/// <summary>The kind of a JSONPath selector.</summary>
[Flags]
public enum SelectorKind
{
    /// <summary>No selector.</summary>
    Undefined = 0x0,

    // subtype
    /// <summary>A flag for the selectors that select at most one node.</summary>
    Singular = 0x1,
    /// <summary>A flag for the selectors that can select many nodes.</summary>
    Group = 0x2,

    // selectors
    /// <summary>The root <c>$</c>, or the current node <c>@</c>.</summary>
    Root = 0x8 | Singular,
    /// <summary>A member name, such as <c>['title']</c>.</summary>
    Name = 0x10 | Singular,
    /// <summary>An array index, such as <c>[0]</c> or <c>[-1]</c>.</summary>
    Index = 0x20 | Singular,
    /// <summary>An array slice, such as <c>[1:5:2]</c>.</summary>
    Slice = 0x40 | Group,
    /// <summary>A filter, such as <c>[?@.price &lt; 10]</c>.</summary>
    Filter = 0x80 | Group,
    /// <summary>Every child, <c>[*]</c>.</summary>
    Wildcard = 0x100 | Group,
    /// <summary>The node and everything below it, <c>..</c>.</summary>
    Descendant = 0x200 | Group
}
