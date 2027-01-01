---
layout: default
title: Helpers
description: "Benchmarks of the Hyperbee.Json helpers: normalized paths, deep comparison, changes by query, and dynamic objects, with speed and memory."
parent: Benchmarks
nav_order: 7
tableOfContents: false
---

# Helpers Benchmarks

The helpers find [normalized paths](../additional-classes/elements.html#find-the-path-of-an-element), compare JSON, [change the matches of a query](../jsonpath/changing.html), and read [dynamic objects](../additional-classes/dynamic.html), with low allocation on both `JsonElement` and `JsonNode`.

## Matches with their paths

`SelectPath` returns each match of a query with its path. These numbers are for the query `$..price`.

| Hyperbee.Json on | Against      | Document       | Speed             | Memory        |
|------------------|--------------|----------------|-------------------|---------------|
| `JsonElement`    | JsonCons     | Book store     | 1.6 times as fast | 9 times less  |
|                  | JsonCons     | 20,000 objects | 3.9 times as fast | 16 times less |
| `JsonNode`       | JsonPath.Net | Book store     | 13 times as fast  | 35 times less |
|                  | JsonPath.Net | 20,000 objects | 9 times as fast   | 31 times less |
|                  | Newtonsoft   | Book store     | 1.9 times as fast | 3 times less  |

The best result in each row is bold.

| Time | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| Book store | 3.3 μs | 5.2 μs | **1.8 μs** | 21.8 μs | 3.5 μs |
| 20,000 objects | 7.3 ms | 29.8 ms | **5.8 ms** | 50.0 ms | not measured |

| Memory | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| Book store | 744 B | 6,936 B | **728 B** | 25,400 B | 2,088 B |
| 20,000 objects | **1.1 MB** | 18.1 MB | 1.8 MB | 54.5 MB | not measured |

## Comparison

These compare two copies of the book store document.

| Operation | Time | Memory |
|---|---:|---:|
| `DeepEquals` | 3.0 μs | 0 B |
| `DeepEquals`, with the members in another order | 6.0 μs | 4,112 B |
| `GetHashCode` of `JsonElementDeepEqualityComparer` | 2.1 μs | 0 B |

The hash code covers every value of the document, so it also tells apart documents that differ only deep inside.

## Paths, changes and dynamic objects

These also use the book store document.

| Operation | Time | Memory |
|---|---:|---:|
| `JsonPathBuilder`: create it, and find the path of one element | 0.6 μs | 912 B |
| `SetMatches`, for `$..price` | 2.8 μs | 888 B |
| `DynamicJsonConverter`: read the document | 9.5 μs | 3,788 B |
| `DynamicJsonConverter`: write the document | 3.5 μs | 1,448 B |

## How it was measured

- **Setup:** .NET 10 on a computer with an Intel Core i9-9980HK processor at 2.40 GHz, which was also doing other work. The methods took turns in one process, so the load affected all of them. Each number is the median of five runs. Times on your computer will differ.
- **Work included:** the documents are already parsed, and the text of every path is read. JsonCons and JsonPath.Net reuse a parsed query. Hyperbee.Json and Newtonsoft.Json get the query text on each call.
- **Documents:** the [book store](jsonpath.html#the-document), and an array of 20,000 objects with an `id` and a `price`.
- **Versions:** JsonCons.JsonPath 1.1.0, JsonPath.Net 3.2.1, and Newtonsoft.Json 13.0.4.

To run the BenchmarkDotNet version of these yourself, clone the [repository](https://github.com/Stillpoint-Software/hyperbee.json) and run this in `test/Hyperbee.Json.Benchmark`:

```bash
dotnet run -c Release -f net10.0 -- --filter *HelperBenchmark*
```
