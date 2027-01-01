using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Tests.TestSupport;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hyperbee.Json.Tests.Path.Query;

[TestClass]
public class JsonPathArrayTests : JsonTestBase
{
    [TestMethod]
    [DataRow( "$[1:3]", typeof( JsonDocument ) )]
    [DataRow( "$[1:3]", typeof( JsonNode ) )]
    public void ArraySlice( string query, Type sourceType )
    {
        // consensus: ["second", "third"]

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query ).ToList();
        var expected = new[]
        {
            source.FromJsonPathPointer("$[1]"),
            source.FromJsonPathPointer("$[2]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[0:5]", typeof( JsonDocument ) )]
    [DataRow( "$[0:5]", typeof( JsonNode ) )]
    public void ArraySliceOnExactMatch( string query, Type sourceType )
    {
        // consensus: ["first", "second", "third", "forth", "fifth"]

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[0]"),
            source.FromJsonPathPointer("$[1]"),
            source.FromJsonPathPointer("$[2]"),
            source.FromJsonPathPointer("$[3]"),
            source.FromJsonPathPointer("$[4]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[7:10]", typeof( JsonDocument ) )]
    [DataRow( "$[7:10]", typeof( JsonNode ) )]
    public void ArraySliceOnNonOverlappingArray( string query, Type sourceType )
    {
        // consensus: []

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[1:3]", typeof( JsonDocument ) )]
    [DataRow( "$[1:3]", typeof( JsonNode ) )]
    public void ArraySliceOnObject( string query, Type sourceType )
    {
        // consensus: []

        const string json = """
        {
            ":": 42,
            "more": "string",
            "a": 1,
            "b": 2,
            "c": 3,
            "1:3": "nice"
        }
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[1:10]", typeof( JsonDocument ) )]
    [DataRow( "$[1:10]", typeof( JsonNode ) )]
    public void ArraySliceOnPartiallyOverlappingArray( string query, Type sourceType )
    {
        // consensus: ["second", "third"]

        const string json = """
        [
            "first",
            "second",
            "third"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[1]"),
            source.FromJsonPathPointer("$[2]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[2:113667776004]", typeof( JsonDocument ) )]
    [DataRow( "$[2:113667776004]", typeof( JsonNode ) )]
    public void ArraySliceWithLargeNumberForEnd( string query, Type sourceType )
    {
        // consensus: ["third", "forth", "fifth"]

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[2]"),
            source.FromJsonPathPointer("$[3]"),
            source.FromJsonPathPointer("$[4]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[2:-113667776004:-1]", typeof( JsonDocument ) )]
    [DataRow( "$[2:-113667776004:-1]", typeof( JsonNode ) )]
    public void ArraySliceWithLargeNumberForEndAndNegativeStep( string query, Type sourceType )
    {
        // rfc: ["third","second","first"] 
        // consensus: none

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[2]"),
            source.FromJsonPathPointer("$[1]"),
            source.FromJsonPathPointer("$[0]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[-113667776004:2]", typeof( JsonDocument ) )]
    [DataRow( "$[-113667776004:2]", typeof( JsonNode ) )]
    public void ArraySliceWithLargeNumberForStart( string query, Type sourceType )
    {
        // consensus: ["first", "second"]

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[0]"),
            source.FromJsonPathPointer("$[1]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[113667776004:2:-1]", typeof( JsonDocument ) )]
    [DataRow( "$[113667776004:2:-1]", typeof( JsonNode ) )]
    public void ArraySliceWithLargeNumberForStartAndNegativeStep( string query, Type sourceType )
    {
        // rfc: ["fifth","forth"]
        // consensus: [] partial

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[4]"),
            source.FromJsonPathPointer("$[3]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[-4:-5]", typeof( JsonDocument ) )]
    [DataRow( "$[-4:-5]", typeof( JsonNode ) )]
    public void ArraySliceWithNegativeStartAndEndAndRangeOfNegative1( string query, Type sourceType )
    {
        // consensus: []

        const string json = """
        [
            2,
            "a",
            4,
            5,
            100,
            "nice"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[-4:-4]", typeof( JsonDocument ) )]
    [DataRow( "$[-4:-4]", typeof( JsonNode ) )]
    public void ArraySliceWithNegativeStartAndEndAndRangeOf0( string query, Type sourceType )
    {
        // consensus: []

        const string json = """
        [
            2,
            "a",
            4,
            5,
            100,
            "nice"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[-4:-3]", typeof( JsonDocument ) )]
    [DataRow( "$[-4:-3]", typeof( JsonNode ) )]
    public void ArraySliceWithNegativeStartAndEndAndRangeOf1( string query, Type sourceType )
    {
        // consensus: [4]

        const string json = """
        [
            2,
            "a",
            4,
            5,
            100,
            "nice"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[2]")


        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[-4:1]", typeof( JsonDocument ) )]
    [DataRow( "$[-4:1]", typeof( JsonNode ) )]
    public void ArraySliceWithNegativeStartAndPositiveEndAndRangeOfNegative1( string query, Type sourceType )
    {
        // consensus: []

        const string json = """
        [
            2,
            "a",
            4,
            5,
            100,
            "nice"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[-4:2]", typeof( JsonDocument ) )]
    [DataRow( "$[-4:2]", typeof( JsonNode ) )]
    public void ArraySliceWithNegativeStartAndPositiveEndAndRangeOf0( string query, Type sourceType )
    {
        // consensus: []

        const string json = """
        [
            2,
            "a",
            4,
            5,
            100,
            "nice"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[-4:3]", typeof( JsonDocument ) )]
    [DataRow( "$[-4:3]", typeof( JsonNode ) )]
    public void ArraySliceWithNegativeStartAndPositiveEndAndRangeOf1( string query, Type sourceType )
    {
        // consensus: [4]

        const string json = """
        [
            2,
            "a",
            4,
            5,
            100,
            "nice"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[2]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[3:0:-2]", typeof( JsonDocument ) )]
    [DataRow( "$[3:0:-2]", typeof( JsonNode ) )]
    public void ArraySliceWithNegativeStep( string query, Type sourceType )
    {
        // rfc: ["forth","second"]
        // consensus: none

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[3]"),
            source.FromJsonPathPointer("$[1]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[0:3:-2]", typeof( JsonDocument ) )]
    [DataRow( "$[0:3:-2]", typeof( JsonNode ) )]
    public void ArraySliceWithNegativeStepAndStartGreaterThanEnd( string query, Type sourceType )
    {
        // rfc: []
        // consensus: none

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[7:3:-1]", typeof( JsonDocument ) )]
    [DataRow( "$[7:3:-1]", typeof( JsonNode ) )]
    public void ArraySliceWithNegativeStepOnPartiallyOverlappingArray( string query, Type sourceType )
    {
        // rfc: ["fifth"]
        // consensus: none

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[4]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[::-2]", typeof( JsonDocument ) )]
    [DataRow( "$[::-2]", typeof( JsonNode ) )]
    public void ArraySliceWithNegativeStepOnly( string query, Type sourceType )
    {
        // consensus: none
        // rfc: ["fifth","third","first"] //rfc

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[4]"),
            source.FromJsonPathPointer("$[2]"),
            source.FromJsonPathPointer("$[0]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[1:]", typeof( JsonDocument ) )]
    [DataRow( "$[1:]", typeof( JsonNode ) )]
    public void ArraySliceWithOpenEnd( string query, Type sourceType )
    {
        // consensus: ["second", "third", "forth", "fifth"]

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[1]"),
            source.FromJsonPathPointer("$[2]"),
            source.FromJsonPathPointer("$[3]"),
            source.FromJsonPathPointer("$[4]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[3::-1]", typeof( JsonDocument ) )]
    [DataRow( "$[3::-1]", typeof( JsonNode ) )]
    public void ArraySliceWithOpenEndAndNegativeStep( string query, Type sourceType )
    {
        // rfc: ["forth","third","second","first"]
        // consensus: none

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[3]"),
            source.FromJsonPathPointer("$[2]"),
            source.FromJsonPathPointer("$[1]"),
            source.FromJsonPathPointer("$[0]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[:2]", typeof( JsonDocument ) )]
    [DataRow( "$[:2]", typeof( JsonNode ) )]
    public void ArraySliceWithOpenStart( string query, Type sourceType )
    {
        // consensus: ["first", "second"]

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[0]"),
            source.FromJsonPathPointer("$[1]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[::]", typeof( JsonDocument ) )]
    [DataRow( "$[::]", typeof( JsonNode ) )]
    public void ArraySliceWithOpenStartAndEndAndStepEmpty( string query, Type sourceType )
    {
        // consensus: ["first", "second"]

        const string json = """
        [
            "first",
            "second"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[0]"),
            source.FromJsonPathPointer("$[1]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[:]", typeof( JsonDocument ) )]
    [DataRow( "$[:]", typeof( JsonNode ) )]
    public void ArraySliceWithOpenStartAndEndOnObject( string query, Type sourceType )
    {
        // consensus: []

        const string json = """
        {
            ":": 42,
            "more": "string"
        }
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[:2:-1]", typeof( JsonDocument ) )]
    [DataRow( "$[:2:-1]", typeof( JsonNode ) )]
    public void ArraySliceWithOpenStartAndNegativeStep( string query, Type sourceType )
    {
        // rfc: ["fifth","forth"]
        // consensus: none

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[4]"),
            source.FromJsonPathPointer("$[3]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[3:-4]", typeof( JsonDocument ) )]
    [DataRow( "$[3:-4]", typeof( JsonNode ) )]
    public void ArraySliceWithPositiveStartAndNegativeEndAndRangeOfNegative1( string query, Type sourceType )
    {
        // consensus: []

        const string json = """
        [
            2,
            "a",
            4,
            5,
            100,
            "nice"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[3:-3]", typeof( JsonDocument ) )]
    [DataRow( "$[3:-3]", typeof( JsonNode ) )]
    public void ArraySliceWithPositiveStartAndNegativeEndAndRangeOf0( string query, Type sourceType )
    {
        // consensus: []

        const string json = """
        [
            2,
            "a",
            4,
            5,
            100,
            "nice"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[3:-2]", typeof( JsonDocument ) )]
    [DataRow( "$[3:-2]", typeof( JsonNode ) )]
    public void ArraySliceWithPositiveStartAndNegativeEndAndRangeOf1( string query, Type sourceType )
    {
        // consensus: [5]

        const string json = """
        [
            2,
            "a",
            4,
            5,
            100,
            "nice"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[3]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[2:1]", typeof( JsonDocument ) )]
    [DataRow( "$[2:1]", typeof( JsonNode ) )]
    public void ArraySliceWithRangeOfNegative1( string query, Type sourceType )
    {
        // consensus: []

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[0:0]", typeof( JsonDocument ) )]
    [DataRow( "$[0:0]", typeof( JsonNode ) )]
    public void ArraySliceWithRangeOf0( string query, Type sourceType )
    {
        // consensus: []

        const string json = """
        [
            "first",
            "second"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[0:1]", typeof( JsonDocument ) )]
    [DataRow( "$[0:1]", typeof( JsonNode ) )]
    public void ArraySliceWithRangeOf1( string query, Type sourceType )
    {
        // consensus: ["first"]

        const string json = """
        [
            "first",
            "second"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[0]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[-1:]", typeof( JsonDocument ) )]
    [DataRow( "$[-1:]", typeof( JsonNode ) )]
    public void ArraySliceWithStartNegative1AndOpenEnd( string query, Type sourceType )
    {
        // consensus: ["third"]

        const string json = """
        [
            "first",
            "second",
            "third"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[2]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[-2:]", typeof( JsonDocument ) )]
    [DataRow( "$[-2:]", typeof( JsonNode ) )]
    public void ArraySliceWithStartMinus2AndOpenEnd( string query, Type sourceType )
    {
        // consensus: ["second", "third"]

        const string json = """
        [
            "first",
            "second",
            "third"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[1]"),
            source.FromJsonPathPointer("$[2]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[-4:]", typeof( JsonDocument ) )]
    [DataRow( "$[-4:]", typeof( JsonNode ) )]
    public void ArraySliceWithStartLargeNegativeNumberAndOpenEndOnShortArray( string query, Type sourceType )
    {
        // consensus: ["first", "second", "third"]

        const string json = """
        [
            "first",
            "second",
            "third"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[0]"),
            source.FromJsonPathPointer("$[1]"),
            source.FromJsonPathPointer("$[2]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[0:3:2]", typeof( JsonDocument ) )]
    [DataRow( "$[0:3:2]", typeof( JsonNode ) )]
    public void ArraySliceWithStep( string query, Type sourceType )
    {
        // consensus: ["first", "third"]

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[0]"),
            source.FromJsonPathPointer("$[2]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[0:3:0]", typeof( JsonDocument ) )]
    [DataRow( "$[0:3:0]", typeof( JsonNode ) )]
    public void ArraySliceWithStep0( string query, Type sourceType )
    {
        // rfc: []
        // consensus: none

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = Enumerable.Empty<object>();

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[0:3:1]", typeof( JsonDocument ) )]
    [DataRow( "$[0:3:1]", typeof( JsonNode ) )]
    public void ArraySliceWithStep1( string query, Type sourceType )
    {
        // consensus: ["first", "second", "third"]

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[0]"),
            source.FromJsonPathPointer("$[1]"),
            source.FromJsonPathPointer("$[2]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[0:4:2]", typeof( JsonDocument ) )]
    [DataRow( "$[0:4:2]", typeof( JsonNode ) )]
    public void ArraySliceWithStepButEndNotAligned( string query, Type sourceType )
    {
        // consensus: ["first", "third"]

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[0]"),
            source.FromJsonPathPointer("$[2]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    [TestMethod]
    [DataRow( "$[1:3:]", typeof( JsonDocument ) )]
    [DataRow( "$[1:3:]", typeof( JsonNode ) )]
    public void ArraySliceWithStepEmpty( string query, Type sourceType )
    {
        // consensus: ["second", "third"]

        const string json = """
        [
            "first",
            "second",
            "third",
            "forth",
            "fifth"
        ]
        """;
        var source = GetDocumentAdapter( sourceType, json );

        var matches = source.Select( query );
        var expected = new[]
        {
            source.FromJsonPathPointer("$[1]"),
            source.FromJsonPathPointer("$[2]")
        };

        Assert.IsTrue( expected.SequenceEqual( matches ) );
    }

    // The time has to grow with the length of the array, and not with its square. These take
    // well under a second, and took far longer than the limit when each child was looked up by index.

    [TestMethod]
    [Timeout( 10_000 )]
    [DataRow( "$.items[*].price", 60_000 )]
    [DataRow( "$.items[?@.price > 100].price", 30_000 )]
    [DataRow( "$.items..price", 60_000 )]
    public void LargeArray_ShouldTakeLinearTime( string query, int expected )
    {
        var items = Enumerable.Range( 0, 60_000 ).Select( i => $$"""{"price":{{(i % 2 == 0 ? 120 : 30)}}}""" );
        using var document = JsonDocument.Parse( $$"""{"items":[{{string.Join( ',', items )}}]}""" );

        Assert.AreEqual( expected, document.RootElement.Select( query ).Count() );
    }

    [TestMethod]
    [DataRow( "$[*].a", "$[0]['a']|$[1]['a']" )]
    [DataRow( "$[?@.a > 1].a", "$[1]['a']" )]
    [DataRow( "$[*].b[*].c", "$[0]['b'][0]['c']|$[1]['b'][0]['c']|$[1]['b'][1]['c']" )]
    [DataRow( "$[*].b[?@.c > 3].c", "$[1]['b'][0]['c']|$[1]['b'][1]['c']" )]
    public void SelectPath_ShouldGiveThePathOfEachMatch( string query, string expected )
    {
        using var document = JsonDocument.Parse( """[{"a":1,"b":[{"c":3}]},{"a":2,"b":[{"c":4},{"c":5}]}]""" );

        Assert.AreEqual( expected, string.Join( '|', document.RootElement.SelectPath( query ).Select( x => x.Path ) ) );
    }

    [TestMethod]
    [DataRow( "$[-5]", 0 )]
    [DataRow( "$[*][-5]", 0 )]
    [DataRow( "$[*][-2]", 1 )]
    [DataRow( "$[0,-5]", 1 )]
    [DataRow( "$..[-5]", 0 )]
    public void Index_ShouldNotMatch_WhenItIsBeforeTheStart( string query, int expected )
    {
        const string source = "[[1,2],[3]]";

        Assert.AreEqual( expected, JsonDocument.Parse( source ).Select( query ).Count() );
        Assert.AreEqual( expected, JsonNode.Parse( source ).Select( query ).Count() );
    }

    [TestMethod]
    [DataRow( "$..*", "5" )]
    [DataRow( "$..*", "'x'" )]
    [DataRow( "$..*", "null" )]
    [DataRow( "$..*", "[]" )]
    [DataRow( "$.*", "5" )]
    [DataRow( "$..[0]", "5" )]
    public void Descendants_ShouldNotIncludeTheRoot( string query, string source )
    {
        source = source.Replace( '\'', '"' );

        Assert.AreEqual( 0, JsonDocument.Parse( source ).Select( query ).Count() );
        Assert.AreEqual( 0, JsonNode.Parse( source ).Select( query ).Count() );
    }

    [TestMethod]
    [DataRow( "$[1:4]", "1,2,3" )]
    [DataRow( "$[::2]", "0,2,4" )]
    [DataRow( "$[::-1]", "5,4,3,2,1,0" )]
    [DataRow( "$[4:0:-2]", "4,2" )]
    [DataRow( "$[-2:]", "4,5" )]
    [DataRow( "$[1:3,0,::3]", "1,2,0,0,3" )]
    [DataRow( "$[::0]", "" )]
    public void Slice_ShouldKeepTheOrder( string query, string expected )
    {
        const string source = "[0,1,2,3,4,5]";

        Assert.AreEqual( expected, string.Join( ',', JsonDocument.Parse( source ).Select( query ) ) );
        Assert.AreEqual( expected, string.Join( ',', JsonNode.Parse( source ).Select( query ) ) );
    }

    [TestMethod]
    [DataRow( "$..a" )]
    [DataRow( "$[?@.a > 1]" )]
    [DataRow( "$[*][*]" )]
    public void Select_ShouldEnumerateMoreThanOnce( string query )
    {
        using var document = JsonDocument.Parse( """[{"a":1},{"a":2},{"a":{"a":3}}]""" );

        var matches = document.RootElement.Select( query );
        var expected = matches.Select( x => x.GetRawText() ).ToArray();

        Assert.AreNotEqual( 0, expected.Length );
        CollectionAssert.AreEqual( expected, matches.Select( x => x.GetRawText() ).ToArray() );

        // two enumerations of the same query, at the same time

        var pairs = matches.Zip( matches, ( x, y ) => (x.GetRawText(), y.GetRawText()) ).ToArray();

        Assert.AreEqual( expected.Length, pairs.Length );
        Assert.IsTrue( pairs.All( x => x.Item1 == x.Item2 ) );
    }

    [TestMethod]
    public void Select_ShouldStopEarly()
    {
        using var document = JsonDocument.Parse( """[{"a":1},{"a":2},{"a":3}]""" );

        var matches = document.RootElement.Select( "$..a" );

        Assert.AreEqual( 1, matches.First().GetInt32() );
        Assert.AreEqual( 1, matches.First().GetInt32() );
        Assert.AreEqual( 3, matches.Count() );
    }
}
