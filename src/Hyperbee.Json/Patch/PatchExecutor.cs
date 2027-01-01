using System.Buffers;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Hyperbee.Json.Core;
using Hyperbee.Json.Pointer;

namespace Hyperbee.Json.Patch;

/// <summary>
/// An operation with its pointers parsed and its value ready to use.
/// </summary>
internal readonly struct PreparedOperation( PatchOperationType type, JsonPointer path, JsonPointer from, object value )
{
    public readonly PatchOperationType Type = type;
    public readonly JsonPointer Path = path;
    public readonly JsonPointer From = from;

    // For a test operation this is the expected JsonNode. It is only read, so every run can share it.
    public readonly object Value = value;
}

internal enum RootMode
{
    /// <summary>The caller receives the new root.</summary>
    Return,

    /// <summary>The caller keeps the original root, so its contents must change in place.</summary>
    InPlace,

    /// <summary>The caller drops the document when the patch fails, so there is nothing to roll back.</summary>
    Discard
}

/// <summary>
/// Applies prepared operations to a <see cref="JsonNode"/>.
/// </summary>
/// <remarks>
/// Each operation checks everything that can fail before it changes the document, so a failed operation
/// leaves no trace of its own. The undo log only has to cover the operations before it.
/// </remarks>
internal static class PatchExecutor
{
    public static bool TryPrepare( List<PatchOperation> operations, out PreparedOperation[] prepared, out JsonPatchError error )
    {
        var count = operations.Count;
        PreparedOperation[] result = count == 0 ? [] : new PreparedOperation[count];

        prepared = null;

        for ( var i = 0; i < count; i++ )
        {
            var operation = operations[i];
            JsonPointer from = null;
            object value = null;

            if ( !TryParse( operation.Path, out var path ) )
            {
                error = new JsonPatchError( JsonPatchErrorKind.InvalidPointer, i, operation, operation.Path );
                return false;
            }

            switch ( operation.Operation )
            {
                case PatchOperationType.Move:
                case PatchOperationType.Copy:
                    if ( !TryParse( operation.From, out from ) )
                    {
                        error = new JsonPatchError( JsonPatchErrorKind.InvalidPointer, i, operation, operation.From );
                        return false;
                    }

                    break;

                case PatchOperationType.Add:
                case PatchOperationType.Replace:
                case PatchOperationType.Test:
                    value = PatchValue.Normalize( operation.Value );

                    if ( value is JsonElement { ValueKind: JsonValueKind.Undefined } )
                    {
                        error = new JsonPatchError( JsonPatchErrorKind.InvalidValue, i, operation, operation.Path );
                        return false;
                    }

                    if ( operation.Operation == PatchOperationType.Test && value is not JsonNode )
                        value = PatchValue.ToNode( value );

                    break;

                case PatchOperationType.Remove:
                    break;

                default:
                    error = new JsonPatchError( JsonPatchErrorKind.InvalidOperation, i, operation, operation.Path );
                    return false;
            }

            result[i] = new PreparedOperation( operation.Operation, path, from, value );
        }

        prepared = result;
        error = default;
        return true;
    }

    // JsonPointer also reads the URI fragment form, '#/a'. An operation holds the plain form only.
    private static bool TryParse( string text, out JsonPointer pointer )
    {
        pointer = null;
        return text is not null && !text.StartsWith( '#' ) && JsonPointer.TryParse( text, out pointer );
    }

