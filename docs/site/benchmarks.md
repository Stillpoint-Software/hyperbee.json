---
layout: default
title: Benchmarks
description: "Hyperbee.Json benchmarks: JSONPath speed and memory on JsonElement and JsonNode, compared with JsonCons.JsonPath, JsonPath.Net, and Newtonsoft.Json."
has_children: true
nav_order: 4
tableOfContents: false
---

# Benchmarks

Hyperbee.Json `JsonPath` is a low allocation, high performance, fully [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html) compliant implementation.

## Average speed and memory

| Hyperbee.Json on | Against      | Average speed     | Average memory |
|------------------|--------------|-------------------|----------------|
| `JsonElement`    | JsonCons     | 1.9 times as fast | 13 times less  |
|                  | Newtonsoft   | 1.7 times as fast | 10 times less  |
| `JsonNode`       | JsonPath.Net | 12 times as fast  | 82 times less  |
|                  | Newtonsoft   | 2.3 times as fast | 12 times less  |

## Time per query

Here are 10 queries, run on the standard book store document. The best result in each row is bold.

| Query | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `$.store.book[0].title` | 177 ns | 248 ns | **97 ns** | 1,758 ns | 441 ns |
| `$.store.book[*].author` | 450 ns | 491 ns | **301 ns** | 3,421 ns | 510 ns |
| `$.store.book[0:3:2]` | 303 ns | 282 ns | **237 ns** | 1,504 ns | 439 ns |
| `$..author` | 869 ns | 2,043 ns | **477 ns** | 11,946 ns | 1,111 ns |
| `$..['bicycle','price']` | 1,347 ns | 2,841 ns | **668 ns** | 13,709 ns | 1,478 ns |
| `$..*` | 1,304 ns | 3,328 ns | 1,174 ns | 17,594 ns | **1,145 ns** |
| `$..book[?@.isbn]` | 1,096 ns | 3,125 ns | **578 ns** | 13,351 ns | NA |
| `$.store.book[?(@.price < 10)].title` | 758 ns | 1,405 ns | **659 ns** | 6,591 ns | 1,311 ns |
| `$.store.book[?(@.price > 10 && @.price < 20)]` | 837 ns | 2,144 ns | **775 ns** | 9,652 ns | 1,644 ns |
| `$.store.book[?(length(@.title) > 10)]` | **726 ns** | 3,189 ns | 817 ns | 8,963 ns | NA |

## Memory allocated per query

| Query | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `$.store.book[0].title` | 32 B | 448 B | **24 B** | 3,024 B | 760 B |
| `$.store.book[*].author` | 112 B | 720 B | **88 B** | 5,704 B | 784 B |
| `$.store.book[0:3:2]` | 112 B | 560 B | **88 B** | 2,624 B | 696 B |
| `$..author` | 112 B | 2,856 B | **88 B** | 20,096 B | 336 B |
| `$..['bicycle','price']` | 112 B | 4,128 B | **88 B** | 22,296 B | 696 B |
| `$..*` | 112 B | 5,912 B | **88 B** | 28,344 B | 320 B |
| `$..book[?@.isbn]` | 112 B | 3,880 B | **88 B** | 23,048 B | NA |
| `$.store.book[?(@.price < 10)].title` | 112 B | 1,376 B | **88 B** | 10,096 B | 2,064 B |
| `$.store.book[?(@.price > 10 && @.price < 20)]` | 112 B | 1,440 B | **88 B** | 14,616 B | 2,880 B |
| `$.store.book[?(length(@.title) > 10)]` | **344 B** | 4,376 B | 448 B | 11,848 B | NA |

`NA` means that the library does not support the query.

See [All Queries](benchmarks/queries.html) for the full results, and [How It Was Measured](benchmarks/method.html) for the setup and the document.
