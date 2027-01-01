---
layout: default
title: JSON Diff
description: "JSON Diff benchmarks: speed, memory, and patch size on JsonElement and JsonNode, compared with JsonPatch.Net and JsonCons.Utilities."
parent: Benchmarks
nav_order: 5
tableOfContents: false
---

# JSON Diff Benchmarks

Hyperbee.Json `JsonDiff` is a low allocation, high performance diff that creates small [RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html) patches. Add a record to the front of 300, and the patch is one operation.

## Average speed and memory

| Hyperbee.Json on | Against       | Average speed     | Average memory |
|------------------|---------------|-------------------|----------------|
| `JsonElement`    | JsonCons      | 13 times as fast  | 117 times less |
| `JsonNode`       | JsonPatch.Net | 1.3 times as fast | 30 times less  |

## Patch size

A small patch is faster to send, store, and apply. These are the operations in each patch, and its length as JSON. JsonPatch.Net and JsonCons create patches of the same size. The best result in each row is bold.

| Array of 300 items | Hyperbee<br>operations | Others<br>operations | Hyperbee<br>characters | Others<br>characters |
|---|---:|---:|---:|---:|
| Insert one record at the front | **1** | 1,141 | **115** | 60,309 |
| Change one value in 10 records | 10 | 10 | 486 | 486 |
| Change every record, and insert one | **301** | 1,440 | **14,707** | 74,852 |
| Shuffle the records | **319** | 1,130 | **34,093** | 59,675 |
| Replace every record | **300** | 1,147 | **35,771** | 60,726 |
| Random numbers | **290** | 298 | **11,877** | 12,383 |

## Time per diff

| Documents | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPatch.Net<br>`JsonNode` |
|---|---:|---:|---:|---:|
| Small object: `replace`, `add` | **0.45 µs** | 4.01 µs | **0.45 µs** | 0.95 µs |
| Small object: `replace`, `remove` | 0.60 µs | 4.16 µs | **0.53 µs** | 0.61 µs |
| Insert one record at the front | **29 µs** | 3,979 µs | 108 µs | 459 µs |
| Change one value in 10 records | **65 µs** | 1,181 µs | 193 µs | 439 µs |
| Change every record, and insert one | **498 µs** | 7,049 µs | 545 µs | 549 µs |
| Shuffle the records | 394 µs | 3,242 µs | 391 µs | **379 µs** |
| Replace every record | 414 µs | 2,853 µs | 478 µs | **376 µs** |
| Random numbers | 62 µs | 462 µs | 93 µs | **52 µs** |

## Memory allocated per diff

| Documents | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPatch.Net<br>`JsonNode` |
|---|---:|---:|---:|---:|
| Small object: `replace`, `add` | 224 B | 4,296 B | **160 B** | 944 B |
| Small object: `replace`, `remove` | 184 B | 3,592 B | **152 B** | 744 B |
| Insert one record at the front | 120 B | 2,459,816 B | **88 B** | 412,984 B |
| Change one value in 10 records | 1,112 B | 676,480 B | **792 B** | 226,376 B |
| Change every record, and insert one | 33,720 B | 2,768,528 B | **24,088 B** | 453,648 B |
| Shuffle the records | 29,336 B | 2,442,080 B | **20,440 B** | 411,376 B |
| Replace every record | 28,824 B | 2,463,627 B | **19,224 B** | 413,688 B |
| Random numbers | **27,512 B** | 349,744 B | 32,984 B | 70,544 B |

Working memory is pooled, so the memory is the operations themselves.

## How it was measured

- **Setup:** .NET 10 and BenchmarkDotNet 0.15.8 on a computer with an Intel Core i9-9980HK processor at 2.40 GHz, which was also doing other work. Each time is the mean of up to 12 rounds, without outliers. Differences of less than about 15% are within the noise. In a second check, where the libraries took turns in one process, the averages were 12 and 1.4 times as fast. Times on your computer will differ.
- **Small objects:** three properties, where one changes and one is added, or one changes and one is removed.
- **Records:** 300 objects with five properties: `id`, `title`, `category`, `price`, and `version`.
- **Random numbers:** two arrays of 300 random numbers from 0 to 99, with nothing else in common.
- **Diff only:** the documents are already parsed. Hyperbee.Json and JsonPatch.Net return operations. JsonCons returns the patch as a `JsonDocument`, and its numbers include creating that document.
- **Averages:** the geometric mean over the eight rows. Inserting at the front has the largest differences. Without that row, memory is 56 times less than JsonCons, and 15 times less than JsonPatch.Net.
- **Versions:** JsonPatch.Net 5.1.1, and JsonCons.Utilities 1.0.0, which supports `JsonElement` only.

To compare the libraries yourself, clone the [repository](https://github.com/Stillpoint-Software/hyperbee.json) and run this in `test/Hyperbee.Json.Benchmark`:

```bash
dotnet run -c Release -f net10.0 -- --filter *JsonDiff*
```

To see the patch sizes:

```bash
dotnet run -c Release -f net10.0 -- diff-sizes
```
