---
layout: default
title: JSON Patch
description: "JSON Patch benchmarks: speed and memory on JsonElement and JsonNode, compared with JsonPatch.Net, JsonCons.Utilities, and Microsoft.AspNetCore.JsonPatch."
parent: Benchmarks
nav_order: 3
tableOfContents: false
---

# JSON Patch Benchmarks

Hyperbee.Json `JsonPatch` is a low allocation, high performance implementation of [RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html). It passes all 95 cases of the community [JSON Patch test suite](https://github.com/json-patch/json-patch-tests).

## Average speed and memory

With a patch that is already in memory:

| Hyperbee.Json on | Against       | Average speed     | Average memory |
|------------------|---------------|-------------------|----------------|
| `JsonElement`    | JsonCons      | 6.4 times as fast | 3.5 times less |
| `JsonNode`       | JsonPatch.Net | 5.6 times as fast | 21 times less  |
|                  | ASP.NET Core  | 6.5 times as fast | 60 times less  |

Reading the patch and applying it once, as an API does for each request:

| Hyperbee.Json on | Against       | Average speed     | Average memory |
|------------------|---------------|-------------------|----------------|
| `JsonNode`       | JsonPatch.Net | 2.5 times as fast | 2.5 times less |
|                  | JsonCons      | 4.8 times as fast | 3.8 times less |

## Time per patch

The operations ran in the order shown. Each patch leaves the document as it was. The best result in each row is bold.

### Patch in memory

| Operations | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPatch.Net<br>`JsonNode` | ASP.NET Core<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `test` | 972 ns | 8,519 ns | **168 ns** | 1,791 ns | 1,616 ns |
| `replace` | 881 ns | 5,758 ns | **114 ns** | 1,140 ns | 443 ns |
| `add`, `remove` | 966 ns | 6,260 ns | **216 ns** | 1,462 ns | 2,245 ns |
| `copy`, `remove` | 1,018 ns | 5,860 ns | **575 ns** | 1,274 ns | 3,106 ns |
| `move`, `move` | 1,189 ns | 7,354 ns | **407 ns** | 1,953 ns | 2,253 ns |
| 6 operations | 1,754 ns | 9,933 ns | **840 ns** | 3,360 ns | 5,925 ns |

### Read and apply

| Operations | Hyperbee<br>`JsonNode` | JsonPatch.Net<br>`JsonNode` | JsonCons<br>`JsonElement` |
|---|---:|---:|---:|
| `test` | **1,517 ns** | 3,951 ns | 9,040 ns |
| `replace` | **812 ns** | 2,401 ns | 6,215 ns |
| `add`, `remove` | **1,276 ns** | 3,403 ns | 7,062 ns |
| `copy`, `remove` | **1,538 ns** | 3,018 ns | 6,482 ns |
| `move`, `move` | **1,651 ns** | 4,155 ns | 8,340 ns |
| 6 operations | **4,566 ns** | 9,401 ns | 11,338 ns |

## Memory allocated per patch

### Patch in memory

| Operations | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPatch.Net<br>`JsonNode` | ASP.NET Core<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `test` | 1,328 B | 5,592 B | **0 B** | 2,504 B | 4,040 B |
| `replace` | 1,376 B | 3,704 B | **48 B** | 1,552 B | 912 B |
| `add`, `remove` | 1,304 B | 4,064 B | **48 B** | 1,640 B | 5,409 B |
| `copy`, `remove` | 1,256 B | 4,304 B | **368 B** | 1,864 B | 7,448 B |
| `move`, `move` | 1,328 B | 4,760 B | **0 B** | 1,808 B | 3,288 B |
| 6 operations | 1,720 B | 6,624 B | **96 B** | 2,336 B | 12,330 B |

### Read and apply

| Operations | Hyperbee<br>`JsonNode` | JsonPatch.Net<br>`JsonNode` | JsonCons<br>`JsonElement` |
|---|---:|---:|---:|
| `test` | **1,136 B** | 3,672 B | 5,664 B |
| `replace` | **728 B** | 2,264 B | 3,776 B |
| `add`, `remove` | **912 B** | 2,640 B | 4,136 B |
| `copy`, `remove` | **1,160 B** | 2,656 B | 4,376 B |
| `move`, `move` | **1,016 B** | 2,632 B | 4,832 B |
| 6 operations | **2,768 B** | 5,200 B | 6,696 B |

## How it was measured

- **Setup:** .NET 10 on a computer with an Intel Core i9-9980HK processor at 2.40 GHz, which was also doing other work. The libraries took turns in one process, so the load affected all of them. Each time is the median of five runs. Times on your computer will differ.
- **Where the result goes:** Hyperbee.Json and ASP.NET Core change a node in place. JsonPatch.Net returns a new document, and so do Hyperbee.Json and JsonCons on a `JsonElement`. Part of each difference is the cost of that copy.
- **Undo:** the Hyperbee.Json times include what it records to restore the document when an operation fails.
- **Average speed:** the geometric mean over the six patches in each run, and then the median of the five runs.
- **Average memory:** the total for the six patches, compared with the total of the other library.
- **Versions:** JsonPatch.Net 5.1.1, JsonCons.Utilities 1.0.0, which supports `JsonElement` only, and Microsoft.AspNetCore.JsonPatch 10.0.15, which uses Newtonsoft.Json.

To compare the libraries yourself, clone the [repository](https://github.com/Stillpoint-Software/hyperbee.json) and run the BenchmarkDotNet version in `test/Hyperbee.Json.Benchmark`:

```bash
dotnet run -c Release -f net10.0 -- --filter *JsonPatchBenchmark*
```

## The document

```json
{"id":42,"title":"Moby Dick","price":8.99,"author":{"first":"Herman","last":"Melville"},"tags":["classic","whale","sea"]}
```
