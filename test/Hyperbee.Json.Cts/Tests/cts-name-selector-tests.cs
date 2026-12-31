// This file was auto generated.

using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Cts.TestSupport;
using AssertExtensions = Hyperbee.Json.Cts.TestSupport.AssertExtensions;

namespace Hyperbee.Json.Cts.Tests;

[TestClass]
public class CtsNameSelectorTest
{
    [TestMethod( DisplayName = @"double quotes (1)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes_1( Type documentType )
    {
        const string selector = "$[\"a\"]";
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

    [TestMethod( DisplayName = @"double quotes, absent data (2)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__absent_data_2( Type documentType )
    {
        const string selector = "$[\"c\"]";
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

    [TestMethod( DisplayName = @"double quotes, array data (3)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__array_data_3( Type documentType )
    {
        const string selector = "$[\"a\"]";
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

    [TestMethod( DisplayName = @"name, double quotes, contains single quote (4)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name__double_quotes__contains_single_quote_4( Type documentType )
    {
        const string selector = "$[\"a'\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a'": "A",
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

    [TestMethod( DisplayName = @"name, double quotes, nested (5)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name__double_quotes__nested_5( Type documentType )
    {
        const string selector = "$[\"a\"][\"b\"][\"c\"]";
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

    [TestMethod( DisplayName = @"double quotes, embedded U+0000 (6)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0000_6( Type documentType )
    {
        const string selector = "$[\"\u0000\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0001 (7)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0001_7( Type documentType )
    {
        const string selector = "$[\"\u0001\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0002 (8)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0002_8( Type documentType )
    {
        const string selector = "$[\"\u0002\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0003 (9)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0003_9( Type documentType )
    {
        const string selector = "$[\"\u0003\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0004 (10)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0004_10( Type documentType )
    {
        const string selector = "$[\"\u0004\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0005 (11)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0005_11( Type documentType )
    {
        const string selector = "$[\"\u0005\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0006 (12)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0006_12( Type documentType )
    {
        const string selector = "$[\"\u0006\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0007 (13)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0007_13( Type documentType )
    {
        const string selector = "$[\"\u0007\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0008 (14)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0008_14( Type documentType )
    {
        const string selector = "$[\"\b\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0009 (15)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0009_15( Type documentType )
    {
        const string selector = "$[\"\t\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+000A (16)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_000A_16( Type documentType )
    {
        const string selector = "$[\"\n\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+000B (17)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_000B_17( Type documentType )
    {
        const string selector = "$[\"\u000b\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+000C (18)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_000C_18( Type documentType )
    {
        const string selector = "$[\"\f\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+000D (19)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_000D_19( Type documentType )
    {
        const string selector = "$[\"\r\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+000E (20)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_000E_20( Type documentType )
    {
        const string selector = "$[\"\u000e\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+000F (21)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_000F_21( Type documentType )
    {
        const string selector = "$[\"\u000f\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0010 (22)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0010_22( Type documentType )
    {
        const string selector = "$[\"\u0010\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0011 (23)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0011_23( Type documentType )
    {
        const string selector = "$[\"\u0011\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0012 (24)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0012_24( Type documentType )
    {
        const string selector = "$[\"\u0012\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0013 (25)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0013_25( Type documentType )
    {
        const string selector = "$[\"\u0013\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0014 (26)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0014_26( Type documentType )
    {
        const string selector = "$[\"\u0014\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0015 (27)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0015_27( Type documentType )
    {
        const string selector = "$[\"\u0015\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0016 (28)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0016_28( Type documentType )
    {
        const string selector = "$[\"\u0016\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0017 (29)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0017_29( Type documentType )
    {
        const string selector = "$[\"\u0017\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0018 (30)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0018_30( Type documentType )
    {
        const string selector = "$[\"\u0018\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0019 (31)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0019_31( Type documentType )
    {
        const string selector = "$[\"\u0019\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+001A (32)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_001A_32( Type documentType )
    {
        const string selector = "$[\"\u001a\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+001B (33)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_001B_33( Type documentType )
    {
        const string selector = "$[\"\u001b\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+001C (34)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_001C_34( Type documentType )
    {
        const string selector = "$[\"\u001c\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+001D (35)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_001D_35( Type documentType )
    {
        const string selector = "$[\"\u001d\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+001E (36)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_001E_36( Type documentType )
    {
        const string selector = "$[\"\u001e\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+001F (37)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_001F_37( Type documentType )
    {
        const string selector = "$[\"\u001f\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded U+0020 (38)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_0020_38( Type documentType )
    {
        const string selector = "$[\" \"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  " ": "A"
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

    [TestMethod( DisplayName = @"double quotes, embedded U+007F (39)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_U_007F_39( Type documentType )
    {
        const string selector = "$[\"\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "": "A"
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

    [TestMethod( DisplayName = @"double quotes, supplementary plane character (40)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__supplementary_plane_character_40( Type documentType )
    {
        const string selector = "$[\"𝄞\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "𝄞": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped double quote (41)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped_double_quote_41( Type documentType )
    {
        const string selector = "$[\"\\\"\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\"": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped reverse solidus (42)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped_reverse_solidus_42( Type documentType )
    {
        const string selector = "$[\"\\\\\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\\": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped solidus (43)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped_solidus_43( Type documentType )
    {
        const string selector = "$[\"\\/\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "/": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped backspace (44)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped_backspace_44( Type documentType )
    {
        const string selector = "$[\"\\b\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\b": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped form feed (45)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped_form_feed_45( Type documentType )
    {
        const string selector = "$[\"\\f\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\f": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped line feed (46)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped_line_feed_46( Type documentType )
    {
        const string selector = "$[\"\\n\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\n": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped carriage return (47)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped_carriage_return_47( Type documentType )
    {
        const string selector = "$[\"\\r\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\r": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped tab (48)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped_tab_48( Type documentType )
    {
        const string selector = "$[\"\\t\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\t": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped ☺, upper case hex (49)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped____upper_case_hex_49( Type documentType )
    {
        const string selector = "$[\"\\u263A\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "☺": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped ☺, lower case hex (50)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped____lower_case_hex_50( Type documentType )
    {
        const string selector = "$[\"\\u263a\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "☺": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped é, lower case hex e (51)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped____lower_case_hex_e_51( Type documentType )
    {
        const string selector = "$[\"\\u00e9\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "é": "A"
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

    [TestMethod( DisplayName = @"double quotes, escaped control character (52)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escaped_control_character_52( Type documentType )
    {
        const string selector = "$[\"\\u001f\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\u001f": "A"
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

    [TestMethod( DisplayName = @"double quotes, surrogate pair 𝄞 (53)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__surrogate_pair____53( Type documentType )
    {
        const string selector = "$[\"\\uD834\\uDD1E\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "𝄞": "A"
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

    [TestMethod( DisplayName = @"double quotes, surrogate pair 😀 (54)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__surrogate_pair____54( Type documentType )
    {
        const string selector = "$[\"\\uD83D\\uDE00\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "😀": "A"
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

    [TestMethod( DisplayName = @"double quotes, before high surrogates (55)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__before_high_surrogates_55( Type documentType )
    {
        const string selector = "$[\"\\uD7FF\\uD7FF\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "퟿퟿": "A"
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

    [TestMethod( DisplayName = @"double quotes, after low surrogates (56)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__after_low_surrogates_56( Type documentType )
    {
        const string selector = "$[\"\\uE000\\uE000\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "": "A"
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

    [TestMethod( DisplayName = @"double quotes, invalid escaped single quote (57)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__invalid_escaped_single_quote_57( Type documentType )
    {
        const string selector = "$[\"\\'\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, embedded double quote (58)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__embedded_double_quote_58( Type documentType )
    {
        const string selector = "$[\"\"\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, incomplete escape (59)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__incomplete_escape_59( Type documentType )
    {
        const string selector = "$[\"\\\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, escape at end of line (60)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__escape_at_end_of_line_60( Type documentType )
    {
        const string selector = "$[\"\\\n\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, question mark escape (61)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__question_mark_escape_61( Type documentType )
    {
        const string selector = "$[\"\\?\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, bell escape (62)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__bell_escape_62( Type documentType )
    {
        const string selector = "$[\"\\a\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, vertical tab escape (63)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__vertical_tab_escape_63( Type documentType )
    {
        const string selector = "$[\"\\v\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, 0 escape (64)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__0_escape_64( Type documentType )
    {
        const string selector = "$[\"\\0\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, x escape (65)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__x_escape_65( Type documentType )
    {
        const string selector = "$[\"\\x12\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, n escape (66)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__n_escape_66( Type documentType )
    {
        const string selector = "$[\"\\N{LATIN CAPITAL LETTER A}\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, unicode escape no hex (67)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__unicode_escape_no_hex_67( Type documentType )
    {
        const string selector = "$[\"\\u\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, unicode escape too few hex (68)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__unicode_escape_too_few_hex_68( Type documentType )
    {
        const string selector = "$[\"\\u123\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, unicode escape upper u (69)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__unicode_escape_upper_u_69( Type documentType )
    {
        const string selector = "$[\"\\U1234\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, unicode escape upper u long (70)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__unicode_escape_upper_u_long_70( Type documentType )
    {
        const string selector = "$[\"\\U0010FFFF\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, unicode escape plus (71)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__unicode_escape_plus_71( Type documentType )
    {
        const string selector = "$[\"\\u+1234\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, unicode escape brackets (72)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__unicode_escape_brackets_72( Type documentType )
    {
        const string selector = "$[\"\\u{1234}\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, unicode escape brackets long (73)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__unicode_escape_brackets_long_73( Type documentType )
    {
        const string selector = "$[\"\\u{10ffff}\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, single high surrogate (74)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__single_high_surrogate_74( Type documentType )
    {
        const string selector = "$[\"\\uD800\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, single low surrogate (75)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__single_low_surrogate_75( Type documentType )
    {
        const string selector = "$[\"\\uDC00\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, high high surrogate (76)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__high_high_surrogate_76( Type documentType )
    {
        const string selector = "$[\"\\uD800\\uD800\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, low low surrogate (77)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__low_low_surrogate_77( Type documentType )
    {
        const string selector = "$[\"\\uDC00\\uDC00\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, surrogate non-surrogate (78)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__surrogate_non_surrogate_78( Type documentType )
    {
        const string selector = "$[\"\\uD800\\u1234\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, non-surrogate surrogate (79)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__non_surrogate_surrogate_79( Type documentType )
    {
        const string selector = "$[\"\\u1234\\uDC00\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, surrogate supplementary (80)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__surrogate_supplementary_80( Type documentType )
    {
        const string selector = "$[\"\\uD800𝄞\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, supplementary surrogate (81)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__supplementary_surrogate_81( Type documentType )
    {
        const string selector = "$[\"𝄞\\uDC00\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, surrogate incomplete low (82)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__surrogate_incomplete_low_82( Type documentType )
    {
        const string selector = "$[\"\\uD800\\uDC0\"]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes (83)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes_83( Type documentType )
    {
        const string selector = "$['a']";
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

    [TestMethod( DisplayName = @"single quotes, absent data (84)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__absent_data_84( Type documentType )
    {
        const string selector = "$['c']";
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

    [TestMethod( DisplayName = @"single quotes, array data (85)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__array_data_85( Type documentType )
    {
        const string selector = "$['a']";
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

    [TestMethod( DisplayName = @"single quotes, embedded U+0000 (86)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0000_86( Type documentType )
    {
        const string selector = "$['\u0000']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0001 (87)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0001_87( Type documentType )
    {
        const string selector = "$['\u0001']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0002 (88)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0002_88( Type documentType )
    {
        const string selector = "$['\u0002']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0003 (89)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0003_89( Type documentType )
    {
        const string selector = "$['\u0003']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0004 (90)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0004_90( Type documentType )
    {
        const string selector = "$['\u0004']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0005 (91)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0005_91( Type documentType )
    {
        const string selector = "$['\u0005']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0006 (92)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0006_92( Type documentType )
    {
        const string selector = "$['\u0006']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0007 (93)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0007_93( Type documentType )
    {
        const string selector = "$['\u0007']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0008 (94)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0008_94( Type documentType )
    {
        const string selector = "$['\b']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0009 (95)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0009_95( Type documentType )
    {
        const string selector = "$['\t']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+000A (96)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_000A_96( Type documentType )
    {
        const string selector = "$['\n']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+000B (97)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_000B_97( Type documentType )
    {
        const string selector = "$['\u000b']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+000C (98)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_000C_98( Type documentType )
    {
        const string selector = "$['\f']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+000D (99)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_000D_99( Type documentType )
    {
        const string selector = "$['\r']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+000E (100)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_000E_100( Type documentType )
    {
        const string selector = "$['\u000e']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+000F (101)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_000F_101( Type documentType )
    {
        const string selector = "$['\u000f']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0010 (102)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0010_102( Type documentType )
    {
        const string selector = "$['\u0010']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0011 (103)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0011_103( Type documentType )
    {
        const string selector = "$['\u0011']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0012 (104)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0012_104( Type documentType )
    {
        const string selector = "$['\u0012']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0013 (105)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0013_105( Type documentType )
    {
        const string selector = "$['\u0013']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0014 (106)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0014_106( Type documentType )
    {
        const string selector = "$['\u0014']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0015 (107)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0015_107( Type documentType )
    {
        const string selector = "$['\u0015']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0016 (108)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0016_108( Type documentType )
    {
        const string selector = "$['\u0016']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0017 (109)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0017_109( Type documentType )
    {
        const string selector = "$['\u0017']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0018 (110)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0018_110( Type documentType )
    {
        const string selector = "$['\u0018']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0019 (111)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0019_111( Type documentType )
    {
        const string selector = "$['\u0019']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+001A (112)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_001A_112( Type documentType )
    {
        const string selector = "$['\u001a']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+001B (113)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_001B_113( Type documentType )
    {
        const string selector = "$['\u001b']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+001C (114)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_001C_114( Type documentType )
    {
        const string selector = "$['\u001c']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+001D (115)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_001D_115( Type documentType )
    {
        const string selector = "$['\u001d']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+001E (116)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_001E_116( Type documentType )
    {
        const string selector = "$['\u001e']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+001F (117)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_001F_117( Type documentType )
    {
        const string selector = "$['\u001f']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded U+0020 (118)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_U_0020_118( Type documentType )
    {
        const string selector = "$[' ']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  " ": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped single quote (119)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped_single_quote_119( Type documentType )
    {
        const string selector = "$['\\'']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "'": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped reverse solidus (120)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped_reverse_solidus_120( Type documentType )
    {
        const string selector = "$['\\\\']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\\": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped solidus (121)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped_solidus_121( Type documentType )
    {
        const string selector = "$['\\/']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "/": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped backspace (122)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped_backspace_122( Type documentType )
    {
        const string selector = "$['\\b']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\b": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped form feed (123)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped_form_feed_123( Type documentType )
    {
        const string selector = "$['\\f']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\f": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped line feed (124)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped_line_feed_124( Type documentType )
    {
        const string selector = "$['\\n']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\n": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped carriage return (125)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped_carriage_return_125( Type documentType )
    {
        const string selector = "$['\\r']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\r": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped tab (126)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped_tab_126( Type documentType )
    {
        const string selector = "$['\\t']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\t": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped ☺, upper case hex (127)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped____upper_case_hex_127( Type documentType )
    {
        const string selector = "$['\\u263A']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "☺": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped ☺, lower case hex (128)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped____lower_case_hex_128( Type documentType )
    {
        const string selector = "$['\\u263a']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "☺": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped é, lower case hex e (129)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped____lower_case_hex_e_129( Type documentType )
    {
        const string selector = "$['\\u00e9']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "é": "A"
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

    [TestMethod( DisplayName = @"single quotes, escaped control character (130)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__escaped_control_character_130( Type documentType )
    {
        const string selector = "$['\\u001f']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "\u001f": "A"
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

    [TestMethod( DisplayName = @"single quotes, surrogate pair 𝄞 (131)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__surrogate_pair____131( Type documentType )
    {
        const string selector = "$['\\uD834\\uDD1E']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "𝄞": "A"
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

    [TestMethod( DisplayName = @"single quotes, surrogate pair 😀 (132)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__surrogate_pair____132( Type documentType )
    {
        const string selector = "$['\\uD83D\\uDE00']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "😀": "A"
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

    [TestMethod( DisplayName = @"single quotes, invalid escaped double quote (133)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__invalid_escaped_double_quote_133( Type documentType )
    {
        const string selector = "$['\\\"']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, embedded single quote (134)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__embedded_single_quote_134( Type documentType )
    {
        const string selector = "$[''']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"single quotes, incomplete escape (135)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__incomplete_escape_135( Type documentType )
    {
        const string selector = "$['\\']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"double quotes, empty (136)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_double_quotes__empty_136( Type documentType )
    {
        const string selector = "$[\"\"]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "A",
                  "b": "B",
                  "": "C"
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

    [TestMethod( DisplayName = @"single quotes, empty (137)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_single_quotes__empty_137( Type documentType )
    {
        const string selector = "$['']";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": "A",
                  "b": "B",
                  "": "C"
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
}


