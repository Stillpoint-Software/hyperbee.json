---
layout: default
title: Performance
description: "Hyperbee.Json benchmarks: JSONPath speed and memory on JsonElement and JsonNode, compared with JsonCons.JsonPath, JsonPath.Net, and Newtonsoft.Json."
nav_order: 4
tableOfContents: false
---

# Performance

Hyperbee.Json is built for speed and low memory use. These benchmarks run 29 JSONPath queries on the standard book store document, and
compare version 4.0 with other .NET libraries.

| Hyperbee.Json on | Compared with              | Average speed     | Average allocation |
|------------------|----------------------------|-------------------|--------------------|
| `JsonElement`    | JsonCons.JsonPath          | 1.9 times as fast | 13 times less      |
| `JsonElement`    | Newtonsoft.Json, `JObject` | 1.7 times as fast | 10 times less      |
| `JsonNode`       | JsonPath.Net               | 12 times as fast  | 82 times less      |
| `JsonNode`       | Newtonsoft.Json, `JObject` | 2.3 times as fast | 12 times less      |

Hyperbee.Json allocates the least memory on every query. On `JsonNode`, it is faster than JsonPath.Net on all 29 queries. On `JsonElement`, it is faster
than JsonCons.JsonPath on 28 of 29, all except `$.store.book[0:3:2]`. On both, it is faster than Newtonsoft.Json on 24 of the 25 queries that
Newtonsoft.Json can read, all except `$..*`.

Only the query is timed: the document is already parsed, and the first run of each query isn't counted. See [how this was measured](#how-this-was-measured).

## Paths

Time in nanoseconds. Lower is better.

| Query                                                    | Hyperbee `JsonElement` | Hyperbee `JsonNode` | JsonCons `JsonElement` | JsonPath.Net `JsonNode` | Newtonsoft `JObject` |
|----------------------------------------------------------|-----------------------:|--------------------:|-----------------------:|------------------------:|---------------------:|
| `$`                                                      |                     20 |                  19 |                     84 |                      44 |                   29 |
| `$.store.*`                                              |                    183 |                 163 |                    259 |                   1,109 |                  286 |
| `$.store.*`, first match                                 |                    148 |                 131 |                    246 |                     833 |                  278 |
| `$.store.book[0]`                                        |                    133 |                  83 |                    200 |                   1,294 |                  338 |
| `$.store.book[0].title`                                  |                    177 |                  97 |                    248 |                   1,758 |                  441 |
| `$.store.book[*]`                                        |                    271 |                 225 |                    285 |                   1,964 |                  372 |
| `$.store.book[*].author`                                 |                    450 |                 301 |                    491 |                   3,421 |                  510 |
| <code>$.store.book<wbr>['category',<wbr>'author']</code> |                    155 |                 125 |                    196 |                   1,052 |                  459 |
| `$.store.book[-1:]`                                      |                    245 |                 184 |                    251 |                   1,352 |                  363 |
| `$.store.book[0,1]`                                      |                    260 |                 183 |                    281 |                   1,632 |                  449 |
| `$.store.book[:2]`                                       |                    272 |                 219 |                    305 |                   1,566 |                  388 |
| `$.store.book[0:3:2]`                                    |                    303 |                 237 |                    282 |                   1,504 |                  439 |
| `$.store.bicycle.color`                                  |                    131 |                  91 |                    210 |                   1,256 |                  354 |

Memory allocated, in bytes:

