# Hyperbee.Json

`Hyperbee.Json` is a high performance JSON toolkit for .NET, built for backend services and the pressure of enterprise workloads. It adds JSON Path, JSON Pointer, JSON Patch, JSON Merge Patch, JSON Diff, and JSON Canonicalization to `System.Text.Json`.

On a busy server, the cost of handling JSON is paid on every request, and every allocation is more work for the garbage collector. `Hyperbee.Json` is designed to keep both small.

- **Full support for `JsonElement` and `JsonNode`.** Every capability works with both. Use `JsonElement` for fast, read-only access, and `JsonNode` when you need to make changes.
- **Low allocation.** Most JSON Path queries that have run before allocate about 100 bytes, even on a document with 20,000 objects.
- **High performance.** JSON Path is on average 1.9 times as fast as JsonCons on `JsonElement`, and 12 times as fast as JsonPath.Net on `JsonNode`.
- **RFC compliant.** Each standard is implemented to its RFC. JSON Path passes all 753 cases in the JSONPath Compliance Test Suite.
- **Ready for production.** There are no package dependencies on .NET 10 and 11. Parsed queries are cached and shared between threads, so you get full speed from plain query text.

```
dotnet add package Hyperbee.Json
```

| Capability                                      | Standard                                                    | Use it to                                            |
|-------------------------------------------------|-------------------------------------------------------------|------------------------------------------------------|
| [JSON Path](#json-path)                         | [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html)     | Select values with a query                           |
| [JSON Pointer](#json-pointer)                   | [RFC 6901](https://www.rfc-editor.org/rfc/rfc6901.html)     | Find one value by its exact location                 |
| [JSON Patch](#json-patch)                       | [RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html)     | Apply a list of changes to a document                |
| [JSON Merge Patch](#json-merge-patch)           | [RFC 7396](https://www.rfc-editor.org/rfc/rfc7396.html)     | Update a document with a partial document            |
| [JSON Diff](#json-diff)                         | Creates [RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html) patches | Get the changes that turn one document into another  |
| [JSON Canonicalization](#json-canonicalization) | [RFC 8785](https://www.rfc-editor.org/rfc/rfc8785.html)     | Get the same bytes for equal documents, to hash or sign |

Targets `net11.0`, `net10.0`, and `netstandard2.1`. MIT licensed. [Read the documentation](https://stillpoint-software.github.io/hyperbee.json/).

## JSON Path

Select values from a document with a query. Filters, slices, descendants, and your own filter functions are supported, and `SelectPath` also returns the path of each match.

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

| Compared with | Average speed            | Average memory      |
|---------------|--------------------------|---------------------|
| JsonCons      | 1.9 times as fast        | 13 times less       |
| JsonPath.Net  | 12 times as fast         | 82 times less       |
| Newtonsoft    | 1.7 to 2.3 times as fast | 10 to 12 times less |

Ranges cover `JsonElement` and `JsonNode`.

**Compliance:** passes all 753 cases in the [JSONPath Compliance Test Suite](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite) as of 2026-12-31, for both `JsonElement` and `JsonNode`.

[Benchmarks](https://stillpoint-software.github.io/hyperbee.json/benchmarks/jsonpath.html) · [Overview](https://stillpoint-software.github.io/hyperbee.json/jsonpath/overview.html) · [Syntax](https://stillpoint-software.github.io/hyperbee.json/jsonpath/syntax.html) · [Functions](https://stillpoint-software.github.io/hyperbee.json/jsonpath/functions.html) · [Comparison](https://stillpoint-software.github.io/hyperbee.json/jsonpath/comparison.html) · [What's new in 4.0](https://stillpoint-software.github.io/hyperbee.json/jsonpath/whats-new.html)

## JSON Pointer

Go straight to one value by its exact location. Parse a pointer once to reuse it, or pass its text.

```csharp
using System.Text.Json;
using Hyperbee.Json.Extensions;

using var document = JsonDocument.Parse( """{ "store": { "book": [ { "title": "Moby Dick" } ] } }""" );

Console.WriteLine( document.FromJsonPointer( "/store/book/0/title" ) );
// Output: Moby Dick
```

| Compared with   | Average speed            | Memory per lookup         |
|-----------------|--------------------------|---------------------------|
| JsonCons        | 1.7 times as fast        | 0 B, against 288 to 376 B |
| JsonPointer.Net | 1.9 to 2.8 times as fast | 0 B, against 32 to 240 B  |

**Compliance:** passes all 24 examples in RFC 6901, for both `JsonElement` and `JsonNode`.

[Benchmarks](https://stillpoint-software.github.io/hyperbee.json/benchmarks/jsonpointer.html) · [Introduction](https://stillpoint-software.github.io/hyperbee.json/jsonpointer.html) · [Syntax](https://stillpoint-software.github.io/hyperbee.json/jsonpointer/syntax.html) · [Reusing pointers](https://stillpoint-software.github.io/hyperbee.json/jsonpointer/reusing.html) · [Converting paths](https://stillpoint-software.github.io/hyperbee.json/jsonpointer/converting.html)

## JSON Patch

Apply a list of changes to a document. If one of them fails, the changes that already ran are undone.

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "first": "John" }""" );

var patch = JsonSerializer.Deserialize<JsonPatch>(
"""
[ { "op": "add", "path": "/last", "value": "Doe" } ]
""" );

patch.Apply( node );

Console.WriteLine( node.ToJsonString() );
// Output: {"first":"John","last":"Doe"}
```

| Compared with | Average speed     | Average memory |
|---------------|-------------------|----------------|
| JsonCons      | 6.4 times as fast | 3.5 times less |
| JsonPatch.Net | 5.6 times as fast | 21 times less  |
| ASP.NET Core  | 6.5 times as fast | 60 times less  |

These averages apply a patch that is already in memory. Hyperbee.Json changes a `JsonNode` in place, while JsonPatch.Net returns a copy. With reading the patch included, Hyperbee.Json is 2.5 times as fast as JsonPatch.Net, and allocates 2.5 times less.

**Compliance:** passes all 95 cases in the community [JSON Patch test suite](https://github.com/json-patch/json-patch-tests), for both `JsonElement` and `JsonNode`.

[Benchmarks](https://stillpoint-software.github.io/hyperbee.json/benchmarks/jsonpatch.html) · [Applying patches](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/applying.html) · [Operations](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/operations.html) · [HTTP PATCH in ASP.NET Core](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/aspnetcore.html)

## JSON Merge Patch

Update a document with a partial document. Properties in the patch are set, and properties that are `null` in the patch are removed. `Create` makes a merge patch from two documents.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "title": "Goodbye!", "draft": true }""" );
var patch = JsonNode.Parse( """{ "title": "Hello!", "draft": null }""" );

node = JsonMergePatch.Apply( node, patch );

Console.WriteLine( node.ToJsonString() );
// Output: {"title":"Hello!"}
```

| Compared with JsonCons | Average speed     | Average memory |
|------------------------|-------------------|----------------|
| Apply a patch          | 2.6 times as fast | 9 times less   |
| Create a patch         | 6.0 times as fast | 31 times less  |

Creating a patch is 2.5 times as fast on a small document, and 26 times as fast on one with 1,000 properties. Applying one straight to a `Utf8JsonWriter` allocates nothing.

**Compliance:** passes every example in RFC 7396, for both `JsonElement` and `JsonNode`.

[Benchmarks](https://stillpoint-software.github.io/hyperbee.json/benchmarks/jsonmergepatch.html) · [Merge Patch](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/merge-patch.html) · [Patch or Merge Patch](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/choosing.html)

## JSON Diff

Compare two documents and get the JSON Patch operations that turn one into the other.

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Extensions;

var source = JsonNode.Parse( """{ "first": "John" }""" );
var target = JsonNode.Parse( """{ "first": "John", "last": "Doe" }""" );

Console.WriteLine( JsonSerializer.Serialize( source.Diff( target ) ) );
// Output: [{"op":"add","path":"/last","value":"Doe"}]
```

Patches stay small. When one record is inserted at the front of 300, Hyperbee.Json creates 1 operation, and the other two libraries create 1,141.

| Compared with | Average speed     | Average memory |
|---------------|-------------------|----------------|
| JsonCons      | 13 times as fast  | 117 times less |
| JsonPatch.Net | 1.3 times as fast | 30 times less  |

That insert raises the memory averages. Without it, Hyperbee.Json allocates 56 times less than JsonCons, and 15 times less than JsonPatch.Net.

[Benchmarks](https://stillpoint-software.github.io/hyperbee.json/benchmarks/jsondiff.html) · [Compare documents](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/diff.html) · [Apply a diff](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/diff.html#apply-a-diff)

## JSON Canonicalization

Write equal documents as the same bytes, whatever their property order, white space, or number format, so that you can hash or sign them.

```csharp
using System.Text.Json;
using Hyperbee.Json.Canonicalization;

using var document = JsonDocument.Parse( """{ "b": 2.50, "a": "x" }""" );

Console.WriteLine( JsonCanonicalizer.CanonicalizeToString( document.RootElement ) );
// Output: {"a":"x","b":2.5}
```

| Compared with | Average speed            | Average memory      |
|---------------|--------------------------|---------------------|
| Jcs.Net       | 5.6 to 7.0 times as fast | 43 to 46 times less |
| MackySoft     | 2.9 to 4.3 times as fast | 24 to 27 times less |

Ranges cover `JsonElement`, `JsonNode`, and JSON text. Writing a `JsonElement` to a buffer you reuse allocates nothing on .NET 10 and 11.

**Compliance:** gives the expected result for all 100 million numbers and every document in the test data of the RFC's author.

[Benchmarks](https://stillpoint-software.github.io/hyperbee.json/benchmarks/jsoncanonicalization.html) · [Introduction](https://stillpoint-software.github.io/hyperbee.json/jsoncanonicalization.html)

## Helpers

- **Change every match of a query** in a `JsonNode` with `SetMatches`, `UpdateMatches`, and `RemoveMatches`.
- **Get the normalized path** of a match, an element, or a node.
- **Compare documents by content** with `DeepEquals`.
- **Convert** a `JsonElement` to a `JsonNode`, and read JSON through `dynamic` objects.

Finding matches with their paths, for `$..price`:

| Compared with | Speed                    | Memory              |
|---------------|--------------------------|---------------------|
| JsonCons      | 1.6 to 3.9 times as fast | 9 to 16 times less  |
| JsonPath.Net  | 9 to 13 times as fast    | 31 to 35 times less |
| Newtonsoft    | 1.1 to 1.9 times as fast | 2.8 to 3 times less |

[Benchmarks](https://stillpoint-software.github.io/hyperbee.json/benchmarks/helpers.html) · [Changing matches](https://stillpoint-software.github.io/hyperbee.json/jsonpath/changing.html) · [Element helpers](https://stillpoint-software.github.io/hyperbee.json/additional-classes/elements.html) · [Dynamic objects](https://stillpoint-software.github.io/hyperbee.json/additional-classes/dynamic.html)

## Credits

Hyperbee.Json is built upon the great work of several open-source projects. Special thanks to:

- Stefan Gössner for the original [JSONPath implementation](https://goessner.net/articles/JsonPath/).
- Atif Aziz's C# port of Goessner's JSONPath library [.NET JSONPath](https://github.com/atifaziz/JSONPath).  
- [JSONPath Compliance Test Suite Team](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite).
- Christoph Burgmer [JSONPath consensus effort](https://cburgmer.github.io/json-path-comparison).
- [Starlight](https://starlight.astro.build/) for the documentation theme.

## Contributing

We welcome contributions! Please see our [Contributing Guide](https://github.com/Stillpoint-Software/.github/blob/main/.github/CONTRIBUTING.md) for more details.


# Status

| Branch     | Action                                                                                                                                                                                                                      |
|------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `main`     | [![Build status](https://github.com/Stillpoint-Software/Hyperbee.Json/actions/workflows/manage_package.yml/badge.svg?event=release)](https://github.com/Stillpoint-Software/Hyperbee.Json/actions/workflows/manage_package.yml)                 |
