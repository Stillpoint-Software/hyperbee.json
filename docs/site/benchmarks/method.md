---
layout: default
title: How It Was Measured
description: "How the Hyperbee.Json benchmarks were measured, the library versions, the document, and how to run them yourself."
parent: Benchmarks
nav_order: 2
---

# How It Was Measured

The benchmarks ran on .NET 10 with BenchmarkDotNet, on a cloud machine with an Intel Xeon processor at 2.60 GHz. Each number is the median of five runs.

- **Query time only:** every library selects from a document that is already parsed. Every match is read, except with `#First()`.
- **Parsed queries:** JsonCons.JsonPath and JsonPath.Net (JsonEverything) reuse a parsed query. Hyperbee.Json and Newtonsoft.Json get the query text on each call. Hyperbee.Json finds it in its cache.
- **Versions:** Hyperbee.Json 4.0.0, JsonCons.JsonPath 1.1.0, JsonPath.Net 3.2.1, and Newtonsoft.Json 13.0.4, with BenchmarkDotNet 0.15.8.
- **Averages:** the geometric mean over the queries that both libraries support.

## Run it yourself

Clone the [repository](https://github.com/Stillpoint-Software/hyperbee.json) and run this in `test/Hyperbee.Json.Benchmark`:

```bash
dotnet run -c Release -f net10.0 -- --filter *JsonPathBenchmark*
```

## The document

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
