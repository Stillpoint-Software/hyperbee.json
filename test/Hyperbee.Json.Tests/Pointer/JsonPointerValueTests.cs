using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using Hyperbee.Json.Pointer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Pointer;

[TestClass]
public class JsonPointerValueTests
{
    [TestMethod]
    [DataRow( "", new string[0] )]
    [DataRow( "#", new string[0] )]
    [DataRow( "/", new[] { "" } )]
    [DataRow( "//", new[] { "", "" } )]
    [DataRow( "/a/0/b", new[] { "a", "0", "b" } )]
    [DataRow( "/a~1b/m~0n/~01", new[] { "a/b", "m~n", "~1" } )]
    [DataRow( "#/a%20b/c%25d", new[] { "a b", "c%d" } )]
    public void Should_parse_segments( string pointer, string[] expected )
    {
        CollectionAssert.AreEqual( expected, JsonPointer.Parse( pointer ).Segments.ToArray() );
        CollectionAssert.AreEqual( expected, JsonPointer.Parse( pointer.AsSpan() ).Segments.ToArray() );
    }

    [TestMethod]
    [DataRow( "", "" )]
    [DataRow( "#", "" )]
    [DataRow( "/", "/" )]
    [DataRow( "#/", "/" )]
    [DataRow( "/a~1b/m~0n", "/a~1b/m~0n" )]
    [DataRow( "#/a%20b/c%25d/%C3%A9", "/a b/c%d/é" )]
    public void Should_format_as_text( string pointer, string expected )
    {
        Assert.AreEqual( expected, JsonPointer.Parse( pointer ).ToString() );
        Assert.AreEqual( expected, JsonPointer.Parse( pointer.AsSpan() ).ToString() );
    }

    [TestMethod]
    [DataRow( "", "#" )]
    [DataRow( "/", "#/" )]
    [DataRow( "/foo/0", "#/foo/0" )]
    [DataRow( "/a~1b", "#/a~1b" )]
    [DataRow( "/c%d", "#/c%25d" )]
    [DataRow( "/e^f", "#/e%5Ef" )]
    [DataRow( "/g|h", "#/g%7Ch" )]
    [DataRow( "/i\\j", "#/i%5Cj" )]
    [DataRow( "/k\"l", "#/k%22l" )]
    [DataRow( "/ ", "#/%20" )]
    [DataRow( "/m~0n", "#/m~0n" )]
    [DataRow( "/é/😀", "#/%C3%A9/%F0%9F%98%80" )]
    [DataRow( "/a#b?c", "#/a%23b?c" )]
    public void Should_format_as_a_fragment( string pointer, string expected )
    {
        var parsed = JsonPointer.Parse( pointer );

        Assert.AreEqual( expected, parsed.ToFragment() );
        Assert.AreEqual( parsed, JsonPointer.Parse( expected ) );
    }

    [TestMethod]
    public void Should_append_segments()
    {
        var pointer = JsonPointer.Root.Append( "a/b" ).Append( 0 ).Append( "m~n" ).Append( 100 ).Append( "" );

        Assert.AreEqual( "/a~1b/0/m~0n/100/", pointer.ToString() );
        Assert.AreEqual( "", JsonPointer.Root.ToString() );

        Assert.ThrowsExactly<ArgumentNullException>( () => pointer.Append( null ) );
        Assert.ThrowsExactly<ArgumentException>( () => pointer.Append( "\uD83D" ) );
        Assert.ThrowsExactly<ArgumentOutOfRangeException>( () => pointer.Append( -1 ) );
    }

    [TestMethod]
    [DataRow( "", "", "" )]
    [DataRow( "/a", "", "/a" )]
    [DataRow( "", "/a", "/a" )]
    [DataRow( "/a", "/b/c", "/a/b/c" )]
    [DataRow( "/a~1b", "/~0", "/a~1b/~0" )]
    public void Should_combine( string first, string second, string expected )
    {
        Assert.AreEqual( expected, JsonPointer.Parse( first ).Combine( JsonPointer.Parse( second ) ).ToString() );
    }

