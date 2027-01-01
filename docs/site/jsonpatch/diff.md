---
layout: default
title: JsonDiff
description: "Compare two JSON documents in C# and get the JSON Patch operations that turn one into the other."
parent: JsonPatch
nav_order: 3
---

# JsonDiff

`JsonDiff` compares two JSON documents and returns the `PatchOperation` values that turn the source into the target.
The result is a standard [RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html) patch, so any JSON Patch library can apply it.

- **Small patches:** One record added to the front of an array is one operation, however long the array is.
- **No setup for arrays of objects:** Records are matched by their content. There is no identifier property to name.
- **Low memory use:** The working memory is pooled, so the result is almost all that is allocated. See the [benchmarks](../benchmarks/jsondiff.html).

## Compare Two Documents

`Diff` is an extension method on `JsonNode`, `JsonElement`, and `JsonDocument`.

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var source = JsonNode.Parse( """{ "first": "John" }""" );
var target = JsonNode.Parse( """{ "first": "John", "last": "Doe" }""" );

var operations = source.Diff( target );

Console.WriteLine( JsonSerializer.Serialize( operations ) );
// Output: [{"op":"add","path":"/last","value":"Doe"}]
```

`JsonDiff<JsonNode>.Diff` and `JsonDiff<JsonElement>.Diff` do the same without the extension method.

```csharp
using System.Text.Json;
using Hyperbee.Json.Patch;

using var source = JsonDocument.Parse( """{ "first": "John", "age": 41 }""" );
using var target = JsonDocument.Parse( """{ "first": "Mark" }""" );

var operations = JsonDiff<JsonElement>.Diff( source.RootElement, target.RootElement );

foreach ( var operation in operations )
{
    Console.WriteLine( $"{operation.Operation} {operation.Path}" );
}
// Output: Replace /first
// Output: Remove /age
```

The result is empty when the documents are equal. The order of the properties in an object doesn't matter.

## Apply a Diff

Pass the operations to a `JsonPatch` to bring the source up to date.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Patch;

var source = JsonNode.Parse( """{ "name": "Ann", "tags": [ "a", "b" ] }""" );
var target = JsonNode.Parse( """{ "name": "Anna", "tags": [ "a", "b", "c" ] }""" );

var patch = new JsonPatch( source.Diff( target ) );

patch.Apply( source );

Console.WriteLine( JsonNode.DeepEquals( source, target ) );
// Output: True
```

`Diff` compares the whole documents before it returns, so you can change either one while you read the result.

Apply the operations in the order that they are returned. The index of an array item depends on the operations before it.

The value of an operation is the node from the target, not a copy. With `JsonElement` and `JsonDocument`, use the operations, or
serialize them, before you dispose the target document.

## Arrays

An item that is inserted or removed doesn't affect the operations for the other items. An item that changed gets operations for
only the properties that differ.

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var source = JsonNode.Parse(
"""
[
    { "id": 1, "title": "Sword of Honour", "price": 12.99 },
    { "id": 2, "title": "Moby Dick", "price": 8.99 }
]
""" );

var target = JsonNode.Parse(
"""
[
    { "id": 3, "title": "Sayings of the Century", "price": 8.95 },
    { "id": 1, "title": "Sword of Honour", "price": 12.99 },
    { "id": 2, "title": "Moby Dick", "price": 7.50 }
]
""" );

foreach ( var operation in source.Diff( target ) )
{
    Console.WriteLine( JsonSerializer.Serialize( operation ) );
}
// Output: {"op":"add","path":"/0","value":{"id":3,"title":"Sayings of the Century","price":8.95}}
// Output: {"op":"replace","path":"/2/price","value":7.50}
```

Records are still matched when every one of them has changed, such as after a new version number, because they have other values in
common. When two items have so little in common that a single `replace` is smaller, the item is replaced as a whole.

## Compare Objects

`Diff` also takes two .NET objects, and compares the JSON that `JsonSerializer` writes for them.

```csharp
using System.Text.Json;
using Hyperbee.Json.Patch;

var source = new { Name = "Ann", Age = 41 };
var target = new { Name = "Ann", Age = 42 };

var operations = JsonDiff<JsonElement>.Diff( source, target );

Console.WriteLine( JsonSerializer.Serialize( operations ) );
// Output: [{"op":"replace","path":"/Age","value":42}]
```

## Ahead-of-Time Compilation

Comparing nodes, elements, and documents works in apps that are trimmed or compiled ahead of time. To compare objects in such an
app, pass the type information of a source generated `JsonSerializerContext`. Its options, such as the naming policy, apply too.

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;
using Hyperbee.Json.Patch;

var source = new Person( "Ann", 41 );
var target = new Person( "Ann", 42 );

foreach ( var operation in JsonDiff<JsonElement>.Diff( source, target, PersonContext.Default.Person ) )
{
    Console.WriteLine( $"{operation.Operation} {operation.Path} {operation.Value}" );
}
// Output: Replace /age 42

public record Person( string Name, int Age );

[JsonSourceGenerationOptions( PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase )]
[JsonSerializable( typeof( Person ) )]
public partial class PersonContext : JsonSerializerContext;
```
