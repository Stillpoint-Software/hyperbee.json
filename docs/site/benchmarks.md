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
