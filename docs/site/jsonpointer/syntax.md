---
layout: default
title: Pointer Syntax
description: "JSON Pointer syntax reference: segments, array indexes, and escaping, with C# examples."
parent: JsonPointer
nav_order: 1
---

# Pointer Syntax

A JSON Pointer is a series of property names and array indexes, each preceded by `/`.

| Pointer                  | Selects
|:-------------------------|:-----------
| `/store/book`            | The `book` property of `store`
| `/store/book/0`          | The first item in `book`
| `/store/book/0/category` | The `category` of the first item

## Escaping

Two characters have special meaning in a pointer, so they are escaped when they appear in a property name.

| Character | Escaped as
|:----------|:-----------
| `~`       | `~0`
| `/`       | `~1`

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Pointer;

var node = JsonNode.Parse( """{ "a/b": 1, "m~n": 2 }""" );

Console.WriteLine( JsonPointer<JsonNode>.FromPointer( node, "/a~1b" ) );
Console.WriteLine( JsonPointer<JsonNode>.FromPointer( node, "/m~0n" ) );
// Output: 1
// Output: 2
```

## Missing Values

`FromPointer` returns the default value when nothing is found: `null` for a `JsonNode`, or an element with a `ValueKind` of `Undefined` for a `JsonElement`.
Use `TryGetFromPointer` to test for a value explicitly.

```csharp
using System.Text.Json;
using Hyperbee.Json.Pointer;

using var document = JsonDocument.Parse( """{ "name": "Ann" }""" );
var root = document.RootElement;

if ( JsonPointer<JsonElement>.TryGetFromPointer( root, "/name", out var name ) )
{
    Console.WriteLine( name.GetString() );
}

Console.WriteLine( JsonPointer<JsonElement>.TryGetFromPointer( root, "/age", out _ ) );
Console.WriteLine( JsonPointer<JsonElement>.FromPointer( root, "/age" ).ValueKind );
// Output: Ann
// Output: False
// Output: Undefined
```
