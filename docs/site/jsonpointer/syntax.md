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
| An empty string          | The whole document
| `/store/book`            | The `book` property of `store`
| `/store/book/0`          | The first item in `book`
| `/store/book/0/category` | The `category` of the first item
| `/`                      | The property whose name is an empty string

## Names and Indexes

The document decides if a segment is a name or an index. `/2024` is the property `2024` of an object, and item 2024 of an array.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var node = JsonNode.Parse( """{ "2024": [ "first", "second" ] }""" );

Console.WriteLine( node.FromJsonPointer( "/2024/1" ) );
// Output: second
```

An index is `0`, or digits that do not start with `0`. In an array, segments such as `-1`, `+1`, and `01` find nothing. 
So does `-`, which [JSON Patch](../jsonpatch.html) uses for the position after the last item.

## Escaping

Two characters have special meaning in a pointer, so they are escaped when they appear in a property name.

| Character | Escaped as
|:----------|:-----------
| `~`       | `~0`
| `/`       | `~1`

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var node = JsonNode.Parse( """{ "a/b": 1, "m~n": 2 }""" );

Console.WriteLine( node.FromJsonPointer( "/a~1b" ) );
Console.WriteLine( node.FromJsonPointer( "/m~0n" ) );
// Output: 1
// Output: 2
```

[`JsonPointer.Append`](reusing.html#building) adds the escapes for you.

## URI Fragments

A pointer can be the fragment of a URI, as in the `$ref` of a JSON Schema or an OpenAPI document. It starts with `#`, and is percent-encoded.
Every method that reads a pointer accepts this form, and `ToFragment` writes it.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;
using Hyperbee.Json.Pointer;

var node = JsonNode.Parse( """{ "sale price": 7.50 }""" );

Console.WriteLine( node.FromJsonPointer( "#/sale%20price" ) );
Console.WriteLine( JsonPointer.Parse( "/sale price" ).ToFragment() );
// Output: 7.50
// Output: #/sale%20price
```

## Missing Values

`FromJsonPointer` returns the default value when nothing is found: `null` for a `JsonNode`, or an element with a `ValueKind` of `Undefined` for a `JsonElement`.
Use `TryGetFromJsonPointer` to tell a missing value from a JSON `null`.

```csharp
using System.Text.Json;
using Hyperbee.Json.Extensions;

using var document = JsonDocument.Parse( """{ "name": "Ann" }""" );

if ( document.TryGetFromJsonPointer( "/name", out var name ) )
{
    Console.WriteLine( name.GetString() );
}

Console.WriteLine( document.TryGetFromJsonPointer( "/age", out _ ) );
Console.WriteLine( document.FromJsonPointer( "/age" ).ValueKind );
// Output: Ann
// Output: False
// Output: Undefined
```

## Invalid Pointers

Text is not a pointer when it does not start with `/`, or when `~` is not followed by `0` or `1`. In a URI fragment, an invalid percent-encoding is an error too.

| Method                                           | For invalid text
|:-------------------------------------------------|:-----------
| `TryGetFromJsonPointer`, `TryGetFromPointer`     | Returns false
| `JsonPointer.TryParse`                           | Returns false
| `FromJsonPointer`, `FromPointer`                 | Throws an `ArgumentException`
| `JsonPointer.Parse`                              | Throws a `FormatException`

## Changes after 4.0.0

Pointers follow RFC 6901 more closely than they did in 4.0.0, so some give a different result.

| Pointer               | In 4.0.0              | Now
|:----------------------|:----------------------|:-----------
| An empty string       | Threw                 | The whole document
| `/` and `#/`          | The whole document    | The property whose name is an empty string
| `/2024`, on an object | Found nothing         | The property `2024`
| `#/a%20b`             | Was not decoded       | The property `a b`
| `/-1`, `/+1`, `/01`   | An item of an array   | Nothing, unless an object has a property with that name
| `/a~2`                | The property `a~2`    | Not a valid pointer
