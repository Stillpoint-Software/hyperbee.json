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

## When to use it

**Use Hyperbee.Json when:**

- Your code holds both `JsonElement` and `JsonNode`, and you want one query API for both.
- You want JSONPath, JSON Pointer, JSON Patch, and JSON Diff in one package.
- You need the path of each match, or your own filter functions.

**Use something else when:**

- **You already use `JObject`.** Newtonsoft.Json has `SelectTokens` built in, and Hyperbee.Json doesn't read Newtonsoft types.
- **Invalid JSONPath queries must always be rejected.** Hyperbee.Json accepts some queries that the RFC forbids. See [conformance](#conformance).

## Compared with other libraries

|                          | Hyperbee.Json                  | JsonPath.Net       | JsonCons.JsonPath | Newtonsoft.Json     |
|--------------------------|--------------------------------|--------------------|-------------------|---------------------|
| **Queries**              | `JsonElement` and `JsonNode`   | `JsonNode`         | `JsonElement`     | `JObject`, `JToken` |
| **JSON Patch and Diff**  | Included                       | Separate package   | Separate package  | No                  |

Hyperbee.Json caches parsed queries, so passing the same query text again skips the parsing. You get this speed without managing query objects yourself.

## What is included

| Feature      | Use it to                                                | Documentation |
|--------------|----------------------------------------------------------|---------------|
| JSONPath     | Select values with a query                               | [Overview](https://stillpoint-software.github.io/hyperbee.json/jsonpath/overview.html), [Syntax](https://stillpoint-software.github.io/hyperbee.json/jsonpath/syntax.html), [Functions](https://stillpoint-software.github.io/hyperbee.json/jsonpath/functions.html) |
| JSON Pointer | Find one value by its exact location                     | [Introduction](https://stillpoint-software.github.io/hyperbee.json/jsonpointer.html), [Syntax](https://stillpoint-software.github.io/hyperbee.json/jsonpointer/syntax.html) |
| JSON Patch   | Apply a list of changes to a document                    | [Applying Patches](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/applying.html), [Operations](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/operations.html) |
| JSON Diff    | Get the changes that turn one document into another      | [JsonDiff](https://stillpoint-software.github.io/hyperbee.json/jsonpatch/diff.html) |

## Conformance

It passes 700 of the 753 cases in the [JSONPath Compliance Test Suite](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite)
as of 2026-12-29, for both `JsonElement` and `JsonNode`. In 39 of the other cases it accepts a query that the RFC forbids. The other 14
cover regular expressions in `match` and `search`, characters outside the Basic Multilingual Plane, and array indexes beyond 32 bits.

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
