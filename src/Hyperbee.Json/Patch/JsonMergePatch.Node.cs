using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Core;

namespace Hyperbee.Json.Patch;

public static partial class JsonMergePatch
{
    // Apply

    private static JsonNode ApplyNode( JsonNode target, JsonNode patch )
    {
        if ( patch is not JsonObject patchObject )
            return patch?.DeepClone();

        // A patch can be a part of the document it is applied to. Copy it, so that it does not change while it is read.
        if ( target != null && ReferenceEquals( target.Root, patch.Root ) )
            patchObject = (JsonObject) patch.DeepClone();

        var targetObject = target as JsonObject ?? new JsonObject( target?.Options );
        MergeInto( targetObject, patchObject );

        return targetObject;
    }

    private static JsonNode ApplyNode( JsonNode target, JsonElement patch )
    {
        // The new nodes keep a reference to the element. Clone copies nothing unless the document can be disposed.
        patch = patch.Clone();

        if ( patch.ValueKind != JsonValueKind.Object )
            return ToNode( patch, target?.Options );

        var targetObject = target as JsonObject ?? new JsonObject( target?.Options );
        MergeInto( targetObject, patch );

        return targetObject;
    }

    private static void MergeInto( JsonObject target, JsonObject patch )
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

#if NETSTANDARD
        foreach ( var (name, change) in patch )
        {
#else
        // Reading by index avoids the enumerator, which JsonObject allocates
        for ( var i = 0; i < patch.Count; i++ )
        {
            var (name, change) = patch.GetAt( i );
#endif
            switch ( change )
            {
                case null:
                    target.Remove( name );
                    break;

                case JsonObject changeObject:
                    if ( target.TryGetPropertyValue( name, out var value ) && value is JsonObject valueObject )
                    {
                        MergeInto( valueObject, changeObject );
                        break;
                    }

                    var added = new JsonObject( target.Options );
                    MergeInto( added, changeObject );
                    target[name] = added;
                    break;

                default:
                    target[name] = change.DeepClone();
                    break;
            }
        }
    }

    private static void MergeInto( JsonObject target, JsonElement patch )
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var patchProperties = new PropertyFinder( patch, default );

        foreach ( var property in patch.EnumerateObject() )
        {
            if ( !patchProperties.IsLast( property ) )
                continue;

            var name = property.Name;
            var change = property.Value;

            switch ( change.ValueKind )
            {
                case JsonValueKind.Null:
                    target.Remove( name );
                    break;

                case JsonValueKind.Object:
                    if ( target.TryGetPropertyValue( name, out var value ) && value is JsonObject valueObject )
                    {
                        MergeInto( valueObject, change );
                        break;
                    }

                    var added = new JsonObject( target.Options );
                    MergeInto( added, change );
                    target[name] = added;
                    break;

                default:
                    target[name] = ToNode( change, target.Options );
                    break;
            }
        }

        patchProperties.Dispose();
    }

    private static JsonNode ToNode( JsonElement element, JsonNodeOptions? options )
    {
        return element.ValueKind switch
        {
            JsonValueKind.Object => JsonObject.Create( element, options ),
            JsonValueKind.Array => JsonArray.Create( element, options ),
            _ => JsonValue.Create( element, options )
        };
    }

    // Create

    private static bool CreateNode( JsonNode source, JsonNode target, NullMode nulls, out JsonNode patch )
    {
        patch = null;

        if ( target is not JsonObject targetObject )
        {
            patch = target?.DeepClone();
            return true;
        }

        string path = null;
        JsonObject changes;

        var created = source is JsonObject sourceObject
            ? TryGetChanges( sourceObject, targetObject, nulls, out changes, ref path )
            : TryCopy( targetObject, nulls, out changes, ref path );

        if ( !created )
            return nulls == NullMode.Throw ? throw NullNotSupported( path ) : false;

        patch = changes ?? new JsonObject( targetObject.Options );
        return true;
    }

    // Gets the changes between two objects, or null when there are none. On failure, every level adds its name to the path.
    private static bool TryGetChanges( JsonObject source, JsonObject target, NullMode nulls, out JsonObject changes, ref string path )
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        changes = null;

#if NETSTANDARD
        foreach ( var (name, value) in target )
        {
#else
        for ( var i = 0; i < target.Count; i++ )
        {
            var (name, value) = target.GetAt( i );
#endif
            var exists = source.TryGetPropertyValue( name, out var sourceValue );

            JsonNode change;

            switch ( value )
            {
                case null when exists && sourceValue is null:
                    continue;

                case null when nulls != NullMode.Omit:
                    path = ToSegment( name );
                    return false;

                case null when !exists:
                    continue;

                case null:
                    change = null;
                    break;

                case JsonObject valueObject:
                    JsonObject valueChanges;

                    var created = sourceValue is JsonObject sourceObject
                        ? TryGetChanges( sourceObject, valueObject, nulls, out valueChanges, ref path )
                        : TryCopy( valueObject, nulls, out valueChanges, ref path );

                    if ( !created )
                    {
                        path = ToSegment( name ) + path;
                        return false;
                    }

                    if ( valueChanges is null )
                        continue;

                    change = valueChanges;
                    break;

                default:
                    if ( JsonNodeEquality.DeepEquals( sourceValue, value ) )
                        continue;

                    change = value.DeepClone();
                    break;
            }

            (changes ??= new JsonObject( target.Options )).Add( name, change );
        }

#if NETSTANDARD
        foreach ( var (name, _) in source )
        {
#else
        for ( var i = 0; i < source.Count; i++ )
        {
            var name = source.GetAt( i ).Key;
#endif
            if ( !target.ContainsKey( name ) )
                (changes ??= new JsonObject( target.Options )).Add( name, null );
        }

        return true;
    }

    // Copies an object that is new in the target. Null properties can't be copied.
    private static bool TryCopy( JsonObject value, NullMode nulls, out JsonObject copy, ref string path )
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        copy = new JsonObject( value.Options );

#if NETSTANDARD
        foreach ( var (name, child) in value )
        {
#else
        for ( var i = 0; i < value.Count; i++ )
        {
            var (name, child) = value.GetAt( i );
#endif
            switch ( child )
            {
                case null when nulls == NullMode.Omit:
                    break;

                case null:
                    path = ToSegment( name );
                    return false;

                case JsonObject childObject:
                    if ( !TryCopy( childObject, nulls, out var childCopy, ref path ) )
                    {
                        path = ToSegment( name ) + path;
                        return false;
                    }

                    copy.Add( name, childCopy );
                    break;

                default:
                    copy.Add( name, child.DeepClone() );
                    break;
            }
        }

        return true;
    }
}
