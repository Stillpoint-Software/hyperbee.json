// This file was auto generated.

using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Cts.TestSupport;
using AssertExtensions = Hyperbee.Json.Cts.TestSupport.AssertExtensions;

namespace Hyperbee.Json.Cts.Tests;

[TestClass]
public class CtsSliceSelectorTest
{
    [TestMethod( DisplayName = @"slice selector (1)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice_selector_1( Type documentType )
    {
        const string selector = "$[1:3]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice selector with step (2)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice_selector_with_step_2( Type documentType )
    {
        const string selector = "$[1:6:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  1,
                  3,
                  5
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice selector with everything omitted, short form (3)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice_selector_with_everything_omitted__short_form_3( Type documentType )
    {
        const string selector = "$[:]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice selector with everything omitted, long form (4)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice_selector_with_everything_omitted__long_form_4( Type documentType )
    {
        const string selector = "$[::]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice selector with start omitted (5)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice_selector_with_start_omitted_5( Type documentType )
    {
        const string selector = "$[:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice selector with start and end omitted (6)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice_selector_with_start_and_end_omitted_6( Type documentType )
    {
        const string selector = "$[::2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  0,
                  2,
                  4,
                  6,
                  8
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"negative step with default start and end (7)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_negative_step_with_default_start_and_end_7( Type documentType )
    {
        const string selector = "$[::-1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  3,
                  2,
                  1,
                  0
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"negative step with default start (8)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_negative_step_with_default_start_8( Type documentType )
    {
        const string selector = "$[:0:-1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  3,
                  2,
                  1
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"negative step with default end (9)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_negative_step_with_default_end_9( Type documentType )
    {
        const string selector = "$[2::-1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  1,
                  0
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"larger negative step (10)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_larger_negative_step_10( Type documentType )
    {
        const string selector = "$[::-2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  3,
                  1
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"negative range with default step (11)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_negative_range_with_default_step_11( Type documentType )
    {
        const string selector = "$[-1:-3]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"negative range with negative step (12)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_negative_range_with_negative_step_12( Type documentType )
    {
        const string selector = "$[-1:-3:-1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  9,
                  8
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"negative range with larger negative step (13)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_negative_range_with_larger_negative_step_13( Type documentType )
    {
        const string selector = "$[-1:-6:-2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  9,
                  7,
                  5
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"larger negative range with larger negative step (14)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_larger_negative_range_with_larger_negative_step_14( Type documentType )
    {
        const string selector = "$[-1:-7:-2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  9,
                  7,
                  5
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"negative from, positive to (15)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_negative_from__positive_to_15( Type documentType )
    {
        const string selector = "$[-5:7]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  5,
                  6
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"negative from (16)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_negative_from_16( Type documentType )
    {
        const string selector = "$[-2:]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  8,
                  9
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"positive from, negative to (17)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_positive_from__negative_to_17( Type documentType )
    {
        const string selector = "$[1:-1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"negative from, positive to, negative step (18)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_negative_from__positive_to__negative_step_18( Type documentType )
    {
        const string selector = "$[-1:1:-1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  9,
                  8,
                  7,
                  6,
                  5,
                  4,
                  3,
                  2
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"positive from, negative to, negative step (19)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_positive_from__negative_to__negative_step_19( Type documentType )
    {
        const string selector = "$[7:-5:-1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  7,
                  6
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"in serial, on nested array (20)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_in_serial__on_nested_array_20( Type documentType )
    {
        const string selector = "$[1:3][1:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  [
                    "a",
                    "b",
                    "c"
                  ],
                  [
                    "d",
                    "e",
                    "f"
                  ],
                  [
                    "g",
                    "h",
                    "i"
                  ]
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "e",
                  "h"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"in serial, on flat array (21)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_in_serial__on_flat_array_21( Type documentType )
    {
        const string selector = "$[1:3][::]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"negative from, negative to, positive step (22)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_negative_from__negative_to__positive_step_22( Type documentType )
    {
        const string selector = "$[-5:-2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  5,
                  6,
                  7
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"too many colons (23)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_too_many_colons_23( Type documentType )
    {
        const string selector = "$[1:2:3:4]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"non-integer array index (24)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_non_integer_array_index_24( Type documentType )
    {
        const string selector = "$[1:2:a]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"zero step (25)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_zero_step_25( Type documentType )
    {
        const string selector = "$[1:2:0]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"empty range (26)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_empty_range_26( Type documentType )
    {
        const string selector = "$[2:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice selector with everything omitted with empty array (27)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice_selector_with_everything_omitted_with_empty_array_27( Type documentType )
    {
        const string selector = "$[:]";
        var document = TestHelper.Parse( documentType,
            """
                []
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"negative step with empty array (28)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_negative_step_with_empty_array_28( Type documentType )
    {
        const string selector = "$[::-1]";
        var document = TestHelper.Parse( documentType,
            """
                []
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"maximal range with positive step (29)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_maximal_range_with_positive_step_29( Type documentType )
    {
        const string selector = "$[0:10]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"maximal range with negative step (30)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_maximal_range_with_negative_step_30( Type documentType )
    {
        const string selector = "$[9:0:-1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  9,
                  8,
                  7,
                  6,
                  5,
                  4,
                  3,
                  2,
                  1
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"excessively large to value (31)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_excessively_large_to_value_31( Type documentType )
    {
        const string selector = "$[2:113667776004]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"excessively small from value (32)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_excessively_small_from_value_32( Type documentType )
    {
        const string selector = "$[-113667776004:1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  0
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"excessively large from value with negative step (33)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_excessively_large_from_value_with_negative_step_33( Type documentType )
    {
        const string selector = "$[113667776004:0:-1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  9,
                  8,
                  7,
                  6,
                  5,
                  4,
                  3,
                  2,
                  1
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"excessively small to value with negative step (34)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_excessively_small_to_value_with_negative_step_34( Type documentType )
    {
        const string selector = "$[3:-113667776004:-1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  3,
                  2,
                  1,
                  0
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"excessively large step (35)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_excessively_large_step_35( Type documentType )
    {
        const string selector = "$[1:10:113667776004]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  1
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"excessively small step (36)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_excessively_small_step_36( Type documentType )
    {
        const string selector = "$[-1:-10:-113667776004]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  9
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"start, min exact (37)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_start__min_exact_37( Type documentType )
    {
        const string selector = "$[-9007199254740991::]";
        var document = TestHelper.Parse( documentType,
            """
                []
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"start, max exact (38)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_start__max_exact_38( Type documentType )
    {
        const string selector = "$[9007199254740991::]";
        var document = TestHelper.Parse( documentType,
            """
                []
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"start, min exact - 1 (39)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_start__min_exact___1_39( Type documentType )
    {
        const string selector = "$[-9007199254740992::]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"start, max exact + 1 (40)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_start__max_exact___1_40( Type documentType )
    {
        const string selector = "$[9007199254740992::]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"end, min exact (41)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_end__min_exact_41( Type documentType )
    {
        const string selector = "$[:-9007199254740991:]";
        var document = TestHelper.Parse( documentType,
            """
                []
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"end, max exact (42)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_end__max_exact_42( Type documentType )
    {
        const string selector = "$[:9007199254740991:]";
        var document = TestHelper.Parse( documentType,
            """
                []
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"end, min exact - 1 (43)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_end__min_exact___1_43( Type documentType )
    {
        const string selector = "$[:-9007199254740992:]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"end, max exact + 1 (44)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_end__max_exact___1_44( Type documentType )
    {
        const string selector = "$[:9007199254740992:]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"step, min exact (45)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_step__min_exact_45( Type documentType )
    {
        const string selector = "$[::-9007199254740991]";
        var document = TestHelper.Parse( documentType,
            """
                []
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"step, max exact (46)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_step__max_exact_46( Type documentType )
    {
        const string selector = "$[::9007199254740991]";
        var document = TestHelper.Parse( documentType,
            """
                []
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"step, min exact - 1 (47)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_step__min_exact___1_47( Type documentType )
    {
        const string selector = "$[::-9007199254740992]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"step, max exact + 1 (48)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_step__max_exact___1_48( Type documentType )
    {
        const string selector = "$[::9007199254740992]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"overflowing to value (49)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_overflowing_to_value_49( Type documentType )
    {
        const string selector = "$[2:231584178474632390847141970017375815706539969331281128078915168015826259279872]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"underflowing from value (50)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_underflowing_from_value_50( Type documentType )
    {
        const string selector = "$[-231584178474632390847141970017375815706539969331281128078915168015826259279872:1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"overflowing from value with negative step (51)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_overflowing_from_value_with_negative_step_51( Type documentType )
    {
        const string selector = "$[231584178474632390847141970017375815706539969331281128078915168015826259279872:0:-1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"underflowing to value with negative step (52)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_underflowing_to_value_with_negative_step_52( Type documentType )
    {
        const string selector = "$[3:-231584178474632390847141970017375815706539969331281128078915168015826259279872:-1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"overflowing step (53)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_overflowing_step_53( Type documentType )
    {
        const string selector = "$[1:10:231584178474632390847141970017375815706539969331281128078915168015826259279872]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"underflowing step (54)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_underflowing_step_54( Type documentType )
    {
        const string selector = "$[-1:-10:-231584178474632390847141970017375815706539969331281128078915168015826259279872]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"start, leading 0 (55)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_start__leading_0_55( Type documentType )
    {
        const string selector = "$[01::]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"start, decimal (56)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_start__decimal_56( Type documentType )
    {
        const string selector = "$[1.0::]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"start, plus (57)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_start__plus_57( Type documentType )
    {
        const string selector = "$[+1::]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"start, minus space (58)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_start__minus_space_58( Type documentType )
    {
        const string selector = "$[- 1::]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"start, -0 (59)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_start___0_59( Type documentType )
    {
        const string selector = "$[-0::]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"start, leading -0 (60)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_start__leading__0_60( Type documentType )
    {
        const string selector = "$[-01::]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"end, leading 0 (61)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_end__leading_0_61( Type documentType )
    {
        const string selector = "$[:01:]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"end, decimal (62)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_end__decimal_62( Type documentType )
    {
        const string selector = "$[:1.0:]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"end, plus (63)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_end__plus_63( Type documentType )
    {
        const string selector = "$[:+1:]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"end, minus space (64)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_end__minus_space_64( Type documentType )
    {
        const string selector = "$[:- 1:]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"end, -0 (65)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_end___0_65( Type documentType )
    {
        const string selector = "$[:-0:]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"end, leading -0 (66)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_end__leading__0_66( Type documentType )
    {
        const string selector = "$[:-01:]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"step, leading 0 (67)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_step__leading_0_67( Type documentType )
    {
        const string selector = "$[::01]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"step, decimal (68)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_step__decimal_68( Type documentType )
    {
        const string selector = "$[::1.0]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"step, plus (69)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_step__plus_69( Type documentType )
    {
        const string selector = "$[::+1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"step, minus space (70)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_step__minus_space_70( Type documentType )
    {
        const string selector = "$[::- 1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"step, -0 (71)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_step___0_71( Type documentType )
    {
        const string selector = "$[::-0]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"step, leading -0 (72)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_step__leading__0_72( Type documentType )
    {
        const string selector = "$[::-01]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"explicit start, omitted end and step (73)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_explicit_start__omitted_end_and_step_73( Type documentType )
    {
        const string selector = "$[9::]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  9
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"explicit start equal to length, omitted end and step (74)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_explicit_start_equal_to_length__omitted_end_and_step_74( Type documentType )
    {
        const string selector = "$[10::]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  3,
                  4,
                  5,
                  6,
                  7,
                  8,
                  9
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }
}


