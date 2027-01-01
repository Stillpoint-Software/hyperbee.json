using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Descriptors;
using Hyperbee.Json.Descriptors.Node;
using Hyperbee.Json.Patch;
using Hyperbee.Json.Path;
using Hyperbee.Json.Path.Filters;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;
using Hyperbee.Json.Pointer;
using Hyperbee.Json.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Path.Query;

// Queries over a node type that an application registers, and the functions that it adds. A type descriptor from
// outside of the library is read only through the public interfaces.

[TestClass]
public class JsonPathCustomTypeTests
{
    [ClassInitialize]
    public static void Initialize( TestContext _ ) => JsonTypeDescriptorRegistry.Register( new CustomDescriptor() );

    [TestMethod]
    [DataRow( "$.items[*].name", """["a","b"]""" )]
    [DataRow( "$.items[?@.price < 10].name", """["a"]""" )]
    [DataRow( "$.items[?@.price == 9.5].name", """["a"]""" )] // the accessor returns a float
    [DataRow( "$.items[?@.price == 8.95 || @.price == 19.95].name", """["b"]""" )]
    [DataRow( "$.items[?@.name >= 'b'].name", """["b"]""" )]
    [DataRow( "$.items[?@.name == $.items[0].name].name", """["a"]""" )]
    [DataRow( "$.items[?@.sold == true].name", """["a"]""" )]
    [DataRow( "$.items[?@.sold == null].name", """["b"]""" )]
    [DataRow( "$.items[?@.tags == ['x','y']].name", """["a"]""" )]
    [DataRow( "$.items[?'z' in @.tags].name", """["b"]""" )]
    [DataRow( "$.items[?@.tags[-1] == 'y'].name", """["a"]""" )]
    [DataRow( "$.items[?length(@.tags) == 2 && length(@.name) == 1 && length(@) == 4].name", """["a"]""" )]
    [DataRow( "$.items[?count(@.tags[*]) == 1].name", """["b"]""" )]
    [DataRow( "$.items[?match(@.name, '[ab]')].name", """["a","b"]""" )]
    [DataRow( "$.items[?@.price * 2 == 19].name", """["a"]""" )]
    public void Select_ShouldReadCustomNodes( string query, string expected )
    {
        var root = new CustomNode( JsonNode.Parse(
            """
            {
                "items": [
                    { "name": "a", "price": 9.5, "sold": true, "tags": ["x","y"] },
                    { "name": "b", "price": 19.95, "sold": null, "tags": ["z"] }
                ]
            }
            """ ) );

        var results = new JsonArray( JsonPath<CustomNode>.Select( root, query ).Select( x => x.Value?.DeepClone() ).ToArray() );

        Assert.AreEqual( expected, results.ToJsonString() );
    }

    [TestMethod]
    public void Diff_ShouldReadCustomNodes()
    {
        const string source = """{"id":1,"items":[{"n":1,"v":true},{"n":2,"v":"a/b"},[1,2.5]],"old":null}""";
        const string target = """{"id":1,"items":[{"n":0,"v":"new"},{"n":1,"v":true},{"n":2,"v":"c"},[1,2.5]],"a/b":{}}""";

        var expected = JsonDiff<JsonNode>.Diff( JsonNode.Parse( source ), JsonNode.Parse( target ) ).ToArray();
        var actual = JsonDiff<CustomNode>.Diff( new CustomNode( JsonNode.Parse( source ) ), new CustomNode( JsonNode.Parse( target ) ) ).ToArray();

        Assert.HasCount( 4, expected );
        CollectionAssert.AreEqual( expected.Select( x => (x.Operation, x.Path) ).ToArray(), actual.Select( x => (x.Operation, x.Path) ).ToArray() );
    }

