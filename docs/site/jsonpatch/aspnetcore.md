---
layout: default
title: HTTP PATCH in ASP.NET Core
description: "Handle HTTP PATCH with JSON Patch in an ASP.NET Core API: a complete endpoint, the status code for each error, and how to keep it safe."
parent: JsonPatch
nav_order: 6
---

# HTTP PATCH in ASP.NET Core

`JsonPatch` binds directly from a request body. It needs no input formatter, no Newtonsoft.Json, and no extra package.
This page uses JSON Patch. See [Patch or Merge Patch](choosing.html) to choose between the two formats.

## A complete endpoint

This API stores books. A client sends the changes, and gets the changed book back.

```csharp
using System.Collections.Concurrent;
using System.Text.Json;
using Hyperbee.Json.Patch;

var app = WebApplication.CreateBuilder( args ).Build();

var books = new ConcurrentDictionary<int, Book> { [1] = new( 1, "Moby Dick", 8.99m, ["classic"] ) };

app.MapPatch( "/books/{id}", ( int id, JsonPatch patch ) =>
{
    if ( !books.TryGetValue( id, out var book ) )
        return Results.NotFound();

    if ( patch.Any( x => x.Operation == PatchOperationType.Copy ) )
        return Results.Problem( "This API does not accept 'copy'.", statusCode: 422 );

    // Patch a JSON copy of the book, so a bad patch never touches the stored one
    var node = JsonSerializer.SerializeToNode( book, JsonSerializerOptions.Web );

    if ( !patch.TryApply( node, out var result, out var error ) )
        return Results.Problem( error.Message, statusCode: GetStatusCode( error.Kind ) );

    Book? patched;

    try
    {
        patched = result.Deserialize<Book>( JsonSerializerOptions.Web );
    }
    catch ( JsonException )
    {
        return Results.Problem( "The patched document is not a book.", statusCode: 422 );
    }

    if ( patched is null || patched.Id != id || string.IsNullOrEmpty( patched.Title ) )
        return Results.Problem( "A book needs a title, and its id cannot change.", statusCode: 422 );

    // Save only if nobody else changed the book in the meantime
    return books.TryUpdate( id, patched, book ) ? Results.Ok( patched ) : Results.Conflict();
} )
.Accepts<JsonPatch>( "application/json-patch+json" );

app.Run();

static int GetStatusCode( JsonPatchErrorKind kind ) => kind switch
{
    JsonPatchErrorKind.InvalidPointer => 400, // not a valid patch document
    JsonPatchErrorKind.TestFailed => 409,     // the document is not in the state the client expects
    _ => 422                                  // a valid patch that does not fit this document
};

record Book( int Id, string Title, decimal Price, string[] Tags );
```

Send it a patch:

```bash
curl -X PATCH http://localhost:5000/books/1 \
  -H "Content-Type: application/json-patch+json" \
  -d '[
        { "op": "test", "path": "/title", "value": "Moby Dick" },
        { "op": "replace", "path": "/price", "value": 7.5 },
        { "op": "add", "path": "/tags/-", "value": "whales" }
      ]'
```

```json
{"id":1,"title":"Moby Dick","price":7.5,"tags":["classic","whales"]}
```

## Status codes

[RFC 5789](https://www.rfc-editor.org/rfc/rfc5789.html#section-2.2) suggests a status code for each kind of failure.

| Failure                                         | Status | Where it comes from
|:------------------------------------------------|:-------|:-----------
| The body is not a valid patch document          | 400    | ASP.NET Core, when it reads `JsonPatch`
| A `path` or `from` is not a valid JSON Pointer  | 400    | `JsonPatchErrorKind.InvalidPointer`
| A `test` found a different value                | 409    | `JsonPatchErrorKind.TestFailed`
| The patch does not fit the document             | 422    | Every other `JsonPatchErrorKind`
| The patched document breaks your rules          | 422    | Your own validation
| The content type is not `application/json-patch+json` | 415 | `Accepts<JsonPatch>( … )`

`TryApply` reports these without throwing, so a request that fails costs about as much as one that succeeds.

## Controllers

A controller action works the same way.

```csharp
[HttpPatch( "{id}" )]
[Consumes( "application/json-patch+json" )]
public IActionResult Patch( int id, [FromBody] JsonPatch patch )
```

Keep the built-in `System.Text.Json` formatter. If the app calls `AddNewtonsoftJson`, Newtonsoft.Json reads the body instead. It does not
know the JSON Patch format, and can turn a `remove` into an `add` without an error.

## Patch a stored JSON document

When you store JSON, you don't need a class. Patch the document itself:

```csharp
using System.Text.Json;
using Hyperbee.Json.Patch;

using var stored = JsonDocument.Parse( """{ "theme": "light", "pageSize": 20 }""" );

var patch = new JsonPatch().Replace( "/theme", "dark" );

if ( patch.TryApply( stored.RootElement, out var result ) )
    Console.WriteLine( result.ToJsonString() );

// Output: {"theme":"dark","pageSize":20}
```

## Keep it safe

A patch comes from outside, so treat it like any other input.

- **Patch what the client may see.** A patch can change every property of the JSON you apply it to. Serialize a type that holds only the
  properties a client may change, or check the others afterward, as the endpoint does with `Id`.
- **Validate the result, not the patch.** Many different patches lead to the same document. Check the patched object with the rules you use for a `POST`.
- **Think about `copy`.** Each `copy` of the whole document into itself doubles its size, so 30 short operations can make it a billion times larger.
  Refuse `copy` if your clients don't need it, as the endpoint does. Limiting the number of operations helps only if the limit is small.
- **Limit the request size.** ASP.NET Core accepts 30 MB by default. Use `[RequestSizeLimit]` or Kestrel's `MaxRequestBodySize` to lower that.

## Two people, one document

A client can guard its own change with a `test`. If the value has changed, the whole patch fails with 409, and nothing is saved:

```json
[
    { "op": "test", "path": "/price", "value": 8.99 },
    { "op": "replace", "path": "/price", "value": 7.5 }
]
```

The server still has to save safely. Another request can change the book between the read and the write. The endpoint uses `TryUpdate`, which
saves only if the stored book is still the one it read. With a database, use its row version, or an `ETag` and `If-Match`.
