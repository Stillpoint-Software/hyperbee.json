using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Hyperbee.Json.Core;
using Hyperbee.Json.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Core;

[TestClass]
public class BoundedCacheTests
{
    private sealed record Entry( string Text );

    [TestMethod]
    public void Should_create_an_entry_once()
    {
        var created = 0;
        var cache = new BoundedCache<Entry>( text => { created++; return new Entry( text ); } );

        var first = cache.GetOrAdd( "a" );

        Assert.AreSame( first, cache.GetOrAdd( "a" ) );
        Assert.AreSame( first, cache.GetOrAdd( "xax".AsSpan( 1, 1 ) ) );
        Assert.AreEqual( 1, created );
    }

    [TestMethod]
    public void Should_limit_the_number_of_entries()
    {
        var cache = new BoundedCache<Entry>( text => new Entry( text ), 100 );

        for ( var i = 0; i < 10_000; i++ )
        {
            cache.GetOrAdd( i.ToString() );
            Assert.IsTrue( cache.Count <= 200 );
        }
    }

    [TestMethod]
    public void Should_count_long_text_as_more_than_one_entry()
    {
        var cache = new BoundedCache<Entry>( text => new Entry( text ), 100 );

        for ( var i = 0; i < 1_000; i++ )
            cache.GetOrAdd( i + new string( 'x', 25_600 ) );

        Assert.IsTrue( cache.Count <= 2, $"{cache.Count}" );
    }

    [TestMethod]
    public void Should_keep_an_entry_in_use()
    {
        var created = 0;
        var cache = new BoundedCache<Entry>( text => { if ( text == "hot" ) created++; return new Entry( text ); }, 100 );

        for ( var i = 0; i < 10_000; i++ )
        {
            cache.GetOrAdd( i.ToString() );
            cache.GetOrAdd( "hot" );
        }

        Assert.AreEqual( 1, created );
    }

    [TestMethod]
    public void Should_not_keep_text_that_is_not_valid()
    {
        var cache = new BoundedCache<Entry>( text => text == "null" ? null : throw new FormatException() );

        Assert.IsNull( cache.GetOrAdd( "null" ) );
        Assert.ThrowsExactly<FormatException>( () => cache.GetOrAdd( "throw" ) );
        Assert.ThrowsExactly<ArgumentNullException>( () => cache.GetOrAdd( null ) );
        Assert.AreEqual( 0, cache.Count );
    }

    [TestMethod]
    public void Should_clear()
    {
        var cache = new BoundedCache<Entry>( text => new Entry( text ), 1 );

        cache.GetOrAdd( "a" );
        cache.GetOrAdd( "b" );
        cache.Clear();

        Assert.AreEqual( 0, cache.Count );
    }

    [TestMethod]
    public void Should_be_safe_between_threads()
    {
        var cache = new BoundedCache<Entry>( text => new Entry( text ), 50 );

        Parallel.For( 0, 200_000, i =>
        {
            var text = (i % 500).ToString();
            Assert.AreEqual( text, cache.GetOrAdd( text ).Text );
        } );

        Assert.IsTrue( cache.Count <= 100 );
    }

    [TestMethod]
    public void Queries_should_still_match_after_they_leave_the_cache()
    {
        using var document = JsonDocument.Parse( """{"a":[1,2,3]}""" );
        var node = JsonNode.Parse( """{"a":[1,2,3]}""" );

        for ( var i = 0; i < 10_000; i++ )
        {
            var query = $"$.a[?@ > {i % 5_000}]";
            var expected = Math.Max( 0, 3 - i % 5_000 );

            Assert.AreEqual( expected, document.Select( query ).Count() );
            Assert.AreEqual( expected, node.Select( query ).Count() );
        }
    }
}
