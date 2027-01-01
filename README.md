# Hyperbee.Json

`Hyperbee.Json` adds JSONPath ([RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html)), JSON Pointer ([RFC 6901](https://www.rfc-editor.org/rfc/rfc6901.html)),
JSON Patch ([RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html)), and JSON Diff to `System.Text.Json`. It works directly on both `JsonElement` and `JsonNode`.

```
dotnet add package Hyperbee.Json
```

```csharp
using System.Text.Json;
using Hyperbee.Json.Extensions;

using var document = JsonDocument.Parse(
"""
{
    "book": [
        { "title": "Moby Dick", "price": 8.99 },
        { "title": "Sword of Honour", "price": 12.99 }
    ]
}
""" );

foreach ( var title in document.Select( "$.book[?(@.price < 10)].title" ) )
{
    Console.WriteLine( title );
}
// Output: Moby Dick
```

Targets `net11.0`, `net10.0`, and `netstandard2.1`. MIT licensed. [Read the documentation](https://stillpoint-software.github.io/hyperbee.json/).

## New in 4.0

- **About twice as fast as 3.5.** Across 31 queries, 4.0 is on average 1.9 times as fast as 3.5.2 on `JsonElement`, and 2.1 times as fast on `JsonNode`.
- **Far less memory.** Most queries that have run before allocate about 100 bytes, even on large documents. `$..id` on 20,000 objects allocates 112 bytes. In 3.5.2 it allocated 20.6 MB.
- **New filters are ready in microseconds.** The first use of a filter took over 6 ms in 3.5.2, and takes 2.2 µs in 4.0.
- **Strict RFC 9535 conformance.** Some queries that 3.x accepted need a small change. See [Upgrading to 4.0](https://stillpoint-software.github.io/hyperbee.json/jsonpath/upgrading.html).

[What's New in 4.0](https://stillpoint-software.github.io/hyperbee.json/jsonpath/whats-new.html) has the timings and how they were measured.

## When to use it

**Use Hyperbee.Json when:**

- Your code holds both `JsonElement` and `JsonNode`, and you want one query API for both.
- You want JSONPath, JSON Pointer, JSON Patch, and JSON Diff in one package.
- You need the path of each match, or your own filter functions.

**Use something else when:**

- **You already use `JObject`.** Newtonsoft.Json has `SelectTokens` built in, and Hyperbee.Json doesn't read Newtonsoft types.

## Compared with other libraries

|                          | Hyperbee.Json                  | JsonPath.Net       | JsonCons.JsonPath | Newtonsoft.Json     |
|--------------------------|--------------------------------|--------------------|-------------------|---------------------|
| **Queries**              | `JsonElement` and `JsonNode`   | `JsonNode`         | `JsonElement`     | `JObject`, `JToken` |
| **JSON Patch and Diff**  | Included                       | Separate package   | Separate package  | No                  |

Hyperbee.Json caches parsed queries, so passing the same query text again skips the parsing. You get this speed without managing query objects yourself.

## What is included

| Feature      | Use it to                                                | Documentation |
|--------------|----------------------------------------------------------|---------------|
| JSONPath     | Select values with a query                               | [Overview](https://stillpoint-software.github.io/hyperbee.json/jsonpath/overview.html), [What's new](https://stillpoint-software.github.io/hyperbee.json/jsonpath/whats-new.html), [Syntax](https://stillpoint-software.github.io/hyperbee.json/jsonpath/syntax.html), [Functions](https://stillpoint-software.github.io/hyperbee.json/jsonpath/functions.html) |
| JSON Pointer | Find one value by its exact location                     | [Introduction](https://stillpoint-software.github.io/hyperbee.json/jsonpointer.html), [Syntax](https://stillpoint-software.github.io/hyperbee.json/jsonpointer/syntax.html) |
| JSON Patch   | Apply a list of changes to a document                    | [Applying Patches](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/applying.html), [Operations](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/operations.html) |
| JSON Diff    | Get the changes that turn one document into another      | [JsonDiff](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/diff.html) |

## Conformance

It passes all 753 cases in the [JSONPath Compliance Test Suite](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite)
as of 2026-12-31, for both `JsonElement` and `JsonNode`. An invalid query is rejected with a message that gives the position of the error.

## Target frameworks

`net11.0`, `net10.0`, `netstandard2.1`.

`net8.0` and `net9.0` both reached end of support on 2026-11-10 and are no longer built
directly. `netstandard2.1` takes their place, so a `net8.0` or `net9.0` project resolves
that asset and keeps working. Building this repository requires the .NET 11 SDK; the
older targeting packs come from NuGet, so one SDK covers every target.

## Benchmarks

Here is a performance comparison of various JSONPath queries on the standard book store document.

```json
{
  "store": {
    "book": [
      {
        "category": "reference",
        "author": "Nigel Rees",
        "title": "Sayings of the Century",
        "price": 8.95
      },
      {
        "category": "fiction",
        "author": "Evelyn Waugh",
        "title": "Sword of Honour",
        "price": 12.99
      },
      {
        "category": "fiction",
        "author": "Herman Melville",
        "title": "Moby Dick",
        "isbn": "0-553-21311-3",
        "price": 8.99
      },
      {
        "category": "fiction",
        "author": "J. R. R. Tolkien",
        "title": "The Lord of the Rings",
        "isbn": "0-395-19395-8",
        "price": 22.99
      }
    ],
    "bicycle": {
      "color": "red",
      "price": 19.95
    }
  }
}
```

> .NET 10, BenchmarkDotNet on an Intel Xeon 2.60GHz cloud machine, median of five runs. `#First()` takes only the first match. `NA` indicates the library
> does not support that query.

| Method                  |           Mean |          Error |        StdDev |  Allocated |
|-------------------------|---------------:|---------------:|--------------:|-----------:|
| `$..[?(@.price < 10)]`  |                |                |               |            |
| Hyperbee.JsonNode       |    1,647.44 ns |      33.748 ns |     29.917 ns |       88 B |
| Hyperbee.JsonElement    |    1,879.80 ns |      23.917 ns |     21.202 ns |      112 B |
| JsonCons.JsonElement    |    7,715.78 ns |     195.542 ns |    163.287 ns |    9,272 B |
| Newtonsoft.JObject      |    7,818.18 ns |   1,352.023 ns |  1,129.001 ns |   12,272 B |
| JsonEverything.JsonNode |   24,172.16 ns |     768.353 ns |    641.610 ns |   42,152 B |
| `$..['bicycle','price']` |                |                |               |            |
| Hyperbee.JsonNode       |      668.47 ns |       8.738 ns |      7.746 ns |       88 B |
| Hyperbee.JsonElement    |    1,347.43 ns |       6.830 ns |      6.055 ns |      112 B |
| Newtonsoft.JObject      |    1,478.35 ns |      15.970 ns |     12.468 ns |      696 B |
| JsonCons.JsonElement    |    2,840.61 ns |      84.021 ns |     65.598 ns |    4,128 B |
| JsonEverything.JsonNode |   13,708.73 ns |     471.541 ns |    368.148 ns |   22,296 B |
| `$..*`                  |                |                |               |            |
| Newtonsoft.JObject      |    1,145.04 ns |       2.956 ns |      2.308 ns |      320 B |
| Hyperbee.JsonNode       |    1,173.59 ns |      10.636 ns |      9.429 ns |       88 B |
| Hyperbee.JsonElement    |    1,304.11 ns |       4.891 ns |      4.335 ns |      112 B |
| JsonCons.JsonElement    |    3,327.71 ns |      30.271 ns |     28.316 ns |    5,912 B |
| JsonEverything.JsonNode |   17,594.32 ns |     193.845 ns |    171.838 ns |   28,344 B |
| `$..author`             |                |                |               |            |
| Hyperbee.JsonNode       |      476.74 ns |       2.028 ns |      1.798 ns |       88 B |
| Hyperbee.JsonElement    |      868.72 ns |      16.578 ns |     14.696 ns |      112 B |
| Newtonsoft.JObject      |    1,110.54 ns |       9.071 ns |      7.575 ns |      336 B |
| JsonCons.JsonElement    |    2,043.49 ns |      11.767 ns |     10.431 ns |    2,856 B |
| JsonEverything.JsonNode |   11,945.64 ns |      87.943 ns |     82.262 ns |   20,096 B |
| `$..book[?@.isbn]`      |                |                |               |            |
| Hyperbee.JsonNode       |      577.72 ns |       1.569 ns |      1.225 ns |       88 B |
| Hyperbee.JsonElement    |    1,095.82 ns |       7.860 ns |      7.352 ns |      112 B |
| JsonCons.JsonElement    |    3,125.37 ns |     148.918 ns |    124.353 ns |    3,880 B |
| JsonEverything.JsonNode |   13,351.26 ns |     150.015 ns |    140.324 ns |   23,048 B |
| Newtonsoft.JObject      |             NA |             NA |            NA |         NA |
| `$..book[?@.price == 8.99 && @.category == 'fiction']` |                |                |               |            |
| Hyperbee.JsonNode       |    1,062.17 ns |      26.341 ns |     23.350 ns |       88 B |
| Hyperbee.JsonElement    |    1,465.15 ns |       9.728 ns |      8.624 ns |      112 B |
| JsonCons.JsonElement    |    4,115.07 ns |      98.431 ns |     76.849 ns |    4,072 B |
| JsonEverything.JsonNode |   22,169.53 ns |   1,421.395 ns |  1,186.929 ns |   32,208 B |
| Newtonsoft.JObject      |             NA |             NA |            NA |         NA |
| `$..book[0,1]`          |                |                |               |            |
| Hyperbee.JsonNode       |      491.98 ns |       1.011 ns |      0.789 ns |       88 B |
| Hyperbee.JsonElement    |      980.16 ns |       1.453 ns |      1.214 ns |      112 B |
| Newtonsoft.JObject      |    1,264.43 ns |      12.083 ns |     10.711 ns |      584 B |
| JsonCons.JsonElement    |    2,221.90 ns |      33.405 ns |     27.895 ns |    3,032 B |
| JsonEverything.JsonNode |   12,534.96 ns |     252.495 ns |    210.845 ns |   20,184 B |
| `$.store..price`        |                |                |               |            |
| Hyperbee.JsonNode       |      485.44 ns |       9.855 ns |      8.737 ns |       88 B |
| Hyperbee.JsonElement    |      815.11 ns |      29.722 ns |     27.802 ns |      112 B |
| Newtonsoft.JObject      |    1,128.06 ns |      18.550 ns |     14.483 ns |      472 B |
| JsonCons.JsonElement    |    2,055.95 ns |      78.092 ns |     69.227 ns |    2,864 B |
| JsonEverything.JsonNode |   12,246.16 ns |     166.155 ns |    155.422 ns |   20,440 B |
| `$.store.* #First()`    |                |                |               |            |
| Hyperbee.JsonNode       |      130.96 ns |       0.474 ns |      0.396 ns |       88 B |
| Hyperbee.JsonElement    |      148.31 ns |       2.715 ns |      2.539 ns |      112 B |
| JsonCons.JsonElement    |      245.54 ns |       4.284 ns |      3.578 ns |      568 B |
| Newtonsoft.JObject      |      277.99 ns |       5.906 ns |      4.931 ns |      568 B |
| JsonEverything.JsonNode |      832.72 ns |      24.050 ns |     22.497 ns |    1,640 B |
| `$.store.*`             |                |                |               |            |
| Hyperbee.JsonNode       |      163.49 ns |       2.832 ns |      2.510 ns |       88 B |
| Hyperbee.JsonElement    |      183.29 ns |       4.381 ns |      3.883 ns |      112 B |
| JsonCons.JsonElement    |      259.30 ns |       4.747 ns |      3.706 ns |      568 B |
| Newtonsoft.JObject      |      286.46 ns |       3.127 ns |      2.772 ns |      568 B |
| JsonEverything.JsonNode |    1,109.22 ns |      16.715 ns |     13.050 ns |    1,952 B |
| `$.store.bicycle.color` |                |                |               |            |
| Hyperbee.JsonNode       |       90.87 ns |       0.867 ns |      0.724 ns |       24 B |
| Hyperbee.JsonElement    |      130.98 ns |       1.005 ns |      0.839 ns |       32 B |
| JsonCons.JsonElement    |      210.43 ns |       1.286 ns |      1.203 ns |      416 B |
| Newtonsoft.JObject      |      354.33 ns |       6.786 ns |      5.667 ns |      632 B |
| JsonEverything.JsonNode |    1,256.42 ns |      21.473 ns |     20.086 ns |    2,296 B |
| `$.store.book[-1:]`     |                |                |               |            |
| Hyperbee.JsonNode       |      184.11 ns |       5.873 ns |      5.494 ns |       88 B |
| Hyperbee.JsonElement    |      245.22 ns |       4.969 ns |      4.149 ns |      112 B |
| JsonCons.JsonElement    |      251.28 ns |       3.936 ns |      3.287 ns |      528 B |
| Newtonsoft.JObject      |      362.75 ns |       8.075 ns |      7.159 ns |      656 B |
| JsonEverything.JsonNode |    1,352.44 ns |      44.198 ns |     39.181 ns |    2,312 B |
| `$.store.book[:2]`      |                |                |               |            |
| Hyperbee.JsonNode       |      218.95 ns |      26.429 ns |     22.070 ns |       88 B |
| Hyperbee.JsonElement    |      272.05 ns |       2.237 ns |      1.983 ns |      112 B |
| JsonCons.JsonElement    |      305.39 ns |      17.961 ns |     16.801 ns |      560 B |
| Newtonsoft.JObject      |      388.27 ns |       5.296 ns |      4.954 ns |      648 B |
| JsonEverything.JsonNode |    1,565.89 ns |      45.283 ns |     37.813 ns |    2,624 B |
| `$.store.book[?(!@.isbn)]` |                |                |               |            |
| Hyperbee.JsonNode       |      306.87 ns |       4.709 ns |      4.175 ns |       88 B |
| Hyperbee.JsonElement    |      408.03 ns |       9.204 ns |      8.610 ns |      112 B |
| JsonCons.JsonElement    |      990.90 ns |      20.303 ns |     18.991 ns |    1,408 B |
| JsonEverything.JsonNode |    3,090.52 ns |      32.884 ns |     27.459 ns |    5,520 B |
| Newtonsoft.JObject      |             NA |             NA |            NA |         NA |
| `$.store.book[?(@.author && @.title)]` |                |                |               |            |
| Hyperbee.JsonNode       |      390.32 ns |       0.950 ns |      0.793 ns |       88 B |
| Hyperbee.JsonElement    |      610.64 ns |      14.682 ns |     12.260 ns |      112 B |
| Newtonsoft.JObject      |    1,296.95 ns |      38.797 ns |     32.397 ns |    2,360 B |
| JsonCons.JsonElement    |    1,574.31 ns |      44.876 ns |     41.977 ns |    1,880 B |
| JsonEverything.JsonNode |    5,703.08 ns |     121.753 ns |    101.669 ns |   10,240 B |
| `$.store.book[?(@.category == 'fiction')]` |                |                |               |            |
| Hyperbee.JsonNode       |      610.73 ns |       9.558 ns |      8.473 ns |       88 B |
| Hyperbee.JsonElement    |      655.93 ns |      22.845 ns |     20.252 ns |      112 B |
| Newtonsoft.JObject      |    1,102.36 ns |      14.719 ns |     13.048 ns |    1,912 B |
| JsonCons.JsonElement    |    1,156.45 ns |      32.806 ns |     30.687 ns |    1,472 B |
| JsonEverything.JsonNode |    5,995.10 ns |     217.907 ns |    181.962 ns |    9,288 B |
| `$.store.book[?(@.price < 10 \|\| @.category == 'fiction')]` |                |                |               |            |
| Hyperbee.JsonNode       |      850.10 ns |       4.316 ns |      3.826 ns |       88 B |
| Hyperbee.JsonElement    |      913.43 ns |      36.348 ns |     32.222 ns |      112 B |
| Newtonsoft.JObject      |    1,726.87 ns |      31.638 ns |     29.595 ns |    2,872 B |
| JsonCons.JsonElement    |    2,268.67 ns |     111.021 ns |    103.849 ns |    1,600 B |
| JsonEverything.JsonNode |   10,678.57 ns |     204.962 ns |    171.153 ns |   15,744 B |
| `$.store.book[?(@.price < 10)].title` |                |                |               |            |
| Hyperbee.JsonNode       |      659.29 ns |       7.763 ns |      6.882 ns |       88 B |
| Hyperbee.JsonElement    |      757.68 ns |      29.047 ns |     24.256 ns |      112 B |
| Newtonsoft.JObject      |    1,310.59 ns |      23.045 ns |     20.429 ns |    2,064 B |
| JsonCons.JsonElement    |    1,405.01 ns |      28.232 ns |     26.408 ns |    1,376 B |
| JsonEverything.JsonNode |    6,591.00 ns |     104.468 ns |     92.608 ns |   10,096 B |
| `$.store.book[?(@.price == 8.99)]` |                |                |               |            |
| Hyperbee.JsonNode       |      600.43 ns |      24.438 ns |     21.664 ns |       88 B |
| Hyperbee.JsonElement    |      628.08 ns |       8.887 ns |      7.421 ns |      112 B |
| Newtonsoft.JObject      |    1,105.75 ns |      12.985 ns |     12.146 ns |    1,920 B |
| JsonCons.JsonElement    |    1,301.20 ns |      39.031 ns |     34.600 ns |    1,312 B |
| JsonEverything.JsonNode |    5,706.93 ns |   1,109.849 ns |    926.774 ns |    8,344 B |
| `$.store.book[?(@.price > 10 && @.price < 20)]` |                |                |               |            |
| Hyperbee.JsonNode       |      775.11 ns |       8.982 ns |      8.402 ns |       88 B |
| Hyperbee.JsonElement    |      837.08 ns |      11.152 ns |      9.313 ns |      112 B |
| Newtonsoft.JObject      |    1,643.89 ns |      20.541 ns |     18.209 ns |    2,880 B |
| JsonCons.JsonElement    |    2,143.91 ns |      36.485 ns |     30.466 ns |    1,440 B |
| JsonEverything.JsonNode |    9,651.93 ns |     146.084 ns |    129.500 ns |   14,616 B |
| `$.store.book[?(length(@.title) > 10)]` |                |                |               |            |
| Hyperbee.JsonElement    |      726.44 ns |      20.138 ns |     18.837 ns |      344 B |
| Hyperbee.JsonNode       |      816.51 ns |      30.399 ns |     26.948 ns |      448 B |
| JsonCons.JsonElement    |    3,189.27 ns |      61.764 ns |     54.752 ns |    4,376 B |
| JsonEverything.JsonNode |    8,963.31 ns |      89.187 ns |     83.426 ns |   11,848 B |
| Newtonsoft.JObject      |             NA |             NA |            NA |         NA |
| `$.store.book['category','author']` |                |                |               |            |
| Hyperbee.JsonNode       |      124.72 ns |       1.018 ns |      0.902 ns |       88 B |
| Hyperbee.JsonElement    |      154.67 ns |       2.814 ns |      2.350 ns |      112 B |
| JsonCons.JsonElement    |      196.29 ns |       1.334 ns |      1.183 ns |      408 B |
| Newtonsoft.JObject      |      459.38 ns |      12.849 ns |     10.032 ns |    1,000 B |
| JsonEverything.JsonNode |    1,052.15 ns |      18.695 ns |     17.488 ns |    2,032 B |
| `$.store.book[*].author` |                |                |               |            |
| Hyperbee.JsonNode       |      301.17 ns |       1.620 ns |      1.516 ns |       88 B |
| Hyperbee.JsonElement    |      450.44 ns |       8.430 ns |      7.039 ns |      112 B |
| JsonCons.JsonElement    |      490.51 ns |      10.842 ns |      9.611 ns |      720 B |
| Newtonsoft.JObject      |      510.01 ns |       2.981 ns |      2.489 ns |      784 B |
| JsonEverything.JsonNode |    3,421.47 ns |      60.101 ns |     53.278 ns |    5,704 B |
| `$.store.book[*]`       |                |                |               |            |
| Hyperbee.JsonNode       |      225.47 ns |       2.476 ns |      2.195 ns |       88 B |
| Hyperbee.JsonElement    |      271.27 ns |       7.803 ns |      6.516 ns |      112 B |
| JsonCons.JsonElement    |      284.99 ns |       3.852 ns |      3.603 ns |      592 B |
| Newtonsoft.JObject      |      371.50 ns |       2.607 ns |      2.311 ns |      632 B |
| JsonEverything.JsonNode |    1,964.42 ns |      76.115 ns |     59.426 ns |    3,240 B |
| `$.store.book[0,1]`     |                |                |               |            |
| Hyperbee.JsonNode       |      183.04 ns |       0.940 ns |      0.833 ns |       88 B |
| Hyperbee.JsonElement    |      260.49 ns |      10.419 ns |      8.700 ns |      112 B |
| JsonCons.JsonElement    |      281.34 ns |       6.169 ns |      5.152 ns |      560 B |
| Newtonsoft.JObject      |      449.37 ns |      17.573 ns |     14.674 ns |      736 B |
| JsonEverything.JsonNode |    1,631.86 ns |      40.059 ns |     35.512 ns |    2,656 B |
| `$.store.book[0:3:2]`   |                |                |               |            |
| Hyperbee.JsonNode       |      237.37 ns |       2.761 ns |      2.447 ns |       88 B |
| JsonCons.JsonElement    |      281.52 ns |       7.549 ns |      6.692 ns |      560 B |
| Hyperbee.JsonElement    |      303.43 ns |       1.412 ns |      1.252 ns |      112 B |
| Newtonsoft.JObject      |      438.57 ns |       5.718 ns |      5.069 ns |      696 B |
| JsonEverything.JsonNode |    1,503.64 ns |      18.053 ns |     16.004 ns |    2,624 B |
| `$.store.book[0].title` |                |                |               |            |
| Hyperbee.JsonNode       |       97.42 ns |       0.408 ns |      0.341 ns |       24 B |
| Hyperbee.JsonElement    |      177.23 ns |       5.251 ns |      4.655 ns |       32 B |
| JsonCons.JsonElement    |      247.51 ns |       4.808 ns |      4.262 ns |      448 B |
| Newtonsoft.JObject      |      440.68 ns |       5.518 ns |      4.608 ns |      760 B |
| JsonEverything.JsonNode |    1,757.92 ns |      26.592 ns |     22.205 ns |    3,024 B |
| `$.store.book[0]`       |                |                |               |            |
| Hyperbee.JsonNode       |       83.29 ns |       0.642 ns |      0.600 ns |       24 B |
| Hyperbee.JsonElement    |      133.00 ns |       6.353 ns |      5.943 ns |       32 B |
| JsonCons.JsonElement    |      200.36 ns |       4.627 ns |      4.328 ns |      416 B |
| Newtonsoft.JObject      |      337.69 ns |       3.013 ns |      2.671 ns |      616 B |
| JsonEverything.JsonNode |    1,293.66 ns |      23.525 ns |     20.854 ns |    2,288 B |
| `$`                     |                |                |               |            |
| Hyperbee.JsonNode       |       18.95 ns |       0.329 ns |      0.257 ns |       24 B |
| Hyperbee.JsonElement    |       19.68 ns |       0.467 ns |      0.414 ns |       32 B |
| Newtonsoft.JObject      |       28.96 ns |       1.186 ns |      1.110 ns |      104 B |
| JsonEverything.JsonNode |       44.05 ns |       0.889 ns |      0.788 ns |      136 B |
| JsonCons.JsonElement    |       84.10 ns |       5.749 ns |      4.488 ns |      320 B |

The [Benchmarks](https://stillpoint-software.github.io/hyperbee.json/benchmarks.html) page has the averages and how these were measured.

## Credits

Hyperbee.Json is built upon the great work of several open-source projects. Special thanks to:

- System.Text.Json team for their work on the `System.Text.Json` library.
- Stefan Gössner for the original [JSONPath implementation](https://goessner.net/articles/JsonPath/).
- Atif Aziz's C# port of Goessner's JSONPath library [.NET JSONPath](https://github.com/atifaziz/JSONPath).  
- [JSONPath Compliance Test Suite Team](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite).
- Christoph Burgmer [JSONPath consensus effort](https://cburgmer.github.io/json-path-comparison).
- [Starlight](https://starlight.astro.build/) for the documentation theme.

## Contributing

We welcome contributions! Please see our [Contributing Guide](https://github.com/Stillpoint-Software/.github/blob/main/.github/CONTRIBUTING.md) for more details.


# Status

| Branch     | Action                                                                                                                                                                                                                      |
|------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `main`     | [![Build status](https://github.com/Stillpoint-Software/Hyperbee.Json/actions/workflows/manage_package.yml/badge.svg?event=release)](https://github.com/Stillpoint-Software/Hyperbee.Json/actions/workflows/manage_package.yml)                 |
