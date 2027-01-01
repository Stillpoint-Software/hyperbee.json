---
layout: default
title: JsonPatch
description: "Introduction to JSON Patch (RFC 6902) for System.Text.Json: apply patches to JSON documents and create them from differences."
nav_order: 2
---

# Hyperbee JsonPatch

A JSON Patch is a list of changes to a JSON document, as defined in [RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html).
Hyperbee JsonPatch applies one to a `JsonNode` or a `JsonElement`, completely or not at all.

## Features

- **Conformance:** Passes all 95 cases of the community [JSON Patch test suite](https://github.com/json-patch/json-patch-tests), on both `JsonElement` and `JsonNode`.
- **High performance:** Faster than JsonPatch.Net, JsonCons and Microsoft.AspNetCore.JsonPatch. See the [benchmarks](benchmarks/jsonpatch.html).
- **Low allocations:** A `test` or a `move` on a `JsonNode` allocates nothing once the patch has been used.
- **All or nothing:** When an operation fails, the document is exactly as it was, including the order of its properties.
- **Errors without exceptions:** `TryApply` tells you which operation failed, and why.
- **Reusable:** One patch can be applied any number of times, and by several threads at once.
- **AOT ready:** Works in trimmed and ahead-of-time compiled apps.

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

You can also build the same patch in code.

```csharp
using Hyperbee.Json.Patch;

var patch = new JsonPatch()
    .Replace( "/price", 7.50 )
    .Add( "/isbn", "0-553-21311-3" );
```

### Applying a Patch

Patches can be applied to a `JsonNode` in place, or to a `JsonElement` to produce a new `JsonNode`. If an operation fails, 
the changes already made are rolled back. `TryApply` reports the error without an exception. See [Applying Patches](jsonpatch/applying.html).

### JsonPatch Operations

JsonPatch supports `add`, `copy`, `move`, `remove`, `replace`, and `test`. See [Operations](jsonpatch/operations.html).

### HTTP PATCH

[HTTP PATCH in ASP.NET Core](jsonpatch/aspnetcore.html) shows a complete endpoint, with the status code for each error.

### JsonDiff

`JsonDiff` compares two documents and returns the operations that turn the first into the second. See [JsonDiff](jsonpatch/diff.html).

### JSON Merge Patch

`JsonMergePatch` applies and creates partial documents, as defined in [RFC 7396](https://www.rfc-editor.org/rfc/rfc7396.html). See [Merge Patch](jsonpatch/merge-patch.html),
and [Patch or Merge Patch](jsonpatch/choosing.html) to decide between the two.
