---
layout: default
title: Benchmarks
description: "Hyperbee.Json benchmarks: speed and memory for each JSON standard on JsonElement and JsonNode, compared with other .NET libraries."
has_children: true
nav_order: 4
tableOfContents: false
---

# Benchmarks

Hyperbee.Json is built for low allocation and high performance, on both `JsonElement` and `JsonNode`. These are the averages for each capability, compared with other .NET libraries.

## JSON Path

| Hyperbee.Json on | Against      | Average speed     | Average memory |
|------------------|--------------|-------------------|----------------|
| `JsonElement`    | JsonCons     | 1.9 times as fast | 13 times less  |
|                  | Newtonsoft   | 1.7 times as fast | 10 times less  |
| `JsonNode`       | JsonPath.Net | 12 times as fast  | 82 times less  |
|                  | Newtonsoft   | 2.3 times as fast | 12 times less  |

See the [JSON Path benchmarks](benchmarks/jsonpath.html) for the time and memory of each query.

## JSON Pointer

These averages are for the text of a pointer on each call. Hyperbee.Json allocates nothing to find a value.

| Hyperbee.Json on | Against         | Average speed     | Memory per lookup         |
|------------------|-----------------|-------------------|---------------------------|
| `JsonElement`    | JsonCons        | 1.7 times as fast | 0 B, against 288 to 376 B |
|                  | JsonPointer.Net | 1.9 times as fast | 0 B, against 32 to 240 B  |
| `JsonNode`       | JsonPointer.Net | 2.8 times as fast | 0 B, against 56 to 168 B  |

See the [JSON Pointer benchmarks](benchmarks/jsonpointer.html) for each pointer, and for pointers that are already parsed.

## JSON Patch

These averages apply a patch that is already in memory. Hyperbee.Json changes a `JsonNode` in place, while JsonPatch.Net returns a copy.

| Hyperbee.Json on | Against       | Average speed     | Average memory |
|------------------|---------------|-------------------|----------------|
| `JsonElement`    | JsonCons      | 6.4 times as fast | 3.5 times less |
| `JsonNode`       | JsonPatch.Net | 5.6 times as fast | 21 times less  |
|                  | ASP.NET Core  | 6.5 times as fast | 60 times less  |

See the [JSON Patch benchmarks](benchmarks/jsonpatch.html) for each operation, and for reading a patch and applying it once.

## JSON Merge Patch

| Hyperbee.Json on `JsonElement` | Against  | Average speed     | Average memory |
|--------------------------------|----------|-------------------|----------------|
| Apply a patch                  | JsonCons | 2.6 times as fast | 9 times less   |
| Create a patch                 | JsonCons | 6.0 times as fast | 31 times less  |

Creating a patch is 2.5 times as fast on a small document, and 26 times as fast on one with 1,000 properties.

See the [JSON Merge Patch benchmarks](benchmarks/jsonmergepatch.html) for each document, and for `JsonNode`.

## JSON Canonicalization

| Hyperbee.Json on | Against   | Average speed     | Average memory |
|------------------|-----------|-------------------|----------------|
| `JsonElement`    | Jcs.Net   | 5.6 times as fast | 43 times less  |
|                  | MackySoft | 2.9 times as fast | 24 times less  |
| `JsonNode`       | Jcs.Net   | 7.0 times as fast | 46 times less  |
|                  | MackySoft | 4.1 times as fast | 27 times less  |
| JSON text        | Jcs.Net   | 5.7 times as fast | 43 times less  |
|                  | MackySoft | 4.3 times as fast | 26 times less  |

See the [JSON Canonicalization benchmarks](benchmarks/jsoncanonicalization.html) for each document.

## Helpers

See the [helpers benchmarks](benchmarks/helpers.html) for matches with their paths, comparison, changes by query, and dynamic objects.
