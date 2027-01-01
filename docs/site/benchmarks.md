---
layout: default
title: Benchmarks
description: "Hyperbee.Json benchmarks: JSONPath speed and memory on JsonElement and JsonNode, compared with JsonCons.JsonPath, JsonPath.Net, and Newtonsoft.Json."
nav_order: 4
tableOfContents: false
---

# Benchmarks

Here is a performance comparison of various JSONPath queries on the standard book store document. Hyperbee.Json allocates the least memory on every query,
and is faster on average than each of the other libraries:

| Hyperbee.Json on | Compared with              | Average speed     | Average allocation |
|------------------|----------------------------|-------------------|--------------------|
| `JsonElement`    | JsonCons.JsonPath          | 1.9 times as fast | 13 times less      |
|                  | Newtonsoft.Json, `JObject` | 1.7 times as fast | 10 times less      |
| `JsonNode`       | JsonPath.Net               | 12 times as fast  | 82 times less      |
|                  | Newtonsoft.Json, `JObject` | 2.3 times as fast | 12 times less      |

> .NET 10, BenchmarkDotNet on an Intel Xeon 2.60GHz cloud machine, median of five runs. `#First()` takes only the first match. `NA` indicates the library
> does not support that query.

## Paths

| Method                  |           Mean |          Error |        StdDev |  Allocated |
|-------------------------|---------------:|---------------:|--------------:|-----------:|
| `$.store.* #First()`    |                |                |               |            |
| Hyperbee.JsonNode       |      130.96 ns |       0.474 ns |      0.396 ns |       88 B |
| Hyperbee.JsonElement    |      148.31 ns |       2.715 ns |      2.539 ns |      112 B |
| JsonCons.JsonElement    |      245.54 ns |       4.284 ns |      3.578 ns |      568 B |
| Newtonsoft.JObject      |      277.99 ns |       5.906 ns |      4.931 ns |      568 B |
| JsonEverything.JsonNode |      832.72 ns |      24.050 ns |     22.497 ns |    1,640 B |
| `$.store.*`             |                |                |               |            |
| Hyperbee.JsonNode       |      163.49 ns |       2.832 ns |      2.510 ns |       88 B |
| Hyperbee.JsonElement    |      183.29 ns |       4.381 ns |      3.883 ns |      112 B |
| JsonCons.JsonElement    |      259.30 ns |       4.747 ns |      3.706 ns |      568 B |
| Newtonsoft.JObject      |      286.46 ns |       3.127 ns |      2.772 ns |      568 B |
| JsonEverything.JsonNode |    1,109.22 ns |      16.715 ns |     13.050 ns |    1,952 B |
| `$.store.bicycle.color` |                |                |               |            |
| Hyperbee.JsonNode       |       90.87 ns |       0.867 ns |      0.724 ns |       24 B |
| Hyperbee.JsonElement    |      130.98 ns |       1.005 ns |      0.839 ns |       32 B |
| JsonCons.JsonElement    |      210.43 ns |       1.286 ns |      1.203 ns |      416 B |
| Newtonsoft.JObject      |      354.33 ns |       6.786 ns |      5.667 ns |      632 B |
| JsonEverything.JsonNode |    1,256.42 ns |      21.473 ns |     20.086 ns |    2,296 B |
| `$.store.book[-1:]`     |                |                |               |            |
| Hyperbee.JsonNode       |      184.11 ns |       5.873 ns |      5.494 ns |       88 B |
| Hyperbee.JsonElement    |      245.22 ns |       4.969 ns |      4.149 ns |      112 B |
| JsonCons.JsonElement    |      251.28 ns |       3.936 ns |      3.287 ns |      528 B |
| Newtonsoft.JObject      |      362.75 ns |       8.075 ns |      7.159 ns |      656 B |
| JsonEverything.JsonNode |    1,352.44 ns |      44.198 ns |     39.181 ns |    2,312 B |
| `$.store.book[:2]`      |                |                |               |            |
| Hyperbee.JsonNode       |      218.95 ns |      26.429 ns |     22.070 ns |       88 B |
| Hyperbee.JsonElement    |      272.05 ns |       2.237 ns |      1.983 ns |      112 B |
| JsonCons.JsonElement    |      305.39 ns |      17.961 ns |     16.801 ns |      560 B |
| Newtonsoft.JObject      |      388.27 ns |       5.296 ns |      4.954 ns |      648 B |
| JsonEverything.JsonNode |    1,565.89 ns |      45.283 ns |     37.813 ns |    2,624 B |
| `$.store.book['category','author']` |                |                |               |            |
| Hyperbee.JsonNode       |      124.72 ns |       1.018 ns |      0.902 ns |       88 B |
| Hyperbee.JsonElement    |      154.67 ns |       2.814 ns |      2.350 ns |      112 B |
| JsonCons.JsonElement    |      196.29 ns |       1.334 ns |      1.183 ns |      408 B |
| Newtonsoft.JObject      |      459.38 ns |      12.849 ns |     10.032 ns |    1,000 B |
| JsonEverything.JsonNode |    1,052.15 ns |      18.695 ns |     17.488 ns |    2,032 B |
| `$.store.book[*].author` |                |                |               |            |
| Hyperbee.JsonNode       |      301.17 ns |       1.620 ns |      1.516 ns |       88 B |
| Hyperbee.JsonElement    |      450.44 ns |       8.430 ns |      7.039 ns |      112 B |
| JsonCons.JsonElement    |      490.51 ns |      10.842 ns |      9.611 ns |      720 B |
| Newtonsoft.JObject      |      510.01 ns |       2.981 ns |      2.489 ns |      784 B |
| JsonEverything.JsonNode |    3,421.47 ns |      60.101 ns |     53.278 ns |    5,704 B |
| `$.store.book[*]`       |                |                |               |            |
| Hyperbee.JsonNode       |      225.47 ns |       2.476 ns |      2.195 ns |       88 B |
| Hyperbee.JsonElement    |      271.27 ns |       7.803 ns |      6.516 ns |      112 B |
| JsonCons.JsonElement    |      284.99 ns |       3.852 ns |      3.603 ns |      592 B |
| Newtonsoft.JObject      |      371.50 ns |       2.607 ns |      2.311 ns |      632 B |
| JsonEverything.JsonNode |    1,964.42 ns |      76.115 ns |     59.426 ns |    3,240 B |
| `$.store.book[0,1]`     |                |                |               |            |
| Hyperbee.JsonNode       |      183.04 ns |       0.940 ns |      0.833 ns |       88 B |
| Hyperbee.JsonElement    |      260.49 ns |      10.419 ns |      8.700 ns |      112 B |
| JsonCons.JsonElement    |      281.34 ns |       6.169 ns |      5.152 ns |      560 B |
| Newtonsoft.JObject      |      449.37 ns |      17.573 ns |     14.674 ns |      736 B |
| JsonEverything.JsonNode |    1,631.86 ns |      40.059 ns |     35.512 ns |    2,656 B |
| `$.store.book[0:3:2]`   |                |                |               |            |
| Hyperbee.JsonNode       |      237.37 ns |       2.761 ns |      2.447 ns |       88 B |
| JsonCons.JsonElement    |      281.52 ns |       7.549 ns |      6.692 ns |      560 B |
| Hyperbee.JsonElement    |      303.43 ns |       1.412 ns |      1.252 ns |      112 B |
| Newtonsoft.JObject      |      438.57 ns |       5.718 ns |      5.069 ns |      696 B |
| JsonEverything.JsonNode |    1,503.64 ns |      18.053 ns |     16.004 ns |    2,624 B |
| `$.store.book[0].title` |                |                |               |            |
| Hyperbee.JsonNode       |       97.42 ns |       0.408 ns |      0.341 ns |       24 B |
| Hyperbee.JsonElement    |      177.23 ns |       5.251 ns |      4.655 ns |       32 B |
| JsonCons.JsonElement    |      247.51 ns |       4.808 ns |      4.262 ns |      448 B |
| Newtonsoft.JObject      |      440.68 ns |       5.518 ns |      4.608 ns |      760 B |
| JsonEverything.JsonNode |    1,757.92 ns |      26.592 ns |     22.205 ns |    3,024 B |
| `$.store.book[0]`       |                |                |               |            |
| Hyperbee.JsonNode       |       83.29 ns |       0.642 ns |      0.600 ns |       24 B |
| Hyperbee.JsonElement    |      133.00 ns |       6.353 ns |      5.943 ns |       32 B |
| JsonCons.JsonElement    |      200.36 ns |       4.627 ns |      4.328 ns |      416 B |
| Newtonsoft.JObject      |      337.69 ns |       3.013 ns |      2.671 ns |      616 B |
| JsonEverything.JsonNode |    1,293.66 ns |      23.525 ns |     20.854 ns |    2,288 B |
| `$`                     |                |                |               |            |
| Hyperbee.JsonNode       |       18.95 ns |       0.329 ns |      0.257 ns |       24 B |
| Hyperbee.JsonElement    |       19.68 ns |       0.467 ns |      0.414 ns |       32 B |
| Newtonsoft.JObject      |       28.96 ns |       1.186 ns |      1.110 ns |      104 B |
| JsonEverything.JsonNode |       44.05 ns |       0.889 ns |      0.788 ns |      136 B |
| JsonCons.JsonElement    |       84.10 ns |       5.749 ns |      4.488 ns |      320 B |

