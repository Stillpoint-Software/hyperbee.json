---
layout: default
title: Overview
description: "Select JsonElement and JsonNode values with JSONPath in C#, and get the path of each match."
parent: JsonPath
nav_order: 1
---

# Hyperbee JsonPath

Hyperbee JsonPath is a high-performance JSONPath parser for `System.Text.Json`, that supports both `JsonElement` and `JsonNode`.
The library is designed to be fast and extensible, allowing support for other JSON document types and functions.

## Features

Hyperbee is fast, lightweight, and supports **both** `JsonElement` and `JsonNode`.

- High Performance, low allocating.
- Supports **both** `JsonElement`, and `JsonNode`.
- Deferred execution queries with `IEnumerable`.
- Enhanced JsonPath syntax.
- Extendable to support additional JSON document types.
- Follows [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html).

## JSONPath RFC

Hyperbee.Json follows [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html), and aims to support the [JSONPath consensus](https://cburgmer.github.io/json-path-comparison) 
when the RFC is unopinionated. When the RFC is unopinionated, and where the consensus is ambiguous or not aligned with our 
performance and usability goals, we may deviate. Our goal is to provide a robust and performant library while strengthening our alignment with the RFC and the community.

It passes 700 of the 753 cases in the [JSONPath Compliance Test Suite](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite)
as of 2026-12-29, for both `JsonElement` and `JsonNode`. In 39 of the other cases it accepts a query that the RFC forbids. The other 14
cover regular expressions in `match` and `search`, characters outside the Basic Multilingual Plane, and array indexes beyond 32 bits.

## Usage

### Selecting Elements

```csharp
using System.Text.Json;
using Hyperbee.Json.Extensions;

var json = """
{ 
  "store": { 
    "book": [
      { "category": "fiction" }, 
      { "category": "science" } 
    ] 
  } 
}
""";

var root = JsonDocument.Parse(json);
var result = root.Select("$.store.book[*].category");

foreach (var item in result)
{
    Console.WriteLine(item);
}
// Output: fiction
// Output: science
```

### Selecting Nodes

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var json = """
{ 
  "store": { 
    "book": [
      { "category": "fiction" }, 
      { "category": "science" } 
    ] 
  } 
}
""";

var root = JsonNode.Parse(json);
var result = root.Select("$.store.book[0].category");

Console.WriteLine(result.First()); // Output: fiction
```

### Selecting Elements with Path

```csharp
using System.Text.Json;
using Hyperbee.Json.Extensions;

var json = """
{ 
  "store": { 
    "book": [
      { "category": "fiction" }, 
      { "category": "science" } 
    ] 
  } 
}
""";

var root = JsonDocument.Parse(json);
var (element, path) = root.SelectPath("$.store.book[*].category").First();

Console.WriteLine(element); // Output: fiction
Console.WriteLine(path);    // Output: $.store.book[0].category
```

