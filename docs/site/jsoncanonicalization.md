---
layout: default
title: JsonCanonicalization
description: "Introduction to JSON Canonicalization (RFC 8785, JCS) for System.Text.Json: get the same bytes for equal documents, from JsonElement, JsonNode, or JSON text."
nav_order: 3.5
---

# Hyperbee JsonCanonicalization

The same JSON data can be written in many ways, and each one has a different hash. `JsonCanonicalizer` writes it in the one
way that [RFC 8785](https://www.rfc-editor.org/rfc/rfc8785.html), the JSON Canonicalization Scheme (JCS), defines. Equal
documents then have equal bytes, whoever wrote them and however they were formatted along the way.

Use it to sign a document and verify it after another system has reformatted it, to detect changes, to build cache keys, and
to find duplicates.

## Features

- **Exact:** it gives the expected result for all 100 million numbers and every document in the test data of the RFC's author, on .NET 11, .NET 10, and `netstandard2.1`.
- **Low allocation:** it walks a `JsonElement` or `JsonNode` tree directly, without writing it as text first. On .NET 10 and 11, writing an element to a buffer you reuse allocates nothing.
- **Strict:** it throws for data that two systems could read differently, such as a repeated property name.
- **Ready for ahead-of-time compilation:** it needs no reflection or run-time code generation.

## Usage

### Basic Usage

```csharp
using System.Text.Json;
using Hyperbee.Json.Canonicalization;

using var first = JsonDocument.Parse( """{ "price": 10.0, "name": "Dune" }""" );
using var second = JsonDocument.Parse( """{"name":"D\u0075ne","price":1e1}""" );

Console.WriteLine( JsonCanonicalizer.CanonicalizeToString( first.RootElement ) );
Console.WriteLine( JsonCanonicalizer.CanonicalizeToString( second.RootElement ) );
// Output: {"name":"Dune","price":10}
// Output: {"name":"Dune","price":10}
```

### Using JsonNode

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Canonicalization;

var node = new JsonObject { ["total"] = 45.00m, ["currency"] = "EUR" };

Console.WriteLine( JsonCanonicalizer.CanonicalizeToString( node ) );
// Output: {"currency":"EUR","total":45}
```

### Methods

There are three methods. Each one takes a `JsonElement`, a `JsonNode`, a `string` of JSON text, or a `ReadOnlySpan<byte>` of
UTF-8 JSON text.

| Method                               | Result
|:-------------------------------------|:-----------
| `Canonicalize( json )`               | A new `byte[]` of UTF-8, ready to hash or sign
| `Canonicalize( json, destination )`  | Writes UTF-8 to an `IBufferWriter<byte>`
| `CanonicalizeToString( json )`       | A `string`, to read or log

If you have JSON text and don't need it as a document, pass the text. That skips creating the document.

## Learn More

- [Hashing and Signing](jsoncanonicalization/hashing.html) hashes a document, signs and verifies one, and hashes many without allocating.
- [Canonical Form](jsoncanonicalization/canonical-form.html) lists the rules for properties, numbers, and strings.
- [Errors](jsoncanonicalization/errors.html) covers data that has no canonical form, and negative zero.
- [Benchmarks](benchmarks/jsoncanonicalization.html) compares the speed and memory with other packages.
