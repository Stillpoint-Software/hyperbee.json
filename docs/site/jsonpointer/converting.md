---
layout: default
title: Converting Paths
description: "Convert between JSON Pointer and JSONPath notation in C#."
parent: JsonPointer
nav_order: 4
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

The root `$` becomes an empty pointer, or `#` as a fragment.

A pointer identifies one location, so a path that can match several throws a `NotSupportedException`. So does a negative index, such as `$[-1]`, because a pointer cannot count from the end of an array.

## JSON Pointer to JSONPath

```csharp
using Hyperbee.Json.Pointer;

Console.WriteLine( JsonPathPointerConverter.ConvertJsonPointerToJsonPath( "/store/book/0/title" ) );
Console.WriteLine( JsonPathPointerConverter.ConvertJsonPointerToJsonPath( "/a~1b" ) );
// Output: $.store.book[0].title
// Output: $['a/b']
```

Names that JSONPath does not allow after a dot are quoted and escaped. Pass `JsonPointerConvertOptions.Normalized` for an [RFC 9535 normalized path](https://www.rfc-editor.org/rfc/rfc9535.html#name-normalized-paths), which always quotes names.

```csharp
using Hyperbee.Json.Pointer;

var path = JsonPathPointerConverter.ConvertJsonPointerToJsonPath( "/store/book/0/title", JsonPointerConvertOptions.Normalized );

Console.WriteLine( path );
// Output: $['store']['book'][0]['title']
```

A pointer does not say if `/0` is an array index or a property name, and a path has to. Digits become an index.
