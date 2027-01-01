---
layout: default
title: JSONPath Pointers
description: "Find a single JSON value with a normalized JSONPath in place of a JSON Pointer."
parent: JsonPointer
nav_order: 3
---

# JSONPath Pointers

`JsonPathPointer` acts like JSON Pointer, but takes a JSONPath expression. It returns a single value, without the cost of running a full query.

```csharp
using System.Text.Json;
using Hyperbee.Json.Pointer;

using var document = JsonDocument.Parse( """{ "store": { "book": [ { "title": "Moby Dick" } ] } }""" );

var title = JsonPathPointer<JsonElement>.FromPointer( document.RootElement, "$.store.book[0].title" );

Console.WriteLine( title.GetString() );
// Output: Moby Dick
```

`JsonPathPointer` also provides `TryGetFromPointer`, which reports whether the value was found.

## Supported Syntax

The path must be absolute and must identify one location. Dotted names, quoted names, and array indexes are supported.

| Path                       | Supported
|:---------------------------|:-----------
| `$.store.book[0].title`    | Yes
| `$['store']['book'][0]`    | Yes
| `$.store.*`                | No, wildcards can match many values
| `$..title`                 | No, descendants can match many values
| `$.store.book[0,1]`        | No, unions can match many values

`FromPointer` throws a `NotSupportedException` for an unsupported or invalid path, and `TryGetFromPointer` returns false. Use a [JSONPath query](../jsonpath/overview.html) to select more than one value.
