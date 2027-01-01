using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Hyperbee.Json.Dynamic;

/// <summary>
/// Wraps JSON, so that its values can be reached through <see langword="dynamic"/>.
/// </summary>
#if !NETSTANDARD
[RequiresDynamicCode( DynamicCode.Message )]
[RequiresUnreferencedCode( DynamicCode.Message )]
#endif
public static class JsonDynamicHelper
{
    /// <summary>
    /// Wraps a node. Values can be read, changed and added.
    /// </summary>
    /// <param name="value">The JSON to wrap.</param>
    public static dynamic ConvertToDynamic( JsonNode value ) => new DynamicJsonNode( ref value );

    /// <summary>
    /// Wraps an element, for reading.
    /// </summary>
    /// <param name="value">The JSON to wrap.</param>
    public static dynamic ConvertToDynamic( JsonElement value ) => new DynamicJsonElement( ref value );

    /// <summary>
    /// Wraps the root of a document, for reading.
    /// </summary>
    /// <param name="value">The JSON to wrap.</param>
    public static dynamic ConvertToDynamic( JsonDocument value ) => ConvertToDynamic( value.RootElement );
}

internal static class DynamicCode
{
    public const string Message = "C# dynamic needs code that is generated at run time.";
}
