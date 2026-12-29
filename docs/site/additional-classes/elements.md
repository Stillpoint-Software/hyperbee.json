---
layout: default
title: Element Helpers
description: "Convert a JsonElement to a JsonNode, find the path of an element, and compare two elements by content."
parent: Additional Classes
nav_order: 1
---

# Element Helpers

These classes fill gaps in what `JsonElement` offers on its own.

| Class                             | Description
|:----------------------------------|:-----------
| `JsonNodeFactory`                 | Converts a `JsonElement` to a `JsonNode`
| `JsonPathBuilder`                 | Returns the JSONPath location of a `JsonElement`
| `JsonElement.DeepEquals`          | Compares two elements by content
| `JsonElementDeepEqualityComparer` | An `IEqualityComparer<JsonElement>` that compares by content

## Convert to JsonNode

`JsonNodeFactory` avoids the cost of serializing and deserializing, or of parsing the raw text again.

```csharp
using System.Text.Json;
using Hyperbee.Json.Core;

using var document = JsonDocument.Parse( """{ "name": "Ann" }""" );

var node = JsonNodeFactory.Create( document.RootElement );
node["name"] = "Anna";

Console.WriteLine( node.ToJsonString() );
// Output: {"name":"Anna"}
```

## Find the Path of an Element

A `JsonNode` can report its own path, but a `JsonElement` cannot. `JsonPathBuilder` finds it for you.

```csharp
using System.Text.Json;
using Hyperbee.Json.Core;

using var document = JsonDocument.Parse( """{ "store": { "book": [ { "title": "Moby Dick" } ] } }""" );

var title = document.RootElement.GetProperty( "store" ).GetProperty( "book" )[0].GetProperty( "title" );
var builder = new JsonPathBuilder( document );

Console.WriteLine( builder.GetPath( title ) );
// Output: $.store.book[0].title
```

## Compare Elements

`DeepEquals` compares content, so property order and white space don't matter.

```csharp
using System.Text.Json;
using Hyperbee.Json.Extensions;

using var first = JsonDocument.Parse( """{ "a": 1, "b": [ 2, 3 ] }""" );
using var second = JsonDocument.Parse( """{"b":[2,3],"a":1}""" );

Console.WriteLine( first.RootElement.DeepEquals( second.RootElement ) );
// Output: True
```

Use `JsonElementDeepEqualityComparer` where a comparer is expected, such as `Distinct` or a `HashSet`.

```csharp
using System.Text.Json;
using Hyperbee.Json.Core;

using var document = JsonDocument.Parse( """[ { "id": 1 }, { "id": 1 }, { "id": 2 } ]""" );

var distinct = document.RootElement.EnumerateArray().Distinct( new JsonElementDeepEqualityComparer() );

Console.WriteLine( distinct.Count() );
// Output: 2
```
