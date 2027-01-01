---
layout: default
title: Hashing and Signing
description: "Hash, sign, and verify JSON documents in C# with RFC 8785 canonical JSON and SHA-256 or ECDSA."
parent: JsonCanonicalization
nav_order: 1
---

# Hashing and Signing

Equal documents have the same canonical bytes, so they have the same hash, and a signature stays valid after another system
reformats the document.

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
