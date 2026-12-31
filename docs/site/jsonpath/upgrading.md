---
layout: default
title: Upgrading to 4.0
description: "JSONPath queries that changed in Hyperbee.Json 4.0, with the replacement for each one."
parent: JsonPath
nav_order: 6
---

# Upgrading to 4.0

Version 4.0 follows [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html) strictly, so a query gives the same result here as in any other
library that follows the RFC. Some queries that 3.x accepted need a small change. The replacements below also work in 3.5.2, except the one 
for exact numbers, so you can change your queries before you upgrade.

For the reasons to upgrade, see [What's New in 4.0](whats-new.html).

## Queries that give a different result

These don't throw, so look for them first.

| 3.x query                                | 4.0 replacement                       | Why
|------------------------------------------|---------------------------------------|------------------------------------------
| `match(@.a, '^x.*$')`                    | `match(@.a, 'x.*')`                   | `^` and `$` are ordinary characters. `match()` covers the whole string.
| `search(@.a, '^x')`                      | `match(@.a, 'x.*')`                   | The same, for text at the start of a string.
| `search(@.a, 'x$')`                      | `match(@.a, '.*x')`                   | The same, for text at the end of a string.
| `$..book['category','author']`           | `$..book[*]['category','author']`     | A name selects from an object, and never from the items of an array.
| `@.a == 0`, where `a` is `0.0000001`     | `@.a < 0.000001 && @.a > -0.000001`   | Numbers are compared exactly.
| `false < true`                           |                                       | Only two numbers or two strings have an order. The result is false.
| `$..*` on a single value                 | `$`                                   | A value has no descendants, so nothing is selected.

## Queries that are rejected

These throw a `NotSupportedException` that gives the position of the error. A query is checked when it is parsed, so an invalid filter is 
rejected even when there is nothing to filter.

| 3.x query                                | 4.0 replacement
|------------------------------------------|------------------------------------------
| `$.a-b`                                  | `$['a-b']`
| `True`, `False`, `Null`                  | `true`, `false`, `null`
| An empty query                           | `$`
| `(@.a) == 1`                             | `@.a == 1`
| `!!@.a`                                  | `@.a`
| `!@.a == 1`                              | `!(@.a == 1)`
| `(@.a < 5) == false`                     | `!(@.a < 5)`
| `@.a[ 0 ] == 1`                          | `@.a[0] == 1`
| `.1`, `+1`, `01`, `1.`                   | `0.1`, `1`, `1`, `1.0`
| `$[0,]`                                  | `$[0]`

## Public types that are removed

These were part of the old filter engine, and nothing in the library uses them now.

| Removed type                                     | 4.0 replacement
|--------------------------------------------------|------------------------------------------
| `FilterRuntime<TNode>`, `IFilterRuntime<TNode>`  | `FilterParser<TNode>.Compile`, which returns a function you can keep and reuse
| `TruthyExpression`                               | None
| `FilterException`                                | None. The library never threw it.
| `FilterParser` and its constants                 | None. `FilterParser<TNode>` is still there.

## What stays the same

The extensions to the RFC still work: math (`+` `-` `*` `/` `%`), `in`, and JSON arrays and objects as values. So do your own
[functions](functions.html).
