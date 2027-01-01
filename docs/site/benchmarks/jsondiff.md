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
| `JsonElement`    | JsonCons      | 14 times as fast  | 117 times less |
| `JsonNode`       | JsonPatch.Net | 1.7 times as fast | 32 times less  |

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
| Small object: `replace`, `add` | 0.44 µs | 3.89 µs | **0.39 µs** | 0.74 µs |
| Small object: `replace`, `remove` | 0.36 µs | 3.01 µs | **0.33 µs** | 0.50 µs |
| Insert one record at the front | **14 µs** | 2,603 µs | 69 µs | 370 µs |
| Change one value in 10 records | **35 µs** | 802 µs | 84 µs | 284 µs |
| Change every record, and insert one | **362 µs** | 3,096 µs | 370 µs | 369 µs |
| Shuffle the records | **276 µs** | 2,620 µs | 280 µs | 360 µs |
| Replace every record | 340 µs | 2,689 µs | **332 µs** | 355 µs |
| Random numbers | 50 µs | 359 µs | **46 µs** | 51 µs |

## Memory allocated per diff

| Documents | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPatch.Net<br>`JsonNode` |
|---|---:|---:|---:|---:|
| Small object: `replace`, `add` | 224 B | 4,296 B | **160 B** | 944 B |
| Small object: `replace`, `remove` | 184 B | 3,592 B | **152 B** | 744 B |
| Insert one record at the front | 120 B | 2,459,816 B | **88 B** | 412,984 B |
| Change one value in 10 records | 1,112 B | 676,480 B | **792 B** | 226,376 B |
| Change every record, and insert one | 33,720 B | 2,768,535 B | **24,088 B** | 453,648 B |
| Shuffle the records | 29,336 B | 2,442,080 B | **20,440 B** | 411,376 B |
| Replace every record | 28,824 B | 2,463,627 B | **19,224 B** | 413,688 B |
| Random numbers | 27,512 B | 349,744 B | **18,584 B** | 70,544 B |

Working memory is pooled, so the memory is the operations themselves.

## How it was measured

- **Setup:** .NET 10 and BenchmarkDotNet 0.15.8 on a computer with an Intel Core i9-9980HK processor at 2.40 GHz, which was also doing other work. Each time is the mean of up to 12 rounds, without outliers. Differences of less than about 10% are within the noise. In a second check, where the libraries took turns in one process, the averages were 14 and 1.6 times as fast. Times on your computer will differ.
- **Small objects:** three properties, where one changes and one is added, or one changes and one is removed.
- **Records:** 300 objects with five properties: `id`, `title`, `category`, `price`, and `version`.
- **Random numbers:** two arrays of 300 random numbers from 0 to 99, with nothing else in common.
- **Diff only:** the documents are already parsed. Hyperbee.Json and JsonPatch.Net return operations. JsonCons returns the patch as a `JsonDocument`, and its numbers include creating that document.
- **Averages:** the geometric mean over the eight rows. Inserting at the front has the largest differences. Without that row, memory is 56 times less than JsonCons, and 16 times less than JsonPatch.Net.
- **Versions:** JsonPatch.Net 5.1.1, and JsonCons.Utilities 1.0.0, which supports `JsonElement` only.

To compare the libraries yourself, clone the [repository](https://github.com/Stillpoint-Software/hyperbee.json) and run this in `test/Hyperbee.Json.Benchmark`:

```bash
dotnet run -c Release -f net10.0 -- --filter *JsonDiff*
```

To see the patch sizes:

```bash
dotnet run -c Release -f net10.0 -- diff-sizes
```
