---
layout: default
title: Merge Patch
description: "Apply and create JSON Merge Patch (RFC 7396) documents in C# with System.Text.Json JsonElement and JsonNode."
parent: JsonPatch
nav_order: 4
---

# JSON Merge Patch

A JSON Merge Patch is a partial document. Send the properties that change, and leave out the rest. `JsonMergePatch` applies
merge patches and creates them, as defined in [RFC 7396](https://www.rfc-editor.org/rfc/rfc7396.html), on both `JsonElement` and `JsonNode`.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var node = JsonNode.Parse( """{ "title": "Goodbye!", "author": { "first": "John", "last": "Doe" }, "tags": [ "a", "b" ] }""" );
var patch = JsonNode.Parse( """{ "title": "Hello!", "author": { "last": null }, "tags": [ "c" ] }""" );

node = JsonMergePatch.Apply( node, patch );

Console.WriteLine( node.ToJsonString() );
// Output: {"title":"Hello!","author":{"first":"John"},"tags":["c"]}
```

To decide between this and a list of operations, see [Patch or Merge Patch](choosing.html).

## The rules

| In the patch             | What happens to the same property in the document
|:-------------------------|:-----------
| `null`                   | It is removed, if it exists
| An object                | The object is merged into it, one property at a time
| Any other value          | It is replaced, or added if it is new. This includes arrays
| Nothing                  | It stays the same

If the patch itself is not an object, it replaces the whole document.

## Apply a patch

| Method                                                              | Result
|:--------------------------------------------------------------------|:-----------
| `JsonNode Apply( JsonNode target, JsonNode patch )`                 | Changes `target` in place, and returns it
| `JsonNode Apply( JsonNode target, JsonElement patch )`              | The same, with a patch that was read as an element
| `JsonElement Apply( JsonElement target, JsonElement patch )`        | Returns a new element, and leaves `target` unchanged
| `void Apply( JsonElement target, JsonElement patch, Utf8JsonWriter writer )` | Writes the result, without building it in memory

Always use the node that `Apply` returns. When the target or the patch is not an object, the result is a new node.

### Patch a JsonElement

The result doesn't depend on the two documents, so they can be disposed.

```csharp
using System.Text.Json;
using Hyperbee.Json.Patch;

using var document = JsonDocument.Parse( """{"name":"Ann","age":41}""" );
using var patch = JsonDocument.Parse( """{"age":42,"city":"Oslo"}""" );

var result = JsonMergePatch.Apply( document.RootElement, patch.RootElement );

Console.WriteLine( result );
// Output: {"name":"Ann","age":42,"city":"Oslo"}
```

### Write the result to a stream

With a `Utf8JsonWriter`, the patched document goes straight to a file or a response. On .NET 10 and 11, `Apply` allocates no memory for it.

```csharp
using System.Text.Json;
using Hyperbee.Json.Patch;

using var document = JsonDocument.Parse( """{"name":"Ann","age":41}""" );
using var patch = JsonDocument.Parse( """{"age":null}""" );

using var stream = new MemoryStream();
using ( var writer = new Utf8JsonWriter( stream ) )
{
    JsonMergePatch.Apply( document.RootElement, patch.RootElement, writer );
}

Console.WriteLine( System.Text.Encoding.UTF8.GetString( stream.ToArray() ) );
// Output: {"name":"Ann"}
```

## Create a patch

`Create` compares two documents, and returns the merge patch that turns the first into the second.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var source = JsonNode.Parse( """{ "name": "Ann", "address": { "city": "Oslo", "zip": "0150" }, "draft": true }""" );
var target = JsonNode.Parse( """{ "name": "Ann", "address": { "city": "Bergen", "zip": "0150" } }""" );

var patch = JsonMergePatch.Create( source, target );

Console.WriteLine( patch.ToJsonString() );
// Output: {"address":{"city":"Bergen"},"draft":null}
```

When two objects are equal, the patch is `{}`. An array that changed is in the patch as a whole.

### Null values

In a merge patch, `null` removes a property, so no merge patch can set a property to null. This matters when a property is null in the
second document, and was missing or had another value in the first. Choose what happens:

| Method                                                       | When the target sets a property to null
|:-------------------------------------------------------------|:-----------
| `Create( source, target )`                                   | Throws a `JsonPatchException` with the location
| `TryCreate( source, target, out patch )`                     | Returns false
| `Create( source, target, MergePatchNullHandling.Omit )`      | Treats the property as absent

With the first two, a patch that you get always produces exactly the target document.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

var source = JsonNode.Parse( """{ "name": "Ann", "phone": "555-0100" }""" );
var target = JsonNode.Parse( """{ "name": "Anna", "phone": null }""" );

try
{
    JsonMergePatch.Create( source, target );
}
catch ( JsonPatchException ex )
{
    Console.WriteLine( ex.Message );
}

var patch = JsonMergePatch.Create( source, target, MergePatchNullHandling.Omit );

Console.WriteLine( patch.ToJsonString() );
Console.WriteLine( JsonMergePatch.Apply( source, patch ).ToJsonString() );
// Output: A merge patch cannot set '/phone' to null, because null removes a property.
// Output: {"name":"Anna","phone":null}
// Output: {"name":"Anna"}
```

These nulls work in every merge patch:

- A null that is the same in both documents. It is left out of the patch, and stays in the document.
- A null inside an array, because arrays are replaced as a whole.
- A document that is null as a whole.

If your documents need to set properties to null, use [JSON Patch](../jsonpatch.html), where `null` is a value like any other.

## Good to know

- **Conformance:** all the examples in RFC 7396 are in the test suite, for both document types. 15,000 random pairs of documents and patches are
  checked against the algorithm in the RFC, and 15,000 random pairs of documents are compared, patched, and checked again.
- **Repeated names:** if an object in a `JsonElement` has the same name twice, the last value is used, as in `System.Text.Json`.
- **Untouched values keep their text:** in a `JsonElement` result, a number such as `1.0` or `12345678901234567890.5` is copied as it was written.
- **Property order:** existing properties keep their place, and new ones go last.
- **Ahead-of-time compilation:** `JsonMergePatch` works in apps published with Native AOT.
- **Speed and memory:** see the [Merge Patch benchmarks](../benchmarks/jsonmergepatch.html).
