---
layout: default
title: JSON Path
description: "JSON Path benchmarks: speed and memory on JsonElement and JsonNode, compared with JsonCons.JsonPath, JsonPath.Net, and Newtonsoft.Json."
parent: Benchmarks
nav_order: 1
tableOfContents: false
---

# JSON Path Benchmarks

Hyperbee.Json `JsonPath` is a low allocation, high performance, fully [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html) compliant implementation.

## Average speed and memory

| Hyperbee.Json on | Against      | Average speed     | Average memory |
|------------------|--------------|-------------------|----------------|
| `JsonElement`    | JsonCons     | 1.9 times as fast | 13 times less  |
|                  | Newtonsoft   | 1.7 times as fast | 10 times less  |
| `JsonNode`       | JsonPath.Net | 12 times as fast  | 82 times less  |
|                  | Newtonsoft   | 2.3 times as fast | 12 times less  |

## Time per query

These are all 29 queries, run on the [standard book store document](#the-document). The best result in each row is bold, and `NA` means that the library does not support the query.

### Paths

| Query | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `$` | 20 ns | 84 ns | **19 ns** | 44 ns | 29 ns |
| `$.store.*` | 183 ns | 259 ns | **163 ns** | 1,109 ns | 286 ns |
| `$.store.*`, first match | 148 ns | 246 ns | **131 ns** | 833 ns | 278 ns |
| `$.store.bicycle.color` | 131 ns | 210 ns | **91 ns** | 1,256 ns | 354 ns |
| `$.store.book[0]` | 133 ns | 200 ns | **83 ns** | 1,294 ns | 338 ns |
| `$.store.book[0].title` | 177 ns | 248 ns | **97 ns** | 1,758 ns | 441 ns |
| `$.store.book[*]` | 271 ns | 285 ns | **225 ns** | 1,964 ns | 372 ns |
| `$.store.book[*].author` | 450 ns | 491 ns | **301 ns** | 3,421 ns | 510 ns |
| `$.store.book[0,1]` | 260 ns | 281 ns | **183 ns** | 1,632 ns | 449 ns |
| <code>$.store.book<wbr>[&#39;category&#39;,&#39;author&#39;]</code> | 155 ns | 196 ns | **125 ns** | 1,052 ns | 459 ns |
| `$.store.book[-1:]` | 245 ns | 251 ns | **184 ns** | 1,352 ns | 363 ns |
| `$.store.book[:2]` | 272 ns | 305 ns | **219 ns** | 1,566 ns | 388 ns |
| `$.store.book[0:3:2]` | 303 ns | 282 ns | **237 ns** | 1,504 ns | 439 ns |

### Descendants

| Query | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `$..*` | 1,304 ns | 3,328 ns | 1,174 ns | 17,594 ns | **1,145 ns** |
| `$..author` | 869 ns | 2,043 ns | **477 ns** | 11,946 ns | 1,111 ns |
| `$.store..price` | 815 ns | 2,056 ns | **485 ns** | 12,246 ns | 1,128 ns |
| `$..['bicycle','price']` | 1,347 ns | 2,841 ns | **668 ns** | 13,709 ns | 1,478 ns |
| `$..book[0,1]` | 980 ns | 2,222 ns | **492 ns** | 12,535 ns | 1,264 ns |

### Filters

| Query | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `$..[?(@.price < 10)]` | 1,880 ns | 7,716 ns | **1,647 ns** | 24,172 ns | 7,818 ns |
| `$..book[?@.isbn]` | 1,096 ns | 3,125 ns | **578 ns** | 13,351 ns | NA |
| <code>$..book<wbr>[?@.price == 8.99 <wbr>&amp;&amp; @.category == &#39;fiction&#39;]</code> | 1,465 ns | 4,115 ns | **1,062 ns** | 22,170 ns | NA |
| `$.store.book[?(!@.isbn)]` | 408 ns | 991 ns | **307 ns** | 3,091 ns | NA |
| <code>$.store.book<wbr>[?(@.author <wbr>&amp;&amp; @.title)]</code> | 611 ns | 1,574 ns | **390 ns** | 5,703 ns | 1,297 ns |
| <code>$.store.book<wbr>[?(@.category == &#39;fiction&#39;)]</code> | 656 ns | 1,156 ns | **611 ns** | 5,995 ns | 1,102 ns |
| <code>$.store.book<wbr>[?(@.price &lt; 10 <wbr>\|\| @.category == &#39;fiction&#39;)]</code> | 913 ns | 2,269 ns | **850 ns** | 10,679 ns | 1,727 ns |
| <code>$.store.book<wbr>[?(@.price &lt; 10)].title</code> | 758 ns | 1,405 ns | **659 ns** | 6,591 ns | 1,311 ns |
| <code>$.store.book<wbr>[?(@.price == 8.99)]</code> | 628 ns | 1,301 ns | **600 ns** | 5,707 ns | 1,106 ns |
| <code>$.store.book<wbr>[?(@.price &gt; 10 <wbr>&amp;&amp; @.price &lt; 20)]</code> | 837 ns | 2,144 ns | **775 ns** | 9,652 ns | 1,644 ns |
| <code>$.store.book<wbr>[?(length(@.title) &gt; 10)]</code> | **726 ns** | 3,189 ns | 817 ns | 8,963 ns | NA |

On `$..*`, Newtonsoft also returns the root of the document.

## Memory allocated per query

Hyperbee.Json allocates the least memory on every query.

### Paths

| Query | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `$` | 32 B | 320 B | **24 B** | 136 B | 104 B |
| `$.store.*` | 112 B | 568 B | **88 B** | 1,952 B | 568 B |
| `$.store.*`, first match | 112 B | 568 B | **88 B** | 1,640 B | 568 B |
| `$.store.bicycle.color` | 32 B | 416 B | **24 B** | 2,296 B | 632 B |
| `$.store.book[0]` | 32 B | 416 B | **24 B** | 2,288 B | 616 B |
| `$.store.book[0].title` | 32 B | 448 B | **24 B** | 3,024 B | 760 B |
| `$.store.book[*]` | 112 B | 592 B | **88 B** | 3,240 B | 632 B |
| `$.store.book[*].author` | 112 B | 720 B | **88 B** | 5,704 B | 784 B |
| `$.store.book[0,1]` | 112 B | 560 B | **88 B** | 2,656 B | 736 B |
| <code>$.store.book<wbr>[&#39;category&#39;,&#39;author&#39;]</code> | 112 B | 408 B | **88 B** | 2,032 B | 1,000 B |
| `$.store.book[-1:]` | 112 B | 528 B | **88 B** | 2,312 B | 656 B |
| `$.store.book[:2]` | 112 B | 560 B | **88 B** | 2,624 B | 648 B |
| `$.store.book[0:3:2]` | 112 B | 560 B | **88 B** | 2,624 B | 696 B |

### Descendants

| Query | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `$..*` | 112 B | 5,912 B | **88 B** | 28,344 B | 320 B |
| `$..author` | 112 B | 2,856 B | **88 B** | 20,096 B | 336 B |
| `$.store..price` | 112 B | 2,864 B | **88 B** | 20,440 B | 472 B |
| `$..['bicycle','price']` | 112 B | 4,128 B | **88 B** | 22,296 B | 696 B |
| `$..book[0,1]` | 112 B | 3,032 B | **88 B** | 20,184 B | 584 B |

### Filters

| Query | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `$..[?(@.price < 10)]` | 112 B | 9,272 B | **88 B** | 42,152 B | 12,272 B |
| `$..book[?@.isbn]` | 112 B | 3,880 B | **88 B** | 23,048 B | NA |
| <code>$..book<wbr>[?@.price == 8.99 <wbr>&amp;&amp; @.category == &#39;fiction&#39;]</code> | 112 B | 4,072 B | **88 B** | 32,208 B | NA |
| `$.store.book[?(!@.isbn)]` | 112 B | 1,408 B | **88 B** | 5,520 B | NA |
| <code>$.store.book<wbr>[?(@.author <wbr>&amp;&amp; @.title)]</code> | 112 B | 1,880 B | **88 B** | 10,240 B | 2,360 B |
| <code>$.store.book<wbr>[?(@.category == &#39;fiction&#39;)]</code> | 112 B | 1,472 B | **88 B** | 9,288 B | 1,912 B |
| <code>$.store.book<wbr>[?(@.price &lt; 10 <wbr>\|\| @.category == &#39;fiction&#39;)]</code> | 112 B | 1,600 B | **88 B** | 15,744 B | 2,872 B |
| <code>$.store.book<wbr>[?(@.price &lt; 10)].title</code> | 112 B | 1,376 B | **88 B** | 10,096 B | 2,064 B |
| <code>$.store.book<wbr>[?(@.price == 8.99)]</code> | 112 B | 1,312 B | **88 B** | 8,344 B | 1,920 B |
| <code>$.store.book<wbr>[?(@.price &gt; 10 <wbr>&amp;&amp; @.price &lt; 20)]</code> | 112 B | 1,440 B | **88 B** | 14,616 B | 2,880 B |
| <code>$.store.book<wbr>[?(length(@.title) &gt; 10)]</code> | **344 B** | 4,376 B | 448 B | 11,848 B | NA |

## How it was measured

- **Setup:** .NET 10 and BenchmarkDotNet 0.15.8 on a cloud machine with an Intel Xeon processor at 2.60 GHz. Each number is the median of five runs. The error is under 5% of the time for 135 of the 141 results. Times on your computer will differ.
- **Query time only:** every library selects from a document that is already parsed. Every match is read, except in the "first match" row.
- **Parsed queries:** JsonCons.JsonPath and JsonPath.Net reuse a parsed query. Hyperbee.Json and Newtonsoft.Json get the query text on each call. Hyperbee.Json finds it in its cache.
- **Averages:** the geometric mean over the queries that both libraries support.
- **Versions:** Hyperbee.Json 4.0.0, JsonCons.JsonPath 1.1.0, JsonPath.Net 3.2.1, and Newtonsoft.Json 13.0.4.

To compare the libraries yourself, clone the [repository](https://github.com/Stillpoint-Software/hyperbee.json) and run this in `test/Hyperbee.Json.Benchmark`:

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
