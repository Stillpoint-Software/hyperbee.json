---
layout: default
title: JSON Pointer
description: "JSON Pointer benchmarks: speed and memory on JsonElement and JsonNode, compared with JsonCons.Utilities and JsonPointer.Net."
parent: Benchmarks
nav_order: 2
tableOfContents: false
---

# JSON Pointer Benchmarks

Hyperbee.Json `JsonPointer` is a high performance implementation of [RFC 6901](https://www.rfc-editor.org/rfc/rfc6901.html) that allocates nothing to find a value.

## Average speed and memory

With a pointer that is already parsed:

| Hyperbee.Json on | Against         | Average speed     | Memory per lookup |
|------------------|-----------------|-------------------|-------------------|
| `JsonElement`    | JsonCons        | 1.9 times as fast | 0 B, against 40 B |
|                  | JsonPointer.Net | 3.5 times as fast | 0 B, against 32 to 240 B |
| `JsonNode`       | JsonPointer.Net | 3.9 times as fast | 0 B, against 56 to 168 B |

With the text of the pointer on each call:

| Hyperbee.Json on | Against         | Average speed     | Memory per lookup |
|------------------|-----------------|-------------------|-------------------|
| `JsonElement`    | JsonCons        | 1.7 times as fast | 0 B, against 288 to 376 B |
|                  | JsonPointer.Net | 1.9 times as fast | 0 B, against 32 to 240 B |
| `JsonNode`       | JsonPointer.Net | 2.8 times as fast | 0 B, against 56 to 168 B |

## Time per lookup

These pointers ran on the standard book store document. The best result in each row is bold.

### Parsed pointer

| Pointer | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | JsonPointer.Net<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPointer.Net<br>`JsonNode` |
|---|---:|---:|---:|---:|---:|
| `/store` | 67 ns | 133 ns | 168 ns | **31 ns** | 84 ns |
| `/store/bicycle/color` | 124 ns | 233 ns | 402 ns | **95 ns** | 361 ns |
| `/store/book/0/title` | 156 ns | 276 ns | 552 ns | **95 ns** | 399 ns |
| `/store/book/2/isbn` | 154 ns | 259 ns | 599 ns | **79 ns** | 377 ns |
| `/store/book/3/price` | 144 ns | 252 ns | 686 ns | **103 ns** | 548 ns |

### Text

| Pointer | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | JsonPointer.Net<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPointer.Net<br>`JsonNode` |
|---|---:|---:|---:|---:|---:|
| `/store` | 156 ns | 305 ns | 193 ns | **64 ns** | 100 ns |
| `/store/bicycle/color` | 262 ns | 420 ns | 425 ns | **155 ns** | 425 ns |
| `/store/book/0/title` | 271 ns | 491 ns | 589 ns | **139 ns** | 386 ns |
| `/store/book/2/isbn` | 260 ns | 457 ns | 656 ns | **112 ns** | 386 ns |
| `/store/book/3/price` | 260 ns | 457 ns | 712 ns | **136 ns** | 534 ns |

## Memory allocated per lookup

### Parsed pointer

| Pointer | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | JsonPointer.Net<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPointer.Net<br>`JsonNode` |
|---|---:|---:|---:|---:|---:|
| `/store` | **0 B** | 40 B | 32 B | **0 B** | 56 B |
| `/store/bicycle/color` | **0 B** | 40 B | 136 B | **0 B** | 168 B |
| `/store/book/0/title` | **0 B** | 40 B | 176 B | **0 B** | 168 B |
| `/store/book/2/isbn` | **0 B** | 40 B | 208 B | **0 B** | 168 B |
| `/store/book/3/price` | **0 B** | 40 B | 240 B | **0 B** | 168 B |

### Text

| Pointer | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | JsonPointer.Net<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPointer.Net<br>`JsonNode` |
|---|---:|---:|---:|---:|---:|
| `/store` | **0 B** | 288 B | 32 B | **0 B** | 56 B |
| `/store/bicycle/color` | **0 B** | 360 B | 136 B | **0 B** | 168 B |
| `/store/book/0/title` | **0 B** | 376 B | 176 B | **0 B** | 168 B |
| `/store/book/2/isbn` | **0 B** | 376 B | 208 B | **0 B** | 168 B |
| `/store/book/3/price` | **0 B** | 376 B | 240 B | **0 B** | 168 B |

## How it was measured

- **Setup:** .NET 10 on a computer with an Intel Core i9-9980HK processor at 2.40 GHz, which was also doing other work. The libraries took turns in one process, so the load affected all of them. Each time is the median of five runs. Times on your computer will differ.
- **Lookup time only:** the document is already parsed.
- **Text:** JsonCons and JsonPointer.Net read the text on each call. So does Hyperbee.Json on a `JsonElement`. On a `JsonNode`, Hyperbee.Json keeps recent pointers in a cache of limited size, and finds the pointer there.
- **Averages:** the geometric mean over the five pointers in each run, and then the median of the five runs.
- **Versions:** JsonCons.Utilities 1.0.0, which supports `JsonElement` only, and JsonPointer.Net 7.1.0.

To compare the libraries yourself, clone the [repository](https://github.com/Stillpoint-Software/hyperbee.json) and run the BenchmarkDotNet version in `test/Hyperbee.Json.Benchmark`:

```bash
dotnet run -c Release -f net10.0 -- --filter *JsonPointerBenchmark*
```