## Descendants

| Method                  |           Mean |          Error |        StdDev |  Allocated |
|-------------------------|---------------:|---------------:|--------------:|-----------:|
| `$..['bicycle','price']` |                |                |               |            |
| Hyperbee.JsonNode       |      668.47 ns |       8.738 ns |      7.746 ns |       88 B |
| Hyperbee.JsonElement    |    1,347.43 ns |       6.830 ns |      6.055 ns |      112 B |
| Newtonsoft.JObject      |    1,478.35 ns |      15.970 ns |     12.468 ns |      696 B |
| JsonCons.JsonElement    |    2,840.61 ns |      84.021 ns |     65.598 ns |    4,128 B |
| JsonEverything.JsonNode |   13,708.73 ns |     471.541 ns |    368.148 ns |   22,296 B |
| `$..*`                  |                |                |               |            |
| Newtonsoft.JObject      |    1,145.04 ns |       2.956 ns |      2.308 ns |      320 B |
| Hyperbee.JsonNode       |    1,173.59 ns |      10.636 ns |      9.429 ns |       88 B |
| Hyperbee.JsonElement    |    1,304.11 ns |       4.891 ns |      4.335 ns |      112 B |
| JsonCons.JsonElement    |    3,327.71 ns |      30.271 ns |     28.316 ns |    5,912 B |
| JsonEverything.JsonNode |   17,594.32 ns |     193.845 ns |    171.838 ns |   28,344 B |
| `$..author`             |                |                |               |            |
| Hyperbee.JsonNode       |      476.74 ns |       2.028 ns |      1.798 ns |       88 B |
| Hyperbee.JsonElement    |      868.72 ns |      16.578 ns |     14.696 ns |      112 B |
| Newtonsoft.JObject      |    1,110.54 ns |       9.071 ns |      7.575 ns |      336 B |
| JsonCons.JsonElement    |    2,043.49 ns |      11.767 ns |     10.431 ns |    2,856 B |
| JsonEverything.JsonNode |   11,945.64 ns |      87.943 ns |     82.262 ns |   20,096 B |
| `$..book[0,1]`          |                |                |               |            |
| Hyperbee.JsonNode       |      491.98 ns |       1.011 ns |      0.789 ns |       88 B |
| Hyperbee.JsonElement    |      980.16 ns |       1.453 ns |      1.214 ns |      112 B |
| Newtonsoft.JObject      |    1,264.43 ns |      12.083 ns |     10.711 ns |      584 B |
| JsonCons.JsonElement    |    2,221.90 ns |      33.405 ns |     27.895 ns |    3,032 B |
| JsonEverything.JsonNode |   12,534.96 ns |     252.495 ns |    210.845 ns |   20,184 B |
| `$.store..price`        |                |                |               |            |
| Hyperbee.JsonNode       |      485.44 ns |       9.855 ns |      8.737 ns |       88 B |
| Hyperbee.JsonElement    |      815.11 ns |      29.722 ns |     27.802 ns |      112 B |
| Newtonsoft.JObject      |    1,128.06 ns |      18.550 ns |     14.483 ns |      472 B |
| JsonCons.JsonElement    |    2,055.95 ns |      78.092 ns |     69.227 ns |    2,864 B |
| JsonEverything.JsonNode |   12,246.16 ns |     166.155 ns |    155.422 ns |   20,440 B |

