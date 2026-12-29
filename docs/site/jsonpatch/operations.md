---
layout: default
title: Operations
description: "Reference for the JSON Patch operations add, remove, replace, move, copy, and test, with C# examples."
parent: JsonPatch
nav_order: 2
---

# JsonPatch Operations

Each operation has an `op` and a `path`. Paths use [JSON Pointer](../jsonpointer.html) syntax.

| Operation | Uses    | Description
|:----------|:--------|:-----------
| `add`     | `value` | Adds a property, or inserts an array item. An existing property is replaced
| `remove`  |         | Removes the value at `path`
| `replace` | `value` | Replaces the value at `path`, which must exist
| `move`    | `from`  | Removes the value at `from` and adds it at `path`
| `copy`    | `from`  | Copies the value at `from` to `path`
| `test`    | `value` | Fails the patch unless the value at `path` equals `value`

## Example

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "name": "Ann", "tags": [ "a", "c" ], "old": 1 }""" );

var patch = JsonSerializer.Deserialize<JsonPatch>(
"""
[
    { "op": "test", "path": "/name", "value": "Ann" },
    { "op": "add", "path": "/tags/1", "value": "b" },
    { "op": "move", "from": "/old", "path": "/new" },
    { "op": "copy", "from": "/name", "path": "/alias" },
    { "op": "replace", "path": "/name", "value": "Anna" }
]
""" );

patch.Apply( node );

Console.WriteLine( node.ToJsonString() );
// Output: {"name":"Anna","tags":["a","b","c"],"new":1,"alias":"Ann"}
```

## Working with Arrays

An `add` with an index inserts before the item at that index. Use `-` to add to the end.

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "tags": [ "b" ] }""" );

var patch = JsonSerializer.Deserialize<JsonPatch>(
"""
[
    { "op": "add", "path": "/tags/0", "value": "a" },
    { "op": "add", "path": "/tags/-", "value": "c" }
]
""" );

patch.Apply( node );

Console.WriteLine( node.ToJsonString() );
// Output: {"tags":["a","b","c"]}
```

## Creating Operations in Code

Build a patch from `PatchOperation` values when you don't have a patch document.

```csharp
using System.Text.Json;
using Hyperbee.Json.Patch;

var patch = new JsonPatch(
    new PatchOperation( PatchOperationType.Add, "/title", From: null, Value: "New Book" ),
    new PatchOperation( PatchOperationType.Move, "/isbn", From: "/id", Value: null ),
    new PatchOperation( PatchOperationType.Remove, "/draft", From: null, Value: null )
);

Console.WriteLine( JsonSerializer.Serialize( patch ) );
// Output: [{"op":"add","path":"/title","value":"New Book"},{"op":"move","path":"/isbn","from":"/id"},{"op":"remove","path":"/draft"}]
```
