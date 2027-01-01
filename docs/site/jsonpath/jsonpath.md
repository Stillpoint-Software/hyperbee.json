---
layout: default
title: JsonPath
description: "Introduction to Hyperbee JsonPath, a JSONPath (RFC 9535) implementation for System.Text.Json JsonElement and JsonNode."
has_children: true
nav_order: 1
---

# Hyperbee JsonPath

Hyperbee `JsonPath` is a low allocation, high performance, fully [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html) compliant implementation for `System.Text.Json`. It works directly on both `JsonElement` and `JsonNode`.
The library is designed to be fast and extensible, allowing support for other JSON document types and functions.

## Features

- **High Performance:** About twice as fast as 3.5, and most queries that have run before allocate about 100 bytes. See [What's New in 4.0](whats-new.html).
- **Supports:** `JsonElement` and `JsonNode`.
- **Extensible:** Easily extended to support additional JSON document types and functions.
- **`IEnumerable` Results:** Deferred execution queries with `IEnumerable`.
- **Standards based:** Follows the JSONPath specification, [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html), and passes its whole [compliance test suite](overview.html#jsonpath-rfc). 
