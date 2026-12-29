---
layout: default
title: JsonDiff
description: "Compare two JSON documents in C# and get the JSON Patch operations that turn one into the other."
parent: JsonPatch
nav_order: 3
---

# JsonDiff

`JsonDiff` compares two JSON documents and returns the `PatchOperation` values that turn the source into the target.

## Compare Two Documents

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var source = JsonNode.Parse( """{ "first": "John" }""" );
var target = JsonNode.Parse( """{ "first": "John", "last": "Doe" }""" );

var operations = JsonDiff<JsonNode>.Diff( source, target );

Console.WriteLine( JsonSerializer.Serialize( operations ) );
// Output: [{"op":"add","path":"/last","value":"Doe"}]
```

Use `JsonDiff<JsonElement>` to compare elements.

```csharp
using System.Text.Json;
using Hyperbee.Json.Patch;

using var source = JsonDocument.Parse( """{ "first": "John", "age": 41 }""" );
using var target = JsonDocument.Parse( """{ "first": "Mark" }""" );

var operations = JsonDiff<JsonElement>.Diff( source.RootElement, target.RootElement );

foreach ( var operation in operations.OrderBy( x => x.Path ) )
{
    Console.WriteLine( $"{operation.Operation} {operation.Path}" );
}
// Output: Remove /age
// Output: Replace /first
```

## Apply a Diff

Pass the operations to a `JsonPatch` to bring the source up to date.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var source = JsonNode.Parse( """{ "name": "Ann", "tags": [ "a", "b" ] }""" );
var target = JsonNode.Parse( """{ "name": "Anna", "tags": [ "a", "b", "c" ] }""" );

var patch = new JsonPatch( JsonDiff<JsonNode>.Diff( source, target ).ToArray() );

patch.Apply( source );

Console.WriteLine( JsonNode.DeepEquals( source, target ) );
// Output: True
```

`Diff` evaluates lazily. Call `ToArray` before you apply the result, so that the source isn't modified while it is being compared.