    /// <summary>
    /// Applies the operations in order. When one fails, <paramref name="root"/> and its contents are as they were.
    /// </summary>
    public static bool TryExecute( ref JsonNode root, List<PatchOperation> source, PreparedOperation[] operations, RootMode mode, long maxCopySize, out JsonPatchError error, out Exception exception )
    {
        var original = root;
        var budget = new CopyBudget( maxCopySize );
        var log = new UndoLog();
        var completed = false;
        var index = 0;

        error = default;
        exception = null;

        try
        {
            for ( ; index < operations.Length; index++ )
            {
                ref readonly var operation = ref operations[index];

                // The last operation needs no undo, unless the root is no longer the one the caller wants to keep.
                // Its contents are checked after the last operation, and that check can fail too.
                var record = mode != RootMode.Discard &&
                             (index < operations.Length - 1 ||
                              (mode == RootMode.InPlace && (operation.Path.IsRoot || !ReferenceEquals( root, original ))));

                var kind = Execute( ref root, operation, record, ref log, ref budget, out var atFrom );

                if ( kind == JsonPatchErrorKind.None )
                    continue;

                error = CreateError( kind, index, source, atFrom );
                return false;
            }

            if ( mode == RootMode.InPlace && !ReferenceEquals( root, original ) && !TryReplaceContents( original, root ) )
            {
                do
                    index--;
                while ( !operations[index].Path.IsRoot ); // report the operation that set the root

                error = CreateError( JsonPatchErrorKind.RootTypeChanged, index, source, false );
                return false;
            }

            completed = true;
            return true;
        }
        catch ( ArgumentException ex )
        {
            // System.Text.Json reads an object's properties on first access, and throws when a name repeats.
            error = CreateError( JsonPatchErrorKind.DuplicateProperty, index, source, false );
            exception = ex;
            return false;
        }
        finally
        {
            if ( !completed )
            {
                log.Rollback( ref root );
                root = original;
            }

            log.Dispose();
        }
    }

    private static JsonPatchError CreateError( JsonPatchErrorKind kind, int index, List<PatchOperation> source, bool atFrom )
    {
        var operation = source[index];
        return new JsonPatchError( kind, index, operation, atFrom ? operation.From : operation.Path );
    }

    private static JsonPatchErrorKind Execute( ref JsonNode root, in PreparedOperation operation, bool record, ref UndoLog log, ref CopyBudget budget, out bool atFrom )
    {
        JsonPatchErrorKind kind;
        UndoEntry undo;

        atFrom = false;

        switch ( operation.Type )
        {
            case PatchOperationType.Add:
                kind = Insert( ref root, operation.Path, PatchValue.ToNode( operation.Value ), out undo );
                break;

            case PatchOperationType.Remove:
                kind = Remove( ref root, operation.Path, out _, out undo );
                break;

            case PatchOperationType.Replace:
                kind = Replace( ref root, operation.Path, operation.Value, out undo );
                break;

            case PatchOperationType.Copy:
                kind = Find( root, operation.From.Segments, out var source );

                if ( kind == JsonPatchErrorKind.None )
                    kind = budget.Spend( source );

                if ( kind != JsonPatchErrorKind.None )
                {
                    atFrom = true;
                    return kind;
                }

                kind = Insert( ref root, operation.Path, source?.DeepClone(), out undo );
                break;

            case PatchOperationType.Move:
                return Move( ref root, operation, record, ref log, out atFrom );

            case PatchOperationType.Test:
                kind = Find( root, operation.Path.Segments, out var target );

                if ( kind != JsonPatchErrorKind.None )
                    return kind;

                return JsonNodeEquality.DeepEquals( target, (JsonNode) operation.Value )
                    ? JsonPatchErrorKind.None
                    : JsonPatchErrorKind.TestFailed;

            default:
                return JsonPatchErrorKind.InvalidOperation;
        }

        if ( record && kind == JsonPatchErrorKind.None )
            log.Push( undo );

        return kind;
    }

