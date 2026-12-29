---
layout: default
title: Additional Classes
description: "Helpers for converting, comparing, and locating System.Text.Json elements, and for reading JSON as dynamic objects."
nav_order: 99
---

# Additional Classes

In addition to JSONPath, a few additional classes are provided to support element conversion and comparison, 
path lookup, and dynamic property access.

## JsonNodeFactory

Converts a `JsonElement` to a `JsonNode` with minimal memory allocation. See [Element Helpers](additional-classes/elements.html#convert-to-jsonnode).

## JsonPath Pointer

Finds a single value using normalized JSONPath notation. See [JSONPath Pointers](jsonpointer/jsonpath-pointer.html).

## JsonElement Path

Finds the path of a `JsonElement`. See [Element Helpers](additional-classes/elements.html#find-the-path-of-an-element).

## Equality Helpers

Compares two `JsonElement` values by content. See [Element Helpers](additional-classes/elements.html#compare-elements).

## Dynamic Object Serialization

Reads and writes JSON through `dynamic` objects. See [Dynamic Objects](additional-classes/dynamic.html).
