---
layout: default
title: Dynamic Objects
description: "Read and write JSON through C# dynamic objects with System.Text.Json."
parent: Additional Classes
nav_order: 2
---

# Dynamic Objects

Read and write JSON through `dynamic` objects, with the names of the document as properties.

## Convert to Dynamic

`JsonDynamicHelper.ConvertToDynamic` wraps a `JsonDocument`, `JsonElement`, or `JsonNode`.

```csharp
using System.Text.Json;
using Hyperbee.Json.Dynamic;

using var document = JsonDocument.Parse( """{ "store": { "book": [ { "author": "Nigel Rees", "price": 8.95 } ] } }""" );

var root = JsonDynamicHelper.ConvertToDynamic( document );
var book = root.store.book[0];

string author = book.author;
decimal price = book.price;

Console.WriteLine( author );
Console.WriteLine( price == 8.95m );
// Output: Nigel Rees
// Output: True
```

## Serialize Dynamic Objects

Add `DynamicJsonConverter` to your serializer options to deserialize to `dynamic` and back.

```csharp
using System.Text.Json;
using Hyperbee.Json.Dynamic;

var options = new JsonSerializerOptions { Converters = { new DynamicJsonConverter() } };

var root = JsonSerializer.Deserialize<dynamic>( """{"store":{"bicycle":{"color":"red"}}}""", options );
string color = root.store.bicycle.color;
string json = JsonSerializer.Serialize<dynamic>( root, options );

Console.WriteLine( color );
Console.WriteLine( json );
// Output: red
// Output: {"store":{"bicycle":{"color":"red"}}}
```

The converter writes any value that `System.Text.Json` can write: objects, arrays, numbers, dates and your own types.

```csharp
using System.Dynamic;
using System.Text.Json;
using Hyperbee.Json.Dynamic;

var options = new JsonSerializerOptions { Converters = { new DynamicJsonConverter() } };

dynamic order = new ExpandoObject();
order.id = 7;
order.total = 19.95m;
order.lines = new object[] { "pen", 2, true };

string json = JsonSerializer.Serialize<dynamic>( order, options );

Console.WriteLine( json );
// Output: {"id":7,"total":19.95,"lines":["pen",2,true]}
```

Threads can share one converter, so you can keep a single `JsonSerializerOptions` for the whole application.

### Converting values as they are read

The converter reads an enumeration as a string. Set `TryReadValueHandler` to convert strings and numbers yourself. The handler 
gets the [normalized path](elements.html#find-the-path-of-an-element) of each value, so it can convert only the values that you name.
