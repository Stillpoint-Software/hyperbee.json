---
layout: default
title: JSON Merge Patch
description: "JSON Merge Patch benchmarks: speed and memory of applying and creating merge patches on JsonElement and JsonNode, compared with JsonCons.Utilities."
parent: Benchmarks
nav_order: 4
tableOfContents: false
---

# JSON Merge Patch Benchmarks

Hyperbee.Json `JsonMergePatch` is a low allocation, high performance implementation of [RFC 7396](https://www.rfc-editor.org/rfc/rfc7396.html) that passes every example in the standard.

## Average speed and memory

| Hyperbee.Json on `JsonElement` | Against  | Average speed     | Average memory |
|--------------------------------|----------|-------------------|----------------|
| Apply a patch                  | JsonCons | 2.6 times as fast | 9 times less   |
| Create a patch                 | JsonCons | 6.0 times as fast | 31 times less  |

Hyperbee.Json also works on `JsonNode`, where applying a patch changes the document in place. JsonCons supports `JsonElement` only.

## Time

The best result in each row is bold.

### Apply a patch

| Document | Hyperbee<br>`JsonElement` | Hyperbee<br>to a writer | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` |
|---|---:|---:|---:|---:|
| Small | 2.8 µs | 2.0 µs | 5.9 µs | **0.18 µs** |
| Nested | 14.4 µs | 6.9 µs | 47.4 µs | **0.25 µs** |
| Large | 258 µs | 145 µs | 643 µs | **8.1 µs** |

### Create a patch

| Document | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` |
|---|---:|---:|---:|
| Small | 3.0 µs | 7.4 µs | **0.51 µs** |
| Nested | 11.8 µs | 40.4 µs | **6.9 µs** |
| Large | 369 µs | 9,608 µs | **125 µs** |

On large objects, `JsonMergePatch` makes an index of the property names, so the time grows in step with the size of the document.

## Memory allocated

### Apply a patch

| Document | Hyperbee<br>`JsonElement` | Hyperbee<br>to a writer | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` |
|---|---:|---:|---:|---:|
| Small | 464 B | **0 B** | 4,328 B | 160 B |
| Nested | 3,720 B | **0 B** | 29,864 B | 144 B |
| Large | 45,672 B | **0 B** | 418,360 B | 5,280 B |

On `JsonElement`, the memory is the patched document itself. Working memory is pooled.

### Create a patch

| Document | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` |
|---|---:|---:|---:|
| Small | **408 B** | 3,760 B | 1,064 B |
| Nested | **464 B** | 41,504 B | 1,504 B |
| Large | **4,992 B** | 176,256 B | 15,528 B |

## How it was measured

- **Setup:** .NET 10 on a computer with an Intel Core i9-9980HK processor at 2.40 GHz, which was also doing other work. The libraries took turns in one process, so the load affected all of them. Each time is the fastest round of a run, and the median over five runs. Times on your computer will differ.
- **Small:** the example in section 3 of the RFC, with four changes.
- **Nested:** an order with nested objects and 20 items, where three nested values change.
- **Large:** one object with 1,000 properties, where 100 change, 10 are removed, and 10 are new.
- **Merge time only:** the documents and patches are already parsed. On `JsonNode`, the same patch is applied to the same document again and again, so properties that it removes are already gone.
- **Averages:** the geometric mean over the three documents.
- **Versions:** JsonCons.Utilities 1.0.0, and BenchmarkDotNet 0.15.8 for the memory.

To compare the libraries yourself, clone the [repository](https://github.com/Stillpoint-Software/hyperbee.json) and run the BenchmarkDotNet version in `test/Hyperbee.Json.Benchmark`:

```bash
dotnet run -c Release -f net10.0 -- --filter *JsonMergePatchBenchmark*
```