    private static JsonPatchErrorKind Move( ref JsonNode root, in PreparedOperation operation, bool record, ref UndoLog log, out bool atFrom )
    {
        var path = operation.Path;
        var from = operation.From;

        atFrom = false;

        if ( path.StartsWith( from ) )
        {
            if ( from.Segments.Length != path.Segments.Length )
                return JsonPatchErrorKind.MoveIntoChild;

            atFrom = true;
            return Find( root, from.Segments, out _ ); // moving a value to where it already is has no effect
        }

        // RFC 6902 defines a move as a remove followed by an add, so 'path' is read after the value is gone.

        var kind = Remove( ref root, from, out var value, out var undoRemove );

        if ( kind != JsonPatchErrorKind.None )
        {
            atFrom = true;
            return kind;
        }

        var moved = false;

        try
        {
            kind = Insert( ref root, path, value, out var undoInsert );

            if ( kind != JsonPatchErrorKind.None )
                return kind;

            moved = true;

            if ( record )
            {
                log.Push( undoRemove );
                log.Push( undoInsert );
            }

            return kind;
        }
        finally
        {
            if ( !moved )
                undoRemove.Revert( ref root );
        }
    }

    private static JsonPatchErrorKind Insert( ref JsonNode root, JsonPointer pointer, JsonNode value, out UndoEntry undo )
    {
        undo = default;

        if ( pointer.IsRoot )
        {
            undo = UndoEntry.Root( root );
            root = value;
            return JsonPatchErrorKind.None;
        }

        var segments = pointer.Segments;
        var kind = Find( root, segments[..^1], out var parent );

        if ( kind != JsonPatchErrorKind.None )
            return kind;

        var token = segments[^1];

        switch ( parent )
        {
            case JsonObject jsonObject:
                if ( jsonObject.TryGetPropertyValue( token, out var existing ) )
                {
                    undo = UndoEntry.SetProperty( jsonObject, token, existing );
                    jsonObject[token] = value;
                }
                else
                {
                    undo = UndoEntry.RemoveProperty( jsonObject, token );
                    jsonObject.Add( token, value );
                }

                return JsonPatchErrorKind.None;

            case JsonArray jsonArray:
                int index;

                if ( token == "-" )
                    index = jsonArray.Count;
                else if ( !JsonPointer.TryParseIndex( token, out index ) )
                    return JsonPatchErrorKind.InvalidIndex;
                else if ( index > jsonArray.Count )
                    return JsonPatchErrorKind.IndexOutOfRange;

                undo = UndoEntry.RemoveItem( jsonArray, index );
                jsonArray.Insert( index, value );
                return JsonPatchErrorKind.None;

            default:
                return JsonPatchErrorKind.LocationNotFound;
        }
    }

    private static JsonPatchErrorKind Remove( ref JsonNode root, JsonPointer pointer, out JsonNode value, out UndoEntry undo )
    {
        value = null;
        undo = default;

        if ( pointer.IsRoot )
        {
            undo = UndoEntry.Root( root );
            value = root;
            root = null;
            return JsonPatchErrorKind.None;
        }

        var segments = pointer.Segments;
        var kind = Find( root, segments[..^1], out var parent );

        if ( kind != JsonPatchErrorKind.None )
            return kind;

        var token = segments[^1];

        switch ( parent )
        {
            case JsonObject jsonObject:
                if ( !jsonObject.TryGetPropertyValue( token, out value ) )
                    return JsonPatchErrorKind.LocationNotFound;

                undo = UndoEntry.InsertProperty( jsonObject, token, value );
                jsonObject.Remove( token );
                return JsonPatchErrorKind.None;

            case JsonArray jsonArray:
                kind = FindIndex( jsonArray, token, out var index );

                if ( kind != JsonPatchErrorKind.None )
                    return kind;

                value = jsonArray[index];
                undo = UndoEntry.InsertItem( jsonArray, index, value );
                jsonArray.RemoveAt( index );
                return JsonPatchErrorKind.None;

            default:
                return JsonPatchErrorKind.LocationNotFound;
        }
    }