On `$..*`, Newtonsoft also returns the root of the document.

## Filters

| Method                  |           Mean |          Error |        StdDev |  Allocated |
|-------------------------|---------------:|---------------:|--------------:|-----------:|
| `$..[?(@.price < 10)]`  |                |                |               |            |
| Hyperbee.JsonNode       |    1,647.44 ns |      33.748 ns |     29.917 ns |       88 B |
| Hyperbee.JsonElement    |    1,879.80 ns |      23.917 ns |     21.202 ns |      112 B |
| JsonCons.JsonElement    |    7,715.78 ns |     195.542 ns |    163.287 ns |    9,272 B |
| Newtonsoft.JObject      |    7,818.18 ns |   1,352.023 ns |  1,129.001 ns |   12,272 B |
| JsonEverything.JsonNode |   24,172.16 ns |     768.353 ns |    641.610 ns |   42,152 B |
| `$..book[?@.isbn]`      |                |                |               |            |
| Hyperbee.JsonNode       |      577.72 ns |       1.569 ns |      1.225 ns |       88 B |
| Hyperbee.JsonElement    |    1,095.82 ns |       7.860 ns |      7.352 ns |      112 B |
| JsonCons.JsonElement    |    3,125.37 ns |     148.918 ns |    124.353 ns |    3,880 B |
| JsonEverything.JsonNode |   13,351.26 ns |     150.015 ns |    140.324 ns |   23,048 B |
| Newtonsoft.JObject      |             NA |             NA |            NA |         NA |
| `$..book[?@.price == 8.99 && @.category == 'fiction']` |                |                |               |            |
| Hyperbee.JsonNode       |    1,062.17 ns |      26.341 ns |     23.350 ns |       88 B |
| Hyperbee.JsonElement    |    1,465.15 ns |       9.728 ns |      8.624 ns |      112 B |
| JsonCons.JsonElement    |    4,115.07 ns |      98.431 ns |     76.849 ns |    4,072 B |
| JsonEverything.JsonNode |   22,169.53 ns |   1,421.395 ns |  1,186.929 ns |   32,208 B |
| Newtonsoft.JObject      |             NA |             NA |            NA |         NA |
| `$.store.book[?(!@.isbn)]` |                |                |               |            |
| Hyperbee.JsonNode       |      306.87 ns |       4.709 ns |      4.175 ns |       88 B |
| Hyperbee.JsonElement    |      408.03 ns |       9.204 ns |      8.610 ns |      112 B |
| JsonCons.JsonElement    |      990.90 ns |      20.303 ns |     18.991 ns |    1,408 B |
| JsonEverything.JsonNode |    3,090.52 ns |      32.884 ns |     27.459 ns |    5,520 B |
| Newtonsoft.JObject      |             NA |             NA |            NA |         NA |
| `$.store.book[?(@.author && @.title)]` |                |                |               |            |
| Hyperbee.JsonNode       |      390.32 ns |       0.950 ns |      0.793 ns |       88 B |
| Hyperbee.JsonElement    |      610.64 ns |      14.682 ns |     12.260 ns |      112 B |
| Newtonsoft.JObject      |    1,296.95 ns |      38.797 ns |     32.397 ns |    2,360 B |
| JsonCons.JsonElement    |    1,574.31 ns |      44.876 ns |     41.977 ns |    1,880 B |
| JsonEverything.JsonNode |    5,703.08 ns |     121.753 ns |    101.669 ns |   10,240 B |
| `$.store.book[?(@.category == 'fiction')]` |                |                |               |            |
| Hyperbee.JsonNode       |      610.73 ns |       9.558 ns |      8.473 ns |       88 B |
| Hyperbee.JsonElement    |      655.93 ns |      22.845 ns |     20.252 ns |      112 B |
| Newtonsoft.JObject      |    1,102.36 ns |      14.719 ns |     13.048 ns |    1,912 B |
| JsonCons.JsonElement    |    1,156.45 ns |      32.806 ns |     30.687 ns |    1,472 B |
| JsonEverything.JsonNode |    5,995.10 ns |     217.907 ns |    181.962 ns |    9,288 B |
| `$.store.book[?(@.price < 10 \|\| @.category == 'fiction')]` |                |                |               |            |
| Hyperbee.JsonNode       |      850.10 ns |       4.316 ns |      3.826 ns |       88 B |
| Hyperbee.JsonElement    |      913.43 ns |      36.348 ns |     32.222 ns |      112 B |
| Newtonsoft.JObject      |    1,726.87 ns |      31.638 ns |     29.595 ns |    2,872 B |
| JsonCons.JsonElement    |    2,268.67 ns |     111.021 ns |    103.849 ns |    1,600 B |
| JsonEverything.JsonNode |   10,678.57 ns |     204.962 ns |    171.153 ns |   15,744 B |
| `$.store.book[?(@.price < 10)].title` |                |                |               |            |
| Hyperbee.JsonNode       |      659.29 ns |       7.763 ns |      6.882 ns |       88 B |
| Hyperbee.JsonElement    |      757.68 ns |      29.047 ns |     24.256 ns |      112 B |
| Newtonsoft.JObject      |    1,310.59 ns |      23.045 ns |     20.429 ns |    2,064 B |
| JsonCons.JsonElement    |    1,405.01 ns |      28.232 ns |     26.408 ns |    1,376 B |
| JsonEverything.JsonNode |    6,591.00 ns |     104.468 ns |     92.608 ns |   10,096 B |
| `$.store.book[?(@.price == 8.99)]` |                |                |               |            |
| Hyperbee.JsonNode       |      600.43 ns |      24.438 ns |     21.664 ns |       88 B |
| Hyperbee.JsonElement    |      628.08 ns |       8.887 ns |      7.421 ns |      112 B |
| Newtonsoft.JObject      |    1,105.75 ns |      12.985 ns |     12.146 ns |    1,920 B |
| JsonCons.JsonElement    |    1,301.20 ns |      39.031 ns |     34.600 ns |    1,312 B |
| JsonEverything.JsonNode |    5,706.93 ns |   1,109.849 ns |    926.774 ns |    8,344 B |
| `$.store.book[?(@.price > 10 && @.price < 20)]` |                |                |               |            |
| Hyperbee.JsonNode       |      775.11 ns |       8.982 ns |      8.402 ns |       88 B |
| Hyperbee.JsonElement    |      837.08 ns |      11.152 ns |      9.313 ns |      112 B |
| Newtonsoft.JObject      |    1,643.89 ns |      20.541 ns |     18.209 ns |    2,880 B |
| JsonCons.JsonElement    |    2,143.91 ns |      36.485 ns |     30.466 ns |    1,440 B |
| JsonEverything.JsonNode |    9,651.93 ns |     146.084 ns |    129.500 ns |   14,616 B |
| `$.store.book[?(length(@.title) > 10)]` |                |                |               |            |
| Hyperbee.JsonElement    |      726.44 ns |      20.138 ns |     18.837 ns |      344 B |
| Hyperbee.JsonNode       |      816.51 ns |      30.399 ns |     26.948 ns |      448 B |
| JsonCons.JsonElement    |    3,189.27 ns |      61.764 ns |     54.752 ns |    4,376 B |
| JsonEverything.JsonNode |    8,963.31 ns |      89.187 ns |     83.426 ns |   11,848 B |
| Newtonsoft.JObject      |             NA |             NA |            NA |         NA |

## How this was measured

- **Query time only:** every library selects from a document that is already parsed. Every match is read, except with `#First()`.
- **Parsed queries:** JsonCons.JsonPath and JsonPath.Net (JsonEverything) reuse a parsed query. Hyperbee.Json and Newtonsoft.Json get the query text on each call. Hyperbee.Json finds it in its cache.
- **Versions:** Hyperbee.Json 4.0.0, JsonCons.JsonPath 1.1.0, JsonPath.Net 3.2.1, and Newtonsoft.Json 13.0.4, with BenchmarkDotNet 0.15.8.
- **Averages:** the geometric mean over the queries that both libraries support.

To run the benchmark yourself, clone the [repository](https://github.com/Stillpoint-Software/hyperbee.json) and run this in `test/Hyperbee.Json.Benchmark`:

```bash
dotnet run -c Release -f net10.0 -- --filter *JsonPathBenchmark*
```

### The document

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
