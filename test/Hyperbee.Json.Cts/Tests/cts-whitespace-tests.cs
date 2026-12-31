// This file was auto generated.

using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Cts.TestSupport;
using AssertExtensions = Hyperbee.Json.Cts.TestSupport.AssertExtensions;

namespace Hyperbee.Json.Cts.Tests;

[TestClass]
public class CtsWhitespaceTest
{
    [TestMethod( DisplayName = @"filter, nonbreaking space before a segment is invalid (1)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__nonbreaking_space_before_a_segment_is_invalid_1( Type documentType )
    {
        const string selector = "$ .a";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"filter, space between question mark and expression (2)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__space_between_question_mark_and_expression_2( Type documentType )
    {
        const string selector = "$[? @.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, newline between question mark and expression (3)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__newline_between_question_mark_and_expression_3( Type documentType )
    {
        const string selector = "$[?\n@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, tab between question mark and expression (4)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__tab_between_question_mark_and_expression_4( Type documentType )
    {
        const string selector = "$[?\t@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, return between question mark and expression (5)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__return_between_question_mark_and_expression_5( Type documentType )
    {
        const string selector = "$[?\r@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, space between question mark and parenthesized expression (6)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__space_between_question_mark_and_parenthesized_expression_6( Type documentType )
    {
        const string selector = "$[? (@.a)]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, newline between question mark and parenthesized expression (7)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__newline_between_question_mark_and_parenthesized_expression_7( Type documentType )
    {
        const string selector = "$[?\n(@.a)]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, tab between question mark and parenthesized expression (8)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__tab_between_question_mark_and_parenthesized_expression_8( Type documentType )
    {
        const string selector = "$[?\t(@.a)]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, return between question mark and parenthesized expression (9)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__return_between_question_mark_and_parenthesized_expression_9( Type documentType )
    {
        const string selector = "$[?\r(@.a)]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, space between parenthesized expression and bracket (10)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__space_between_parenthesized_expression_and_bracket_10( Type documentType )
    {
        const string selector = "$[?(@.a) ]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, newline between parenthesized expression and bracket (11)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__newline_between_parenthesized_expression_and_bracket_11( Type documentType )
    {
        const string selector = "$[?(@.a)\n]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, tab between parenthesized expression and bracket (12)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__tab_between_parenthesized_expression_and_bracket_12( Type documentType )
    {
        const string selector = "$[?(@.a)\t]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, return between parenthesized expression and bracket (13)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__return_between_parenthesized_expression_and_bracket_13( Type documentType )
    {
        const string selector = "$[?(@.a)\r]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, space between bracket and question mark (14)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__space_between_bracket_and_question_mark_14( Type documentType )
    {
        const string selector = "$[ ?@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, newline between bracket and question mark (15)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__newline_between_bracket_and_question_mark_15( Type documentType )
    {
        const string selector = "$[\n?@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, tab between bracket and question mark (16)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__tab_between_bracket_and_question_mark_16( Type documentType )
    {
        const string selector = "$[\t?@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, return between bracket and question mark (17)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__return_between_bracket_and_question_mark_17( Type documentType )
    {
        const string selector = "$[\r?@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"filter, space before the closing parenthesis of a comparison (18)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__space_before_the_closing_parenthesis_of_a_comparison_18( Type documentType )
    {
        const string selector = "$[?(1 == 1 )]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  0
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

    [TestMethod( DisplayName = @"filter, trailing space after the final segment is invalid (19)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__trailing_space_after_the_final_segment_is_invalid_19( Type documentType )
    {
        const string selector = "$.a ";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"filter, space inside a singular index segment is invalid (20)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__space_inside_a_singular_index_segment_is_invalid_20( Type documentType )
    {
        const string selector = "$[?@[ 0 ] == 1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"filter, space inside a singular name segment is invalid (21)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter__space_inside_a_singular_name_segment_is_invalid_21( Type documentType )
    {
        const string selector = "$[?@['a' ] == 1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"functions, space between function name and parenthesis (22)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__space_between_function_name_and_parenthesis_22( Type documentType )
    {
        const string selector = "$[?count (@.*)==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"functions, newline between function name and parenthesis (23)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__newline_between_function_name_and_parenthesis_23( Type documentType )
    {
        const string selector = "$[?count\n(@.*)==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"functions, tab between function name and parenthesis (24)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__tab_between_function_name_and_parenthesis_24( Type documentType )
    {
        const string selector = "$[?count\t(@.*)==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"functions, return between function name and parenthesis (25)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__return_between_function_name_and_parenthesis_25( Type documentType )
    {
        const string selector = "$[?count\r(@.*)==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"functions, space between parenthesis and arg (26)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__space_between_parenthesis_and_arg_26( Type documentType )
    {
        const string selector = "$[?count( @.*)==1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, newline between parenthesis and arg (27)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__newline_between_parenthesis_and_arg_27( Type documentType )
    {
        const string selector = "$[?count(\n@.*)==1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, tab between parenthesis and arg (28)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__tab_between_parenthesis_and_arg_28( Type documentType )
    {
        const string selector = "$[?count(\t@.*)==1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, return between parenthesis and arg (29)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__return_between_parenthesis_and_arg_29( Type documentType )
    {
        const string selector = "$[?count(\r@.*)==1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, space between arg and comma (30)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__space_between_arg_and_comma_30( Type documentType )
    {
        const string selector = "$[?search(@ ,'[a-z]+')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "foo",
                  "123"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, newline between arg and comma (31)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__newline_between_arg_and_comma_31( Type documentType )
    {
        const string selector = "$[?search(@\n,'[a-z]+')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "foo",
                  "123"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, tab between arg and comma (32)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__tab_between_arg_and_comma_32( Type documentType )
    {
        const string selector = "$[?search(@\t,'[a-z]+')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "foo",
                  "123"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, return between arg and comma (33)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__return_between_arg_and_comma_33( Type documentType )
    {
        const string selector = "$[?search(@\r,'[a-z]+')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "foo",
                  "123"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, space between comma and arg (34)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__space_between_comma_and_arg_34( Type documentType )
    {
        const string selector = "$[?search(@, '[a-z]+')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "foo",
                  "123"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, newline between comma and arg (35)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__newline_between_comma_and_arg_35( Type documentType )
    {
        const string selector = "$[?search(@,\n'[a-z]+')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "foo",
                  "123"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, tab between comma and arg (36)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__tab_between_comma_and_arg_36( Type documentType )
    {
        const string selector = "$[?search(@,\t'[a-z]+')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "foo",
                  "123"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, return between comma and arg (37)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__return_between_comma_and_arg_37( Type documentType )
    {
        const string selector = "$[?search(@,\r'[a-z]+')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "foo",
                  "123"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, space between arg and parenthesis (38)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__space_between_arg_and_parenthesis_38( Type documentType )
    {
        const string selector = "$[?count(@.* )==1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, newline between arg and parenthesis (39)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__newline_between_arg_and_parenthesis_39( Type documentType )
    {
        const string selector = "$[?count(@.*\n)==1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, tab between arg and parenthesis (40)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__tab_between_arg_and_parenthesis_40( Type documentType )
    {
        const string selector = "$[?count(@.*\t)==1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, return between arg and parenthesis (41)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__return_between_arg_and_parenthesis_41( Type documentType )
    {
        const string selector = "$[?count(@.*\r)==1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, spaces in a relative singular selector (42)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__spaces_in_a_relative_singular_selector_42( Type documentType )
    {
        const string selector = "$[?length(@ .a .b) == 3]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": {
                      "b": "foo"
                    }
                  },
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": {
                      "b": "foo"
                    }
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, newlines in a relative singular selector (43)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__newlines_in_a_relative_singular_selector_43( Type documentType )
    {
        const string selector = "$[?length(@\n.a\n.b) == 3]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": {
                      "b": "foo"
                    }
                  },
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": {
                      "b": "foo"
                    }
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, tabs in a relative singular selector (44)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__tabs_in_a_relative_singular_selector_44( Type documentType )
    {
        const string selector = "$[?length(@\t.a\t.b) == 3]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": {
                      "b": "foo"
                    }
                  },
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": {
                      "b": "foo"
                    }
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, returns in a relative singular selector (45)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__returns_in_a_relative_singular_selector_45( Type documentType )
    {
        const string selector = "$[?length(@\r.a\r.b) == 3]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": {
                      "b": "foo"
                    }
                  },
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": {
                      "b": "foo"
                    }
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, spaces in an absolute singular selector (46)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__spaces_in_an_absolute_singular_selector_46( Type documentType )
    {
        const string selector = "$..[?length(@)==length($ [0] .a)]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "foo"
                  },
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, newlines in an absolute singular selector (47)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__newlines_in_an_absolute_singular_selector_47( Type documentType )
    {
        const string selector = "$..[?length(@)==length($\n[0]\n.a)]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "foo"
                  },
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, tabs in an absolute singular selector (48)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__tabs_in_an_absolute_singular_selector_48( Type documentType )
    {
        const string selector = "$..[?length(@)==length($\t[0]\t.a)]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "foo"
                  },
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"functions, returns in an absolute singular selector (49)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_functions__returns_in_an_absolute_singular_selector_49( Type documentType )
    {
        const string selector = "$..[?length(@)==length($\r[0]\r.a)]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "foo"
                  },
                  {}
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "foo"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space before || (50)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_before____50( Type documentType )
    {
        const string selector = "$[?@.a ||@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "c": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline before || (51)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_before____51( Type documentType )
    {
        const string selector = "$[?@.a\n||@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "c": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab before || (52)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_before____52( Type documentType )
    {
        const string selector = "$[?@.a\t||@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "c": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return before || (53)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_before____53( Type documentType )
    {
        const string selector = "$[?@.a\r||@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "c": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space after || (54)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_after____54( Type documentType )
    {
        const string selector = "$[?@.a|| @.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "c": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline after || (55)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_after____55( Type documentType )
    {
        const string selector = "$[?@.a||\n@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "c": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab after || (56)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_after____56( Type documentType )
    {
        const string selector = "$[?@.a||\t@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "c": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return after || (57)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_after____57( Type documentType )
    {
        const string selector = "$[?@.a||\r@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "c": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space before && (58)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_before____58( Type documentType )
    {
        const string selector = "$[?@.a &&@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline before && (59)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_before____59( Type documentType )
    {
        const string selector = "$[?@.a\n&&@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab before && (60)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_before____60( Type documentType )
    {
        const string selector = "$[?@.a\t&&@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return before && (61)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_before____61( Type documentType )
    {
        const string selector = "$[?@.a\r&&@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space after && (62)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_after____62( Type documentType )
    {
        const string selector = "$[?@.a&& @.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline after && (63)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_after____63( Type documentType )
    {
        const string selector = "$[?@.a&& @.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab after && (64)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_after____64( Type documentType )
    {
        const string selector = "$[?@.a&& @.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return after && (65)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_after____65( Type documentType )
    {
        const string selector = "$[?@.a&& @.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space before == (66)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_before____66( Type documentType )
    {
        const string selector = "$[?@.a ==@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline before == (67)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_before____67( Type documentType )
    {
        const string selector = "$[?@.a\n==@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab before == (68)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_before____68( Type documentType )
    {
        const string selector = "$[?@.a\t==@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return before == (69)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_before____69( Type documentType )
    {
        const string selector = "$[?@.a\r==@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space after == (70)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_after____70( Type documentType )
    {
        const string selector = "$[?@.a== @.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline after == (71)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_after____71( Type documentType )
    {
        const string selector = "$[?@.a==\n@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab after == (72)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_after____72( Type documentType )
    {
        const string selector = "$[?@.a==\t@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return after == (73)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_after____73( Type documentType )
    {
        const string selector = "$[?@.a==\r@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space before != (74)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_before____74( Type documentType )
    {
        const string selector = "$[?@.a !=@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline before != (75)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_before____75( Type documentType )
    {
        const string selector = "$[?@.a\n!=@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab before != (76)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_before____76( Type documentType )
    {
        const string selector = "$[?@.a\t!=@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return before != (77)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_before____77( Type documentType )
    {
        const string selector = "$[?@.a\r!=@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space after != (78)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_after____78( Type documentType )
    {
        const string selector = "$[?@.a!= @.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline after != (79)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_after____79( Type documentType )
    {
        const string selector = "$[?@.a!=\n@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab after != (80)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_after____80( Type documentType )
    {
        const string selector = "$[?@.a!=\t@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return after != (81)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_after____81( Type documentType )
    {
        const string selector = "$[?@.a!=\r@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space before < (82)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_before___82( Type documentType )
    {
        const string selector = "$[?@.a <@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline before < (83)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_before___83( Type documentType )
    {
        const string selector = "$[?@.a\n<@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab before < (84)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_before___84( Type documentType )
    {
        const string selector = "$[?@.a\t<@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return before < (85)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_before___85( Type documentType )
    {
        const string selector = "$[?@.a\r<@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space after < (86)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_after___86( Type documentType )
    {
        const string selector = "$[?@.a< @.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline after < (87)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_after___87( Type documentType )
    {
        const string selector = "$[?@.a<\n@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab after < (88)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_after___88( Type documentType )
    {
        const string selector = "$[?@.a<\t@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return after < (89)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_after___89( Type documentType )
    {
        const string selector = "$[?@.a<\r@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space before > (90)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_before___90( Type documentType )
    {
        const string selector = "$[?@.b >@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline before > (91)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_before___91( Type documentType )
    {
        const string selector = "$[?@.b\n>@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab before > (92)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_before___92( Type documentType )
    {
        const string selector = "$[?@.b\t>@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return before > (93)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_before___93( Type documentType )
    {
        const string selector = "$[?@.b\r>@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space after > (94)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_after___94( Type documentType )
    {
        const string selector = "$[?@.b> @.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline after > (95)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_after___95( Type documentType )
    {
        const string selector = "$[?@.b>\n@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab after > (96)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_after___96( Type documentType )
    {
        const string selector = "$[?@.b>\t@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return after > (97)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_after___97( Type documentType )
    {
        const string selector = "$[?@.b>\r@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space before <= (98)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_before____98( Type documentType )
    {
        const string selector = "$[?@.a <=@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline before <= (99)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_before____99( Type documentType )
    {
        const string selector = "$[?@.a\n<=@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab before <= (100)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_before____100( Type documentType )
    {
        const string selector = "$[?@.a\t<=@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return before <= (101)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_before____101( Type documentType )
    {
        const string selector = "$[?@.a\r<=@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space after <= (102)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_after____102( Type documentType )
    {
        const string selector = "$[?@.a<= @.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline after <= (103)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_after____103( Type documentType )
    {
        const string selector = "$[?@.a<=\n@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab after <= (104)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_after____104( Type documentType )
    {
        const string selector = "$[?@.a<=\t@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return after <= (105)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_after____105( Type documentType )
    {
        const string selector = "$[?@.a<=\r@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space before >= (106)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_before____106( Type documentType )
    {
        const string selector = "$[?@.b >=@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline before >= (107)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_before____107( Type documentType )
    {
        const string selector = "$[?@.b\n>=@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab before >= (108)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_before____108( Type documentType )
    {
        const string selector = "$[?@.b\t>=@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return before >= (109)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_before____109( Type documentType )
    {
        const string selector = "$[?@.b\r>=@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space after >= (110)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_after____110( Type documentType )
    {
        const string selector = "$[?@.b>= @.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline after >= (111)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_after____111( Type documentType )
    {
        const string selector = "$[?@.b>=\n@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab after >= (112)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_after____112( Type documentType )
    {
        const string selector = "$[?@.b>=\t@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return after >= (113)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_after____113( Type documentType )
    {
        const string selector = "$[?@.b>=\r@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 2,
                    "b": 1
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space between logical not and test expression (114)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_between_logical_not_and_test_expression_114( Type documentType )
    {
        const string selector = "$[?! @.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "d": "f"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline between logical not and test expression (115)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_between_logical_not_and_test_expression_115( Type documentType )
    {
        const string selector = "$[?!\n@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "d": "f"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab between logical not and test expression (116)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_between_logical_not_and_test_expression_116( Type documentType )
    {
        const string selector = "$[?!\t@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "d": "f"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return between logical not and test expression (117)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_between_logical_not_and_test_expression_117( Type documentType )
    {
        const string selector = "$[?!\r@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "d": "f"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, space between logical not and parenthesized expression (118)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__space_between_logical_not_and_parenthesized_expression_118( Type documentType )
    {
        const string selector = "$[?! (@.a=='b')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "a": "b",
                    "d": "f"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, newline between logical not and parenthesized expression (119)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__newline_between_logical_not_and_parenthesized_expression_119( Type documentType )
    {
        const string selector = "$[?!\n(@.a=='b')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "a": "b",
                    "d": "f"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, tab between logical not and parenthesized expression (120)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__tab_between_logical_not_and_parenthesized_expression_120( Type documentType )
    {
        const string selector = "$[?!\t(@.a=='b')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "a": "b",
                    "d": "f"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"operators, return between logical not and parenthesized expression (121)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_operators__return_between_logical_not_and_parenthesized_expression_121( Type documentType )
    {
        const string selector = "$[?!\r(@.a=='b')]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "a": "b",
                    "d": "f"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "a",
                    "d": "e"
                  },
                  {
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"selectors, space between root and bracket (122)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__space_between_root_and_bracket_122( Type documentType )
    {
        const string selector = "$ ['a']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, newline between root and bracket (123)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__newline_between_root_and_bracket_123( Type documentType )
    {
        const string selector = "$\n['a']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, tab between root and bracket (124)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__tab_between_root_and_bracket_124( Type documentType )
    {
        const string selector = "$\t['a']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, return between root and bracket (125)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__return_between_root_and_bracket_125( Type documentType )
    {
        const string selector = "$\r['a']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, space between bracket and bracket (126)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__space_between_bracket_and_bracket_126( Type documentType )
    {
        const string selector = "$['a'] ['b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": {
                    "b": "ab"
                  }
                }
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

    [TestMethod( DisplayName = @"selectors, newline between bracket and bracket (127)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__newline_between_bracket_and_bracket_127( Type documentType )
    {
        const string selector = "$['a'] \n['b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": {
                    "b": "ab"
                  }
                }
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

    [TestMethod( DisplayName = @"selectors, tab between bracket and bracket (128)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__tab_between_bracket_and_bracket_128( Type documentType )
    {
        const string selector = "$['a'] \t['b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": {
                    "b": "ab"
                  }
                }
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

    [TestMethod( DisplayName = @"selectors, return between bracket and bracket (129)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__return_between_bracket_and_bracket_129( Type documentType )
    {
        const string selector = "$['a'] \r['b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": {
                    "b": "ab"
                  }
                }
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

    [TestMethod( DisplayName = @"selectors, space between root and dot (130)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__space_between_root_and_dot_130( Type documentType )
    {
        const string selector = "$ .a";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, newline between root and dot (131)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__newline_between_root_and_dot_131( Type documentType )
    {
        const string selector = "$\n.a";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, tab between root and dot (132)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__tab_between_root_and_dot_132( Type documentType )
    {
        const string selector = "$\t.a";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, return between root and dot (133)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__return_between_root_and_dot_133( Type documentType )
    {
        const string selector = "$\r.a";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, space between dot and name (134)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__space_between_dot_and_name_134( Type documentType )
    {
        const string selector = "$. a";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"selectors, newline between dot and name (135)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__newline_between_dot_and_name_135( Type documentType )
    {
        const string selector = "$.\na";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"selectors, tab between dot and name (136)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__tab_between_dot_and_name_136( Type documentType )
    {
        const string selector = "$.\ta";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"selectors, return between dot and name (137)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__return_between_dot_and_name_137( Type documentType )
    {
        const string selector = "$.\ra";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"selectors, space between recursive descent and name (138)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__space_between_recursive_descent_and_name_138( Type documentType )
    {
        const string selector = "$.. a";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"selectors, newline between recursive descent and name (139)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__newline_between_recursive_descent_and_name_139( Type documentType )
    {
        const string selector = "$..\na";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"selectors, tab between recursive descent and name (140)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__tab_between_recursive_descent_and_name_140( Type documentType )
    {
        const string selector = "$..\ta";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"selectors, return between recursive descent and name (141)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__return_between_recursive_descent_and_name_141( Type documentType )
    {
        const string selector = "$..\ra";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"selectors, space between bracket and selector (142)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__space_between_bracket_and_selector_142( Type documentType )
    {
        const string selector = "$[ 'a']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, newline between bracket and selector (143)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__newline_between_bracket_and_selector_143( Type documentType )
    {
        const string selector = "$[\n'a']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, tab between bracket and selector (144)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__tab_between_bracket_and_selector_144( Type documentType )
    {
        const string selector = "$[\t'a']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, return between bracket and selector (145)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__return_between_bracket_and_selector_145( Type documentType )
    {
        const string selector = "$[\r'a']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, space between selector and bracket (146)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__space_between_selector_and_bracket_146( Type documentType )
    {
        const string selector = "$['a' ]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, newline between selector and bracket (147)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__newline_between_selector_and_bracket_147( Type documentType )
    {
        const string selector = "$['a'\n]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, tab between selector and bracket (148)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__tab_between_selector_and_bracket_148( Type documentType )
    {
        const string selector = "$['a'\t]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, return between selector and bracket (149)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__return_between_selector_and_bracket_149( Type documentType )
    {
        const string selector = "$['a'\r]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab"
                }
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

    [TestMethod( DisplayName = @"selectors, space between selector and comma (150)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__space_between_selector_and_comma_150( Type documentType )
    {
        const string selector = "$['a' ,'b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab",
                  "b": "bc"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab",
                  "bc"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"selectors, newline between selector and comma (151)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__newline_between_selector_and_comma_151( Type documentType )
    {
        const string selector = "$['a'\n,'b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab",
                  "b": "bc"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab",
                  "bc"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"selectors, tab between selector and comma (152)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__tab_between_selector_and_comma_152( Type documentType )
    {
        const string selector = "$['a'\t,'b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab",
                  "b": "bc"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab",
                  "bc"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"selectors, return between selector and comma (153)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__return_between_selector_and_comma_153( Type documentType )
    {
        const string selector = "$['a'\r,'b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab",
                  "b": "bc"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab",
                  "bc"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"selectors, space between comma and selector (154)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__space_between_comma_and_selector_154( Type documentType )
    {
        const string selector = "$['a', 'b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab",
                  "b": "bc"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab",
                  "bc"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"selectors, newline between comma and selector (155)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__newline_between_comma_and_selector_155( Type documentType )
    {
        const string selector = "$['a',\n'b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab",
                  "b": "bc"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab",
                  "bc"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"selectors, tab between comma and selector (156)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__tab_between_comma_and_selector_156( Type documentType )
    {
        const string selector = "$['a',\t'b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab",
                  "b": "bc"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab",
                  "bc"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"selectors, return between comma and selector (157)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_selectors__return_between_comma_and_selector_157( Type documentType )
    {
        const string selector = "$['a',\r'b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "ab",
                  "b": "bc"
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "ab",
                  "bc"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, space between start and colon (158)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__space_between_start_and_colon_158( Type documentType )
    {
        const string selector = "$[1 :5:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, newline between start and colon (159)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__newline_between_start_and_colon_159( Type documentType )
    {
        const string selector = "$[1\n:5:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, tab between start and colon (160)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__tab_between_start_and_colon_160( Type documentType )
    {
        const string selector = "$[1\t:5:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, return between start and colon (161)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__return_between_start_and_colon_161( Type documentType )
    {
        const string selector = "$[1\r:5:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, space between colon and end (162)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__space_between_colon_and_end_162( Type documentType )
    {
        const string selector = "$[1: 5:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, newline between colon and end (163)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__newline_between_colon_and_end_163( Type documentType )
    {
        const string selector = "$[1:\n5:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, tab between colon and end (164)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__tab_between_colon_and_end_164( Type documentType )
    {
        const string selector = "$[1:\t5:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, return between colon and end (165)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__return_between_colon_and_end_165( Type documentType )
    {
        const string selector = "$[1:\r5:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, space between end and colon (166)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__space_between_end_and_colon_166( Type documentType )
    {
        const string selector = "$[1:5 :2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, newline between end and colon (167)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__newline_between_end_and_colon_167( Type documentType )
    {
        const string selector = "$[1:5\n:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, tab between end and colon (168)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__tab_between_end_and_colon_168( Type documentType )
    {
        const string selector = "$[1:5\t:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, return between end and colon (169)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__return_between_end_and_colon_169( Type documentType )
    {
        const string selector = "$[1:5\r:2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, space between colon and step (170)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__space_between_colon_and_step_170( Type documentType )
    {
        const string selector = "$[1:5: 2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, newline between colon and step (171)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__newline_between_colon_and_step_171( Type documentType )
    {
        const string selector = "$[1:5:\n2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, tab between colon and step (172)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__tab_between_colon_and_step_172( Type documentType )
    {
        const string selector = "$[1:5:\t2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"slice, return between colon and step (173)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_slice__return_between_colon_and_step_173( Type documentType )
    {
        const string selector = "$[1:5:\r2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  2,
                  3,
                  4,
                  5,
                  6
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2,
                  4
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }
}


