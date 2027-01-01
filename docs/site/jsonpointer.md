---
layout: default
title: JsonPointer
description: "Introduction to JSON Pointer (RFC 6901) for System.Text.Json: find a single value in a JsonElement or JsonNode."
nav_order: 3
---

# Hyperbee JsonPointer

Hyperbee JsonPointer finds one value in a JSON document by its exact location, as defined in [RFC 6901](https://www.rfc-editor.org/rfc/rfc6901.html).
It works directly on both `JsonElement` and `JsonNode`.

## Features

- **High Performance:** Goes straight to the value. On a `JsonElement`, even the text of a pointer is used as it is, without parsing it first.
- **No Allocations:** Nothing is allocated to find a value with a parsed pointer, or with text on a `JsonElement`.
- **Conformance:** Gives the result in RFC 6901 for all 24 of its examples, including the URI fragments.
- **Supports both `JsonElement` and `JsonNode`:** One API for both JSON document types.

## Usage

### Basic Usage

The extension methods work on `JsonDocument`, `JsonElement`, and `JsonNode`.

```csharp
using System.Text.Json;
using Hyperbee.Json.Extensions;

using var document = JsonDocument.Parse( """{ "store": { "book": [ { "category": "fiction" }, { "category": "science" } ] } }""" );

var value = document.FromJsonPointer( "/store/book/0/category" );

Console.WriteLine( value.GetString() );
// Output: fiction
```

### Using JsonNode

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var node = JsonNode.Parse( """{ "store": { "book": [ { "category": "fiction" }, { "category": "science" } ] } }""" );

var value = node.FromJsonPointer( "/store/book/1/category" );

Console.WriteLine( value.GetValue<string>() );
// Output: science
```

### Testing for a Value

`TryGetFromJsonPointer` returns false when the location does not exist, or when the text is not a valid pointer.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var node = JsonNode.Parse( """{ "name": "Ann", "email": null }""" );

Console.WriteLine( node.TryGetFromJsonPointer( "/email", out _ ) );
Console.WriteLine( node.TryGetFromJsonPointer( "/age", out _ ) );
// Output: True
// Output: False
```

### Reusing a Pointer

Parse a pointer once to use it many times, and to build other pointers from it.

```csharp
using System.Text.Json;
using Hyperbee.Json.Pointer;

using var document = JsonDocument.Parse( """{ "store": { "book": [ { "title": "Moby Dick" } ] } }""" );

var pointer = JsonPointer.Parse( "/store/book" ).Append( 0 ).Append( "title" );

if ( pointer.TryGetValue( document.RootElement, out var title ) )
    Console.WriteLine( $"{pointer} is {title}" );
// Output: /store/book/0/title is Moby Dick
```

### Generic Methods

`JsonPointer<TNode>` has the same methods for code that is generic over the document type. It also works with a type that has its own registered descriptor.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Pointer;

var node = JsonNode.Parse( """{ "name": "Ann" }""" );

Console.WriteLine( JsonPointer<JsonNode>.FromPointer( node, "/name" ) );
// Output: Ann
```

## Learn More

- [Pointer Syntax](jsonpointer/syntax.html) covers escaping, arrays, URI fragments, and missing values.
- [Reusing Pointers](jsonpointer/reusing.html) parses, builds, and compares pointers.
- [JSONPath Pointers](jsonpointer/jsonpath-pointer.html) finds a single value using JSONPath notation.
- [Converting Paths](jsonpointer/converting.html) translates between JSON Pointer and JSONPath.
- [Benchmarks](benchmarks/jsonpointer.html) compares the speed and memory with other libraries.
