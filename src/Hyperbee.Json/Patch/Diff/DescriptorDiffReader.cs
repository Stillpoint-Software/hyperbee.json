using System.Globalization;
using Hyperbee.Json.Descriptors;

namespace Hyperbee.Json.Patch.Diff;

/// <summary>
/// Reads a node type that an application registered with <see cref="JsonTypeDescriptorRegistry"/>.
/// </summary>
internal readonly struct DescriptorDiffReader<TNode>( ITypeDescriptor<TNode> descriptor ) : IDiffReader<TNode, (TNode Value, string Name)>
{
    public NodeKind GetKind( TNode node ) => descriptor.ValueAccessor.GetNodeKind( node );

    public bool DeepEquals( TNode left, TNode right ) => descriptor.NodeActions.DeepEquals( left, right );

    public void AddItems( TNode node, ref PooledBuffer<TNode> items )
    {
        foreach ( var item in descriptor.ValueAccessor.EnumerateArray( node ) )
            items.Add( item );
    }

    public void AddProperties( TNode node, ref PooledBuffer<(TNode Value, string Name)> properties )
    {
        foreach ( var property in descriptor.ValueAccessor.EnumerateObject( node ) )
            properties.Add( property );
    }

    public object GetObject( TNode node ) => node;

    public TNode GetValue( in (TNode Value, string Name) property ) => property.Value;

    public string GetName( in (TNode Value, string Name) property ) => property.Name;

    public bool NameEquals( in (TNode Value, string Name) left, in (TNode Value, string Name) right ) => left.Name == right.Name;

    public void AppendName( in (TNode Value, string Name) property, ref PooledBuffer<char> path ) =>
        property.Name.AsSpan().CopyTo( path.AddSpan( property.Name.Length ) );

    public Digest GetNameDigest( in (TNode Value, string Name) property ) =>
        new( DigestHash.FromName( property.Name ), property.Name.Length + 4 );

    public Digest GetValueDigest( TNode node )
    {
        if ( !descriptor.ValueAccessor.TryGetValue( node, out var value ) || value == null )
            return new Digest( DigestHash.Null, 4 );

        var text = value.ToString( CultureInfo.InvariantCulture );
        return new Digest( DigestHash.FromText( text ), text.Length );
    }
}