    [TestMethod]
    [DataRow( "$[?isEven(@)]", "[2,4]" )]
    [DataRow( "$[?!isEven(@)]", "[1,3]" )]
    [DataRow( "$[?isEven(@) && @ > 2]", "[4]" )]
    [DataRow( "$[?isEven(@ + 1)]", "[1,3]" )] // an integer stays an integer
    [DataRow( "$[?half(@) == 0.5]", "[1]" )]
    [DataRow( "$[?half(@) < 1.5]", "[1,2]" )]
    [DataRow( "$[?half(@) * 2 == 3]", "[3]" )]
    [DataRow( "$[?tenth(@) == 0.1]", "[1]" )] // a float compares by the number that it stands for
    [DataRow( "$[?describe(@, 'x') == 'Scalar']", "[1,2,3,4]" )]
    [DataRow( "$[?describe('x', @) == 'NodeList']", "[1,2,3,4]" )]
    [DataRow( "$[?describe('x', @ == 1) == 'Scalar']", "[1,2,3,4]" )]
    [DataRow( "$[?describe('x', null) == 'Null']", "[1,2,3,4]" )]
    [DataRow( "$[?describe('x', [1]) == 'NodeList']", "[1,2,3,4]" )]
    [DataRow( "$[?describe('x', @.a) == 'NodeList']", "[1,2,3,4]" )]
    [DataRow( "$[?describe('x', isEven(@)) == 'Scalar']", "[1,2,3,4]" )]
    public void Select_ShouldCallCustomFunctions( string query, string expected )
    {
        var results = new JsonArray( JsonPath<CustomNode>.Select( new CustomNode( JsonNode.Parse( "[1,2,3,4]" ) ), query )
            .Select( x => x.Value.DeepClone() )
            .ToArray() );

        Assert.AreEqual( expected, results.ToJsonString() );
    }

    [TestMethod]
    [DataRow( "$[?half(@)]" )] // must be compared
    [DataRow( "$[?half(@.*) == 1]" )] // expects a singular query
    [DataRow( "$[?half() == 1]" )]
    [DataRow( "$[?half(@, 1) == 1]" )]
    [DataRow( "$[?isEven(@) == true]" )] // must not be compared
    public void Select_ShouldCheckCustomFunctions( string query )
    {
        Assert.ThrowsExactly<NotSupportedException>( () => JsonPath<CustomNode>.Select( new CustomNode( new JsonArray() ), query ) );
    }

    [TestMethod]
    public void Select_ShouldReportExceptionFromCustomFunction()
    {
        var root = new CustomNode( JsonNode.Parse( "[1]" ) );

        var exception = Assert.ThrowsExactly<FilterCompilerException>( () => JsonPath<CustomNode>.Select( root, "$[?fail(@) == 1]" ).ToArray() );
        Assert.IsInstanceOfType<InvalidOperationException>( exception.InnerException );
    }

    [TestMethod]
    [DataRow( "", """{"a":[1,{"0":2}]}""" )]
    [DataRow( "/a/0", "1" )]
    [DataRow( "/a/1/0", "2" )]
    [DataRow( "#/a/1/0", "2" )]
    [DataRow( "/a/2", null )]
    [DataRow( "/a/-1", null )]
    [DataRow( "/a/01", null )]
    [DataRow( "/a/0/b", null )]
    [DataRow( "/b", null )]
    [DataRow( "/~2", null )]
    public void Pointer_ShouldReadCustomNodes( string pointer, string expected )
    {
        var root = new CustomNode( JsonNode.Parse( """{"a":[1,{"0":2}]}""" ) );

        Assert.AreEqual( expected != null, JsonPointer<CustomNode>.TryGetFromPointer( root, pointer, out var value ) );
        Assert.AreEqual( expected, value?.Value.ToJsonString() );

        if ( JsonPointer.TryParse( pointer, out var parsed ) )
            Assert.AreEqual( expected, JsonPointer<CustomNode>.FromPointer( root, parsed )?.Value.ToJsonString() );
    }

    // A node type that wraps a JsonNode

    private sealed record CustomNode( JsonNode Value );

    private sealed class CustomDescriptor : ITypeDescriptor<CustomNode>
    {
        public IValueAccessor<CustomNode> ValueAccessor { get; } = new CustomAccessor();
        public INodeActions<CustomNode> NodeActions { get; } = new CustomActions();
        public FunctionRegistry Functions { get; } = new();

        public CustomDescriptor()
        {
            Functions.Register( "count", () => new CountNodeFunctionForCustom() );
            Functions.Register( "length", () => new Hyperbee.Json.Descriptors.Node.Functions.LengthNodeFunction() );
            Functions.Register( "match", () => new Hyperbee.Json.Descriptors.Node.Functions.MatchNodeFunction() );
            Functions.Register( "isEven", () => new CustomFunction( nameof( CustomFunction.IsEven ), CompareConstraint.MustNotCompare ) );
            Functions.Register( "half", () => new CustomFunction( nameof( CustomFunction.Half ), CompareConstraint.MustCompare | CompareConstraint.ExpectNormalized ) );
            Functions.Register( "tenth", () => new CustomFunction( nameof( CustomFunction.Tenth ), CompareConstraint.MustCompare ) );
            Functions.Register( "describe", () => new CustomFunction( nameof( CustomFunction.Describe ), CompareConstraint.MustCompare ) );
            Functions.Register( "fail", () => new CustomFunction( nameof( CustomFunction.Fail ), CompareConstraint.MustCompare ) );
        }
    }

