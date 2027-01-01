---
layout: default
title: Additional Classes
description: "Helpers for converting, comparing, and locating System.Text.Json elements, and for reading JSON as dynamic objects."
nav_order: 99
---

# Additional Classes

Fast, low allocation tools for everyday work with `JsonElement` and `JsonNode`: conversion, comparison, paths, and dynamic access.

## JsonNodeFactory

Converts a `JsonElement` to a `JsonNode` with minimal memory allocation. See [Element Helpers](additional-classes/elements.html#convert-to-jsonnode).

## JsonPath Pointer

Finds a single value using normalized JSONPath notation. See [JSONPath Pointers](jsonpointer/jsonpath-pointer.html).

## Normalized Paths

Finds the [RFC 9535](https://www.rfc-editor.org/rfc/rfc9535.html#section-2.7) normalized path of a `JsonElement` or a `JsonNode`. See [Element Helpers](additional-classes/elements.html#find-the-path-of-an-element).

## Equality Helpers

Compares two `JsonElement` values by content, with numbers compared by value. See [Element Helpers](additional-classes/elements.html#compare-elements).

## Changing Matches

Sets, updates, or removes every value that matches a JSONPath query. See [Changing Matches](jsonpath/changing.html).

## Dynamic Object Serialization

Reads and writes JSON through `dynamic` objects. See [Dynamic Objects](additional-classes/dynamic.html).
