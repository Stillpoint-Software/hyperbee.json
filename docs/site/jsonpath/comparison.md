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

## Query caching

Hyperbee.Json caches parsed queries, so passing the same query text again skips the parsing. You get this speed without managing query objects yourself.