    private static JsonPatchErrorKind Replace( ref JsonNode root, JsonPointer pointer, object value, out UndoEntry undo )
    {
        undo = default;

        if ( pointer.IsRoot )
        {
            undo = UndoEntry.Root( root );
            root = PatchValue.ToNode( value );
            return JsonPatchErrorKind.None;
        }

        var segments = pointer.Segments;
        var kind = Find( root, segments[..^1], out var parent );

        if ( kind != JsonPatchErrorKind.None )
            return kind;

        var token = segments[^1];

        switch ( parent )
        {
            case JsonObject jsonObject:
                if ( !jsonObject.TryGetPropertyValue( token, out var property ) )
                    return JsonPatchErrorKind.LocationNotFound;

                undo = UndoEntry.SetProperty( jsonObject, token, property );
                jsonObject[token] = PatchValue.ToNode( value );
                return JsonPatchErrorKind.None;

            case JsonArray jsonArray:
                kind = FindIndex( jsonArray, token, out var index );

                if ( kind != JsonPatchErrorKind.None )
                    return kind;

                undo = UndoEntry.SetItem( jsonArray, index, jsonArray[index] );
                jsonArray[index] = PatchValue.ToNode( value );
                return JsonPatchErrorKind.None;

            default:
                return JsonPatchErrorKind.LocationNotFound;
        }
    }

    // A null node is a JSON null that exists, so success is separate from the node.
    private static JsonPatchErrorKind Find( JsonNode root, ReadOnlySpan<string> segments, out JsonNode node )
    {
        node = root;

        foreach ( var segment in segments )
        {
            switch ( node )
            {
                case JsonObject jsonObject:
                    if ( !jsonObject.TryGetPropertyValue( segment, out node ) )
                        return JsonPatchErrorKind.LocationNotFound;

                    break;

                case JsonArray jsonArray:
                    var kind = FindIndex( jsonArray, segment, out var index );

                    if ( kind != JsonPatchErrorKind.None )
                        return kind;

                    node = jsonArray[index];
                    break;

                default:
                    return JsonPatchErrorKind.LocationNotFound;
            }
        }

        return JsonPatchErrorKind.None;
    }

    private static JsonPatchErrorKind FindIndex( JsonArray array, string token, out int index )
    {
        if ( !JsonPointer.TryParseIndex( token, out index ) )
            return token == "-" ? JsonPatchErrorKind.IndexOutOfRange : JsonPatchErrorKind.InvalidIndex; // '-' is past the end

        return index < array.Count ? JsonPatchErrorKind.None : JsonPatchErrorKind.IndexOutOfRange;
    }

    private static bool TryReplaceContents( JsonNode target, JsonNode source )
    {
        switch ( target )
        {
            case JsonObject targetObject when source is JsonObject sourceObject:
                {
                    var properties = sourceObject.ToArray();

                    sourceObject.Clear(); // a node can have only one parent
                    targetObject.Clear();

                    foreach ( var (name, value) in properties )
                        targetObject[name] = value;

                    return true;
                }

            case JsonArray targetArray when source is JsonArray sourceArray:
                {
                    var items = sourceArray.ToArray();

                    sourceArray.Clear();
                    targetArray.Clear();

                    foreach ( var item in items )
                        targetArray.Add( item );

                    return true;
                }

            default:
                return false;
        }
    }

    private enum UndoKind : byte
    {
        Root,
        SetProperty,
        InsertProperty,
        RemoveProperty,
        SetItem,
        InsertItem,
        RemoveItem
    }

