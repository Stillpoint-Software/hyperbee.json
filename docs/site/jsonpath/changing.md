---
layout: default
title: Changing Matches
description: "Set, update, or remove every value of a JsonNode that matches a JSONPath query in C#."
parent: JsonPath
nav_order: 3
---

# Changing Matches

Change every value that matches a JSONPath query with one call. These extension methods work on a `JsonNode`, in place, and return the
number of matches.

| Method          | Description
|:----------------|:-----------
| `SetMatches`    | Replaces every match with a value
| `UpdateMatches` | Replaces every match with a value that you make from it
| `RemoveMatches` | Removes every match from its object or array

All matches are found before the first change, so a change can't affect what the query matches.

## Set

Each match gets its own copy of the value. Pass `null` for a JSON null.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var node = JsonNode.Parse( """{ "user": "ann", "password": "a", "backup": { "password": "b" } }""" );

var count = node.SetMatches( "$..password", "***" );

Console.WriteLine( count );
Console.WriteLine( node.ToJsonString() );
// Output: 2
// Output: {"user":"ann","password":"***","backup":{"password":"***"}}
```

## Update

The function gets the current value and returns the new one. When a match is inside another match, the inner one is updated first.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var node = JsonNode.Parse( """{ "book": [ { "price": 8 }, { "price": 12 } ] }""" );

node.UpdateMatches( "$.book[?@.price > 10].price", price => price.GetValue<int>() / 2 );

Console.WriteLine( node.ToJsonString() );
// Output: {"book":[{"price":8},{"price":6}]}
```

## Remove

Removing many items from one array stays fast, because the items that are left move only once.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var node = JsonNode.Parse( """{ "book": [ { "price": 8 }, { "price": 12 }, { "price": 20 } ] }""" );

node.RemoveMatches( "$.book[?@.price > 10]" );

Console.WriteLine( node.ToJsonString() );
// Output: {"book":[{"price":8}]}
```

The root has no parent, so the query `$` throws an `InvalidOperationException`.

## Change a JsonElement

A `JsonElement` is read-only. Convert it with [`JsonNodeFactory`](../additional-classes/elements.html#convert-to-jsonnode), and change the node.