| Query                                                    | Hyperbee `JsonElement` | Hyperbee `JsonNode` | JsonCons `JsonElement` | JsonPath.Net `JsonNode` | Newtonsoft `JObject` |
|----------------------------------------------------------|-----------------------:|--------------------:|-----------------------:|------------------------:|---------------------:|
| `$`                                                      |                     32 |                  24 |                    320 |                     136 |                  104 |
| `$.store.*`                                              |                    112 |                  88 |                    568 |                   1,952 |                  568 |
| `$.store.*`, first match                                 |                    112 |                  88 |                    568 |                   1,640 |                  568 |
| `$.store.book[0]`                                        |                     32 |                  24 |                    416 |                   2,288 |                  616 |
| `$.store.book[0].title`                                  |                     32 |                  24 |                    448 |                   3,024 |                  760 |
| `$.store.book[*]`                                        |                    112 |                  88 |                    592 |                   3,240 |                  632 |
| `$.store.book[*].author`                                 |                    112 |                  88 |                    720 |                   5,704 |                  784 |
| <code>$.store.book<wbr>['category',<wbr>'author']</code> |                    112 |                  88 |                    408 |                   2,032 |                1,000 |
| `$.store.book[-1:]`                                      |                    112 |                  88 |                    528 |                   2,312 |                  656 |
| `$.store.book[0,1]`                                      |                    112 |                  88 |                    560 |                   2,656 |                  736 |
| `$.store.book[:2]`                                       |                    112 |                  88 |                    560 |                   2,624 |                  648 |
| `$.store.book[0:3:2]`                                    |                    112 |                  88 |                    560 |                   2,624 |                  696 |
| `$.store.bicycle.color`                                  |                     32 |                  24 |                    416 |                   2,296 |                  632 |

## Descendants

Time in nanoseconds. Lower is better.

| Query                    | Hyperbee `JsonElement` | Hyperbee `JsonNode` | JsonCons `JsonElement` | JsonPath.Net `JsonNode` | Newtonsoft `JObject` |
|--------------------------|-----------------------:|--------------------:|-----------------------:|------------------------:|---------------------:|
| `$.store..price`         |                    815 |                 485 |                  2,056 |                  12,246 |                1,128 |
| `$..author`              |                    869 |                 477 |                  2,043 |                  11,946 |                1,111 |
| `$..*`                   |                  1,304 |               1,174 |                  3,328 |                  17,594 |                1,145 |
| `$..['bicycle','price']` |                  1,347 |                 668 |                  2,841 |                  13,709 |                1,478 |
| `$..book[0,1]`           |                    980 |                 492 |                  2,222 |                  12,535 |                1,264 |

Memory allocated, in bytes:

| Query                    | Hyperbee `JsonElement` | Hyperbee `JsonNode` | JsonCons `JsonElement` | JsonPath.Net `JsonNode` | Newtonsoft `JObject` |
|--------------------------|-----------------------:|--------------------:|-----------------------:|------------------------:|---------------------:|
| `$.store..price`         |                    112 |                  88 |                  2,864 |                  20,440 |                  472 |
| `$..author`              |                    112 |                  88 |                  2,856 |                  20,096 |                  336 |
| `$..*`                   |                    112 |                  88 |                  5,912 |                  28,344 |                  320 |
| `$..['bicycle','price']` |                    112 |                  88 |                  4,128 |                  22,296 |                  696 |
| `$..book[0,1]`           |                    112 |                  88 |                  3,032 |                  20,184 |                  584 |

On `$..*`, Newtonsoft also returns the root of the document.

## Filters

Time in nanoseconds. Lower is better.