    // Entries hold the container itself, not a path. They are reverted in reverse order, so the container
    // is always in the state it was in when the entry was made.
    [StructLayout( LayoutKind.Auto )]
    private readonly struct UndoEntry
    {
        private readonly UndoKind _kind;
        private readonly int _index;
        private readonly JsonNode _container;
        private readonly string _name;
        private readonly JsonNode _value;

        private UndoEntry( UndoKind kind, JsonNode container, string name, int index, JsonNode value )
        {
            _kind = kind;
            _container = container;
            _name = name;
            _index = index;
            _value = value;
        }

        public static UndoEntry Root( JsonNode value ) => new( UndoKind.Root, null, null, 0, value );
        public static UndoEntry SetProperty( JsonObject container, string name, JsonNode value ) => new( UndoKind.SetProperty, container, name, 0, value );
        public static UndoEntry InsertProperty( JsonObject container, string name, JsonNode value ) => new( UndoKind.InsertProperty, container, name, IndexOf( container, name ), value );
        public static UndoEntry RemoveProperty( JsonObject container, string name ) => new( UndoKind.RemoveProperty, container, name, 0, null );
        public static UndoEntry SetItem( JsonArray container, int index, JsonNode value ) => new( UndoKind.SetItem, container, null, index, value );
        public static UndoEntry InsertItem( JsonArray container, int index, JsonNode value ) => new( UndoKind.InsertItem, container, null, index, value );
        public static UndoEntry RemoveItem( JsonArray container, int index ) => new( UndoKind.RemoveItem, container, null, index, null );

        public void Revert( ref JsonNode root )
        {
            switch ( _kind )
            {
                case UndoKind.Root:
                    root = _value;
                    break;
                case UndoKind.SetProperty:
                    ((JsonObject) _container)[_name] = _value;
                    break;
                case UndoKind.InsertProperty:
                    InsertAt( (JsonObject) _container, _index, _name, _value );
                    break;
                case UndoKind.RemoveProperty:
                    ((JsonObject) _container).Remove( _name );
                    break;
                case UndoKind.SetItem:
                    ((JsonArray) _container)[_index] = _value;
                    break;
                case UndoKind.InsertItem:
                    ((JsonArray) _container).Insert( _index, _value );
                    break;
                case UndoKind.RemoveItem:
                    ((JsonArray) _container).RemoveAt( _index );
                    break;
            }
        }

#if NETSTANDARD
        private static int IndexOf( JsonObject container, string name )
        {
            var ignoreCase = container.Options?.PropertyNameCaseInsensitive ?? false;
            var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            var index = 0;

            foreach ( var property in container )
            {
                if ( string.Equals( property.Key, name, comparison ) )
                    return index;

                index++;
            }

            return index;
        }

        private static void InsertAt( JsonObject container, int index, string name, JsonNode value )
        {
            // System.Text.Json 8 can only append, so take off the properties that follow and put them back.
            var following = container.Skip( index ).ToArray();

            foreach ( var property in following )
                container.Remove( property.Key );

            container.Add( name, value );

            foreach ( var property in following )
                container.Add( property.Key, property.Value );
        }
#else
        private static int IndexOf( JsonObject container, string name ) => container.IndexOf( name );

        private static void InsertAt( JsonObject container, int index, string name, JsonNode value ) => container.Insert( index, name, value );
#endif
    }

    private struct UndoLog
    {
        private UndoEntry[] _entries;
        private int _count;

        public void Push( in UndoEntry entry )
        {
            if ( _entries is null )
                _entries = ArrayPool<UndoEntry>.Shared.Rent( 16 );
            else if ( _count == _entries.Length )
                Grow();

            _entries[_count++] = entry;
        }

        public void Rollback( ref JsonNode root )
        {
            while ( _count > 0 )
            {
                var entry = _entries[--_count];
                _entries[_count] = default;
                entry.Revert( ref root );
            }
        }

        public void Dispose()
        {
            if ( _entries is null )
                return;

            Array.Clear( _entries, 0, _count ); // do not let the pool keep the document alive
            ArrayPool<UndoEntry>.Shared.Return( _entries );
            _entries = null;
        }

        private void Grow()
        {
            var entries = ArrayPool<UndoEntry>.Shared.Rent( _entries.Length * 2 );
            Array.Copy( _entries, entries, _count );
            Array.Clear( _entries, 0, _count );
            ArrayPool<UndoEntry>.Shared.Return( _entries );
            _entries = entries;
        }
    }
}
