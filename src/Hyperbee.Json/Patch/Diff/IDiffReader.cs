using Hyperbee.Json.Descriptors;

namespace Hyperbee.Json.Patch.Diff;

/// <summary>
/// What the differ reads from a node. The readers, nodes, and properties of the
/// known types are all structs, so that the JIT compiles the differ for each of them and can inline the calls.
/// </summary>
internal interface IDiffReader<TNode, TProperty>
{
    NodeKind GetKind( TNode node );

    bool DeepEquals( TNode left, TNode right );

    void AddItems( TNode node, ref PooledBuffer<TNode> items );

    void AddProperties( TNode node, ref PooledBuffer<TProperty> properties );

    /// <summary>
    /// The node as the value of an operation.
    /// </summary>
    object GetObject( TNode node );

    TNode GetValue( in TProperty property );

    string GetName( in TProperty property );

    bool NameEquals( in TProperty left, in TProperty right );

    void AppendName( in TProperty property, ref PooledBuffer<char> path );

    Digest GetNameDigest( in TProperty property );

    /// <summary>
    /// The digest of a node that is not an object or an array.
    /// </summary>
    Digest GetValueDigest( TNode node );
}
