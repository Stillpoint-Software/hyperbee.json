---
layout: default
title: Applying Patches
description: "Apply a JSON Patch to a JsonNode or JsonElement in C#, and see what happens when an operation fails."
parent: JsonPatch
nav_order: 1
---

# Applying Patches

`JsonPatch` works with both `JsonNode` and `JsonElement`. The difference is where the result goes.

| Method                             | Result
|:-----------------------------------|:-----------
| `void Apply( JsonNode node )`      | Modifies `node` in place
| `JsonNode Apply( JsonElement element )` | Returns a new `JsonNode`, and leaves `element` unchanged

## Patch a JsonNode

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "store": { "book": [ { "category": "fiction" }, { "category": "science" } ] } }""" );

var patch = JsonSerializer.Deserialize<JsonPatch>(
"""
[
    { "op": "add", "path": "/store/book/0/title", "value": "New Book" },
    { "op": "remove", "path": "/store/book/1" }
]
""" );

patch.Apply( node );

Console.WriteLine( node.ToJsonString() );
// Output: {"store":{"book":[{"category":"fiction","title":"New Book"}]}}
```

## Patch a JsonElement

A `JsonElement` is read-only, so `Apply` returns the patched document as a `JsonNode`.

```csharp
using System.Text.Json;
using Hyperbee.Json.Patch;

using var document = JsonDocument.Parse( """{ "first": "John" }""" );

var patch = JsonSerializer.Deserialize<JsonPatch>(
"""
[ { "op": "add", "path": "/last", "value": "Doe" } ]
""" );

var result = patch.Apply( document.RootElement );

Console.WriteLine( result.ToJsonString() );
Console.WriteLine( document.RootElement.GetRawText() );
// Output: {"first":"John","last":"Doe"}
// Output: { "first": "John" }
```

## Errors and Rollback

An operation that cannot be applied throws a `JsonPatchException`. Before the exception reaches your code, the operations that already
ran are undone, so a `JsonNode` is not left partly patched.

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "first": "John" }""" );

var patch = JsonSerializer.Deserialize<JsonPatch>(
"""
[
    { "op": "add", "path": "/last", "value": "Doe" },
    { "op": "remove", "path": "/missing" }
]
""" );

try
{
    patch.Apply( node );
}
catch ( JsonPatchException ex )
{
    Console.WriteLine( ex.Message );
}

Console.WriteLine( node.ToJsonString() );
// Output: The target location '/missing' did not exist.
// Output: {"first":"John"}
```

A patch document that is malformed, for example one with an unknown `op` or no `path`, throws a `JsonException` when it is deserialized.
