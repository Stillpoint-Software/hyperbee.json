// This file was auto generated.

using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Cts.TestSupport;
using AssertExtensions = Hyperbee.Json.Cts.TestSupport.AssertExtensions;

namespace Hyperbee.Json.Cts.Tests;

[TestClass]
public class CtsFunctionsTest
{
    [TestMethod( DisplayName = @"count, count function (1)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_count__count_function_1( Type documentType )
    {
        const string selector = "$[?count(@..*)>2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": [
                      1,
                      2,
                      3
                    ]
                  },
                  {
                    "a": [
                      1
                    ],
                    "d": "f"
                  },
                  {
                    "a": 1,
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": [
                      1,
                      2,
                      3
                    ]
                  },
                  {
                    "a": [
                      1
                    ],
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"count, single-node arg (2)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_count__single_node_arg_2( Type documentType )
    {
        const string selector = "$[?count(@.a)>1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": [
                      1,
                      2,
                      3
                    ]
                  },
                  {
                    "a": [
                      1
                    ],
                    "d": "f"
                  },
                  {
                    "a": 1,
                    "d": "f"
                  }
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

    [TestMethod( DisplayName = @"count, multiple-selector arg (3)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_count__multiple_selector_arg_3( Type documentType )
    {
        const string selector = "$[?count(@['a','d'])>1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": [
                      1,
                      2,
                      3
                    ]
                  },
                  {
                    "a": [
                      1
                    ],
                    "d": "f"
                  },
                  {
                    "a": 1,
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": [
                      1
                    ],
                    "d": "f"
                  },
                  {
                    "a": 1,
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"count, non-query arg, number (4)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_count__non_query_arg__number_4( Type documentType )
    {
        const string selector = "$[?count(1)>2]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"count, non-query arg, string (5)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_count__non_query_arg__string_5( Type documentType )
    {
        const string selector = "$[?count('string')>2]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"count, non-query arg, true (6)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_count__non_query_arg__true_6( Type documentType )
    {
        const string selector = "$[?count(true)>2]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"count, non-query arg, false (7)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_count__non_query_arg__false_7( Type documentType )
    {
        const string selector = "$[?count(false)>2]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"count, non-query arg, null (8)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_count__non_query_arg__null_8( Type documentType )
    {
        const string selector = "$[?count(null)>2]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"count, result must be compared (9)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_count__result_must_be_compared_9( Type documentType )
    {
        const string selector = "$[?count(@..*)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"count, no params (10)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_count__no_params_10( Type documentType )
    {
        const string selector = "$[?count()==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"count, too many params (11)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_count__too_many_params_11( Type documentType )
    {
        const string selector = "$[?count(@.a,@.b)==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"length, string data (12)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__string_data_12( Type documentType )
    {
        const string selector = "$[?length(@.a)>=2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab"
                  },
                  {
                    "a": "d"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"length, string data, unicode (13)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__string_data__unicode_13( Type documentType )
    {
        const string selector = "$[?length(@)==2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "☺",
                  "☺☺",
                  "☺☺☺",
                  "ж",
                  "жж",
                  "жжж",
                  "磨",
                  "阿美",
                  "形声字"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "☺☺",
                  "жж",
                  "阿美"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"length, length counts a supplementary Unicode character once (14)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__length_counts_a_supplementary_Unicode_character_once_14( Type documentType )
    {
        const string selector = "$[?length(@) == 1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "😀"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "😀"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"length, array data (15)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__array_data_15( Type documentType )
    {
        const string selector = "$[?length(@.a)>=2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": [
                      1,
                      2,
                      3
                    ]
                  },
                  {
                    "a": [
                      1
                    ]
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": [
                      1,
                      2,
                      3
                    ]
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"length, missing data (16)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__missing_data_16( Type documentType )
    {
        const string selector = "$[?length(@.a)>=2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "d": "f"
                  }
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

    [TestMethod( DisplayName = @"length, number arg (17)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__number_arg_17( Type documentType )
    {
        const string selector = "$[?length(1)>=2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "d": "f"
                  }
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

    [TestMethod( DisplayName = @"length, true arg (18)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__true_arg_18( Type documentType )
    {
        const string selector = "$[?length(true)>=2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "d": "f"
                  }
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

    [TestMethod( DisplayName = @"length, false arg (19)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__false_arg_19( Type documentType )
    {
        const string selector = "$[?length(false)>=2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "d": "f"
                  }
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

    [TestMethod( DisplayName = @"length, null arg (20)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__null_arg_20( Type documentType )
    {
        const string selector = "$[?length(null)>=2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "d": "f"
                  }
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

    [TestMethod( DisplayName = @"length, result must be compared (21)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__result_must_be_compared_21( Type documentType )
    {
        const string selector = "$[?length(@.a)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"length, no params (22)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__no_params_22( Type documentType )
    {
        const string selector = "$[?length()==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"length, too many params (23)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__too_many_params_23( Type documentType )
    {
        const string selector = "$[?length(@.a,@.b)==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"length, non-singular query arg (24)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__non_singular_query_arg_24( Type documentType )
    {
        const string selector = "$[?length(@.*)<3]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"length, arg is a function expression (25)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__arg_is_a_function_expression_25( Type documentType )
    {
        const string selector = "$.values[?length(@.a)==length(value($..c))]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "c": "cd",
                  "values": [
                    {
                      "a": "ab"
                    },
                    {
                      "a": "d"
                    }
                  ]
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"length, arg is special nothing (26)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__arg_is_special_nothing_26( Type documentType )
    {
        const string selector = "$[?length(value(@.a))>0]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab"
                  },
                  {
                    "c": "d"
                  },
                  {
                    "a": null
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"length, non-singular query arg, multiple index selectors (27)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__non_singular_query_arg__multiple_index_selectors_27( Type documentType )
    {
        const string selector = "$[?length(@[1, 2])<3]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"length, non-singular query arg, multiple name selectors (28)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_length__non_singular_query_arg__multiple_name_selectors_28( Type documentType )
    {
        const string selector = "$[?length(@['a', 'b'])<3]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"match, found match (29)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__found_match_29( Type documentType )
    {
        const string selector = "$[?match(@.a, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, double quotes (30)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__double_quotes_30( Type documentType )
    {
        const string selector = "$[?match(@.a, \"a.*\")]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, regex from the document (31)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__regex_from_the_document_31( Type documentType )
    {
        const string selector = "$.values[?match(@, $.regex)]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "regex": "b.?b",
                  "values": [
                    "abc",
                    "bcd",
                    "bab",
                    "bba",
                    "bbab",
                    "b",
                    true,
                    [],
                    {}
                  ]
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "bab"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, don't select match (32)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__don_t_select_match_32( Type documentType )
    {
        const string selector = "$[?!match(@.a, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab"
                  }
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

    [TestMethod( DisplayName = @"match, not a match (33)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__not_a_match_33( Type documentType )
    {
        const string selector = "$[?match(@.a, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "bc"
                  }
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

    [TestMethod( DisplayName = @"match, select non-match (34)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__select_non_match_34( Type documentType )
    {
        const string selector = "$[?!match(@.a, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "bc"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "bc"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, non-string first arg (35)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__non_string_first_arg_35( Type documentType )
    {
        const string selector = "$[?match(1, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "bc"
                  }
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

    [TestMethod( DisplayName = @"match, non-string second arg (36)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__non_string_second_arg_36( Type documentType )
    {
        const string selector = "$[?match(@.a, 1)]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "bc"
                  }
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

    [TestMethod( DisplayName = @"match, filter, match function, unicode char class, uppercase (37)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__filter__match_function__unicode_char_class__uppercase_37( Type documentType )
    {
        const string selector = "$[?match(@, '\\\\p{Lu}')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "ж",
                  "Ж",
                  "1",
                  "жЖ",
                  true,
                  [],
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "Ж"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, filter, match function, unicode char class negated, uppercase (38)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__filter__match_function__unicode_char_class_negated__uppercase_38( Type documentType )
    {
        const string selector = "$[?match(@, '\\\\P{Lu}')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "ж",
                  "Ж",
                  "1",
                  true,
                  [],
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ж",
                  "1"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, filter, match function, unicode, surrogate pair (39)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__filter__match_function__unicode__surrogate_pair_39( Type documentType )
    {
        const string selector = "$[?match(@, 'a.b')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "a𐄁b",
                  "ab",
                  "1",
                  true,
                  [],
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "a𐄁b"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, dot matcher on \u2028 (40)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__dot_matcher_on__u2028_40( Type documentType )
    {
        const string selector = "$[?match(@, '.')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "\u2028",
                  "\r",
                  "\n",
                  true,
                  [],
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "\u2028"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, dot matcher on \u2029 (41)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__dot_matcher_on__u2029_41( Type documentType )
    {
        const string selector = "$[?match(@, '.')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "\u2029",
                  "\r",
                  "\n",
                  true,
                  [],
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "\u2029"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, result cannot be compared (42)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__result_cannot_be_compared_42( Type documentType )
    {
        const string selector = "$[?match(@.a, 'a.*')==true]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"match, too few params (43)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__too_few_params_43( Type documentType )
    {
        const string selector = "$[?match(@.a)==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"match, too many params (44)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__too_many_params_44( Type documentType )
    {
        const string selector = "$[?match(@.a,@.b,@.c)==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"match, missing closing parenthesis (45)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__missing_closing_parenthesis_45( Type documentType )
    {
        const string selector = "$[?match(@.a, 'a.*']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"match, arg is a function expression (46)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__arg_is_a_function_expression_46( Type documentType )
    {
        const string selector = "$.values[?match(@.a, value($..['regex']))]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "regex": "a.*",
                  "values": [
                    {
                      "a": "ab"
                    },
                    {
                      "a": "ba"
                    }
                  ]
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, dot in character class (47)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__dot_in_character_class_47( Type documentType )
    {
        const string selector = "$[?match(@, 'a[.b]c')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "abc",
                  "a.c",
                  "axc"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "abc",
                  "a.c"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, escaped dot (48)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__escaped_dot_48( Type documentType )
    {
        const string selector = "$[?match(@, 'a\\\\.c')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "abc",
                  "a.c",
                  "axc"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "a.c"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, escaped backslash before dot (49)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__escaped_backslash_before_dot_49( Type documentType )
    {
        const string selector = "$[?match(@, 'a\\\\\\\\.c')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "abc",
                  "a.c",
                  "axc",
                  "a\\\u2028c"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "a\\\u2028c"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, escaped left square bracket (50)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__escaped_left_square_bracket_50( Type documentType )
    {
        const string selector = "$[?match(@, 'a\\\\[.c')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "abc",
                  "a.c",
                  "a[\u2028c"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "a[\u2028c"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, escaped right square bracket (51)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__escaped_right_square_bracket_51( Type documentType )
    {
        const string selector = "$[?match(@, 'a[\\\\].]c')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "abc",
                  "a.c",
                  "a\u2028c",
                  "a]c"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "a.c",
                  "a]c"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, anchored at the start (52)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__anchored_at_the_start_52( Type documentType )
    {
        const string selector = "$[?match(@, 'bc')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "abc",
                  "bc"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "bc"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, anchored at the end (53)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__anchored_at_the_end_53( Type documentType )
    {
        const string selector = "$[?match(@, 'ab')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "abc",
                  "ab"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, not matched before a trailing newline (54)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__not_matched_before_a_trailing_newline_54( Type documentType )
    {
        const string selector = "$[?match(@, 'ab')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "ab\n",
                  "ab"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, alternation (55)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__alternation_55( Type documentType )
    {
        const string selector = "$[?match(@, 'ab|cd')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "ab",
                  "cd",
                  "ac",
                  "abcd"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab",
                  "cd"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, alternation, anchored at the start (56)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__alternation__anchored_at_the_start_56( Type documentType )
    {
        const string selector = "$[?match(@, 'ab|cd')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "xcd",
                  "ab"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, alternation, anchored at the end (57)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__alternation__anchored_at_the_end_57( Type documentType )
    {
        const string selector = "$[?match(@, 'ab|cd')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "abx",
                  "cd"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "cd"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, single-char escapes in character class (58)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__single_char_escapes_in_character_class_58( Type documentType )
    {
        const string selector = "$[?match(@, '[\\\\n\\\\r\\\\t\\\\-\\\\^]')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "\n",
                  "\r",
                  "\t",
                  "-",
                  "^",
                  "n",
                  "r",
                  "t",
                  "\\"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "\n",
                  "\r",
                  "\t",
                  "-",
                  "^"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, caret is an ordinary character (59)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__caret_is_an_ordinary_character_59( Type documentType )
    {
        const string selector = "$[?match(@, '^ab.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "abc",
                  "axc",
                  "ab",
                  "xab",
                  "^abc",
                  "^ab"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "^abc",
                  "^ab"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, dollar is an ordinary character (60)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__dollar_is_an_ordinary_character_60( Type documentType )
    {
        const string selector = "$[?match(@, '.*bc$')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "abc",
                  "axc",
                  "ab",
                  "abcx",
                  "abc$",
                  "xbc$"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "abc$",
                  "xbc$"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, caret in the middle (61)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__caret_in_the_middle_61( Type documentType )
    {
        const string selector = "$[?match(@, 'a^b')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "a^b",
                  "ab",
                  "b"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "a^b"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"match, dollar in the middle (62)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_match__dollar_in_the_middle_62( Type documentType )
    {
        const string selector = "$[?match(@, 'a$b')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "a$b",
                  "ab",
                  "a"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "a$b"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, at the end (63)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__at_the_end_63( Type documentType )
    {
        const string selector = "$[?search(@.a, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "the end is ab"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "the end is ab"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, double quotes (64)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__double_quotes_64( Type documentType )
    {
        const string selector = "$[?search(@.a, \"a.*\")]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "the end is ab"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "the end is ab"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, at the start (65)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__at_the_start_65( Type documentType )
    {
        const string selector = "$[?search(@.a, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab is at the start"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "ab is at the start"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, in the middle (66)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__in_the_middle_66( Type documentType )
    {
        const string selector = "$[?search(@.a, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "contains two matches"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "contains two matches"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, regex from the document (67)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__regex_from_the_document_67( Type documentType )
    {
        const string selector = "$.values[?search(@, $.regex)]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "regex": "b.?b",
                  "values": [
                    "abc",
                    "bcd",
                    "bab",
                    "bba",
                    "bbab",
                    "b",
                    true,
                    [],
                    {}
                  ]
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "bab",
                  "bba",
                  "bbab"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, don't select match (68)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__don_t_select_match_68( Type documentType )
    {
        const string selector = "$[?!search(@.a, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "contains two matches"
                  }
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

    [TestMethod( DisplayName = @"search, not a match (69)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__not_a_match_69( Type documentType )
    {
        const string selector = "$[?search(@.a, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "bc"
                  }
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

    [TestMethod( DisplayName = @"search, select non-match (70)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__select_non_match_70( Type documentType )
    {
        const string selector = "$[?!search(@.a, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "bc"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "bc"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, non-string first arg (71)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__non_string_first_arg_71( Type documentType )
    {
        const string selector = "$[?search(1, 'a.*')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "bc"
                  }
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

    [TestMethod( DisplayName = @"search, non-string second arg (72)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__non_string_second_arg_72( Type documentType )
    {
        const string selector = "$[?search(@.a, 1)]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "bc"
                  }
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

    [TestMethod( DisplayName = @"search, filter, search function, unicode char class, uppercase (73)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__filter__search_function__unicode_char_class__uppercase_73( Type documentType )
    {
        const string selector = "$[?search(@, '\\\\p{Lu}')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "ж",
                  "Ж",
                  "1",
                  "жЖ",
                  true,
                  [],
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "Ж",
                  "жЖ"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, filter, search function, unicode char class negated, uppercase (74)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__filter__search_function__unicode_char_class_negated__uppercase_74( Type documentType )
    {
        const string selector = "$[?search(@, '\\\\P{Lu}')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "ж",
                  "Ж",
                  "1",
                  true,
                  [],
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ж",
                  "1"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, filter, search function, unicode, surrogate pair (75)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__filter__search_function__unicode__surrogate_pair_75( Type documentType )
    {
        const string selector = "$[?search(@, 'a.b')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "a𐄁bc",
                  "abc",
                  "1",
                  true,
                  [],
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "a𐄁bc"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, dot matcher on \u2028 (76)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__dot_matcher_on__u2028_76( Type documentType )
    {
        const string selector = "$[?search(@, '.')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "\u2028",
                  "\r\u2028\n",
                  "\r",
                  "\n",
                  true,
                  [],
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "\u2028",
                  "\r\u2028\n"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, dot matcher on \u2029 (77)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__dot_matcher_on__u2029_77( Type documentType )
    {
        const string selector = "$[?search(@, '.')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "\u2029",
                  "\r\u2029\n",
                  "\r",
                  "\n",
                  true,
                  [],
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "\u2029",
                  "\r\u2029\n"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, result cannot be compared (78)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__result_cannot_be_compared_78( Type documentType )
    {
        const string selector = "$[?search(@.a, 'a.*')==true]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"search, too few params (79)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__too_few_params_79( Type documentType )
    {
        const string selector = "$[?search(@.a)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"search, too many params (80)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__too_many_params_80( Type documentType )
    {
        const string selector = "$[?search(@.a,@.b,@.c)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"search, arg is a function expression (81)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__arg_is_a_function_expression_81( Type documentType )
    {
        const string selector = "$.values[?search(@, value($..['regex']))]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "regex": "b.?b",
                  "values": [
                    "abc",
                    "bcd",
                    "bab",
                    "bba",
                    "bbab",
                    "b",
                    true,
                    [],
                    {}
                  ]
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "bab",
                  "bba",
                  "bbab"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, dot in character class (82)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__dot_in_character_class_82( Type documentType )
    {
        const string selector = "$[?search(@, 'a[.b]c')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "x abc y",
                  "x a.c y",
                  "x axc y"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "x abc y",
                  "x a.c y"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, escaped dot (83)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__escaped_dot_83( Type documentType )
    {
        const string selector = "$[?search(@, 'a\\\\.c')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "x abc y",
                  "x a.c y",
                  "x axc y"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "x a.c y"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, escaped backslash before dot (84)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__escaped_backslash_before_dot_84( Type documentType )
    {
        const string selector = "$[?search(@, 'a\\\\\\\\.c')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "x abc y",
                  "x a.c y",
                  "x axc y",
                  "x a\\\u2028c y"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "x a\\\u2028c y"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, escaped left square bracket (85)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__escaped_left_square_bracket_85( Type documentType )
    {
        const string selector = "$[?search(@, 'a\\\\[.c')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "x abc y",
                  "x a.c y",
                  "x a[\u2028c y"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "x a[\u2028c y"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, escaped right square bracket (86)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__escaped_right_square_bracket_86( Type documentType )
    {
        const string selector = "$[?search(@, 'a[\\\\].]c')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "x abc y",
                  "x a.c y",
                  "x a\u2028c y",
                  "x a]c y"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "x a.c y",
                  "x a]c y"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, caret is an ordinary character (87)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__caret_is_an_ordinary_character_87( Type documentType )
    {
        const string selector = "$[?search(@, '^b')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "abc",
                  "bc",
                  "a^bc"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "a^bc"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, dollar is an ordinary character (88)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__dollar_is_an_ordinary_character_88( Type documentType )
    {
        const string selector = "$[?search(@, 'b$')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "ab",
                  "ab$c",
                  "b"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab$c"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, alternation (89)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__alternation_89( Type documentType )
    {
        const string selector = "$[?search(@, 'ab|cd')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "xabx",
                  "xcdx",
                  "xacx"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "xabx",
                  "xcdx"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"search, single-char escapes in character class (90)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_search__single_char_escapes_in_character_class_90( Type documentType )
    {
        const string selector = "$[?search(@, '[\\\\n\\\\r\\\\t\\\\-\\\\^]')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "a\nb",
                  "a\rb",
                  "a\tb",
                  "a-b",
                  "a^b",
                  "anrtb",
                  "a\\b"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "a\nb",
                  "a\rb",
                  "a\tb",
                  "a-b",
                  "a^b"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"value, single-value nodelist (91)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_value__single_value_nodelist_91( Type documentType )
    {
        const string selector = "$[?value(@.*)==4]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  [
                    4
                  ],
                  {
                    "foo": 4
                  },
                  [
                    5
                  ],
                  {
                    "foo": 5
                  },
                  4
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  [
                    4
                  ],
                  {
                    "foo": 4
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"value, multi-value nodelist (92)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_value__multi_value_nodelist_92( Type documentType )
    {
        const string selector = "$[?value(@.*)==4]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  [
                    4,
                    4
                  ],
                  {
                    "foo": 4,
                    "bar": 4
                  }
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

    [TestMethod( DisplayName = @"value, too few params (93)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_value__too_few_params_93( Type documentType )
    {
        const string selector = "$[?value()==4]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"value, too many params (94)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_value__too_many_params_94( Type documentType )
    {
        const string selector = "$[?value(@.a,@.b)==4]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"value, result must be compared (95)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_value__result_must_be_compared_95( Type documentType )
    {
        const string selector = "$[?value(@.a)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }
}