    private sealed class CountNodeFunctionForCustom() : ExtensionFunction( GetMethod<CountNodeFunctionForCustom>( nameof( Count ) ), CompareConstraint.MustCompare )
    {
        private static ScalarValue<int> Count( IValueType argument ) => ((NodeList<CustomNode>) argument).Count();
    }

    private sealed class CustomFunction( string method, CompareConstraint constraint ) : ExtensionFunction( GetMethod<CustomFunction>( method ), constraint )
    {
        public static ScalarValue<bool> IsEven( IValueType argument ) => GetInteger( argument ) % 2 == 0;
        public static ScalarValue<float> Half( IValueType argument ) => GetInteger( argument ) / 2F;
        public static ScalarValue<float> Tenth( IValueType argument ) => GetInteger( argument ) / 10F;
        public static ScalarValue<string> Describe( IValueType _, IValueType argument ) => argument.ValueKind.ToString();
        public static IValueType Fail( IValueType _ ) => throw new InvalidOperationException( "fail" );

        private static int GetInteger( IValueType argument )
        {
            return argument switch
            {
                ScalarValue<int> scalar => scalar.Value,
                NodeList<CustomNode> nodes => nodes.Single().Value.GetValue<int>(),
                _ => throw new InvalidOperationException()
            };
        }
    }

    private sealed class CustomAccessor : IValueAccessor<CustomNode>
    {
        private static readonly IValueAccessor<JsonNode> Inner = new NodeTypeDescriptor().ValueAccessor;

        public NodeKind GetNodeKind( in CustomNode value ) => Inner.GetNodeKind( value.Value );

        public IEnumerable<(CustomNode, string)> EnumerateObject( in CustomNode value, bool excludeValues = false ) =>
            Inner.EnumerateObject( value.Value, excludeValues ).Select( x => (new CustomNode( x.Item1 ), x.Item2) );

        public IEnumerable<CustomNode> EnumerateArray( in CustomNode value, bool excludeValues = false ) =>
            Inner.EnumerateArray( value.Value, excludeValues ).Select( x => new CustomNode( x ) );

        public int GetArrayLength( in CustomNode value ) => Inner.GetArrayLength( value.Value );
        public CustomNode IndexAt( in CustomNode value, int index ) => new( Inner.IndexAt( value.Value, index ) );

        public bool TryGetIndexAt( in CustomNode value, int index, out CustomNode item )
        {
            var found = Inner.TryGetIndexAt( value.Value, index, out var node );
            item = new CustomNode( node );
            return found;
        }

        public bool TryGetProperty( in CustomNode value, string propertyName, out CustomNode propertyValue )
        {
            var found = Inner.TryGetProperty( value.Value, propertyName, out var node );
            propertyValue = new CustomNode( node );
            return found;
        }

        public bool TryGetValue( CustomNode node, out IConvertible value ) => Inner.TryGetValue( node.Value, out value );
    }

    private sealed class CustomActions : INodeActions<CustomNode>
    {
        private static readonly INodeActions<JsonNode> Inner = new NodeTypeDescriptor().NodeActions;

        public bool TryParse( ref Utf8JsonReader reader, out CustomNode value )
        {
            var parsed = Inner.TryParse( ref reader, out var node );
            value = new CustomNode( node );
            return parsed;
        }

        public bool TryGetFromPointer( in CustomNode node, JsonSegment segment, out CustomNode value )
        {
            var found = Inner.TryGetFromPointer( node.Value, segment, out var result );
            value = new CustomNode( result );
            return found;
        }

        public bool DeepEquals( CustomNode left, CustomNode right ) => Inner.DeepEquals( left.Value, right.Value );

        public IEnumerable<(CustomNode Value, string Key)> GetChildrenWithName( in CustomNode value, ChildEnumerationOptions options ) =>
            Inner.GetChildrenWithName( value.Value, options ).Select( x => (new CustomNode( x.Value ), x.Key) );

        public IEnumerable<CustomNode> GetChildren( CustomNode value, ChildEnumerationOptions options ) =>
            Inner.GetChildren( value.Value, options ).Select( x => new CustomNode( x ) );
    }
}
