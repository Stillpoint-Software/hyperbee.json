// This file was auto generated.

using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Cts.TestSupport;
using AssertExtensions = Hyperbee.Json.Cts.TestSupport.AssertExtensions;

namespace Hyperbee.Json.Cts.Tests;

[TestClass]
public class CtsFilterTest
{
    [TestMethod( DisplayName = @"existence, without segments (1)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_existence__without_segments_1( Type documentType )
    {
        const string selector = "$[?@]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": 1,
                  "b": null
                }
            """ );
        var results = document.Select( selector );
        var expectOneOf = TestHelper.Parse( documentType,
            """
                [
                  [
                    1,
                    null
                  ],
                  [
                    null,
                    1
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchAny( documentType, results, expectOneOf );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"existence (2)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_existence_2( Type documentType )
    {
        const string selector = "$[?@.a]";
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

    [TestMethod( DisplayName = @"existence, present with null (3)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_existence__present_with_null_3( Type documentType )
    {
        const string selector = "$[?@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": null,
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
                    "a": null,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"absolute existence, without segments (4)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_existence__without_segments_4( Type documentType )
    {
        const string selector = "$[?$]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": 1,
                  "b": null
                }
            """ );
        var results = document.Select( selector );
        var expectOneOf = TestHelper.Parse( documentType,
            """
                [
                  [
                    1,
                    null
                  ],
                  [
                    null,
                    1
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchAny( documentType, results, expectOneOf );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"absolute existence, with segments (5)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_existence__with_segments_5( Type documentType )
    {
        const string selector = "$[?$.*.a]";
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
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals string, single quotes (6)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_string__single_quotes_6( Type documentType )
    {
        const string selector = "$[?@.a=='b']";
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
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals numeric string, single quotes (7)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_numeric_string__single_quotes_7( Type documentType )
    {
        const string selector = "$[?@.a=='1']";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "1",
                    "d": "e"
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
                    "a": "1",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals string, double quotes (8)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_string__double_quotes_8( Type documentType )
    {
        const string selector = "$[?@.a==\"b\"]";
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
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals numeric string, double quotes (9)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_numeric_string__double_quotes_9( Type documentType )
    {
        const string selector = "$[?@.a==\"1\"]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "1",
                    "d": "e"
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
                    "a": "1",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number (10)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number_10( Type documentType )
    {
        const string selector = "$[?@.a==1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": "c",
                    "d": "f"
                  },
                  {
                    "a": 2,
                    "d": "f"
                  },
                  {
                    "a": "1",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals null (11)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_null_11( Type documentType )
    {
        const string selector = "$[?@.a==null]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": null,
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
                  {
                    "a": null,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals null, absent from data (12)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_null__absent_from_data_12( Type documentType )
    {
        const string selector = "$[?@.a==null]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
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
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals true (13)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_true_13( Type documentType )
    {
        const string selector = "$[?@.a==true]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": true,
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
                  {
                    "a": true,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals false (14)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_false_14( Type documentType )
    {
        const string selector = "$[?@.a==false]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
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
                  {
                    "a": false,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals self (15)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_self_15( Type documentType )
    {
        const string selector = "$[?@==@]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  null,
                  true,
                  {
                    "a": "b"
                  },
                  [
                    false
                  ]
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  1,
                  null,
                  true,
                  {
                    "a": "b"
                  },
                  [
                    false
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"absolute, equals self (16)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute__equals_self_16( Type documentType )
    {
        const string selector = "$[?$==$]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  null,
                  true,
                  {
                    "a": "b"
                  },
                  [
                    false
                  ]
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  1,
                  null,
                  true,
                  {
                    "a": "b"
                  },
                  [
                    false
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals, absent from index selector equals absent from name selector (17)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals__absent_from_index_selector_equals_absent_from_name_selector_17( Type documentType )
    {
        const string selector = "$[?@.absent==@.list[9]]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "list": [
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
                    "list": [
                      1
                    ]
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"deep equality, arrays (18)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_deep_equality__arrays_18( Type documentType )
    {
        const string selector = "$[?@.a==@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
                    "b": [
                      1,
                      2
                    ]
                  },
                  {
                    "a": [
                      [
                        1,
                        [
                          2
                        ]
                      ]
                    ],
                    "b": [
                      [
                        1,
                        [
                          2
                        ]
                      ]
                    ]
                  },
                  {
                    "a": [
                      [
                        1,
                        [
                          2
                        ]
                      ]
                    ],
                    "b": [
                      [
                        [
                          2
                        ],
                        1
                      ]
                    ]
                  },
                  {
                    "a": [
                      [
                        1,
                        [
                          2
                        ]
                      ]
                    ],
                    "b": [
                      [
                        1,
                        2
                      ]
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
                      [
                        1,
                        [
                          2
                        ]
                      ]
                    ],
                    "b": [
                      [
                        1,
                        [
                          2
                        ]
                      ]
                    ]
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"deep equality, objects (19)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_deep_equality__objects_19( Type documentType )
    {
        const string selector = "$[?@.a==@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
                    "b": {
                      "x": 1,
                      "y": {
                        "z": 1
                      }
                    }
                  },
                  {
                    "a": {
                      "x": 1,
                      "y": {
                        "z": 1
                      }
                    },
                    "b": {
                      "x": 1,
                      "y": {
                        "z": 1
                      }
                    }
                  },
                  {
                    "a": {
                      "x": 1,
                      "y": {
                        "z": 1
                      }
                    },
                    "b": {
                      "y": {
                        "z": 1
                      },
                      "x": 1
                    }
                  },
                  {
                    "a": {
                      "x": 1,
                      "y": {
                        "z": 1
                      }
                    },
                    "b": {
                      "x": 1
                    }
                  },
                  {
                    "a": {
                      "x": 1,
                      "y": {
                        "z": 1
                      }
                    },
                    "b": {
                      "x": 1,
                      "y": {
                        "z": 2
                      }
                    }
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": {
                      "x": 1,
                      "y": {
                        "z": 1
                      }
                    },
                    "b": {
                      "x": 1,
                      "y": {
                        "z": 1
                      }
                    }
                  },
                  {
                    "a": {
                      "x": 1,
                      "y": {
                        "z": 1
                      }
                    },
                    "b": {
                      "y": {
                        "z": 1
                      },
                      "x": 1
                    }
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals string, single quotes (20)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_string__single_quotes_20( Type documentType )
    {
        const string selector = "$[?@.a!='b']";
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
                  {
                    "a": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals numeric string, single quotes (21)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_numeric_string__single_quotes_21( Type documentType )
    {
        const string selector = "$[?@.a!='1']";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "1",
                    "d": "e"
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
                    "a": 1,
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals string, single quotes, different type (22)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_string__single_quotes__different_type_22( Type documentType )
    {
        const string selector = "$[?@.a!='b']";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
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
                    "a": 1,
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals string, double quotes (23)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_string__double_quotes_23( Type documentType )
    {
        const string selector = "$[?@.a!=\"b\"]";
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
                  {
                    "a": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals numeric string, double quotes (24)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_numeric_string__double_quotes_24( Type documentType )
    {
        const string selector = "$[?@.a!=\"1\"]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "1",
                    "d": "e"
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
                    "a": 1,
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals string, double quotes, different types (25)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_string__double_quotes__different_types_25( Type documentType )
    {
        const string selector = "$[?@.a!=\"b\"]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "b",
                    "d": "e"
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
                    "a": 1,
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals number (26)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_number_26( Type documentType )
    {
        const string selector = "$[?@.a!=1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": 2,
                    "d": "f"
                  },
                  {
                    "a": "1",
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 2,
                    "d": "f"
                  },
                  {
                    "a": "1",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals number, different types (27)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_number__different_types_27( Type documentType )
    {
        const string selector = "$[?@.a!=1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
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
                  {
                    "a": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals null (28)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_null_28( Type documentType )
    {
        const string selector = "$[?@.a!=null]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": null,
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
                  {
                    "a": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals null, absent from data (29)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_null__absent_from_data_29( Type documentType )
    {
        const string selector = "$[?@.a!=null]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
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
                  {
                    "d": "e"
                  },
                  {
                    "a": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals true (30)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_true_30( Type documentType )
    {
        const string selector = "$[?@.a!=true]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": true,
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
                  {
                    "a": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"not-equals false (31)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_equals_false_31( Type documentType )
    {
        const string selector = "$[?@.a!=false]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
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
                  {
                    "a": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than string, single quotes (32)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_string__single_quotes_32( Type documentType )
    {
        const string selector = "$[?@.a<'c']";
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
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than string, double quotes (33)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_string__double_quotes_33( Type documentType )
    {
        const string selector = "$[?@.a<\"c\"]";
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
                  {
                    "a": "b",
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than number (34)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_number_34( Type documentType )
    {
        const string selector = "$[?@.a<10]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": 10,
                    "d": "e"
                  },
                  {
                    "a": "c",
                    "d": "f"
                  },
                  {
                    "a": 20,
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than null (35)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_null_35( Type documentType )
    {
        const string selector = "$[?@.a<null]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": null,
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
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than true (36)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_true_36( Type documentType )
    {
        const string selector = "$[?@.a<true]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": true,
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
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than false (37)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_false_37( Type documentType )
    {
        const string selector = "$[?@.a<false]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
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
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than or equal to string, single quotes (38)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_or_equal_to_string__single_quotes_38( Type documentType )
    {
        const string selector = "$[?@.a<='c']";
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
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "a": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than or equal to string, double quotes (39)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_or_equal_to_string__double_quotes_39( Type documentType )
    {
        const string selector = "$[?@.a<=\"c\"]";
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
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "a": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than or equal to number (40)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_or_equal_to_number_40( Type documentType )
    {
        const string selector = "$[?@.a<=10]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": 10,
                    "d": "e"
                  },
                  {
                    "a": "c",
                    "d": "f"
                  },
                  {
                    "a": 20,
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": 10,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than or equal to null (41)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_or_equal_to_null_41( Type documentType )
    {
        const string selector = "$[?@.a<=null]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": null,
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
                  {
                    "a": null,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than or equal to true (42)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_or_equal_to_true_42( Type documentType )
    {
        const string selector = "$[?@.a<=true]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": true,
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
                  {
                    "a": true,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"less than or equal to true, number (43)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_or_equal_to_true__number_43( Type documentType )
    {
        const string selector = "$[?@.a<=true]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0,
                    "d": "e"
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

    [TestMethod( DisplayName = @"less than or equal to false (44)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_less_than_or_equal_to_false_44( Type documentType )
    {
        const string selector = "$[?@.a<=false]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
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
                  {
                    "a": false,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"greater than string, single quotes (45)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_string__single_quotes_45( Type documentType )
    {
        const string selector = "$[?@.a>'c']";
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
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"greater than string, double quotes (46)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_string__double_quotes_46( Type documentType )
    {
        const string selector = "$[?@.a>\"c\"]";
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
                    "a": "d",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"greater than number (47)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_number_47( Type documentType )
    {
        const string selector = "$[?@.a>10]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": 10,
                    "d": "e"
                  },
                  {
                    "a": "c",
                    "d": "f"
                  },
                  {
                    "a": 20,
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 20,
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"greater than null (48)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_null_48( Type documentType )
    {
        const string selector = "$[?@.a>null]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": null,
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
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"greater than true (49)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_true_49( Type documentType )
    {
        const string selector = "$[?@.a>true]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": true,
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
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"greater than false (50)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_false_50( Type documentType )
    {
        const string selector = "$[?@.a>false]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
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
                []
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"greater than false, number (51)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_false__number_51( Type documentType )
    {
        const string selector = "$[?@.a>false]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0,
                    "d": "e"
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

    [TestMethod( DisplayName = @"greater than or equal to string, single quotes (52)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_or_equal_to_string__single_quotes_52( Type documentType )
    {
        const string selector = "$[?@.a>='c']";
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
                    "a": "c",
                    "d": "f"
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

    [TestMethod( DisplayName = @"greater than or equal to string, double quotes (53)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_or_equal_to_string__double_quotes_53( Type documentType )
    {
        const string selector = "$[?@.a>=\"c\"]";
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
                    "a": "c",
                    "d": "f"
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

    [TestMethod( DisplayName = @"greater than or equal to number (54)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_or_equal_to_number_54( Type documentType )
    {
        const string selector = "$[?@.a>=10]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": 10,
                    "d": "e"
                  },
                  {
                    "a": "c",
                    "d": "f"
                  },
                  {
                    "a": 20,
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 10,
                    "d": "e"
                  },
                  {
                    "a": 20,
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"greater than or equal to null (55)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_or_equal_to_null_55( Type documentType )
    {
        const string selector = "$[?@.a>=null]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": null,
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
                  {
                    "a": null,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"greater than or equal to true (56)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_or_equal_to_true_56( Type documentType )
    {
        const string selector = "$[?@.a>=true]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": true,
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
                  {
                    "a": true,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"greater than or equal to false (57)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_greater_than_or_equal_to_false_57( Type documentType )
    {
        const string selector = "$[?@.a>=false]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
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
                  {
                    "a": false,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"exists and not-equals null, absent from data (58)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_exists_and_not_equals_null__absent_from_data_58( Type documentType )
    {
        const string selector = "$[?@.a&&@.a!=null]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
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
                  {
                    "a": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"exists and exists, data false (59)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_exists_and_exists__data_false_59( Type documentType )
    {
        const string selector = "$[?@.a&&@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
                    "b": false
                  },
                  {
                    "b": false
                  },
                  {
                    "c": false
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
                    "b": false
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"exists or exists, data false (60)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_exists_or_exists__data_false_60( Type documentType )
    {
        const string selector = "$[?@.a||@.b]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
                    "b": false
                  },
                  {
                    "b": false
                  },
                  {
                    "c": false
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": false,
                    "b": false
                  },
                  {
                    "b": false
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"and (61)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_and_61( Type documentType )
    {
        const string selector = "$[?@.a>0&&@.a<10]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": -10,
                    "d": "e"
                  },
                  {
                    "a": 5,
                    "d": "f"
                  },
                  {
                    "a": 20,
                    "d": "f"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 5,
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"or (62)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_or_62( Type documentType )
    {
        const string selector = "$[?@.a=='b'||@.a=='d']";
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
                    "a": "c",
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
                    "a": "b",
                    "d": "f"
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

    [TestMethod( DisplayName = @"not expression (63)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_expression_63( Type documentType )
    {
        const string selector = "$[?!(@.a=='b')]";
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

    [TestMethod( DisplayName = @"not exists (64)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_exists_64( Type documentType )
    {
        const string selector = "$[?!@.a]";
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

    [TestMethod( DisplayName = @"not exists, data null (65)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_exists__data_null_65( Type documentType )
    {
        const string selector = "$[?!@.a]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": null,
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

    [TestMethod( DisplayName = @"non-singular existence, wildcard (66)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_non_singular_existence__wildcard_66( Type documentType )
    {
        const string selector = "$[?@.*]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  [],
                  [
                    2
                  ],
                  {},
                  {
                    "a": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  [
                    2
                  ],
                  {
                    "a": 3
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"non-singular existence, multiple (67)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_non_singular_existence__multiple_67( Type documentType )
    {
        const string selector = "$[?@[0, 0, 'a']]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  [],
                  [
                    2
                  ],
                  [
                    2,
                    3
                  ],
                  {
                    "a": 3
                  },
                  {
                    "b": 4
                  },
                  {
                    "a": 3,
                    "b": 4
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  [
                    2
                  ],
                  [
                    2,
                    3
                  ],
                  {
                    "a": 3
                  },
                  {
                    "a": 3,
                    "b": 4
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"non-singular existence, slice (68)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_non_singular_existence__slice_68( Type documentType )
    {
        const string selector = "$[?@[0:2]]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  [],
                  [
                    2
                  ],
                  [
                    2,
                    3,
                    4
                  ],
                  {},
                  {
                    "a": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  [
                    2
                  ],
                  [
                    2,
                    3,
                    4
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"non-singular existence, negated (69)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_non_singular_existence__negated_69( Type documentType )
    {
        const string selector = "$[?!@.*]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  1,
                  [],
                  [
                    2
                  ],
                  {},
                  {
                    "a": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  1,
                  [],
                  {}
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"non-singular query in comparison, slice (70)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_non_singular_query_in_comparison__slice_70( Type documentType )
    {
        const string selector = "$[?@[0:0]==0]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"non-singular query in comparison, all children (71)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_non_singular_query_in_comparison__all_children_71( Type documentType )
    {
        const string selector = "$[?@[*]==0]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"non-singular query in comparison, descendants (72)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_non_singular_query_in_comparison__descendants_72( Type documentType )
    {
        const string selector = "$[?@..a==0]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"non-singular query in comparison, combined (73)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_non_singular_query_in_comparison__combined_73( Type documentType )
    {
        const string selector = "$[?@.a[*].a==0]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"nested (74)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_nested_74( Type documentType )
    {
        const string selector = "$[?@[?@>1]]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  [
                    0
                  ],
                  [
                    0,
                    1
                  ],
                  [
                    0,
                    1,
                    2
                  ],
                  [
                    42
                  ]
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  [
                    0,
                    1,
                    2
                  ],
                  [
                    42
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"name segment on primitive, selects nothing (75)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_segment_on_primitive__selects_nothing_75( Type documentType )
    {
        const string selector = "$[?@.a == 1]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": 1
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

    [TestMethod( DisplayName = @"name segment on array, selects nothing (76)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_name_segment_on_array__selects_nothing_76( Type documentType )
    {
        const string selector = "$[?@['0'] == 5]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  [
                    5,
                    6
                  ]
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

    [TestMethod( DisplayName = @"index segment on object, selects nothing (77)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_index_segment_on_object__selects_nothing_77( Type documentType )
    {
        const string selector = "$[?@[0] == 5]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "0": 5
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

    [TestMethod( DisplayName = @"followed by name selector (78)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_followed_by_name_selector_78( Type documentType )
    {
        const string selector = "$[?@.a==1].b.x";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": {
                      "x": 2
                    }
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  2
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"followed by child segment that selects multiple elements (79)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_followed_by_child_segment_that_selects_multiple_elements_79( Type documentType )
    {
        const string selector = "$[?@.z=='_']['x','y']";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "x": 1,
                    "y": null,
                    "z": "_"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  1,
                  null
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"relative non-singular query, index, equal (80)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__index__equal_80( Type documentType )
    {
        const string selector = "$[?(@[0, 0]==42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, index, not equal (81)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__index__not_equal_81( Type documentType )
    {
        const string selector = "$[?(@[0, 0]!=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, index, less-or-equal (82)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__index__less_or_equal_82( Type documentType )
    {
        const string selector = "$[?(@[0, 0]<=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, name, equal (83)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__name__equal_83( Type documentType )
    {
        const string selector = "$[?(@['a', 'a']==42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, name, not equal (84)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__name__not_equal_84( Type documentType )
    {
        const string selector = "$[?(@['a', 'a']!=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, name, less-or-equal (85)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__name__less_or_equal_85( Type documentType )
    {
        const string selector = "$[?(@['a', 'a']<=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, combined, equal (86)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__combined__equal_86( Type documentType )
    {
        const string selector = "$[?(@[0, '0']==42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, combined, not equal (87)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__combined__not_equal_87( Type documentType )
    {
        const string selector = "$[?(@[0, '0']!=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, combined, less-or-equal (88)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__combined__less_or_equal_88( Type documentType )
    {
        const string selector = "$[?(@[0, '0']<=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, wildcard, equal (89)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__wildcard__equal_89( Type documentType )
    {
        const string selector = "$[?(@.*==42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, wildcard, not equal (90)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__wildcard__not_equal_90( Type documentType )
    {
        const string selector = "$[?(@.*!=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, wildcard, less-or-equal (91)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__wildcard__less_or_equal_91( Type documentType )
    {
        const string selector = "$[?(@.*<=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, slice, equal (92)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__slice__equal_92( Type documentType )
    {
        const string selector = "$[?(@[0:0]==42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, slice, not equal (93)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__slice__not_equal_93( Type documentType )
    {
        const string selector = "$[?(@[0:0]!=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"relative non-singular query, slice, less-or-equal (94)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_relative_non_singular_query__slice__less_or_equal_94( Type documentType )
    {
        const string selector = "$[?(@[0:0]<=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, index, equal (95)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__index__equal_95( Type documentType )
    {
        const string selector = "$[?($[0, 0]==42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, index, not equal (96)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__index__not_equal_96( Type documentType )
    {
        const string selector = "$[?($[0, 0]!=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, index, less-or-equal (97)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__index__less_or_equal_97( Type documentType )
    {
        const string selector = "$[?($[0, 0]<=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, name, equal (98)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__name__equal_98( Type documentType )
    {
        const string selector = "$[?($['a', 'a']==42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, name, not equal (99)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__name__not_equal_99( Type documentType )
    {
        const string selector = "$[?($['a', 'a']!=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, name, less-or-equal (100)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__name__less_or_equal_100( Type documentType )
    {
        const string selector = "$[?($['a', 'a']<=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, combined, equal (101)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__combined__equal_101( Type documentType )
    {
        const string selector = "$[?($[0, '0']==42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, combined, not equal (102)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__combined__not_equal_102( Type documentType )
    {
        const string selector = "$[?($[0, '0']!=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, combined, less-or-equal (103)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__combined__less_or_equal_103( Type documentType )
    {
        const string selector = "$[?($[0, '0']<=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, wildcard, equal (104)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__wildcard__equal_104( Type documentType )
    {
        const string selector = "$[?($.*==42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, wildcard, not equal (105)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__wildcard__not_equal_105( Type documentType )
    {
        const string selector = "$[?($.*!=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, wildcard, less-or-equal (106)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__wildcard__less_or_equal_106( Type documentType )
    {
        const string selector = "$[?($.*<=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, slice, equal (107)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__slice__equal_107( Type documentType )
    {
        const string selector = "$[?($[0:0]==42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, slice, not equal (108)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__slice__not_equal_108( Type documentType )
    {
        const string selector = "$[?($[0:0]!=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"absolute non-singular query, slice, less-or-equal (109)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_absolute_non_singular_query__slice__less_or_equal_109( Type documentType )
    {
        const string selector = "$[?($[0:0]<=42)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"multiple selectors (110)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors_110( Type documentType )
    {
        const string selector = "$[?@.a,?@.b]";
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
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, comparison (111)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__comparison_111( Type documentType )
    {
        const string selector = "$[?@.a=='b',?@.b=='x']";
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

    [TestMethod( DisplayName = @"multiple selectors, overlapping (112)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__overlapping_112( Type documentType )
    {
        const string selector = "$[?@.a,?@.d]";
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
                  },
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, filter and index (113)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__filter_and_index_113( Type documentType )
    {
        const string selector = "$[?@.a,1]";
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
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, filter and wildcard (114)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__filter_and_wildcard_114( Type documentType )
    {
        const string selector = "$[?@.a,*]";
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
                  },
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, filter and slice (115)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__filter_and_slice_115( Type documentType )
    {
        const string selector = "$[?@.a,1:]";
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
                  },
                  {
                    "g": "h"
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
                  },
                  {
                    "b": "c",
                    "d": "f"
                  },
                  {
                    "g": "h"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple selectors, comparison filter, index and slice (116)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_selectors__comparison_filter__index_and_slice_116( Type documentType )
    {
        const string selector = "$[1, ?@.a=='b', 1:]";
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
                    "b": "c",
                    "d": "f"
                  },
                  {
                    "a": "b",
                    "d": "e"
                  },
                  {
                    "b": "c",
                    "d": "f"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, zero and negative zero (117)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__zero_and_negative_zero_117( Type documentType )
    {
        const string selector = "$[?@.a==0]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0,
                    "d": "e"
                  },
                  {
                    "a": 0.1,
                    "d": "f"
                  },
                  {
                    "a": "0",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, negative zero and zero (118)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__negative_zero_and_zero_118( Type documentType )
    {
        const string selector = "$[?@.a==-0]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0,
                    "d": "e"
                  },
                  {
                    "a": 0.1,
                    "d": "f"
                  },
                  {
                    "a": "0",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, with and without decimal fraction (119)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__with_and_without_decimal_fraction_119( Type documentType )
    {
        const string selector = "$[?@.a==1.0]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": 2,
                    "d": "f"
                  },
                  {
                    "a": "1",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, exponent (120)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__exponent_120( Type documentType )
    {
        const string selector = "$[?@.a==1e2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 100,
                    "d": "e"
                  },
                  {
                    "a": 100.1,
                    "d": "f"
                  },
                  {
                    "a": "100",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 100,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, exponent upper e (121)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__exponent_upper_e_121( Type documentType )
    {
        const string selector = "$[?@.a==1E2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 100,
                    "d": "e"
                  },
                  {
                    "a": 100.1,
                    "d": "f"
                  },
                  {
                    "a": "100",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 100,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, positive exponent (122)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__positive_exponent_122( Type documentType )
    {
        const string selector = "$[?@.a==1e+2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 100,
                    "d": "e"
                  },
                  {
                    "a": 100.1,
                    "d": "f"
                  },
                  {
                    "a": "100",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 100,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, negative exponent (123)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__negative_exponent_123( Type documentType )
    {
        const string selector = "$[?@.a==1e-2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0.01,
                    "d": "e"
                  },
                  {
                    "a": 0.02,
                    "d": "f"
                  },
                  {
                    "a": "0.01",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0.01,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, exponent 0 (124)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__exponent_0_124( Type documentType )
    {
        const string selector = "$[?@.a==1e0]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": 2,
                    "d": "f"
                  },
                  {
                    "a": "1",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, exponent -0 (125)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__exponent__0_125( Type documentType )
    {
        const string selector = "$[?@.a==1e-0]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": 2,
                    "d": "f"
                  },
                  {
                    "a": "1",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, exponent +0 (126)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__exponent__0_126( Type documentType )
    {
        const string selector = "$[?@.a==1e+0]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": 2,
                    "d": "f"
                  },
                  {
                    "a": "1",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, exponent leading -0 (127)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__exponent_leading__0_127( Type documentType )
    {
        const string selector = "$[?@.a==1e-02]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0.01,
                    "d": "e"
                  },
                  {
                    "a": 0.02,
                    "d": "f"
                  },
                  {
                    "a": "0.01",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0.01,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, exponent +00 (128)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__exponent__00_128( Type documentType )
    {
        const string selector = "$[?@.a==1e+00]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  },
                  {
                    "a": 2,
                    "d": "f"
                  },
                  {
                    "a": "1",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, decimal fraction (129)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__decimal_fraction_129( Type documentType )
    {
        const string selector = "$[?@.a==1.1]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1.1,
                    "d": "e"
                  },
                  {
                    "a": 1,
                    "d": "f"
                  },
                  {
                    "a": "1.1",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1.1,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, decimal fraction, trailing 0 (130)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__decimal_fraction__trailing_0_130( Type documentType )
    {
        const string selector = "$[?@.a==1.10]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1.1,
                    "d": "e"
                  },
                  {
                    "a": 1,
                    "d": "f"
                  },
                  {
                    "a": "1.1",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1.1,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, decimal fraction, exponent (131)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__decimal_fraction__exponent_131( Type documentType )
    {
        const string selector = "$[?@.a==1.1e2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 110,
                    "d": "e"
                  },
                  {
                    "a": 110.1,
                    "d": "f"
                  },
                  {
                    "a": "110",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 110,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, decimal fraction, positive exponent (132)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__decimal_fraction__positive_exponent_132( Type documentType )
    {
        const string selector = "$[?@.a==1.1e+2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 110,
                    "d": "e"
                  },
                  {
                    "a": 110.1,
                    "d": "f"
                  },
                  {
                    "a": "110",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 110,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, decimal fraction, negative exponent (133)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__decimal_fraction__negative_exponent_133( Type documentType )
    {
        const string selector = "$[?@.a==1.1e-2]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0.011,
                    "d": "e"
                  },
                  {
                    "a": 0.012,
                    "d": "f"
                  },
                  {
                    "a": "0.011",
                    "d": "g"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 0.011,
                    "d": "e"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals number, invalid plus (134)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_plus_134( Type documentType )
    {
        const string selector = "$[?@.a==+1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid minus space (135)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_minus_space_135( Type documentType )
    {
        const string selector = "$[?@.a==- 1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid double minus (136)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_double_minus_136( Type documentType )
    {
        const string selector = "$[?@.a==--1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"decimal literal with two minus signs is invalid (137)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_decimal_literal_with_two_minus_signs_is_invalid_137( Type documentType )
    {
        const string selector = "$[?@ == --1.5]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid no int digit (138)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_no_int_digit_138( Type documentType )
    {
        const string selector = "$[?@.a==.1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid minus no int digit (139)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_minus_no_int_digit_139( Type documentType )
    {
        const string selector = "$[?@.a==-.1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid 00 (140)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_00_140( Type documentType )
    {
        const string selector = "$[?@.a==00]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid leading 0 (141)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_leading_0_141( Type documentType )
    {
        const string selector = "$[?@.a==01]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"decimal literal with a leading zero is invalid (142)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_decimal_literal_with_a_leading_zero_is_invalid_142( Type documentType )
    {
        const string selector = "$[?@ == 01.5]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid no fractional digit (143)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_no_fractional_digit_143( Type documentType )
    {
        const string selector = "$[?@.a==1.]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid middle minus (144)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_middle_minus_144( Type documentType )
    {
        const string selector = "$[?@.a==1.-1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid no fractional digit e (145)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_no_fractional_digit_e_145( Type documentType )
    {
        const string selector = "$[?@.a==1.e1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid no e digit (146)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_no_e_digit_146( Type documentType )
    {
        const string selector = "$[?@.a==1e]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid no e digit minus (147)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_no_e_digit_minus_147( Type documentType )
    {
        const string selector = "$[?@.a==1e-]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid double e (148)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_double_e_148( Type documentType )
    {
        const string selector = "$[?@.a==1eE1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid e digit double minus (149)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_e_digit_double_minus_149( Type documentType )
    {
        const string selector = "$[?@.a==1e--1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid e digit plus minus (150)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_e_digit_plus_minus_150( Type documentType )
    {
        const string selector = "$[?@.a==1e+-1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid e decimal (151)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_e_decimal_151( Type documentType )
    {
        const string selector = "$[?@.a==1e2.3]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals number, invalid multi e (152)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals_number__invalid_multi_e_152( Type documentType )
    {
        const string selector = "$[?@.a==1e2e3]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"equals, special nothing (153)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals__special_nothing_153( Type documentType )
    {
        const string selector = "$.values[?length(@.a) == value($..c)]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "c": "cd",
                  "values": [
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
                }
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "c": "d"
                  },
                  {
                    "a": null
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals, empty node list and empty node list (154)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals__empty_node_list_and_empty_node_list_154( Type documentType )
    {
        const string selector = "$[?@.a == @.b]";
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
                    "c": 3
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"equals, empty node list and special nothing (155)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_equals__empty_node_list_and_special_nothing_155( Type documentType )
    {
        const string selector = "$[?@.a == length(@.b)]";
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
                    "b": 2
                  },
                  {
                    "c": 3
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"object data (156)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_object_data_156( Type documentType )
    {
        const string selector = "$[?@<3]";
        var document = TestHelper.Parse( documentType,
            """
                {
                  "a": 1,
                  "b": 2,
                  "c": 3
                }
            """ );
        var results = document.Select( selector );
        var expectOneOf = TestHelper.Parse( documentType,
            """
                [
                  [
                    1,
                    2
                  ],
                  [
                    2,
                    1
                  ]
                ]
            """ ).Root;

        var match = TestHelper.MatchAny( documentType, results, expectOneOf );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"two consecutive ands (157)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_two_consecutive_ands_157( Type documentType )
    {
        const string selector = "$[?@.a && @.b && @.c]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 1,
                    "c": 3
                  },
                  {
                    "b": 2,
                    "c": 3
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"two consecutive ors (158)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_two_consecutive_ors_158( Type documentType )
    {
        const string selector = "$[?@.a || @.b || @.c]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 1,
                    "c": 3
                  },
                  {
                    "b": 2,
                    "c": 3
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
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
                  },
                  {
                    "a": 1,
                    "c": 3
                  },
                  {
                    "b": 2,
                    "c": 3
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple consecutive ands (159)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_consecutive_ands_159( Type documentType )
    {
        const string selector = "$[?@.a && @.b && @.c && @.d && @.e]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3,
                    "d": 4
                  },
                  {
                    "b": 2,
                    "c": 3,
                    "d": 4,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "c": 3,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3,
                    "d": 4,
                    "e": 5
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3,
                    "d": 4,
                    "e": 5
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple consecutive ors (160)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_consecutive_ors_160( Type documentType )
    {
        const string selector = "$[?@.a || @.b || @.c || @.d || @.e]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3,
                    "d": 4
                  },
                  {
                    "b": 2,
                    "c": 3,
                    "d": 4,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "c": 3,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3,
                    "d": 4,
                    "e": 5
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3,
                    "d": 4
                  },
                  {
                    "b": 2,
                    "c": 3,
                    "d": 4,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "c": 3,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3,
                    "d": 4,
                    "e": 5
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"multiple consecutive ors and ands (161)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_multiple_consecutive_ors_and_ands_161( Type documentType )
    {
        const string selector = "$[?@.a && @.b && @.c || @.d || @.e]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "e": 5
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "d": 4,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
                  },
                  {
                    "c": 3,
                    "d": 4,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "c": 3,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3,
                    "d": 4,
                    "e": 5
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "e": 5
                  },
                  {
                    "d": 4,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
                  },
                  {
                    "c": 3,
                    "d": 4,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "c": 3,
                    "e": 5
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3,
                    "d": 4,
                    "e": 5
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"and binds more tightly than or (162)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_and_binds_more_tightly_than_or_162( Type documentType )
    {
        const string selector = "$[?@.a || @.b && @.c]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "b": 2,
                    "c": 3
                  },
                  {
                    "c": 3
                  },
                  {
                    "b": 2
                  },
                  {
                    "a": 1,
                    "b": 2,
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
                    "b": 2,
                    "c": 3
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"left to right evaluation (163)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_left_to_right_evaluation_163( Type documentType )
    {
        const string selector = "$[?@.a && @.b || @.c]";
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
                  },
                  {
                    "a": 1,
                    "c": 3
                  },
                  {
                    "b": 1,
                    "c": 3
                  },
                  {
                    "c": 3
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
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
                  },
                  {
                    "a": 1,
                    "c": 3
                  },
                  {
                    "b": 1,
                    "c": 3
                  },
                  {
                    "c": 3
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"group terms, left (164)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_group_terms__left_164( Type documentType )
    {
        const string selector = "$[?(@.a || @.b) && @.c]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 1,
                    "c": 3
                  },
                  {
                    "b": 2,
                    "c": 3
                  },
                  {
                    "a": 1
                  },
                  {
                    "b": 2
                  },
                  {
                    "c": 3
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1,
                    "c": 3
                  },
                  {
                    "b": 2,
                    "c": 3
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"group terms, right (165)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_group_terms__right_165( Type documentType )
    {
        const string selector = "$[?@.a && (@.b || @.c)]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": 1
                  },
                  {
                    "a": 1,
                    "b": 2
                  },
                  {
                    "a": 1,
                    "c": 2
                  },
                  {
                    "b": 2
                  },
                  {
                    "c": 2
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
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
                  },
                  {
                    "a": 1,
                    "c": 2
                  },
                  {
                    "a": 1,
                    "b": 2,
                    "c": 3
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"string literal, single quote in double quotes (166)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_string_literal__single_quote_in_double_quotes_166( Type documentType )
    {
        const string selector = "$[?@ == \"quoted' literal\"]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "quoted' literal",
                  "a",
                  "quoted\\' literal"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "quoted' literal"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"string literal, double quote in single quotes (167)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_string_literal__double_quote_in_single_quotes_167( Type documentType )
    {
        const string selector = "$[?@ == 'quoted\" literal']";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "quoted\" literal",
                  "a",
                  "quoted\\\" literal",
                  "'quoted\" literal'"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "quoted\" literal"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"string literal, escaped single quote in single quotes (168)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_string_literal__escaped_single_quote_in_single_quotes_168( Type documentType )
    {
        const string selector = "$[?@ == 'quoted\\' literal']";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "quoted' literal",
                  "a",
                  "quoted\\' literal",
                  "'quoted\" literal'"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "quoted' literal"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"string literal, escaped double quote in double quotes (169)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_string_literal__escaped_double_quote_in_double_quotes_169( Type documentType )
    {
        const string selector = "$[?@ == \"quoted\\\" literal\"]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  "quoted\" literal",
                  "a",
                  "quoted\\\" literal",
                  "'quoted\" literal'"
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  "quoted\" literal"
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"literal true must be compared (170)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_literal_true_must_be_compared_170( Type documentType )
    {
        const string selector = "$[?true]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"literal false must be compared (171)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_literal_false_must_be_compared_171( Type documentType )
    {
        const string selector = "$[?false]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"literal string must be compared (172)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_literal_string_must_be_compared_172( Type documentType )
    {
        const string selector = "$[?'abc']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"literal int must be compared (173)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_literal_int_must_be_compared_173( Type documentType )
    {
        const string selector = "$[?2]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"literal float must be compared (174)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_literal_float_must_be_compared_174( Type documentType )
    {
        const string selector = "$[?2.2]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"literal null must be compared (175)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_literal_null_must_be_compared_175( Type documentType )
    {
        const string selector = "$[?null]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"and, literals must be compared (176)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_and__literals_must_be_compared_176( Type documentType )
    {
        const string selector = "$[?true && false]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"or, literals must be compared (177)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_or__literals_must_be_compared_177( Type documentType )
    {
        const string selector = "$[?true || false]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"and, right hand literal must be compared (178)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_and__right_hand_literal_must_be_compared_178( Type documentType )
    {
        const string selector = "$[?true == false && false]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"or, right hand literal must be compared (179)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_or__right_hand_literal_must_be_compared_179( Type documentType )
    {
        const string selector = "$[?true == false || false]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"and, left hand literal must be compared (180)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_and__left_hand_literal_must_be_compared_180( Type documentType )
    {
        const string selector = "$[?false && true == false]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"or, left hand literal must be compared (181)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_or__left_hand_literal_must_be_compared_181( Type documentType )
    {
        const string selector = "$[?false || true == false]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"unclosed filter selector, no expression (182)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_unclosed_filter_selector__no_expression_182( Type documentType )
    {
        const string selector = "$[?";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"unclosed filter selector (183)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_unclosed_filter_selector_183( Type documentType )
    {
        const string selector = "$[?@.a==1";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"empty filter expression (184)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_empty_filter_expression_184( Type documentType )
    {
        const string selector = "$[?]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"unclosed parenthesized expression (185)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_unclosed_parenthesized_expression_185( Type documentType )
    {
        const string selector = "$[?(@.a==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"true, incorrectly capitalized (186)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_true__incorrectly_capitalized_186( Type documentType )
    {
        const string selector = "$[?@==True]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"quoted True, double quotes (187)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_quoted_True__double_quotes_187( Type documentType )
    {
        const string selector = "$[?@.a==\"True\"]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "True"
                  },
                  {
                    "a": true
                  },
                  {
                    "a": "SomethingElse"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "True"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"quoted True, single quotes (188)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_quoted_True__single_quotes_188( Type documentType )
    {
        const string selector = "$[?@.a=='True']";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "True"
                  },
                  {
                    "a": true
                  },
                  {
                    "a": "SomethingElse"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "True"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"false, incorrectly capitalized (189)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_false__incorrectly_capitalized_189( Type documentType )
    {
        const string selector = "$[?@==False]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"quoted False, double quotes (190)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_quoted_False__double_quotes_190( Type documentType )
    {
        const string selector = "$[?@.a==\"False\"]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "False"
                  },
                  {
                    "a": false
                  },
                  {
                    "a": "SomethingElse"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "False"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"quoted False, single quotes (191)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_quoted_False__single_quotes_191( Type documentType )
    {
        const string selector = "$[?@.a=='False']";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "False"
                  },
                  {
                    "a": false
                  },
                  {
                    "a": "SomethingElse"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "False"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"null, incorrectly capitalized (192)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_null__incorrectly_capitalized_192( Type documentType )
    {
        const string selector = "$[?@==Null]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"quoted Null, double quotes (193)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_quoted_Null__double_quotes_193( Type documentType )
    {
        const string selector = "$[?@.a==\"Null\"]";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "Null"
                  },
                  {
                    "a": null
                  },
                  {
                    "a": "SomethingElse"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "Null"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"quoted Null, single quotes (194)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_quoted_Null__single_quotes_194( Type documentType )
    {
        const string selector = "$[?@.a=='Null']";
        var document = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "Null"
                  },
                  {
                    "a": null
                  },
                  {
                    "a": "SomethingElse"
                  }
                ]
            """ );
        var results = document.Select( selector );
        var expect = TestHelper.Parse( documentType,
            """
                [
                  {
                    "a": "Null"
                  }
                ]
            """ ).Root;

        var match = TestHelper.MatchOne( documentType, results, expect );
        Assert.IsTrue( match );
    }

    [TestMethod( DisplayName = @"parenthesized expression is not comparable, left (195)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_parenthesized_expression_is_not_comparable__left_195( Type documentType )
    {
        const string selector = "$[?(@.a)==1]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"parenthesized expression is not comparable, right (196)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_parenthesized_expression_is_not_comparable__right_196( Type documentType )
    {
        const string selector = "$[?1==(@.a)]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"not not exists (197)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_not_not_exists_197( Type documentType )
    {
        const string selector = "$[?!!@.a]";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"unpaired high surrogate escape in a filter literal is invalid (198)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_unpaired_high_surrogate_escape_in_a_filter_literal_is_invalid_198( Type documentType )
    {
        const string selector = "$[?'\\uD800' == '\\uD800']";
        var document = TestHelper.Parse( documentType, "[]" ); // the error must not depend on the document

        AssertExtensions.ThrowsAny<NotSupportedException, ArgumentException>( () => { _ = document.Select( selector ).ToArray(); } );
    }

    [TestMethod( DisplayName = @"strings are ordered by Unicode scalar value (199)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_strings_are_ordered_by_Unicode_scalar_value_199( Type documentType )
    {
        const string selector = "$[?@ > '\\uE000']";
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

    [TestMethod( DisplayName = @"filter literals accept a raw supplementary character (200)" )]
    [DataRow( typeof( JsonNode ) )]
    [DataRow( typeof( JsonElement ) )]
    public void Test_filter_literals_accept_a_raw_supplementary_character_200( Type documentType )
    {
        const string selector = "$[?@ == '😀']";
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
}


