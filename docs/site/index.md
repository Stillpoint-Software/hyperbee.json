---
layout: default
title: JSONPath, JsonPointer, and JsonPatch for .NET
description: "Query, patch, and compare JSON in .NET with JSONPath, JSON Pointer, JSON Patch, and JSON Diff for System.Text.Json JsonElement and JsonNode."
nav_order: 1
tableOfContents: false
hero:
  title: Fast JSON queries for .NET
  tagline: JSONPath, JsonPointer, JsonPatch, and JsonDiff for System.Text.Json, with support for both JsonElement and JsonNode.
  image:
    alt: Hyperbee logo
    light: ../starlight/src/assets/hyperbee-light.svg
    dark: ../starlight/src/assets/hyperbee-dark.svg
  actions:
    - text: Get started
      link: jsonpath/overview.html
      icon: right-arrow
    - text: Benchmarks
      link: benchmarks.html
      variant: secondary
    - text: View on GitHub
      link: https://github.com/Stillpoint-Software/hyperbee.json
      icon: external
      variant: minimal
---

```bash
dotnet add package Hyperbee.Json
```

```csharp
using System.Text.Json;
using Hyperbee.Json.Extensions;

using var document = JsonDocument.Parse(
"""
{
    "book": [
        { "title": "Moby Dick", "price": 8.99 },
        { "title": "Sword of Honour", "price": 12.99 }
    ]
}
""" );

foreach ( var title in document.Select( "$.book[?(@.price < 10)].title" ) )
{
    Console.WriteLine( title );
}
// Output: Moby Dick
```

`Hyperbee.Json` adds highly optimized implementations of `JsonPath`, `JsonPointer`, `JsonPatch`, and `JsonDiff` to `System.Text.Json`. It works directly on both `JsonElement` and `JsonNode`.

- JSON Path ([RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html))
- JSON Pointer ([RFC 6901](https://www.rfc-editor.org/rfc/rfc6901.html))
- JSON Patch ([RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html))
- JSON Diff

**New in 4.0:** queries run about twice as fast as in 3.5, and most allocate only about 100 bytes, even on large documents. See [What's New in 4.0](jsonpath/whats-new.html).

## When to use it

**Use Hyperbee.Json when:**

- Performance and low memory allocations are core concerns.
- You want an RFC compliant implementation.
- You want to query `JsonElement` or `JsonNode`.
- You want JSONPath, JSON Pointer, JSON Patch, and JSON Diff in one package.
- You need the path of each match, or your own filter functions.

## Features

- **High Performance:** Selects a value from a small document in about 150 ns. [See the benchmarks](benchmarks.html).
- **Low Memory Allocations:** Most queries that have run before allocate about 100 bytes, even on a document with 20,000 objects. [See the numbers](jsonpath/whats-new.html#less-memory).
- **Comprehensive JSON Support:** JSON Path, JSON Pointer, JSON Patch, and JSON Diff in one package.
- **Conformance:** Passes all 753 cases in the [JSONPath Compliance Test Suite](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite). Follows [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html) for JSON Path, [RFC 6901](https://www.rfc-editor.org/rfc/rfc6901.html) for JSON Pointer, and [RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html) for JSON Patch.
- **Supports both `JsonElement` and `JsonNode`:** Works seamlessly with both JSON document types.
- **No package dependencies** on .NET 10 and 11.

## What is included

<div class="hb-cards">

<div>

### JSON Path

JSON Path is a query language for JSON, allowing you to navigate and extract data from JSON documents using a set of path expressions. 
Hyperbee.Json's `JsonPath` implementation is designed for optimal performance, ensuring low memory allocations and fast query execution. 
It follows [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html), and passes the whole [compliance test suite](jsonpath/overview.html#jsonpath-rfc).

[Overview](jsonpath/overview.html) · [What's new](jsonpath/whats-new.html) · [Syntax](jsonpath/syntax.html) · [Functions](jsonpath/functions.html) · [Comparison](jsonpath/comparison.html)

</div>

<div>

### JSON Pointer

JSON Pointer is a syntax for identifying a specific value within a JSON document. It is simple and easy to use, making it an excellent 
choice for pinpointing exact values. Hyperbee.Json's `JsonPointer` implementation adheres to [RFC 6901](https://www.rfc-editor.org/rfc/rfc6901.html).

[Introduction](jsonpointer.html) · [Pointer Syntax](jsonpointer/syntax.html) · [Reusing Pointers](jsonpointer/reusing.html) · [JSONPath Pointers](jsonpointer/jsonpath-pointer.html) · [Converting Paths](jsonpointer/converting.html)

</div>

<div>

### JSON Patch

JSON Patch is a format for describing changes to a JSON document. It allows you to apply partial modifications to JSON data efficiently. 
Hyperbee.Json supports JSON Patch as defined in [RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html), ensuring compatibility and reliability.

[Introduction](jsonpatch.html) · [Applying Patches](jsonpatch/applying.html) · [Operations](jsonpatch/operations.html)

</div>

<div>

### JSON Diff

JSON Diff allows you to compute the difference between two JSON documents, which is useful for versioning and synchronization. 
Hyperbee.Json's implementation is optimized for performance and low memory usage, adhering to the standards set in [RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html).

[Compare documents](jsonpatch/diff.html) · [Apply a diff](jsonpatch/diff.html#apply-a-diff)

</div>

</div>

## Getting Started

To get started with Hyperbee.Json, refer to the documentation for detailed instructions and examples. Install the library via NuGet:

Install via NuGet:

```bash
dotnet add package Hyperbee.Json
```

## Credits

Hyperbee.Json is built upon the great work of several open-source projects. Special thanks to:

- Stefan Gössner for the original [JSONPath implementation](https://goessner.net/articles/JsonPath/).
- Atif Aziz's C# port of Goessner's JSONPath library [.NET JSONPath](https://github.com/atifaziz/JSONPath).  
- [JSONPath Compliance Test Suite Team](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite).
- Christoph Burgmer [JSONPath consensus effort](https://cburgmer.github.io/json-path-comparison).
- [Starlight](https://starlight.astro.build/) for the documentation theme.

## Contributing

We welcome contributions! Please see our [Contributing Guide](https://github.com/Stillpoint-Software/.github/blob/main/.github/CONTRIBUTING.md) 
for more details.
