---
layout: default
title: Errors
description: "See which JSON has no canonical form in C#, such as repeated property names, and how to handle the exceptions and negative zero."
parent: JsonCanonicalization
nav_order: 3
---

# Errors

`Canonicalize` throws a `JsonCanonicalizationException` for data that has no canonical form:

- An object with two properties of the same name, including names that are only the same without their escape sequences
- A string that is not valid Unicode, such as one with half of a surrogate pair
- A number outside the range of a double, such as `1e400`, and `NaN` or `Infinity` in a `JsonNode`

JSON text that is malformed throws a `JsonException`. So does text with comments, trailing commas, or more than 64 levels of
nesting. To accept those, parse the text with your own `JsonDocumentOptions` and pass the `JsonElement`.
`JsonCanonicalizationException` derives from `JsonException`, so one `catch` can handle both.

```csharp
using System.Text.Json;
using Hyperbee.Json.Canonicalization;

try
{
    JsonCanonicalizer.Canonicalize( """{ "amount": 1, "amount": 1000 }""" );
}
catch ( JsonException ex )
{
    Console.WriteLine( ex.Message );
}
// Output: The object has more than one property named "amount".
```

## Negative Zero

The RFC writes `-0` as `0`. A later [erratum](https://www.rfc-editor.org/errata/eid7920) recommends that a parser treats `-0`
as an error, because code that reads the original text can still tell the two apart. Set `RejectNegativeZero` to do that.

```csharp
using Hyperbee.Json.Canonicalization;

Console.WriteLine( JsonCanonicalizer.CanonicalizeToString( "[ -0 ]" ) );
// Output: [0]

var options = new JsonCanonicalizerOptions { RejectNegativeZero = true };

try
{
    JsonCanonicalizer.Canonicalize( "[ -0 ]", options );
}
catch ( JsonCanonicalizationException ex )
{
    Console.WriteLine( ex.Message );
}
// Output: The value contains negative zero.
```
