// This file was auto generated.

using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Cts.TestSupport;
using AssertExtensions = Hyperbee.Json.Cts.TestSupport.AssertExtensions;

namespace Hyperbee.Json.Cts.Tests;

[TestClass]
public class CtsBasicTest
{
    [TestMethod( DisplayName = @"root (1)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_root_1( Type documentType )
    {
        const string selector = "$";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "first",
                  "second"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  [
                    "first",
                    "second"
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"no leading whitespace (2)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_no_leading_whitespace_2( Type documentType )
    {
        const string selector = " $";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"no trailing whitespace (3)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_no_trailing_whitespace_3( Type documentType )
    {
        const string selector = "$ ";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"empty query (4)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_empty_query_4( Type documentType )
    {
        const string selector = "";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"name shorthand (5)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand_5( Type documentType )
    {
        const string selector = "$.a";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "A",
                  "b": "B"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "A"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"name shorthand, extended unicode ☺ (6)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__extended_unicode___6( Type documentType )
    {
        const string selector = "$.☺";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "☺": "A",
                  "b": "B"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "A"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"name shorthand, supplementary plane character (7)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__supplementary_plane_character_7( Type documentType )
    {
        const string selector = "$.😀";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "😀": "A",
                  "b": "B"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "A"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"name shorthand, underscore (8)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__underscore_8( Type documentType )
    {
        const string selector = "$._";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "_": "A",
                  "_foo": "B"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "A"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"name shorthand, symbol (9)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__symbol_9( Type documentType )
    {
        const string selector = "$.&";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"name shorthand, number (10)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__number_10( Type documentType )
    {
        const string selector = "$.1";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"name shorthand, hyphen (11)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__hyphen_11( Type documentType )
    {
        const string selector = "$.a-b";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"name shorthand, absent data (12)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__absent_data_12( Type documentType )
    {
        const string selector = "$.c";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "A",
                  "b": "B"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"name shorthand, array data (13)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__array_data_13( Type documentType )
    {
        const string selector = "$.a";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "first",
                  "second"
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

    [TestMethod( DisplayName = @"name shorthand, object data, nested (14)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__object_data__nested_14( Type documentType )
    {
        const string selector = "$.a.b.c";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": {
                    "b": {
                      "c": "C"
                    }
                  }
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "C"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"wildcard shorthand, object data (15)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_wildcard_shorthand__object_data_15( Type documentType )
    {
        const string selector = "$.*";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "A",
                  "b": "B"
                }
            """ );
        var results = document.Select( selector );
        var expectOneOf = TestHelper.Parse( documentType,
            """
                [
                  [
                    "A",
                    "B"
                  ],
                  [
                    "B",
                    "A"
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchAny( documentType, results, expectOneOf );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"wildcard shorthand, array data (16)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_wildcard_shorthand__array_data_16( Type documentType )
    {
        const string selector = "$.*";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "first",
                  "second"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "first",
                  "second"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"wildcard selector, array data (17)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_wildcard_selector__array_data_17( Type documentType )
    {
        const string selector = "$[*]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "first",
                  "second"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "first",
                  "second"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"wildcard shorthand, then name shorthand (18)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_wildcard_shorthand__then_name_shorthand_18( Type documentType )
    {
        const string selector = "$.*.a";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "x": {
                    "a": "Ax",
                    "b": "Bx"
                  },
                  "y": {
                    "a": "Ay",
                    "b": "By"
                  }
                }
            """ );
        var results = document.Select( selector );
        var expectOneOf = TestHelper.Parse( documentType,
            """
                [
                  [
                    "Ax",
                    "Ay"
                  ],
                  [
                    "Ay",
                    "Ax"
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchAny( documentType, results, expectOneOf );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors (19)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors_19( Type documentType )
    {
        const string selector = "$[0,2]";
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
                  2
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, space instead of comma (20)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__space_instead_of_comma_20( Type documentType )
    {
        const string selector = "$[0 2]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"selector, leading comma (21)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selector__leading_comma_21( Type documentType )
    {
        const string selector = "$[,0]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"selector, trailing comma (22)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selector__trailing_comma_22( Type documentType )
    {
        const string selector = "$[0,]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"selector, trailing comma, space (23)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selector__trailing_comma__space_23( Type documentType )
    {
        const string selector = "$[0, ]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"multiple selectors, name and index, array data (24)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__name_and_index__array_data_24( Type documentType )
    {
        const string selector = "$['a',1]";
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

    [TestMethod( DisplayName = @"multiple selectors, name and index, object data (25)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__name_and_index__object_data_25( Type documentType )
    {
        const string selector = "$['a',1]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": 1,
                  "b": 2
                }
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

    [TestMethod( DisplayName = @"multiple selectors, index and slice (26)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__index_and_slice_26( Type documentType )
    {
        const string selector = "$[1,5:7]";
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
                  5,
                  6
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, index and slice, overlapping (27)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__index_and_slice__overlapping_27( Type documentType )
    {
        const string selector = "$[1,0:3]";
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
                  0,
                  1,
                  2
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, duplicate index (28)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__duplicate_index_28( Type documentType )
    {
        const string selector = "$[1,1]";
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
                  1
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, wildcard and index (29)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__wildcard_and_index_29( Type documentType )
    {
        const string selector = "$[*,1]";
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
                  9,
                  1
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, wildcard and name (30)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__wildcard_and_name_30( Type documentType )
    {
        const string selector = "$[*,'a']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "A",
                  "b": "B"
                }
            """ );
        var results = document.Select( selector );
        var expectOneOf = TestHelper.Parse( documentType,
            """
                [
                  [
                    "A",
                    "B",
                    "A"
                  ],
                  [
                    "B",
                    "A",
                    "A"
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchAny( documentType, results, expectOneOf );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, wildcard and slice (31)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__wildcard_and_slice_31( Type documentType )
    {
        const string selector = "$[*,0:2]";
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
                  9,
                  0,
                  1
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, multiple wildcards (32)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__multiple_wildcards_32( Type documentType )
    {
        const string selector = "$[*,*]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1,
                  2,
                  0,
                  1,
                  2
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"empty segment (33)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_empty_segment_33( Type documentType )
    {
        const string selector = "$[]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"descendant segment, index (34)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_descendant_segment__index_34( Type documentType )
    {
        const string selector = "$..[1]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "o": [
                    0,
                    1,
                    [
                      2,
                      3
                    ]
                  ]
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  1,
                  3
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"descendant segment, name shorthand (35)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_descendant_segment__name_shorthand_35( Type documentType )
    {
        const string selector = "$..a";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "o": [
                    {
                      "a": "b"
                    },
                    {
                      "a": "c"
                    }
                  ]
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "b",
                  "c"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"name shorthand, true (36)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__true_36( Type documentType )
    {
        const string selector = "$.true";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "true": "A",
                  "_foo": "B"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "A"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"name shorthand, false (37)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__false_37( Type documentType )
    {
        const string selector = "$.false";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "false": "A",
                  "_foo": "B"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "A"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"name shorthand, null (38)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_shorthand__null_38( Type documentType )
    {
        const string selector = "$.null";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "null": "A",
                  "_foo": "B"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "A"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"descendant segment, wildcard shorthand, array data (39)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_descendant_segment__wildcard_shorthand__array_data_39( Type documentType )
    {
        const string selector = "$..*";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1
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

    [TestMethod( DisplayName = @"descendant segment, wildcard selector, array data (40)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_descendant_segment__wildcard_selector__array_data_40( Type documentType )
    {
        const string selector = "$..[*]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0,
                  1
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

    [TestMethod( DisplayName = @"descendant segment, wildcard selector, nested arrays (41)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_descendant_segment__wildcard_selector__nested_arrays_41( Type documentType )
    {
        const string selector = "$..[*]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  [
                    [
                      1
                    ]
                  ],
                  [
                    2
                  ]
                ]
            """ );
        var results = document.Select( selector );
        var expectOneOf = TestHelper.Parse( documentType,
            """
                [
                  [
                    [
                      [
                        1
                      ]
                    ],
                    [
                      2
                    ],
                    [
                      1
                    ],
                    1,
                    2
                  ],
                  [
                    [
                      [
                        1
                      ]
                    ],
                    [
                      2
                    ],
                    [
                      1
                    ],
                    2,
                    1
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchAny( documentType, results, expectOneOf );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"descendant segment, wildcard selector, nested objects (42)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_descendant_segment__wildcard_selector__nested_objects_42( Type documentType )
    {
        const string selector = "$..[*]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": {
                    "c": {
                      "e": 1
                    }
                  },
                  "b": {
                    "d": 2
                  }
                }
            """ );
        var results = document.Select( selector );
        var expectOneOf = TestHelper.Parse( documentType,
            """
                [
                  [
                    {
                      "c": {
                        "e": 1
                      }
                    },
                    {
                      "d": 2
                    },
                    {
                      "e": 1
                    },
                    1,
                    2
                  ],
                  [
                    {
                      "c": {
                        "e": 1
                      }
                    },
                    {
                      "d": 2
                    },
                    {
                      "e": 1
                    },
                    2,
                    1
                  ],
                  [
                    {
                      "c": {
                        "e": 1
                      }
                    },
                    {
                      "d": 2
                    },
                    2,
                    {
                      "e": 1
                    },
                    1
                  ],
                  [
                    {
                      "d": 2
                    },
                    {
                      "c": {
                        "e": 1
                      }
                    },
                    {
                      "e": 1
                    },
                    1,
                    2
                  ],
                  [
                    {
                      "d": 2
                    },
                    {
                      "c": {
                        "e": 1
                      }
                    },
                    {
                      "e": 1
                    },
                    2,
                    1
                  ],
                  [
                    {
                      "d": 2
                    },
                    {
                      "c": {
                        "e": 1
                      }
                    },
                    2,
                    {
                      "e": 1
                    },
                    1
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchAny( documentType, results, expectOneOf );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"descendant segment, wildcard shorthand, object data (43)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_descendant_segment__wildcard_shorthand__object_data_43( Type documentType )
    {
        const string selector = "$..*";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "b"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "b"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"descendant segment, wildcard shorthand, nested data (44)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_descendant_segment__wildcard_shorthand__nested_data_44( Type documentType )
    {
        const string selector = "$..*";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "o": [
                    {
                      "a": "b"
                    }
                  ]
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  [
                    {
                      "a": "b"
                    }
                  ],
                  {
                    "a": "b"
                  },
                  "b"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"descendant segment, multiple selectors (45)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_descendant_segment__multiple_selectors_45( Type documentType )
    {
        const string selector = "$..['a','d']";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "a": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "b",
                  "e",
                  "c",
                  "f"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"descendant segment, object traversal, multiple selectors (46)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_descendant_segment__object_traversal__multiple_selectors_46( Type documentType )
    {
        const string selector = "$..['a','d']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "x": {
                    "a": "b",
                    "d": "e"
                  },
                  "y": {
                    "a": "c",
                    "d": "f"
                  }
                }
            """ );
        var results = document.Select( selector );
        var expectOneOf = TestHelper.Parse( documentType,
            """
                [
                  [
                    "b",
                    "e",
                    "c",
                    "f"
                  ],
                  [
                    "c",
                    "f",
                    "b",
                    "e"
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchAny( documentType, results, expectOneOf );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"bald descendant segment (47)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_bald_descendant_segment_47( Type documentType )
    {
        const string selector = "$..";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"current node identifier without filter selector (48)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_current_node_identifier_without_filter_selector_48( Type documentType )
    {
        const string selector = "$[@.a]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"root node identifier in brackets without filter selector (49)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_root_node_identifier_in_brackets_without_filter_selector_49( Type documentType )
    {
        const string selector = "$[$.a]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"root identifier followed by number (50)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_root_identifier_followed_by_number_50( Type documentType )
    {
        const string selector = "$1";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"wildcard shorthand without dot (51)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_wildcard_shorthand_without_dot_51( Type documentType )
    {
        const string selector = "$*";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"repeated root identifier (52)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_repeated_root_identifier_52( Type documentType )
    {
        const string selector = "$$";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"unclosed bracketed selection (53)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_unclosed_bracketed_selection_53( Type documentType )
    {
        const string selector = "$[*";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"function call outside filter selector (54)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_function_call_outside_filter_selector_54( Type documentType )
    {
        const string selector = "$.a.length()";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }
}


