using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Core;
using Hyperbee.Json.Descriptors;

namespace Hyperbee.Json.Patch.Diff;

/// <summary>
/// A node in a struct, because the JIT shares the code of a generic type between all classes.
/// </summary>
internal readonly record struct NodeRef( JsonNode Node );

internal readonly record struct NodeProperty( string Name, JsonNode Value );

internal readonly struct NodeDiffReader : IDiffReader<NodeRef, NodeProperty>
{
    public NodeKind GetKind( NodeRef node ) => node.Node switch
    {
        JsonObject => NodeKind.Object,
        JsonArray => NodeKind.Array,
        _ => NodeKind.Value
    };

    public bool DeepEquals( NodeRef left, NodeRef right ) => AreEqual( left.Node, right.Node );

    private static bool AreEqual( JsonNode left, JsonNode right )
    {
#if !NETSTANDARD
        // The same answer as JsonNode.DeepEquals, which looks up each property by name. Most objects that are equal
        // have their names in the same order.

        switch ( left )
        {
            case JsonValue leftValue when right is JsonValue rightValue && leftValue.TryGetValue( out JsonElement leftElement ) && rightValue.TryGetValue( out JsonElement rightElement ):
                return ElementDiffReader.AreEqual( leftElement, rightElement );

            case JsonArray leftArray when right is JsonArray rightArray:
                {
                    if ( leftArray.Count != rightArray.Count )
                        return false;

                    RuntimeHelpers.EnsureSufficientExecutionStack();

                    for ( var index = 0; index < leftArray.Count; index++ )
                    {
                        if ( !AreEqual( leftArray[index], rightArray[index] ) )
                            return false;
                    }

                    return true;
                }

            case JsonObject leftObject when right is JsonObject rightObject:
                {
                    if ( leftObject.Count != rightObject.Count )
                        return false;

                    RuntimeHelpers.EnsureSufficientExecutionStack();

                    for ( var index = 0; index < leftObject.Count; index++ )
                    {
                        var (leftName, leftChild) = leftObject.GetAt( index );
                        var (rightName, rightChild) = rightObject.GetAt( index );

                        if ( leftName != rightName && !rightObject.TryGetPropertyValue( leftName, out rightChild ) )
                            return false;

                        if ( !AreEqual( leftChild, rightChild ) )
                            return false;
                    }

                    return true;
                }
        }
#endif
        return JsonNodeEquality.DeepEquals( left, right );
    }

    public void AddItems( NodeRef node, ref PooledBuffer<NodeRef> items )
    {
        var array = (JsonArray) node.Node;
        var span = items.AddSpan( array.Count );

        for ( var index = 0; index < span.Length; index++ )
            span[index] = new NodeRef( array[index] );
    }

    public void AddProperties( NodeRef node, ref PooledBuffer<NodeProperty> properties )
    {
        var source = (JsonObject) node.Node;

#if NETSTANDARD
        foreach ( var (name, value) in source )
            properties.Add( new NodeProperty( name, value ) );
#else
        // the enumerator of a JsonObject is allocated

        var span = properties.AddSpan( source.Count );

        for ( var index = 0; index < span.Length; index++ )
        {
            var (name, value) = source.GetAt( index );
            span[index] = new NodeProperty( name, value );
        }
#endif
    }

    public object GetObject( NodeRef node ) => node.Node;

    public NodeRef GetValue( in NodeProperty property ) => new( property.Value );

    public string GetName( in NodeProperty property ) => property.Name;

    public bool NameEquals( in NodeProperty left, in NodeProperty right ) =>
        left.Name == right.Name;

    public void AppendName( in NodeProperty property, ref PooledBuffer<char> path ) =>
        property.Name.AsSpan().CopyTo( path.AddSpan( property.Name.Length ) );

    public Digest GetNameDigest( in NodeProperty property ) =>
        new( DigestHash.FromName( property.Name ), property.Name.Length + 4 );

    public Digest GetValueDigest( NodeRef node )
    {
        if ( node.Node is not JsonValue value )
            return new Digest( DigestHash.Null, 4 );

        // a parsed value is backed by an element

        return value.TryGetValue( out JsonElement element )
            ? ElementDiffReader.Read( element )
            : GetCreatedDigest( value );
    }

    private static Digest GetCreatedDigest( JsonValue value )
    {
        // a value that was created in code only converts to its own type

        switch ( value.GetValueKind() )
        {
            case JsonValueKind.String when value.TryGetValue( out string text ):
                return new Digest( DigestHash.FromText( text ), text.Length + 2 );

            case JsonValueKind.True:
                return new Digest( DigestHash.True, 4 );

            case JsonValueKind.False:
                return new Digest( DigestHash.False, 5 );

            case JsonValueKind.Number when value.TryGetValue( out int integer ):
                return DigestHash.ReadNumber( integer );

            case JsonValueKind.Number when value.TryGetValue( out long longInteger ):
                return DigestHash.ReadNumber( longInteger );

            case JsonValueKind.Number when value.TryGetValue( out double number ):
                return DigestHash.ReadNumber( number );
        }

        return GetWrittenDigest( value );
    }

    private static Digest GetWrittenDigest( JsonValue value )
    {
        // decimal, DateTime, Guid, and so on: read the value as it is written

        using var document = JsonDocument.Parse( value.ToJsonString() );
        return ElementDiffReader.Read( document.RootElement );
    }
}
