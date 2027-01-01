---
layout: default
title: JSON Canonicalization
description: "JSON Canonicalization (RFC 8785) benchmarks: speed and memory on JsonElement, JsonNode, and JSON text, compared with Jcs.Net and MackySoft.Json.Canonicalization."
parent: Benchmarks
nav_order: 6
tableOfContents: false
---

# JSON Canonicalization Benchmarks

Hyperbee.Json `JsonCanonicalizer` is a low allocation, high performance, fully [RFC 8785](https://www.rfc-editor.org/rfc/rfc8785.html) compliant implementation.

## Average speed and memory

| Hyperbee.Json on | Against   | Average speed     | Average memory |
|------------------|-----------|-------------------|----------------|
| `JsonElement`    | Jcs.Net   | 5.6 times as fast | 43 times less  |
|                  | MackySoft | 2.9 times as fast | 24 times less  |
| `JsonNode`       | Jcs.Net   | 7.0 times as fast | 46 times less  |
|                  | MackySoft | 4.1 times as fast | 27 times less  |
| JSON text        | Jcs.Net   | 5.7 times as fast | 43 times less  |
|                  | MackySoft | 4.3 times as fast | 26 times less  |

`MackySoft` is the MackySoft.Json.Canonicalization package.

## Time per document

The best result in each row is bold.

| Document | From | Hyperbee | Jcs.Net | MackySoft |
|---|---|---:|---:|---:|
| Order | `JsonElement` | **3.1 µs** | 12.2 µs | 10.2 µs |
|  | `JsonNode` | **4.5 µs** | 16.2 µs | 15.3 µs |
|  | JSON text | **3.6 µs** | 11.9 µs | 14.6 µs |
| 500 orders | `JsonElement` | **1.6 ms** | 5.4 ms | 4.4 ms |
|  | `JsonNode` | **1.9 ms** | 8.5 ms | 7.4 ms |
|  | JSON text | **1.8 ms** | 7.6 ms | 8.1 ms |
| Coordinates | `JsonElement` | **1.3 ms** | 19.8 ms | 3.2 ms |
|  | `JsonNode` | **1.0 ms** | 19.0 ms | 5.3 ms |
|  | JSON text | **1.5 ms** | 18.9 ms | 5.1 ms |

## Memory allocated per document

Every library returns a new array of UTF-8, and its size is included. It is nearly all that Hyperbee.Json allocates.

| Document | From | Hyperbee | Jcs.Net | MackySoft |
|---|---|---:|---:|---:|
| Order | `JsonElement` | **344 B** | 7.9 KB | 8.3 KB |
|  | `JsonNode` | **344 B** | 8.6 KB | 9.1 KB |
|  | JSON text | **344 B** | 7.9 KB | 8.9 KB |
| 500 orders | `JsonElement` | **163 KB** | 3,952 KB | 3,592 KB |
|  | `JsonNode` | **163 KB** | 4,294 KB | 3,933 KB |
|  | JSON text | **163 KB** | 3,953 KB | 3,880 KB |
| Coordinates | `JsonElement` | **99 KB** | 14,321 KB | 2,742 KB |
|  | `JsonNode` | **100 KB** | 14,520 KB | 2,941 KB |
|  | JSON text | **100 KB** | 14,322 KB | 2,911 KB |

Writing a `JsonElement` to a buffer you reuse takes about the same time, and allocates nothing on .NET 10 and 11.

## How it was measured

The benchmarks ran on .NET 10 with BenchmarkDotNet, on a computer with an Intel Core i9-9980HK processor at 2.40 GHz. Each
number is the median of five runs.

- **Documents:** an order with nested objects, an array of 500 of those orders, and a list of 2,500 coordinates, which is 5,000 numbers of up to 17 digits.
- **Parsed documents:** the `JsonElement` and `JsonNode` rows start from a document that is already parsed. The other packages don't take a `JsonNode`, so their rows include writing it as text first.
- **Same result:** the benchmark checks that every library returns the same bytes before it starts.
- **Versions:** Jcs.Net 0.2.0 and MackySoft.Json.Canonicalization 0.1.0, with BenchmarkDotNet 0.15.8.
- **Averages:** the geometric mean over the three documents. Each ratio compares times from the same run.

Clone the [repository](https://github.com/Stillpoint-Software/hyperbee.json) and run this in `test/Hyperbee.Json.Benchmark`:

```bash
dotnet run -c Release -f net10.0 -- --filter *CanonicalizationBenchmark*
```

See [JSON Canonicalization](../jsoncanonicalization.html) for how to use it.
