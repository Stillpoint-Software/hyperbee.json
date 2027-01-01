---
layout: default
title: JSON Canonicalization
description: "Hash and sign JSON in C# with RFC 8785, the JSON Canonicalization Scheme, from JsonElement, JsonNode, or JSON text."
nav_order: 3.5
---

# JSON Canonicalization

The same JSON data can be written in many ways, and each one has a different hash. `JsonCanonicalizer` writes it in the one
way that [RFC 8785](https://www.rfc-editor.org/rfc/rfc8785.html), the JSON Canonicalization Scheme (JCS), defines. Equal
documents then have equal bytes, whoever wrote them and however they were formatted along the way.

Use it to sign a document and verify it after another system has reformatted it, to detect changes, to build cache keys, and
to find duplicates.

- **Exact:** it gives the expected result for all 100 million numbers and every document in the test data of the RFC's author, on .NET 11, .NET 10, and `netstandard2.1`.
- **Low allocation:** it walks a `JsonElement` or `JsonNode` tree directly, without writing it as text first. On .NET 10 and 11, writing an element to a buffer you reuse allocates nothing.
- **Strict:** it throws for data that two systems could read differently, such as a repeated property name.
- **Ready for ahead-of-time compilation:** it needs no reflection or run-time code generation.

## Canonicalize a Document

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

There are three methods. Each one takes a `JsonElement`, a `JsonNode`, a `string` of JSON text, or a `ReadOnlySpan<byte>` of
UTF-8 JSON text.

| Method                               | Result
|:-------------------------------------|:-----------
| `Canonicalize( json )`               | A new `byte[]` of UTF-8, ready to hash or sign
| `Canonicalize( json, destination )`  | Writes UTF-8 to an `IBufferWriter<byte>`
| `CanonicalizeToString( json )`       | A `string`, to read or log

If you have JSON text and don't need it as a document, pass the text. That skips creating the document.

## Hash a Document

```csharp
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using Hyperbee.Json.Canonicalization;

var order = new JsonObject { ["total"] = 45.00m, ["currency"] = "EUR", ["id"] = 7 };

var hash = SHA256.HashData( JsonCanonicalizer.Canonicalize( order ) );

Console.WriteLine( Convert.ToHexString( hash ) );
// Output: 58DA1DC2200B4BAE8177E8F0C9EAA5A5D37F4F49B6E1564077D5C381F970859E
```

## Sign and Verify a Document

A signature usually travels inside the document it signs. Sign the document without the signature, and remove the signature
again to verify it.

```csharp
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using Hyperbee.Json.Canonicalization;

using var key = ECDsa.Create( ECCurve.NamedCurves.nistP256 );

// The sender
var payment = JsonNode.Parse( """{ "to": "Zoë", "amount": 45.00, "currency": "EUR" }""" ).AsObject();

var signature = key.SignData( JsonCanonicalizer.Canonicalize( payment ), HashAlgorithmName.SHA256 );
payment["signature"] = Convert.ToBase64String( signature );

var message = payment.ToJsonString();

// The receiver
var received = JsonNode.Parse( message ).AsObject();

var receivedSignature = Convert.FromBase64String( received["signature"].GetValue<string>() );
received.Remove( "signature" );

var isValid = key.VerifyData( JsonCanonicalizer.Canonicalize( received ), receivedSignature, HashAlgorithmName.SHA256 );

Console.WriteLine( isValid );
// Output: True
```

## Hash Many Documents

Write to a buffer that you reuse, and hash what it holds. On .NET 10 and 11 nothing in this loop allocates once the buffer is
large enough.

```csharp
using System.Buffers;
using System.Security.Cryptography;
using System.Text.Json;
using Hyperbee.Json.Canonicalization;

using var document = JsonDocument.Parse( """[ { "id": 1, "a": 2 }, { "a": 2.0, "id": 1 }, { "id": 2 } ]""" );

var buffer = new ArrayBufferWriter<byte>();
Span<byte> hash = stackalloc byte[SHA256.HashSizeInBytes];

foreach ( var item in document.RootElement.EnumerateArray() )
{
    buffer.ResetWrittenCount();
    JsonCanonicalizer.Canonicalize( item, buffer );
    SHA256.HashData( buffer.WrittenSpan, hash );

    Console.WriteLine( Convert.ToHexString( hash[..4] ) );
}
// Output: 40291839
// Output: 40291839
// Output: 9E7E6545
```

## The Canonical Form

| Part       | Rule
|:-----------|:-----------
| White space | None between values
| Properties | Sorted at every level by the UTF-16 code units of their names, the same as `StringComparer.Ordinal`
| Arrays     | Keep their order
| Numbers    | Written as ECMAScript does, with the fewest digits that read back as the same double: `4.50` becomes `4.5`, and `1E30` becomes `1e+30`
| Strings    | Only `"`, `\`, and control characters are escaped. Other characters are written as they are, without Unicode normalization
| Encoding   | UTF-8 without a byte order mark

Numbers are doubles, so integers above 2<sup>53</sup> can lose digits: `9007199254740993` becomes `9007199254740992`. The RFC
recommends strings for values that need every digit, such as 64-bit identifiers.

A `JsonNode` can hold .NET values, such as a `decimal` or a `DateTime`. Each one gets the canonical form of the JSON that
`System.Text.Json` writes for it.

## Errors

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

### Negative Zero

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

See the [benchmarks](benchmarks/jsoncanonicalization.html) for speed and memory compared with other packages.
