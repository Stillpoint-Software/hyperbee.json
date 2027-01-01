---
layout: default
title: JSONPath Pointers
description: "Find a single JSON value with a normalized JSONPath in place of a JSON Pointer."
parent: JsonPointer
nav_order: 3
---

# JSONPath Pointers

`FromJsonPathPointer` acts like `FromJsonPointer`, but takes a JSONPath expression. It returns a single value, without the cost of running a full query. It works on `JsonDocument`, `JsonElement` and `JsonNode`.

```csharp
using System.Text.Json;
using Hyperbee.Json.Extensions;

using var document = JsonDocument.Parse( """{ "store": { "book": [ { "title": "Moby Dick" } ] } }""" );

var title = document.FromJsonPathPointer( "$.store.book[0].title" );

Console.WriteLine( title.GetString() );
// Output: Moby Dick
```

## Missing Values

`FromJsonPathPointer` returns the default value when nothing is found: `null` for a `JsonNode`, or an element with a `ValueKind` of `Undefined` for a `JsonElement`.
Use `TryGetFromJsonPathPointer` to tell a missing value from a JSON `null`.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var node = JsonNode.Parse( """{ "name": "Ann", "email": null }""" );

Console.WriteLine( node.TryGetFromJsonPathPointer( "$.email", out _ ) );
Console.WriteLine( node.TryGetFromJsonPathPointer( "$.age", out _ ) );
// Output:
// True
// False
```

## Supported Syntax

The path must be absolute and must identify one location. Dotted names, quoted names, and array indexes are supported.

| Path                       | Supported
|:---------------------------|:-----------
| `$.store.book[0].title`    | Yes
| `$['store']['book'][0]`    | Yes
| `$.store.*`                | No, wildcards can match many values
| `$..title`                 | No, descendants can match many values
| `$.store.book[0,1]`        | No, unions can match many values

`FromJsonPathPointer` throws a `NotSupportedException` for an unsupported or invalid path, and `TryGetFromJsonPathPointer` returns false. Use a [JSONPath query](../jsonpath/overview.html) to select more than one value.

## Other Node Types

The extension methods call `JsonPathPointer<TNode>`. Use its `FromPointer` and `TryGetFromPointer` methods directly for other node types.
