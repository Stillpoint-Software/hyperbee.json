---
layout: default
title: What's New in 4.0
description: "What's new in Hyperbee.Json 4.0: faster JSONPath queries, far less memory, and strict RFC 9535 conformance."
parent: JsonPath
nav_order: 5
---

# What's New in 4.0

Version 4.0 has a new JSONPath parser and a new query engine. Queries run about twice as fast as in 3.5, allocate far less
memory, and follow [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html) strictly.

Most code needs no changes. [Upgrading to 4.0](upgrading.html) lists the queries that do.

## Faster queries

Across 31 queries, 4.0 is on average 1.9 times as fast as 3.5.2 on `JsonElement`, and 2.1 times as fast on `JsonNode`. All 31 are faster
on both. These are some of them, on `JsonElement`:

| Query                                  | Document          | 3.5.2     | 4.0      |
|----------------------------------------|-------------------|-----------|----------|
| `$.store.book[*].author`               | Small             | 599 ns    | 335 ns   |
| `$.store.book[?(@.price < 10)].title`  | Small             | 1,068 ns  | 485 ns   |
| `$..[?(@.price < 10)]`                 | Small             | 5.26 µs   | 1.45 µs  |
| `$[*].owner.name`                      | 20,000 objects    | 5.21 ms   | 2.69 ms  |
| `$[?(@.price < 10)].id`                | 20,000 objects    | 8.23 ms   | 3.14 ms  |
| `$..id`                                | 20,000 objects    | 14.99 ms  | 7.72 ms  |

### The first use of a filter

3.x compiled each new filter to a LINQ expression, which took several milliseconds. 4.0 doesn't compile, so a new query is ready in microseconds:

| First use of                    | 3.5.2     | 4.0      |
|---------------------------------|-----------|----------|
| `$.store.book[?(@.price < 1)]`  | 6,122 µs  | 2.20 µs  |

This matters most when an application starts, and when queries are built at run time.

### Stopping early

Results are read as you ask for them. On a `JsonElement`, taking only the first match no longer reads the rest of a large array:

```csharp
var name = document.Select( "$[*].name" ).First();
```

On 20,000 objects, this takes about 1 µs. In 3.5.2 it took 1.2 ms.

## Less memory

In 3.x, the memory that a query allocated grew with the document. In 4.0, most queries that have run before allocate about 100 bytes, whatever the size
of the document and the number of matches. That includes filters with comparisons, `&&`, `||`, and math:

| Query on `JsonElement`   | Document          | 3.5.2     | 4.0    |
|--------------------------|-------------------|-----------|--------|
| `$..[?(@.price < 10)]`   | Small             | 7.8 KB    | 112 B  |
| `$[*].owner.name`        | 20,000 objects    | 1.1 MB    | 112 B  |
| `$[?(@.price < 10)].id`  | 20,000 objects    | 6.4 MB    | 112 B  |
| `$..id`                  | 20,000 objects    | 20.6 MB   | 112 B  |

Filters that call a function, use `in`, or contain a query with several results still allocate for each item, but 2 to 16 times less than in 3.5.2.
For example, `$[?length(@.name) > 5]` on 20,000 objects allocates 0.9 MB, down from 8.1 MB.

## Strict RFC 9535 conformance

- 4.0 passes all 753 cases in the [JSONPath Compliance Test Suite](https://github.com/jsonpath-standard/jsonpath-compliance-test-suite) as of 2026-12-31, for both `JsonElement` and `JsonNode`.
- Numbers in filters are compared exactly.
- An invalid query is rejected when it is parsed, with a message that gives the position of the error. An invalid filter can't go unnoticed because there was nothing to filter.
- The [extensions](syntax.html#jsonpath-extended-syntax) still work: math, `in`, and JSON arrays and objects as values. So do your own [functions](functions.html).

## How this was measured

3.5.2 and 4.0 ran in one process on .NET 10, taking turns, on a cloud machine with an Intel Xeon processor at 2.60 GHz. Each time is the median of five runs.
The documents were already parsed, and every match was read, except in the example that stops early. Unless it says "first use", the query had
run before. Times on your computer will differ.
