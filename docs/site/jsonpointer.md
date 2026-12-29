---
layout: default
title: JsonPointer
description: "Introduction to JSON Pointer (RFC 6901) for System.Text.Json: find a single value in a JsonElement or JsonNode."
nav_order: 3
---

# Hyperbee JsonPointer

Hyperbee JsonPointer provides a simple and efficient way to navigate JSON documents using pointer syntax, as defined in [RFC 6901](https://www.rfc-editor.org/rfc/rfc6901.html).
It supports both `JsonElement` and `JsonNode`, making it a versatile tool for JSON manipulation in .NET.

## Features

- **High Performance:** Optimized for speed and efficiency.
- **Low Memory Allocations:** Designed to minimize memory usage.
- **Conformance:** Follows RFC 6901 for JSON Pointer.
- **Supports both `JsonElement` and `JsonNode`:** Works seamlessly with both JSON document types.

## Usage

### Basic Usage

Use `JsonPointer` to retrieve a single value from a JSON document.

```csharp
using System.Text.Json;
using Hyperbee.Json.Pointer;

using var document = JsonDocument.Parse( """{ "store": { "book": [ { "category": "fiction" }, { "category": "science" } ] } }""" );

var value = JsonPointer<JsonElement>.FromPointer( document.RootElement, "/store/book/0/category" );

Console.WriteLine( value.GetString() );
// Output: fiction
```

### Using JsonNode

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Pointer;

var node = JsonNode.Parse( """{ "store": { "book": [ { "category": "fiction" }, { "category": "science" } ] } }""" );

var value = JsonPointer<JsonNode>.FromPointer( node, "/store/book/1/category" );

Console.WriteLine( value.GetValue<string>() );
// Output: science
```

## Learn More

- [Pointer Syntax](jsonpointer/syntax.html) covers escaping, arrays, and missing values.
- [JSONPath Pointers](jsonpointer/jsonpath-pointer.html) finds a single value using JSONPath notation.
- [Converting Paths](jsonpointer/converting.html) translates between JSON Pointer and JSONPath.
