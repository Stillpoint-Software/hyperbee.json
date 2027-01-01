---
layout: default
title: Element Helpers
description: "Convert a JsonElement to a JsonNode, find the RFC 9535 normalized path of an element or a node, and compare JSON by content."
parent: Additional Classes
nav_order: 1
---

# Element Helpers

Small, low allocation tools for `JsonElement` and `JsonNode`. See [their benchmarks](../benchmarks/helpers.html).

| Class                             | Description
|:----------------------------------|:-----------
| `JsonNodeFactory`                 | Converts a `JsonElement` to a `JsonNode`
| `JsonPathBuilder`                 | Returns the normalized path of a `JsonElement`
| `JsonNode.GetNormalizedPath`      | Returns the normalized path of a `JsonNode`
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

`JsonPathBuilder` finds where a `JsonElement` is in its document. It returns an
[RFC 9535 normalized path](https://www.rfc-editor.org/rfc/rfc9535.html#section-2.7), which is also a valid query that selects the element. 
Every value has exactly one normalized path, so you can compare paths as text, or use them as keys.

```csharp
using System.Text.Json;
using Hyperbee.Json.Core;

using var document = JsonDocument.Parse( """{ "store": { "book": [ { "title": "Moby Dick" } ] } }""" );

var title = document.RootElement.GetProperty( "store" ).GetProperty( "book" )[0].GetProperty( "title" );
var builder = new JsonPathBuilder( document );

Console.WriteLine( builder.GetPath( title ) );
// Output: $['store']['book'][0]['title']
```

One builder can find the paths of many elements. It works with native AOT, and returns `null` for an element of another document.

For a `JsonNode`, call `GetNormalizedPath`. It escapes names as the RFC says, so the path is a valid query for any name.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var node = JsonNode.Parse( """{ "store": { "book": [ { "title": "Moby Dick" } ] } }""" );
var title = node["store"]["book"][0]["title"];

Console.WriteLine( title.GetNormalizedPath() );
// Output: $['store']['book'][0]['title']
```

To get the paths of the matches of a query, use [`SelectPath`](../jsonpath/overview.html#selecting-with-paths).

## Compare Elements

`DeepEquals` compares content, so property order and white space don't matter. Numbers are compared by value at full precision, 
so `1`, `1.0` and `10e-1` are equal, and large numbers that differ only in the last digit are not.

```csharp
using System.Text.Json;
using Hyperbee.Json.Extensions;

using var first = JsonDocument.Parse( """{ "a": 1, "b": [ 2, 3 ] }""" );
using var second = JsonDocument.Parse( """{"b":[2,3.0],"a":1}""" );

Console.WriteLine( first.RootElement.DeepEquals( second.RootElement ) );
// Output: True
```

`DeepEquals` gives the same result on .NET 10, .NET 11 and .NET Standard 2.1.

Use `JsonElementDeepEqualityComparer` where a comparer is expected, such as `Distinct` or a `HashSet`.

```csharp
using System.Text.Json;
using Hyperbee.Json.Core;

using var document = JsonDocument.Parse( """[ { "id": 1 }, { "id": 1.0 }, { "id": 2 } ]""" );

var distinct = document.RootElement.EnumerateArray().Distinct( new JsonElementDeepEqualityComparer() );

Console.WriteLine( distinct.Count() );
// Output: 2
```
