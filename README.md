# Hyperbee.Json

`Hyperbee.Json` adds JSONPath ([RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html)), JSON Pointer ([RFC 6901](https://www.rfc-editor.org/rfc/rfc6901.html)),
JSON Patch ([RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html)), and JSON Diff to `System.Text.Json`. It works directly on both `JsonElement` and `JsonNode`.

```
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

Targets `net11.0`, `net10.0`, and `netstandard2.1`. MIT licensed. [Read the documentation](https://stillpoint-software.github.io/hyperbee.json/).

## New in 4.0

- **About twice as fast as 3.5.** Across 31 queries, 4.0 is on average 1.9 times as fast as 3.5.2 on `JsonElement`, and 2.1 times as fast on `JsonNode`.
- **Far less memory.** Most queries that have run before allocate about 100 bytes, even on large documents. `$..id` on 20,000 objects allocates 112 bytes. In 3.5.2 it allocated 20.6 MB.
- **New filters are ready in microseconds.** The first use of a filter took over 6 ms in 3.5.2, and takes 2.2 µs in 4.0.
- **Strict RFC 9535 conformance.** Some queries that 3.x accepted need a small change. See [Upgrading to 4.0](https://stillpoint-software.github.io/hyperbee.json/jsonpath/upgrading.html).

[What's New in 4.0](https://stillpoint-software.github.io/hyperbee.json/jsonpath/whats-new.html) has the timings and how they were measured.

## When to use it

**Use Hyperbee.Json when:**

- Your code holds both `JsonElement` and `JsonNode`, and you want one query API for both.
- You want JSONPath, JSON Pointer, JSON Patch, and JSON Diff in one package.
- You need the path of each match, or your own filter functions.

**Use something else when:**

- **You already use `JObject`.** Newtonsoft.Json has `SelectTokens` built in, and Hyperbee.Json doesn't read Newtonsoft types.

## Compared with other libraries

|                          | Hyperbee.Json                  | JsonPath.Net       | JsonCons.JsonPath | Newtonsoft.Json     |
|--------------------------|--------------------------------|--------------------|-------------------|---------------------|
| **Queries**              | `JsonElement` and `JsonNode`   | `JsonNode`         | `JsonElement`     | `JObject`, `JToken` |
| **JSON Patch and Diff**  | Included                       | Separate package   | Separate package  | No                  |

Hyperbee.Json caches parsed queries, so passing the same query text again skips the parsing. You get this speed without managing query objects yourself.

## What is included

| Feature      | Use it to                                                | Documentation |
|--------------|----------------------------------------------------------|---------------|
| JSONPath     | Select values with a query                               | [Overview](https://stillpoint-software.github.io/hyperbee.json/jsonpath/overview.html), [What's new](https://stillpoint-software.github.io/hyperbee.json/jsonpath/whats-new.html), [Syntax](https://stillpoint-software.github.io/hyperbee.json/jsonpath/syntax.html), [Functions](https://stillpoint-software.github.io/hyperbee.json/jsonpath/functions.html) |
| JSON Pointer | Find one value by its exact location                     | [Introduction](https://stillpoint-software.github.io/hyperbee.json/jsonpointer.html), [Syntax](https://stillpoint-software.github.io/hyperbee.json/jsonpointer/syntax.html) |
| JSON Patch   | Apply a list of changes to a document                    | [Applying Patches](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/applying.html), [Operations](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/operations.html) |
| JSON Diff    | Get the changes that turn one document into another      | [JsonDiff](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/diff.html) |

## Conformance

It passes all 753 cases in the [JSONPath Compliance Test Suite](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite)
as of 2026-12-31, for both `JsonElement` and `JsonNode`. An invalid query is rejected with a message that gives the position of the error.

## Target frameworks

`net11.0`, `net10.0`, `netstandard2.1`.

`net8.0` and `net9.0` both reached end of support on 2026-11-10 and are no longer built
directly. `netstandard2.1` takes their place, so a `net8.0` or `net9.0` project resolves
that asset and keeps working. Building this repository requires the .NET 11 SDK; the
older targeting packs come from NuGet, so one SDK covers every target.

## Benchmarks

Hyperbee.Json uses the least memory on all 29 benchmark queries, and it's faster on nearly all of them.

| Hyperbee.Json on | Against      | Average speed     | Average memory |
|------------------|--------------|-------------------|----------------|
| `JsonElement`    | JsonCons     | 1.9 times as fast | 13 times less  |
| `JsonElement`    | Newtonsoft   | 1.7 times as fast | 10 times less  |
| `JsonNode`       | JsonPath.Net | 12 times as fast  | 82 times less  |
| `JsonNode`       | Newtonsoft   | 2.3 times as fast | 12 times less  |

Here are 10 of the queries, run on the standard book store document. The best result in each row is bold.

### Time per query

| Query | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `$.store.book[0].title` | 177 ns | 248 ns | **97 ns** | 1,758 ns | 441 ns |
| `$.store.book[*].author` | 450 ns | 491 ns | **301 ns** | 3,421 ns | 510 ns |
| `$.store.book[0:3:2]` | 303 ns | 282 ns | **237 ns** | 1,504 ns | 439 ns |
| `$..author` | 869 ns | 2,043 ns | **477 ns** | 11,946 ns | 1,111 ns |
| `$..['bicycle','price']` | 1,347 ns | 2,841 ns | **668 ns** | 13,709 ns | 1,478 ns |
| `$..*` | 1,304 ns | 3,328 ns | 1,174 ns | 17,594 ns | **1,145 ns** |
| `$..book[?@.isbn]` | 1,096 ns | 3,125 ns | **578 ns** | 13,351 ns | NA |
| `$.store.book[?(@.price < 10)].title` | 758 ns | 1,405 ns | **659 ns** | 6,591 ns | 1,311 ns |
| `$.store.book[?(@.price > 10 && @.price < 20)]` | 837 ns | 2,144 ns | **775 ns** | 9,652 ns | 1,644 ns |
| `$.store.book[?(length(@.title) > 10)]` | **726 ns** | 3,189 ns | 817 ns | 8,963 ns | NA |

### Memory allocated per query

| Query | Hyperbee<br>`JsonElement` | JsonCons<br>`JsonElement` | Hyperbee<br>`JsonNode` | JsonPath.Net<br>`JsonNode` | Newtonsoft<br>`JObject` |
|---|---:|---:|---:|---:|---:|
| `$.store.book[0].title` | 32 B | 448 B | **24 B** | 3,024 B | 760 B |
| `$.store.book[*].author` | 112 B | 720 B | **88 B** | 5,704 B | 784 B |
| `$.store.book[0:3:2]` | 112 B | 560 B | **88 B** | 2,624 B | 696 B |
| `$..author` | 112 B | 2,856 B | **88 B** | 20,096 B | 336 B |
| `$..['bicycle','price']` | 112 B | 4,128 B | **88 B** | 22,296 B | 696 B |
| `$..*` | 112 B | 5,912 B | **88 B** | 28,344 B | 320 B |
| `$..book[?@.isbn]` | 112 B | 3,880 B | **88 B** | 23,048 B | NA |
| `$.store.book[?(@.price < 10)].title` | 112 B | 1,376 B | **88 B** | 10,096 B | 2,064 B |
| `$.store.book[?(@.price > 10 && @.price < 20)]` | 112 B | 1,440 B | **88 B** | 14,616 B | 2,880 B |
| `$.store.book[?(length(@.title) > 10)]` | **344 B** | 4,376 B | 448 B | 11,848 B | NA |

`NA` means that the library does not support the query. The [Benchmarks](https://stillpoint-software.github.io/hyperbee.json/benchmarks.html) page has all 29 queries, the document, and how these were measured.

## Credits

Hyperbee.Json is built upon the great work of several open-source projects. Special thanks to:

- System.Text.Json team for their work on the `System.Text.Json` library.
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
