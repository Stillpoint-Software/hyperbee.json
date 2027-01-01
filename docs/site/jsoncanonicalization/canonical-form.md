---
layout: default
title: Canonical Form
description: "The RFC 8785 rules for canonical JSON: property order, numbers, strings, and encoding, with examples."
parent: JsonCanonicalization
nav_order: 2
---

# Canonical Form

These are the rules of [RFC 8785](https://www.rfc-editor.org/rfc/rfc8785.html) that `JsonCanonicalizer` follows.

| Part       | Rule
|:-----------|:-----------
| White space | None between values
| Properties | Sorted at every level by the UTF-16 code units of their names, the same as `StringComparer.Ordinal`
| Arrays     | Keep their order
| Numbers    | Written as ECMAScript does, with the fewest digits that read back as the same double: `4.50` becomes `4.5`, and `1E30` becomes `1e+30`
| Strings    | Only `"`, `\`, and control characters are escaped. Other characters are written as they are, without Unicode normalization
| Encoding   | UTF-8 without a byte order mark

## Numbers

Numbers are doubles, so integers above 2<sup>53</sup> can lose digits: `9007199254740993` becomes `9007199254740992`. The RFC
recommends strings for values that need every digit, such as 64-bit identifiers.

## .NET Values

A `JsonNode` can hold .NET values, such as a `decimal` or a `DateTime`. Each one gets the canonical form of the JSON that
`System.Text.Json` writes for it.
