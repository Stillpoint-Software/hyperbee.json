---
layout: default
title: JSONPath, JSON Pointer, and JSON Patch for .NET
description: "High performance JSONPath, JSON Pointer, JSON Patch, JSON Merge Patch, JSON Diff, and JSON Canonicalization for System.Text.Json JsonElement and JsonNode."
nav_order: 1
tableOfContents: false
hero:
  title: High performance JSON for .NET
  tagline: JSON Path, Pointer, Patch, Merge Patch, Diff, and Canonicalization for System.Text.Json, built for backend services and enterprise workloads.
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

`Hyperbee.Json` is a high performance JSON toolkit for .NET, built for backend services and the pressure of enterprise workloads. It adds JSON Path, JSON Pointer, JSON Patch, JSON Merge Patch, JSON Diff, and JSON Canonicalization to `System.Text.Json`.

On a busy server, the cost of handling JSON is paid on every request, and every allocation is more work for the garbage collector. `Hyperbee.Json` is designed to keep both small.

- **Full support for `JsonElement` and `JsonNode`.** Every capability works with both. Use `JsonElement` for fast, read-only access, and `JsonNode` when you need to make changes.
- **Low allocation.** Most JSON Path queries that have run before allocate about 100 bytes, even on a document with 20,000 objects.
- **High performance.** JSON Path is on average 1.9 times as fast as JsonCons on `JsonElement`, and 12 times as fast as JsonPath.Net on `JsonNode`.
- **RFC compliant.** Each standard is implemented to its RFC. JSON Path passes all 753 cases in the JSONPath Compliance Test Suite.
- **Ready for production.** There are no package dependencies on .NET 10 and 11. Parsed queries are cached and shared between threads, so you get full speed from plain query text.

[See the benchmarks](benchmarks.html) and [What's New in 4.0](jsonpath/whats-new.html).

## Example JsonPath query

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

## What is included

<div class="hb-cards">

<div>

### JSON Path

Select values with a query. [RFC&nbsp;9535](https://www.rfc-editor.org/rfc/rfc9535.html).

[Overview](jsonpath/overview.html) · [Syntax](jsonpath/syntax.html) · [Functions](jsonpath/functions.html)

</div>

<div>

### JSON Pointer

Find one value by its exact location. [RFC&nbsp;6901](https://www.rfc-editor.org/rfc/rfc6901.html).

[Introduction](jsonpointer.html) · [Syntax](jsonpointer/syntax.html) · [Reusing pointers](jsonpointer/reusing.html)

</div>

<div>

### JSON Patch

Apply a list of changes to a document. [RFC&nbsp;6902](https://www.rfc-editor.org/rfc/rfc6902.html).

[Introduction](jsonpatch.html) · [Applying patches](jsonpatch/applying.html) · [Operations](jsonpatch/operations.html)

</div>

<div>

### JSON Merge Patch

Update a document with a partial document. [RFC&nbsp;7396](https://www.rfc-editor.org/rfc/rfc7396.html).

[Introduction](jsonpatch/merge-patch.html) · [Patch or Merge Patch](jsonpatch/choosing.html)

</div>

<div>

### JSON Diff

Get the changes that turn one document into another, as a small JSON Patch.

[Introduction](jsonpatch/diff.html) · [Apply a diff](jsonpatch/diff.html#apply-a-diff)

</div>

<div>

### JSON Canonicalization

Get the same bytes for equal documents, to hash or sign. [RFC&nbsp;8785](https://www.rfc-editor.org/rfc/rfc8785.html).

[Introduction](jsoncanonicalization.html) · [Hashing and signing](jsoncanonicalization/hashing.html)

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
