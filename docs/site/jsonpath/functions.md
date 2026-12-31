---
layout: default
title: Functions
description: "JSONPath filter functions length, count, match, search, and value, and how to register your own."
parent: JsonPath
nav_order: 3
---

# JSONPath Functions

JsonPath expressions support basic method calls.

| Method     | Description                                            | Example                                                
|------------|--------------------------------------------------------|------------------------------------------------
| `length()` | Returns the length of an array or string.              | `$.store.book[?(length(@.title) > 5)]`                
| `count()`  | Returns the count of matching elements.                | `$.store.book[?(count(@.authors[*]) > 1)]`            
| `match()`  | Returns true if a whole string matches a regular expression. | `$.store.book[?(match(@.title,'.*Century.*'))]`   
| `search()` | Returns true if part of a string matches a regular expression. | `$.store.book[?(search(@.title,'Sword'))]`             
| `value()`  | Returns the value of a query that selects one node.    | `$.store.book[?(value(@.price) < 10)]`                

`match()` and `search()` use [I-Regexp](https://www.rfc-editor.org/rfc/rfc9485.html) patterns, which have no anchors: `^` and `$` are ordinary 
characters. `match()` always covers the whole string, so `match(@.title, 'Sword.*')` finds the titles that start with "Sword".

## JSONPath Extensions Functions

You can extend the supported function set by registering your own functions.

**Example:** Implement a `JsonNode` Path Function:

**Step 1:** Create a custom function that returns the path of a `JsonNode`.

```csharp
using System.Reflection;
using System.Text.Json.Nodes;
using Hyperbee.Json.Descriptors.Node;
using Hyperbee.Json.Path.Filters.Parser;
using Hyperbee.Json.Path.Filters.Values;

public class PathNodeFunction() : ExtensionFunction( PathMethod, CompareConstraint.MustCompare )
{
    public const string Name = "path";
    private static readonly MethodInfo PathMethod = GetMethod<PathNodeFunction>( nameof( Path ) );

    private static ScalarValue<string> Path( IValueType argument )
    {
        return argument.TryGetNode<JsonNode>( out var node ) ? node?.GetPath() : null;
    }
}
```

**Step 2:** Register your custom function.

```csharp
using System.Text.Json.Nodes;
using Hyperbee.Json.Descriptors;

JsonTypeDescriptorRegistry.GetDescriptor<JsonNode>().Functions
    .Register( PathNodeFunction.Name, () => new PathNodeFunction() );
```

**Step 3:** Use your custom function in a JSONPath query.

```csharp
using Hyperbee.Json.Extensions;

var results = source.Select( "$..[?path(@) == '$.store.book[2].title']" );
```

