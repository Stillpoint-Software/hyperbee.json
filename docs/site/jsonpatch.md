---
layout: default
title: JsonPatch
description: "Introduction to JSON Patch (RFC 6902) for System.Text.Json: apply patches to JSON documents and create them from differences."
nav_order: 2
---

# Hyperbee JsonPatch

Hyperbee JsonPatch is a high-performance library for applying JSON patches to JSON documents, as defined in [RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html).
It supports both `JsonElement` and `JsonNode`, allowing for efficient and flexible modifications of JSON data.

## Features

- **High Performance:** Optimized for speed and efficiency.
- **Low Memory Allocations:** Designed to minimize memory usage.
- **Conformance:** Follows RFC 6902 for JSON Patch.
- **Supports both `JsonElement` and `JsonNode`:** Works seamlessly with both JSON document types.

## Usage

A patch is a list of operations. Deserialize one from JSON, then apply it to a document.

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "title": "Moby Dick", "price": 8.99 }""" );

var patch = JsonSerializer.Deserialize<JsonPatch>(
"""
[
    { "op": "replace", "path": "/price", "value": 7.50 },
    { "op": "add", "path": "/isbn", "value": "0-553-21311-3" }
]
""" );

patch.Apply( node );

Console.WriteLine( node.ToJsonString() );
// Output: {"title":"Moby Dick","price":7.50,"isbn":"0-553-21311-3"}
```

### Applying a Patch

Patches can be applied to a `JsonNode` in place, or to a `JsonElement` to produce a new `JsonNode`. If an operation fails, 
the changes already made are rolled back. See [Applying Patches](jsonpatch/applying.html).

### JsonPatch Operations

JsonPatch supports `add`, `copy`, `move`, `remove`, `replace`, and `test`. See [Operations](jsonpatch/operations.html).

### JsonDiff

`JsonDiff` compares two documents and returns the operations that turn the first into the second. See [JsonDiff](jsonpatch/diff.html).

### JSON Merge Patch

`JsonMergePatch` applies and creates partial documents, as defined in [RFC 7396](https://www.rfc-editor.org/rfc/rfc7396.html). See [Merge Patch](jsonpatch/merge-patch.html),
and [Patch or Merge Patch](jsonpatch/choosing.html) to decide between the two.
