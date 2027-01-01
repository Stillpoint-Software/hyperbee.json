---
layout: default
title: Overview
description: "Select JsonElement and JsonNode values with JSONPath in C#, and get the path of each match."
parent: JsonPath
nav_order: 1
---

# Hyperbee JsonPath

Hyperbee `JsonPath` is a low allocation, high performance, fully [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html) compliant implementation for `System.Text.Json`. It works directly on both `JsonElement` and `JsonNode`.
The library is designed to be fast and extensible, allowing support for other JSON document types and functions.

## Features

Hyperbee is fast, lightweight, and supports **both** `JsonElement` and `JsonNode`.

- High Performance, low allocating. See [the benchmarks](../benchmarks/jsonpath.html).
- Supports **both** `JsonElement`, and `JsonNode`.
- Deferred execution queries with `IEnumerable`.
- Enhanced JsonPath syntax.
- Extendable to support additional JSON document types.
- Follows [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html).

## JSONPath RFC

Hyperbee.Json follows [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html) strictly, so a query gives the same result here as in any other
library that follows the RFC. It also adds a few [extensions](syntax.html#jsonpath-extended-syntax) to filters: math, `in`, and JSON arrays and objects as values.

It passes all 753 cases in the [JSONPath Compliance Test Suite](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite)
as of 2026-12-31, for both `JsonElement` and `JsonNode`.

Upgrading from 3.x? See [What's New in 4.0](whats-new.html), and [Upgrading to 4.0](upgrading.html) for the queries that changed.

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

### Selecting with Paths

`SelectPath` returns each match with its [normalized path](https://www.rfc-editor.org/rfc/rfc9535.html#section-2.7). It works the same on 
`JsonDocument`, `JsonElement`, and `JsonNode`. The path is a valid query that selects only that value.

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
Console.WriteLine(path);    // Output: $['store']['book'][0]['category']
```

To change the matches of a `JsonNode`, see [Changing Matches](changing.html).
