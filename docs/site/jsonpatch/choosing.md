---
layout: default
title: Patch or Merge Patch
description: "JSON Patch (RFC 6902) or JSON Merge Patch (RFC 7396): how they differ, which one fits your API, and the same change written both ways."
parent: JsonPatch
nav_order: 5
---

# Patch or Merge Patch

There are two standards for describing a change to a JSON document, and Hyperbee.Json supports both.

- **[JSON Merge Patch](merge-patch.html)** is a partial document. Send the properties that change.
- **[JSON Patch](../jsonpatch.html)** is a list of operations. Say exactly what to do, and where.

Start with Merge Patch when your documents are objects with simple values. Choose JSON Patch when you need to edit arrays, set nulls, or check
a value before you change it.

## The same change, both ways

This changes the title, removes the draft flag, and adds a tag.

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

const string book = """{"title":"Moby Dik","draft":true,"tags":["whales"]}""";

// Merge Patch: the parts of the document that change
var mergePatch = JsonNode.Parse( """{ "title": "Moby Dick", "draft": null, "tags": [ "whales", "classic" ] }""" );

var merged = JsonMergePatch.Apply( JsonNode.Parse( book ), mergePatch );

// JSON Patch: the operations to run
var patch = JsonSerializer.Deserialize<JsonPatch>(
"""
[
    { "op": "replace", "path": "/title", "value": "Moby Dick" },
    { "op": "remove", "path": "/draft" },
    { "op": "add", "path": "/tags/-", "value": "classic" }
]
""" );

var patched = JsonNode.Parse( book );
patch.Apply( patched );

Console.WriteLine( merged.ToJsonString() );
Console.WriteLine( JsonNode.DeepEquals( merged, patched ) );
// Output: {"title":"Moby Dick","tags":["whales","classic"]}
// Output: True
```

The merge patch sends the whole `tags` array. The JSON Patch adds one item, and works even if someone else added a tag in the meantime.

## How they compare

|                                    | JSON Merge Patch                | JSON Patch
|:-----------------------------------|:--------------------------------|:-----------
| Standard                           | RFC 7396                        | RFC 6902
| Looks like                         | The document itself             | A list of operations
| Media type                         | `application/merge-patch+json`  | `application/json-patch+json`
| Change one property                | Yes                             | Yes
| Remove a property                  | Set it to `null`                | `remove`
| Set a property to null             | No                              | Yes
| Change one item in an array        | Send the whole array            | Yes
| Move or copy a value               | Send the value again            | `move`, `copy`
| Check a value first                | No                              | `test`
| Safe to apply twice                | Yes                             | Depends on the operations
| A property that doesn't exist      | Is added                        | `add` adds it, `replace` and `remove` fail
| Apply                              | `JsonMergePatch.Apply`          | `JsonPatch.Apply`
| Create from two documents          | `JsonMergePatch.Create`         | `JsonDiff<TNode>.Diff`

## Which one to use

**Merge Patch** is a good fit for:

- Settings, profiles, and other forms, where a client sends the fields that the user edited.
- Public APIs, because a client can write the patch by hand, without learning about paths.
- Layered configuration, where each layer overrides a part of the one below it.

**JSON Patch** is a good fit for:

- Large arrays, where you add, remove, or change single items.
- Documents where `null` and a missing property mean different things.
- Several people who edit the same document. A `test` operation makes the patch fail if a value has changed.
- Change logs, because each operation says what was done.

An API can accept both, and tell them apart by the `Content-Type` of the request.
See [HTTP PATCH in ASP.NET Core](aspnetcore.html) for how to write the endpoint.

## Let the documents decide

When you create patches from documents that you don't control, try a merge patch first. `TryCreate` returns false when the change sets a property
to null, and JSON Patch can take over.

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Patch;

static string CreatePatch( JsonNode source, JsonNode target )
{
    return JsonMergePatch.TryCreate( source, target, out var patch )
        ? $"application/merge-patch+json {patch?.ToJsonString() ?? "null"}"
        : $"application/json-patch+json {JsonSerializer.Serialize( JsonDiff<JsonNode>.Diff( source, target ) )}";
}

var source = JsonNode.Parse( """{"name":"Ann","phone":"555-0100"}""" );

Console.WriteLine( CreatePatch( source, JsonNode.Parse( """{"name":"Anna"}""" ) ) );
Console.WriteLine( CreatePatch( source, JsonNode.Parse( """{"name":"Ann","phone":null}""" ) ) );
// Output: application/merge-patch+json {"name":"Anna","phone":null}
// Output: application/json-patch+json [{"op":"replace","path":"/phone","value":null}]
```
