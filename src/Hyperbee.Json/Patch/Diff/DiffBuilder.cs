using System.Globalization;
using System.Runtime.CompilerServices;
using Hyperbee.Json.Descriptors;

namespace Hyperbee.Json.Patch.Diff;

/// <summary>
/// Builds the operations that turn one document into another.
/// </summary>
/// <remarks>
/// <para>
/// The operations are in the order to apply them. The differ adds the operations of a container before it goes into
/// the children of that container, so the path of a child is always its path in the target.
/// </para>
/// <para>
/// Each thread keeps a builder, with its working memory, for the next diff. What is left to allocate is the result: the
/// array, the paths, and the values of a node type that is a struct. A path is only written when an operation needs it.
/// </para>
/// </remarks>
internal sealed partial class DiffBuilder<TNode, TProperty, TReader>
    where TReader : struct, IDiffReader<TNode, TProperty>
{
    // above this many comparisons of names, look the names up in a dictionary
    private const int MaxNameComparisons = 1024;

    // in _matches, for an item that was compared and is equal. No array has this many items in practice.
    private const int IsEqual = 1 << 30;

    [ThreadStatic]
    private static DiffBuilder<TNode, TProperty, TReader> _idle;

    private TReader _reader;

    private PooledBuffer<PatchOperation> _operations;
    private PooledBuffer<TNode> _items;
    private PooledBuffer<TProperty> _properties;
    private PooledBuffer<int> _matches;
    private PooledBuffer<ItemDigest> _digests;
    private PooledBuffer<ChildDigest> _children;

    // the path to the current node, and how much of it is in _path
    private PooledBuffer<PathSegment> _segments;
    private PooledBuffer<char> _path;
    private int _writtenSegments;

    private struct PathSegment( int key )
    {
        public readonly int Key = key; // the index of a property in _properties, or the complement of an array index
        public int End; // where the segment ends in _path
    }

    public static PatchOperation[] Diff( TReader reader, TNode source, TNode target )
    {
        var builder = _idle ?? new DiffBuilder<TNode, TProperty, TReader>();

        _idle = null; // a registered node type could start another diff while this one runs
        builder._reader = reader;

        try
        {
            builder.DiffNode( source, target );

            return builder._operations.Count == 0
                ? []
                : builder._operations.AsSpan( 0, builder._operations.Count ).ToArray();
        }
        finally
        {
            builder.Reset();
            _idle = builder;
        }
    }

    private void Reset()
    {
        _reader = default;
        _operations.Reset();
        _items.Reset();
        _properties.Reset();
        _matches.Reset();
        _segments.Reset();
        _path.Reset();
        _digests.Reset();
        _children.Reset();
        _writtenSegments = 0;
    }

    private void DiffNode( TNode source, TNode target )
    {
        var kind = _reader.GetKind( source );

        if ( kind != _reader.GetKind( target ) )
        {
            AddOperation( PatchOperationType.Replace, target );
            return;
        }

        switch ( kind )
        {
            case NodeKind.Object:
                DiffObject( source, target );
                break;

            case NodeKind.Array:
                DiffArray( source, target );
                break;

            default:
                if ( !_reader.DeepEquals( source, target ) )
                    AddOperation( PatchOperationType.Replace, target );
                break;
        }
    }

    // objects

    private void DiffObject( TNode source, TNode target )
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var sourceIndex = _properties.Count;
        _reader.AddProperties( source, ref _properties );

        var targetIndex = _properties.Count;
        _reader.AddProperties( target, ref _properties );

        var (start, sourceEnd, targetEnd) = (sourceIndex, targetIndex, _properties.Count);

        // most objects have the same names in the same order, at least at the start

        while ( sourceIndex < sourceEnd && targetIndex < targetEnd && _reader.NameEquals( _properties[sourceIndex], _properties[targetIndex] ) )
            DiffProperty( sourceIndex++, targetIndex++ );

        if ( sourceIndex < sourceEnd || targetIndex < targetEnd )
            DiffProperties( sourceIndex, sourceEnd, targetIndex, targetEnd );

        _properties.Truncate( start );
    }

    private void DiffProperties( int sourceIndex, int sourceEnd, int targetStart, int targetEnd )
    {
        var targetCount = targetEnd - targetStart;
        var found = _matches.Count; // whether each target property is also in the source
        _matches.AddSpan( targetCount ).Clear();

        var names = (long) (sourceEnd - sourceIndex) * targetCount > MaxNameComparisons
            ? GetNames( targetStart, targetEnd )
            : null;

        var next = 0; // the names are likely to have the same order, so start after the last one that was found

        for ( ; sourceIndex < sourceEnd; sourceIndex++ )
        {
            var match = -1;

            if ( names != null )
            {
                if ( names.TryGetValue( _reader.GetName( _properties[sourceIndex] ), out var index ) )
                    match = index;
            }
            else
            {
                for ( var count = 0; count < targetCount; count++ )
                {
                    var index = next + count;

                    if ( index >= targetCount )
                        index -= targetCount;

                    if ( !_reader.NameEquals( _properties[sourceIndex], _properties[targetStart + index] ) )
                        continue;

                    match = index;
                    next = index + 1 == targetCount ? 0 : index + 1;
                    break;
                }
            }

            if ( match >= 0 )
            {
                _matches[found + match] = 1;
                DiffProperty( sourceIndex, targetStart + match );
            }
            else
            {
                Push( sourceIndex );
                AddOperation( PatchOperationType.Remove, default, hasValue: false );
                Pop();
            }
        }

        for ( var index = 0; index < targetCount; index++ )
        {
            if ( _matches[found + index] != 0 )
                continue;

            Push( targetStart + index );
            AddOperation( PatchOperationType.Add, _reader.GetValue( _properties[targetStart + index] ) );
            Pop();
        }

        _matches.Truncate( found );
    }

    private Dictionary<string, int> GetNames( int start, int end )
    {
        var names = new Dictionary<string, int>( end - start );

        for ( var index = start; index < end; index++ )
            names[_reader.GetName( _properties[index] )] = index - start;

        return names;
    }

    private void DiffProperty( int sourceIndex, int targetIndex )
    {
        Push( sourceIndex );
        DiffNode( _reader.GetValue( _properties[sourceIndex] ), _reader.GetValue( _properties[targetIndex] ) );
        Pop();
    }

    // arrays

    private void DiffArray( TNode source, TNode target )
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var sourceStart = _items.Count;
        _reader.AddItems( source, ref _items );

        var targetStart = _items.Count;
        _reader.AddItems( target, ref _items );

        var sourceCount = targetStart - sourceStart;
        var targetCount = _items.Count - targetStart;

        // most edits leave the start and the end of an array as they were

        var prefix = 0;
        var shorter = Math.Min( sourceCount, targetCount );

        while ( prefix < shorter && _reader.DeepEquals( _items[sourceStart + prefix], _items[targetStart + prefix] ) )
            prefix++;

        var suffix = 0;
        shorter -= prefix;

        while ( suffix < shorter && _reader.DeepEquals( _items[targetStart - 1 - suffix], _items[targetStart + targetCount - 1 - suffix] ) )
            suffix++;

        sourceCount -= prefix + suffix;
        targetCount -= prefix + suffix;

        if ( sourceCount > 0 || targetCount > 0 )
            DiffItems( sourceStart + prefix, sourceCount, targetStart + prefix, targetCount, prefix );

        _items.Truncate( sourceStart );
    }

    private void DiffItems( int sourceStart, int sourceCount, int targetStart, int targetCount, int offset )
    {
        // _matches has the target index for each source item, or -1 when the item is removed. The indexes only go
        // up, so a target item that has no source item is added. IsEqual marks the items that need no other look.

        var (matches, digests, children) = (_matches.Count, _digests.Count, _children.Count);
        _matches.AddSpan( sourceCount ).Fill( -1 );

        var alignment = MatchItems( sourceStart, sourceCount, targetStart, targetCount, matches );

        // Add and remove items. The items before the current one are already the items of the target, and the items
        // after it are still the items of the source.

        var (sourceIndex, targetIndex) = (0, 0);

        while ( sourceIndex < sourceCount || targetIndex < targetCount )
        {
            if ( sourceIndex < sourceCount && _matches[matches + sourceIndex] < 0 )
            {
                var count = 1;

                while ( sourceIndex + count < sourceCount && _matches[matches + sourceIndex + count] < 0 )
                    count++;

                sourceIndex += count;

                // remove the last one first, so that no path depends on the one before it

                while ( count-- > 0 )
                    AddItemOperation( PatchOperationType.Remove, offset + targetIndex + count, default, hasValue: false );

                continue;
            }

            var next = sourceIndex < sourceCount ? _matches[matches + sourceIndex] & ~IsEqual : targetCount;

            for ( ; targetIndex < next; targetIndex++ )
                AddItemOperation( PatchOperationType.Add, offset + targetIndex, _items[targetStart + targetIndex], hasValue: true );

            if ( sourceIndex < sourceCount )
            {
                sourceIndex++;
                targetIndex++;
            }
        }

        // change the items that are in both

        for ( sourceIndex = 0; sourceIndex < sourceCount; sourceIndex++ )
        {
            targetIndex = _matches[matches + sourceIndex];

            if ( targetIndex < 0 || (targetIndex & IsEqual) != 0 )
                continue; // removed, or equal

            var source = _items[sourceStart + sourceIndex];
            var target = _items[targetStart + targetIndex];

            // an item that was matched without a digest is one of a pair that is equal, or that needs digests now

            var hasDigests = alignment.Contains( sourceIndex, targetIndex );
            var (sourceDigest, targetDigest) = (alignment.Source + sourceIndex, alignment.Target + targetIndex);

            if ( (!hasDigests || _digests[sourceDigest].Hash == _digests[targetDigest].Hash) && _reader.DeepEquals( source, target ) )
                continue;

            Push( ~(offset + targetIndex) );

            if ( hasDigests )
                DiffItem( source, target, sourceDigest, targetDigest );
            else
                DiffItem( source, target );

            Pop();
        }

        _matches.Truncate( matches );
        _digests.Truncate( digests );
        _children.Truncate( children );
    }

    private void DiffItem( TNode source, TNode target )
    {
        if ( _reader.GetKind( source ) == NodeKind.Value )
        {
            AddOperation( PatchOperationType.Replace, target );
            return;
        }

        var (digests, children) = (_digests.Count, _children.Count);

        AddDigest( source );
        AddDigest( target );
        OrderChildren( digests );
        DiffItem( source, target, digests, digests + 1 );

        _digests.Truncate( digests );
        _children.Truncate( children );
    }

    private void DiffItem( TNode source, TNode target, int sourceDigest, int targetDigest )
    {
        // two items that have little in common are smaller as one replace

        GetChangeCost( sourceDigest, targetDigest, out var replace );

        if ( replace )
            AddOperation( PatchOperationType.Replace, target );
        else
            DiffNode( source, target );
    }

    // operations

    private void AddItemOperation( PatchOperationType operation, int index, TNode value, bool hasValue )
    {
        Push( ~index );
        AddOperation( operation, value, hasValue );
        Pop();
    }

    private void AddOperation( PatchOperationType operation, TNode value, bool hasValue = true ) =>
        _operations.Add( new PatchOperation( operation, GetPath(), null, hasValue ? _reader.GetObject( value ) : null ) );

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private void Push( int key ) => _segments.Add( new PathSegment( key ) );

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private void Pop()
    {
        var count = _segments.Count - 1;
        _segments.Truncate( count );

        if ( _writtenSegments <= count )
            return;

        _writtenSegments = count;
        _path.Truncate( count == 0 ? 0 : _segments[count - 1].End );
    }

    private string GetPath()
    {
        for ( ; _writtenSegments < _segments.Count; _writtenSegments++ )
        {
            ref var segment = ref _segments[_writtenSegments];

            _path.Add( '/' );

            if ( segment.Key < 0 )
                AppendIndex( ~segment.Key );
            else
                AppendName( segment.Key );

            segment.End = _path.Count;
        }

        return _path.Count == 0 ? string.Empty : new string( _path.Array, 0, _path.Count );
    }

    private void AppendIndex( int index )
    {
        const int maxDigits = 10;

        var start = _path.Count;
        index.TryFormat( _path.AddSpan( maxDigits ), out var length, default, CultureInfo.InvariantCulture );
        _path.Truncate( start + length );
    }

    private void AppendName( int property )
    {
        var start = _path.Count;
        _reader.AppendName( _properties[property], ref _path );

        // RFC 6901: '~' is written as "~0", and '/' as "~1"

        var escapes = 0;

        foreach ( var value in _path.AsSpan( start, _path.Count - start ) )
        {
            if ( value is '~' or '/' )
                escapes++;
        }

        if ( escapes == 0 )
            return;

        var read = _path.Count - 1;
        _path.AddSpan( escapes );

        for ( var write = _path.Count - 1; write > read; read-- )
        {
            var value = _path[read];

            if ( value is '~' or '/' )
            {
                _path[write--] = value == '~' ? '0' : '1';
                value = '~';
            }

            _path[write--] = value;
        }
    }
}
