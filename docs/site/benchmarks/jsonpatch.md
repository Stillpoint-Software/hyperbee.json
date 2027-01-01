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
| `JsonElement`    | JsonCons      | 6.6 times as fast | 3.5 times less |
| `JsonNode`       | JsonPatch.Net | 5.8 times as fast | 21 times less  |
|                  | ASP.NET Core  | 6.9 times as fast | 60 times less  |

Reading the patch and applying it once, as an API does for each request:

| Hyperbee.Json on | Against       | Average speed     | Average memory |
|------------------|---------------|-------------------|----------------|
| `JsonNode`       | JsonPatch.Net | 2.5 times as fast | 2.5 times less |
|                  | JsonCons      | 5.0 times as fast | 3.8 times less |

## Time per patch

The operations ran in the order shown. Each patch leaves the document as it was. The best result in each row is bold.

### Patch in memory

| Operations | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPatch.Net<br>`JsonNode` | ASP.NET Core<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `test` | 1,012 ns | 8,546 ns | **177 ns** | 1,879 ns | 1,659 ns |
| `replace` | 986 ns | 6,433 ns | **123 ns** | 1,239 ns | 476 ns |
| `add`, `remove` | 971 ns | 6,460 ns | **227 ns** | 1,490 ns | 2,236 ns |
| `copy`, `remove` | 956 ns | 6,568 ns | **444 ns** | 1,466 ns | 3,832 ns |
| `move`, `move` | 1,236 ns | 7,463 ns | **422 ns** | 1,987 ns | 2,303 ns |
| 6 operations | 1,773 ns | 9,669 ns | **909 ns** | 3,422 ns | 6,188 ns |

### Read and apply

| Operations | Hyperbee<br>`JsonNode` | JsonPatch.Net<br>`JsonNode` | JsonCons<br>`JsonElement` |
|---|---:|---:|---:|
| `test` | **1,482 ns** | 4,071 ns | 9,308 ns |
| `replace` | **915 ns** | 2,711 ns | 6,871 ns |
| `add`, `remove` | **1,315 ns** | 3,444 ns | 7,002 ns |
| `copy`, `remove` | **1,451 ns** | 3,302 ns | 7,587 ns |
| `move`, `move` | **1,685 ns** | 4,166 ns | 8,189 ns |
| 6 operations | **4,480 ns** | 9,923 ns | 11,702 ns |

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
| `test` | **1,128 B** | 3,672 B | 5,664 B |
| `replace` | **720 B** | 2,264 B | 3,776 B |
| `add`, `remove` | **904 B** | 2,640 B | 4,136 B |
| `copy`, `remove` | **1,152 B** | 2,656 B | 4,376 B |
| `move`, `move` | **1,008 B** | 2,632 B | 4,832 B |
| 6 operations | **2,760 B** | 5,200 B | 6,696 B |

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
