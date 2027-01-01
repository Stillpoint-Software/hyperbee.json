# Hyperbee.Json

`Hyperbee.Json` adds JSONPath ([RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html)), JSON Pointer ([RFC 6901](https://www.rfc-editor.org/rfc/rfc6901.html)),
JSON Patch ([RFC 6902](https://www.rfc-editor.org/rfc/rfc6902.html)), and JSON Diff to `System.Text.Json`. It works directly on both `JsonElement` and `JsonNode`.

```
dotnet add package Hyperbee.Json
```

## Performance

Hyperbee.Json is fast, and it allocates very little. Across 29 JSONPath queries, it is faster on average than each library below, and it allocates
the least memory on every query:

| Hyperbee.Json on | Compared with              | Average speed     | Average allocation |
|------------------|----------------------------|-------------------|--------------------|
| `JsonElement`    | JsonCons.JsonPath          | 1.9 times as fast | 13 times less      |
| `JsonElement`    | Newtonsoft.Json, `JObject` | 1.7 times as fast | 10 times less      |
| `JsonNode`       | JsonPath.Net               | 12 times as fast  | 82 times less      |
| `JsonNode`       | Newtonsoft.Json, `JObject` | 2.3 times as fast | 12 times less      |

Time for six of the queries, in nanoseconds:

| Query                                           | Hyperbee `JsonElement` | Hyperbee `JsonNode` | JsonCons `JsonElement` | JsonPath.Net `JsonNode` | Newtonsoft `JObject` |
|-------------------------------------------------|-----------------------:|--------------------:|-----------------------:|------------------------:|---------------------:|
| `$.store.book[0].title`                         |                    177 |                  97 |                    248 |                   1,758 |                  441 |
| `$.store.book[*].author`                        |                    450 |                 301 |                    491 |                   3,421 |                  510 |
| `$..author`                                     |                    869 |                 477 |                  2,043 |                  11,946 |                1,111 |
| `$.store.book[?(@.price < 10)].title`           |                    758 |                 659 |                  1,405 |                   6,591 |                1,311 |
| `$.store.book[?(@.price > 10 && @.price < 20)]` |                    837 |                 775 |                  2,144 |                   9,652 |                1,644 |
| `$..[?(@.price < 10)]`                          |                  1,880 |               1,647 |                  7,716 |                  24,172 |                7,818 |

Memory allocated by the same queries, in bytes:

| Query                                           | Hyperbee `JsonElement` | Hyperbee `JsonNode` | JsonCons `JsonElement` | JsonPath.Net `JsonNode` | Newtonsoft `JObject` |
|-------------------------------------------------|-----------------------:|--------------------:|-----------------------:|------------------------:|---------------------:|
| `$.store.book[0].title`                         |                     32 |                  24 |                    448 |                   3,024 |                  760 |
| `$.store.book[*].author`                        |                    112 |                  88 |                    720 |                   5,704 |                  784 |
| `$..author`                                     |                    112 |                  88 |                  2,856 |                  20,096 |                  336 |
| `$.store.book[?(@.price < 10)].title`           |                    112 |                  88 |                  1,376 |                  10,096 |                2,064 |
| `$.store.book[?(@.price > 10 && @.price < 20)]` |                    112 |                  88 |                  1,440 |                  14,616 |                2,880 |
| `$..[?(@.price < 10)]`                          |                    112 |                  88 |                  9,232 |                  42,152 |               12,272 |

Measured on the standard book store document with BenchmarkDotNet and .NET 10, on a shared cloud machine with an Intel Xeon processor at 2.60 GHz.
Only the query is timed: the document is already parsed, and the first run of each query isn't counted. Each number is the median of five runs.
See [all 29 queries and how they were measured](https://stillpoint-software.github.io/hyperbee.json/performance.html).

## Example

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
