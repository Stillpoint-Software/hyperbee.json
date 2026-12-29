---
layout: default
title: Dynamic Objects
description: "Read and write JSON through C# dynamic objects with System.Text.Json."
parent: Additional Classes
nav_order: 2
---

# Dynamic Objects

Basic support is provided for reading and writing JSON through `dynamic` objects. It is intended as a simple helper for basic use cases only.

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

### Enum handling

When deserializing, the converter will treat enumerations as strings. You can override this behavior by setting 
the `TryReadValueHandler` on the converter. This handler will allow you to intercept and convert string and
numeric values during the deserialization process.