| Query                                                        | Hyperbee `JsonElement` | Hyperbee `JsonNode` | JsonCons `JsonElement` | JsonPath.Net `JsonNode` | Newtonsoft `JObject` |
|--------------------------------------------------------------|-----------------------:|--------------------:|-----------------------:|------------------------:|---------------------:|
| `$..book[?@.isbn]`                                           |                  1,096 |                 578 |                  3,125 |                  13,351 |                  n/a |
| `$.store.book[?(@.price < 10)].title`                        |                    758 |                 659 |                  1,405 |                   6,591 |                1,311 |
| `$.store.book[?(@.price > 10 && @.price < 20)]`              |                    837 |                 775 |                  2,144 |                   9,652 |                1,644 |
| `$.store.book[?(@.category == 'fiction')]`                   |                    656 |                 611 |                  1,156 |                   5,995 |                1,102 |
| `$.store.book[?(@.author && @.title)]`                       |                    611 |                 390 |                  1,574 |                   5,703 |                1,297 |
| `$.store.book[?(@.price == 8.99)]`                           |                    628 |                 600 |                  1,301 |                   5,707 |                1,106 |
| `$..[?(@.price < 10)]`                                       |                  1,880 |               1,647 |                  7,716 |                  24,172 |                7,818 |
| `$..book[?@.price == 8.99 && @.category == 'fiction']`       |                  1,465 |               1,062 |                  4,115 |                  22,170 |                  n/a |
| `$.store.book[?(@.price < 10 \|\| @.category == 'fiction')]` |                    913 |                 850 |                  2,269 |                  10,679 |                1,727 |
| `$.store.book[?(!@.isbn)]`                                   |                    408 |                 307 |                    991 |                   3,091 |                  n/a |
| `$.store.book[?(length(@.title) > 10)]`                      |                    726 |                 817 |                  3,189 |                   8,963 |                  n/a |

Memory allocated, in bytes:

| Query                                                        | Hyperbee `JsonElement` | Hyperbee `JsonNode` | JsonCons `JsonElement` | JsonPath.Net `JsonNode` | Newtonsoft `JObject` |
|--------------------------------------------------------------|-----------------------:|--------------------:|-----------------------:|------------------------:|---------------------:|
| `$..book[?@.isbn]`                                           |                    112 |                  88 |                  3,880 |                  23,048 |                  n/a |
| `$.store.book[?(@.price < 10)].title`                        |                    112 |                  88 |                  1,376 |                  10,096 |                2,064 |
| `$.store.book[?(@.price > 10 && @.price < 20)]`              |                    112 |                  88 |                  1,440 |                  14,616 |                2,880 |
| `$.store.book[?(@.category == 'fiction')]`                   |                    112 |                  88 |                  1,472 |                   9,288 |                1,912 |
| `$.store.book[?(@.author && @.title)]`                       |                    112 |                  88 |                  1,880 |                  10,240 |                2,360 |
| `$.store.book[?(@.price == 8.99)]`                           |                    112 |                  88 |                  1,312 |                   8,344 |                1,920 |
| `$..[?(@.price < 10)]`                                       |                    112 |                  88 |                  9,232 |                  42,152 |               12,272 |
| `$..book[?@.price == 8.99 && @.category == 'fiction']`       |                    112 |                  88 |                  4,072 |                  32,208 |                  n/a |
| `$.store.book[?(@.price < 10 \|\| @.category == 'fiction')]` |                    112 |                  88 |                  1,600 |                  15,744 |                2,872 |
| `$.store.book[?(!@.isbn)]`                                   |                    112 |                  88 |                  1,408 |                   5,520 |                  n/a |
| `$.store.book[?(length(@.title) > 10)]`                      |                    344 |                 448 |                  4,376 |                  11,848 |                  n/a |

"n/a" means that the library can't read the query.

## How this was measured

- **Only the query is timed:** every library selects from a document that is already parsed. The first runs of each query are warmup and aren't counted. Every match is read, except where the table says "first match".
- **Parsed queries:** JsonCons.JsonPath and JsonPath.Net reuse a parsed query. Hyperbee.Json and Newtonsoft.Json get the query text on each call. Hyperbee.Json finds it in its cache.
- **Versions:** Hyperbee.Json 4.0.0, JsonCons.JsonPath 1.1.0, JsonPath.Net 3.2.1, and Newtonsoft.Json 13.0.4.
- **Machine:** .NET 10 on a shared cloud machine with an Intel Xeon processor at 2.60 GHz, with BenchmarkDotNet 0.15.8. Each number is the median of five runs.
- **Averages:** the geometric mean over the queries that both libraries support.

Times on your computer will differ. To run the benchmark yourself, clone the [repository](https://github.com/Stillpoint-Software/hyperbee.json) and run
this in `test/Hyperbee.Json.Benchmark`:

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