    [TestMethod]
    public void Should_return_the_parent()
    {
        var pointer = JsonPointer.Parse( "/a~1b/c/0" );
        var parent = pointer.Parent;

        Assert.AreEqual( "/a~1b/c", parent.ToString() );
        Assert.AreEqual( "/a~1b", parent.Parent.ToString() );
        Assert.AreSame( JsonPointer.Root, parent.Parent.Parent );
        Assert.IsNull( JsonPointer.Root.Parent );

        // the parent shares its segments, and must not change them, or see the ones that follow

        Assert.AreEqual( "/a~1b/c/x", parent.Append( "x" ).ToString() );
        Assert.AreEqual( "/a~1b/c/0", pointer.ToString() );
        Assert.AreEqual( JsonPointer.Parse( "/a~1b/c" ), parent );
        Assert.AreEqual( JsonPointer.Parse( "/a~1b/c" ).GetHashCode(), parent.GetHashCode() );

        var node = JsonNode.Parse( """{"a/b":{"c":[1]}}""" );
        Assert.IsTrue( parent.TryGetValue( node, out var value ) );
        Assert.AreEqual( "[1]", value.ToJsonString() );

        using var document = System.Text.Json.JsonDocument.Parse( node.ToJsonString() );
        Assert.IsTrue( parent.TryGetValue( document.RootElement, out var element ) );
        Assert.AreEqual( "[1]", element.GetRawText() );
    }

    [TestMethod]
    [DataRow( "", "", true )]
    [DataRow( "/a", "", true )]
    [DataRow( "/a", "/a", true )]
    [DataRow( "/a/b", "/a", true )]
    [DataRow( "/ab", "/a", false )]
    [DataRow( "/a", "/a/b", false )]
    [DataRow( "", "/", false )]
    public void Should_compare_the_start( string pointer, string start, bool expected )
    {
        Assert.AreEqual( expected, JsonPointer.Parse( pointer ).StartsWith( JsonPointer.Parse( start ) ) );
    }

    [TestMethod]
    public void Should_compare_by_value()
    {
        var left = JsonPointer.Parse( "/a b/0" );
        var right = JsonPointer.Parse( "#/a%20b/0" );
        var other = JsonPointer.Parse( "/a b/1" );

        Assert.IsTrue( left == right );
        Assert.IsFalse( left != right );
        Assert.IsTrue( left.Equals( (object) right ) );
        Assert.AreEqual( left.GetHashCode(), right.GetHashCode() );

        Assert.IsTrue( left != other );
        Assert.IsFalse( left.Equals( null ) );
        Assert.IsFalse( left.Equals( "/a b/0" ) );
        Assert.IsFalse( left == null );
        Assert.IsTrue( (JsonPointer) null == null );

        Assert.AreEqual( 2, new HashSet<JsonPointer> { left, right, other }.Count );
    }

    [TestMethod]
    [DataRow( "0", 0 )]
    [DataRow( "10", 10 )]
    [DataRow( "2147483647", int.MaxValue )]
    public void Should_parse_an_index( string text, int expected )
    {
        Assert.IsTrue( JsonPointer.TryParseIndex( text, out var index ) );
        Assert.AreEqual( expected, index );
    }

    [TestMethod]
    [DataRow( "" )]
    [DataRow( "-" )]
    [DataRow( "-1" )]
    [DataRow( "+1" )]
    [DataRow( "01" )]
    [DataRow( "1a" )]
    [DataRow( "2147483648" )]
    [DataRow( "9999999999" )]
    [DataRow( "99999999999999999999" )]
    public void Should_reject_an_invalid_index( string text ) => Assert.IsFalse( JsonPointer.TryParseIndex( text, out _ ) );

    [TestMethod]
    public void Should_reject_null()
    {
        Assert.ThrowsExactly<ArgumentNullException>( () => JsonPointer.Parse( null ) );
        Assert.IsFalse( JsonPointer.TryParse( null, out _ ) );
    }

    // Builds names from the characters that have a meaning somewhere, and checks that each form gives them back

    [TestMethod]
    public void Should_round_trip_random_names()
    {
        string[] parts = ["a", "0", "1", "-", "~", "/", "~0", "~1", "%", "%25", "#", " ", ".", "'", "\"", "\\", "[", "]", "$", "*", "\n", "\u0001", "é", "😀", "中"];
        var random = new Random( 6901 );

        for ( var i = 0; i < 20_000; i++ )
        {
            var names = Enumerable.Range( 0, random.Next( 0, 5 ) )
                .Select( _ => string.Concat( Enumerable.Range( 0, random.Next( 0, 5 ) ).Select( _ => parts[random.Next( parts.Length )] ) ) )
                .ToArray();

            var pointer = names.Aggregate( JsonPointer.Root, ( current, name ) => current.Append( name ) );

            CollectionAssert.AreEqual( names, JsonPointer.Parse( pointer.ToString() ).Segments.ToArray() );
            CollectionAssert.AreEqual( names, JsonPointer.Parse( pointer.ToFragment() ).Segments.ToArray() );
        }
    }
}
