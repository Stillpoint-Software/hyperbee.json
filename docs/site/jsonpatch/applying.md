---
layout: default
title: Applying Patches
description: "Apply a JSON Patch to a JsonNode or JsonElement in C#, and see what happens when an operation fails."
parent: JsonPatch
nav_order: 1
---

# Applying Patches

`JsonPatch` works with both `JsonNode` and `JsonElement`. The methods differ in where the result goes, and in how they report an error.

| Method                                  | Result                                         | When an operation fails
|:----------------------------------------|:-----------------------------------------------|:-----------
| `void Apply( JsonNode )`                | Changes the node in place                      | Throws `JsonPatchException`
| `JsonNode ApplyTo( JsonNode )`          | Changes the node in place, and returns the root | Throws `JsonPatchException`
| `bool TryApply( JsonNode, out … )`      | Changes the node in place, and returns the root | Returns false
| `JsonNode Apply( JsonElement )`         | Returns a new `JsonNode`                       | Throws `JsonPatchException`
| `bool TryApply( JsonElement, out … )`   | Returns a new `JsonNode`                       | Returns false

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

The result reads the parts that did not change from the original document. Keep the `JsonDocument` open while you use the result, or
pass `document.RootElement.Clone()`.

## Replace the whole document

A path of `""` is the whole document. Use `ApplyTo`, which returns the new root. It returns the same node when the root did not change.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "first": "John" }""" );

var patch = new JsonPatch().Replace( "", new JsonArray( "John", "Ann" ) );

node = patch.ApplyTo( node );

Console.WriteLine( node.ToJsonString() );
// Output: ["John","Ann"]
```

`Apply( JsonNode )` can replace an object with an object, or an array with an array. It cannot turn one into the other in place, so it
throws for the patch above.

## Errors and Rollback

An operation that cannot be applied throws a `JsonPatchException`. Before the exception reaches your code, the operations that already
ran are undone. The `JsonNode` is then exactly as it was, with its properties in the same order.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "first": "John" }""" );

var patch = new JsonPatch()
    .Add( "/last", "Doe" )
    .Remove( "/missing" );

try
{
    patch.Apply( node );
}
catch ( JsonPatchException ex )
{
    Console.WriteLine( ex.Message );
    Console.WriteLine( ex.Error.OperationIndex );
}

Console.WriteLine( node.ToJsonString() );
// Output: The target location '/missing' did not exist.
// Output: 1
// Output: {"first":"John"}
```

## Errors without exceptions

`TryApply` returns false instead of throwing. This is faster when failures are part of normal work, such as a `test` operation that
finds a changed document.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "version": 4, "title": "Draft" }""" );

var patch = new JsonPatch()
    .Test( "/version", 3 )
    .Replace( "/title", "Final" );

if ( !patch.TryApply( node, out var result, out var error ) )
    Console.WriteLine( $"{error.Kind} in operation {error.OperationIndex}: {error.Message}" );

// Output: TestFailed in operation 0: The value at '/version' is not equal to the test value.
```

`JsonPatchError.Kind` is one of these:

| Kind                | Meaning
|:--------------------|:-----------
| `LocationNotFound`  | `path` or `from` does not exist
| `InvalidIndex`      | The last part of an array location is not an index, such as `/tags/first` or `/tags/01`
| `IndexOutOfRange`   | The array index is past the end
| `MoveIntoChild`     | A `move` into a child of the value it moves
| `TestFailed`        | A `test` found a different value
| `RootTypeChanged`   | `Apply( JsonNode )` cannot change the type of the whole document. Use `ApplyTo`
| `InvalidPointer`    | `path` or `from` is not a valid JSON Pointer
| `InvalidValue`      | The value is a `JsonElement` with nothing in it
| `InvalidOperation`  | The `PatchOperationType` is not a defined one
| `DuplicateProperty` | An object has two properties with the same name
| `CopyTooLarge`      | The `copy` operations copied more than `MaxCopySize` allows
| `CopyTooDeep`       | A `copy` of a value that is nested more than 1,000 levels deep

## Limits on copy

A `copy` of a document into itself doubles it. Without a limit, a patch of 30 short operations could use all the memory of your server, so
`JsonPatch` limits what one patch can copy.

`MaxCopySize` is the total for all `copy` operations each time the patch is applied, in bytes of JSON text. The default is 4 MB
(`JsonPatch.DefaultMaxCopySize`). Set it before you apply the patch:

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "a": 1 }""" );

var patch = new JsonPatch { MaxCopySize = 1_000 };

for ( var i = 0; i < 30; i++ )
    patch.Copy( "", $"/copy{i}" );

if ( !patch.TryApply( node, out _, out var error ) )
    Console.WriteLine( $"{error.Kind} in operation {error.OperationIndex}" );

Console.WriteLine( node.ToJsonString() );
// Output: CopyTooLarge in operation 6
// Output: {"a":1}
```

- **To allow more,** set a higher number. `long.MaxValue` allows any size.
- **To refuse every `copy`,** set 0.

The other operations need no limit, because they add no more than the patch itself holds.

A `copy` also fails when its value is nested more than 1,000 levels deep. That is as deep as `Utf8JsonWriter` can write by default.

## Reading a patch

A patch document that is not valid throws a `JsonException` when it is deserialized. That covers an unknown `op`, a missing `path`,
`value` or `from`, and a member that appears twice. Members that an operation does not define are ignored, as RFC 6902 requires.
