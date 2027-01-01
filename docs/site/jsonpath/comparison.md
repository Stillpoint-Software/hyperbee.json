---
layout: default
title: Comparison
description: "Hyperbee.Json compared with JsonPath.Net, JsonCons.JsonPath, and Newtonsoft.Json: supported types, conformance, speed, and memory."
parent: JsonPath
nav_order: 4
---

## Comparison with Other Libraries

There are other excellent .NET JSONPath libraries, some with excellent communities. We are interested in growing our community, and invite participation if you have an idea to share, or an improvement to make.

|                         | Hyperbee.Json                | [JsonPath.Net](https://docs.json-everything.net/path/basics/) | [JsonCons.JsonPath](https://danielaparker.github.io/JsonCons.Net/articles/JsonPath/JsonConsJsonPath.html) | [Newtonsoft.Json](https://www.newtonsoft.com/json) |
|-------------------------|------------------------------|--------------------|-------------------|---------------------|
| **Queries**             | `JsonElement`, `JsonNode`   | `JsonNode`         | `JsonElement`     | `JObject`, `JToken` |
| **JSON Patch and Diff** | Included                     | Separate package   | Separate package  | No                  |

## When to use it

**Use Hyperbee.Json when:**

- Performance and low memory allocations are core concerns.
- You want an RFC compliant implementation.
- You want to query `JsonElement` or `JsonNode`.
- You want JSONPath, JSON Pointer, JSON Patch, and JSON Diff in one package.
- You need the path of each match, or your own filter functions.

## Conformance

Hyperbee.Json passes all 753 cases in the [JSONPath Compliance Test Suite](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite)
as of 2026-12-31, for both `JsonElement` and `JsonNode`.

## Speed and memory

Hyperbee.Json selects a value such as `$.store.book[0].title` in under 200 ns. Most queries that have run before allocate about 100 bytes, even on a document with 20,000 objects.
On average it is 1.9 times as fast as JsonCons.JsonPath on `JsonElement`, and 12 times as fast as JsonPath.Net on `JsonNode`.
See the [JSON Path benchmarks](../benchmarks/jsonpath.html) and how they were measured.

Parsed queries are cached, so passing the same query text again skips the parsing. You get this speed without managing query objects yourself.
