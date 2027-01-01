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
| `move`    | `from`  | Removes the value at `from` and adds it at `path`. An existing property at `path` is replaced
| `copy`    | `from`  | Copies the value at `from` to `path`. An existing property at `path` is replaced
| `test`    | `value` | Fails the patch unless the value at `path` equals `value`

Names are lowercase, as in RFC 6902. A property whose value is `null` exists, so every operation can use it.

A patch can copy 4 MB in total, unless you change `MaxCopySize`. See [Limits on copy](applying.html#limits-on-copy).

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

An `add`, `move` or `copy` to an index inserts before the item at that index. Use `-` to add to the end.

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

A `move` reads `path` after the value is gone. Moving `/0` to `/2` in `["a","b","c"]` gives `["b","c","a"]`.

## Testing a value

A `test` compares whole values. Numbers are equal when their values are, so `1` equals `1.0`. The order of properties does not matter,
and the order of array items does.

Put a `test` first to make sure that the document is in the state you expect.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "stock": 3.0, "size": { "w": 1, "h": 2 } }""" );

var patch = new JsonPatch()
    .Test( "/stock", 3 )
    .Test( "/size", new { h = 2, w = 1 } )
    .Replace( "/stock", 2 );

Console.WriteLine( patch.TryApply( node, out var result ) );
Console.WriteLine( result.ToJsonString() );
// Output: True
// Output: {"stock":2,"size":{"w":1,"h":2}}
```

## Building a Patch in Code

`JsonPatch` has a method for each operation. Each one returns the patch, so you can chain them.

```csharp
using System.Text.Json;
using Hyperbee.Json.Patch;

var patch = new JsonPatch()
    .Test( "/version", 3 )
    .Add( "/title", "New Book" )
    .Move( from: "/id", path: "/isbn" )
    .Remove( "/draft" );

Console.WriteLine( JsonSerializer.Serialize( patch ) );
// Output: [{"op":"test","path":"/version","value":3},{"op":"add","path":"/title","value":"New Book"},{"op":"move","path":"/isbn","from":"/id"},{"op":"remove","path":"/draft"}]
```

A path needs `~1` for a `/` in a property name, and `~0` for a `~`. [JsonPointer](../jsonpointer/reusing.html) adds them for you:

```csharp
using System.Text.Json;
using Hyperbee.Json.Patch;
using Hyperbee.Json.Pointer;

var path = JsonPointer.Root.Append( "paths" ).Append( "/users" );

Console.WriteLine( JsonSerializer.Serialize( new JsonPatch().Remove( path.ToString() ) ) );
// Output: [{"op":"remove","path":"/paths/~1users"}]
```

### Values

A value can be null, a string, a number, a boolean, a date, a `Guid`, a `JsonNode`, a `JsonElement`, or any object that
`System.Text.Json` can serialize. The patch copies a `JsonNode` each time it is applied, so your node and the patched documents stay separate.

Pass a `JsonTypeInfo` to choose how an object is serialized. Trimmed and ahead-of-time compiled apps need this for their own types.

```csharp
patch.Add( "/author", author, AppJsonContext.Default.Author );
```

### From operations

A patch can also be made from `PatchOperation` values, such as the result of [JsonDiff](diff.html).

```csharp
using System.Text.Json;
using Hyperbee.Json.Patch;

var patch = new JsonPatch(
    new PatchOperation( PatchOperationType.Add, "/title", From: null, Value: "New Book" ),
    new PatchOperation( PatchOperationType.Remove, "/draft", From: null, Value: null )
);

Console.WriteLine( JsonSerializer.Serialize( patch ) );
// Output: [{"op":"add","path":"/title","value":"New Book"},{"op":"remove","path":"/draft"}]
```
