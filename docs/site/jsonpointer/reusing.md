---
layout: default
title: Reusing Pointers
description: "Parse a JSON Pointer once in C#, then evaluate, build, compare, and format it."
parent: JsonPointer
nav_order: 2
---

# Reusing Pointers

`JsonPointer` is a parsed pointer. It never changes after it is created, so you can keep it in a static field and share it between threads.

```csharp
using System.Text.Json;
using Hyperbee.Json.Pointer;

var pointer = JsonPointer.Parse( "/user/name" );

foreach ( var json in new[] { """{ "user": { "name": "Ann" } }""", """{ "user": { "name": "Ben" } }""" } )
{
    using var document = JsonDocument.Parse( json );

    if ( pointer.TryGetValue( document.RootElement, out var name ) )
        Console.WriteLine( name.GetString() );
}
// Output: Ann
// Output: Ben
```

`TryGetValue` takes a `JsonElement` or a `JsonNode`. It allocates nothing.

## Parsing

`Parse` throws a `FormatException` when the text is not a valid pointer. Use `TryParse` for text that comes from a user or a request.

```csharp
using Hyperbee.Json.Pointer;

Console.WriteLine( JsonPointer.TryParse( "/user/name", out _ ) );
Console.WriteLine( JsonPointer.TryParse( "user.name", out _ ) );
// Output: True
// Output: False
```

## Building

`Append` adds a property name or an array index. Give names as they are in the document, because the escapes are added for you.

```csharp
using Hyperbee.Json.Pointer;

var pointer = JsonPointer.Root.Append( "paths" ).Append( "/users/{id}" ).Append( "get" );

Console.WriteLine( pointer );
// Output: /paths/~1users~1{id}/get
```

`Combine` adds all the segments of another pointer, and `Parent` removes the last one.

```csharp
using Hyperbee.Json.Pointer;

var book = JsonPointer.Parse( "/store/book/0" );
var title = book.Combine( JsonPointer.Parse( "/title" ) );

Console.WriteLine( title );
Console.WriteLine( title.Parent );
Console.WriteLine( title.StartsWith( book ) );
// Output: /store/book/0/title
// Output: /store/book/0
// Output: True
```

The `Parent` of the root is null.

## Members

| Member                         | Description
|:-------------------------------|:-----------
| `Parse`, `TryParse`            | Reads a pointer, or its [URI fragment](syntax.html#uri-fragments) form
| `Root`                         | The pointer of the whole document
| `TryGetValue`                  | Finds the value in a `JsonElement` or a `JsonNode`
| `Segments`                     | The names and indexes, without their escapes
| `IsRoot`                       | True for the pointer of the whole document
| `Parent`                       | The pointer without its last segment
| `Append`                       | Adds a name or an index
| `Combine`                      | Adds another pointer
| `StartsWith`                   | True when the pointer is at or inside another location
| `ToString`, `ToFragment`       | The pointer as text, or as a URI fragment
| `==`, `Equals`, `GetHashCode`  | Compares the segments, so pointers can be keys in a dictionary
| `TryParseIndex`                | Reads a segment as an array index
