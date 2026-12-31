---
layout: default
title: Comparison
description: "Hyperbee.Json compared with JsonPath.Net, JsonCons.JsonPath, and Newtonsoft.Json: supported types, and when to choose each one."
parent: JsonPath
nav_order: 4
---

## Comparison with Other Libraries

There are other excellent .NET JSONPath libraries, some with excellent communities. This page covers when to choose
each one. We are interested in growing our community, and invite participation if you have an idea to share, or an improvement to make.

|                         | Hyperbee.Json                | [JsonPath.Net](https://docs.json-everything.net/path/basics/) | [JsonCons.JsonPath](https://danielaparker.github.io/JsonCons.Net/articles/JsonPath/JsonConsJsonPath.html) | [Newtonsoft.Json](https://www.newtonsoft.com/json) |
|-------------------------|------------------------------|--------------------|-------------------|---------------------|
| **Queries**             | `JsonElement` and `JsonNode` | `JsonNode`         | `JsonElement`     | `JObject`, `JToken` |
| **JSON Patch and Diff** | Included                     | Separate package   | Separate package  | No                  |

### When to use each one

- **Hyperbee.Json:** your code holds both `JsonElement` and `JsonNode`, or you want JSONPath, JSON Pointer, JSON Patch, and JSON Diff in one package.
- **JsonPath.Net:** you only use `JsonNode`, or already use other json-everything packages such as JsonSchema.Net.
- **JsonCons.JsonPath:** you only use `JsonElement`, or already use other JsonCons packages.
- **Newtonsoft.Json:** you already use `JObject`.

## Conformance

Hyperbee.Json passes all 753 cases in the [JSONPath Compliance Test Suite](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite)
as of 2026-12-31, for both `JsonElement` and `JsonNode`.

## Speed and memory

Hyperbee.Json selects a value such as `$.store.book[0].title` in under 200 ns. Most queries that have run before allocate about 100 bytes, even on a document with 20,000 objects.
On average it is 1.9 times as fast as JsonCons.JsonPath on `JsonElement`, and 12 times as fast as JsonPath.Net on `JsonNode`.
[Performance](../performance.html) has the benchmarks and how they were measured.

Parsed queries are cached, so passing the same query text again skips the parsing. You get this speed without managing query objects yourself.
