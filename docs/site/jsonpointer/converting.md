---
layout: default
title: Converting Paths
description: "Convert between JSON Pointer and JSONPath notation in C#."
parent: JsonPointer
nav_order: 3
---

# Converting Paths

`JsonPathPointerConverter` translates between JSON Pointer and JSONPath.

## JSONPath to JSON Pointer

```csharp
using Hyperbee.Json.Pointer;

Console.WriteLine( JsonPathPointerConverter.ConvertJsonPathToJsonPointer( "$.store.book[0].title" ) );
Console.WriteLine( JsonPathPointerConverter.ConvertJsonPathToJsonPointer( "$['a/b']" ) );
// Output: /store/book/0/title
// Output: /a~1b
```

Pass `JsonPointerConvertOptions.Fragment` to produce a URI fragment.

```csharp
using Hyperbee.Json.Pointer;

var pointer = JsonPathPointerConverter.ConvertJsonPathToJsonPointer( "$.store.book[0]", JsonPointerConvertOptions.Fragment );

Console.WriteLine( pointer );
// Output: #/store/book/0
```

## JSON Pointer to JSONPath

```csharp
using Hyperbee.Json.Pointer;

Console.WriteLine( JsonPathPointerConverter.ConvertJsonPointerToJsonPath( "/store/book/0/title" ) );
Console.WriteLine( JsonPathPointerConverter.ConvertJsonPointerToJsonPath( "/a~1b" ) );
// Output: $.store.book[0].title
// Output: $['a/b']
```
