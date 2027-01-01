using System.Buffers;
using System.Runtime.CompilerServices;
using Hyperbee.Json.Descriptors;
#if !NETSTANDARD
using System.Numerics;
#endif

namespace Hyperbee.Json.Patch.Diff;

// Chooses which items of two arrays belong together.
//
// The choice only affects the size of the patch. Any choice gives a correct one, because DiffItems compares the
// items that are matched, and it adds and removes the rest.
//
// 1. Single edits between items that are equal are found by looking one item ahead.
// 2. Two ranges that are not too large are aligned with an edit distance. For values it counts the operations. For
//    objects and arrays the cost of an edit is about the number of characters that it adds to the patch.
// 3. Larger ranges are first split at items that are equal, and that occur once in each range.
// 4. What is still too large is split at items that share a property value that occurs once in each range. That is
//    often an identifier, so a record is found when its other values have changed.
// 5. What is still too large is aligned with the edit distance, one window at a time.

internal sealed partial class DiffBuilder<TNode, TProperty, TReader>
{
    private const int OperationCost = 32; // the characters of an operation and its path, without the value
    private const int MaxWork = 1 << 15; // steps for one edit distance table, which also limits its memory

    private readonly record struct ItemDigest( ulong Hash, int Size, NodeKind Kind, int ChildStart, int ChildCount )
    {
        /// <summary>
        /// A bit for each child, which depends on its name and value. A bit that another item doesn't have is a child
        /// that is not in that item.
        /// </summary>
        public ulong ChildBits { get; init; }

        /// <summary>
        /// The lowest cost of a child that is not in the other item.
        /// </summary>
        public int MinChildCost { get; init; }

        /// <summary>
        /// Whether the item has so many children that no source item has, that it always is smaller to replace.
        /// </summary>
        public bool IsNew { get; init; }
    }

    private readonly record struct ChildDigest( ulong Name, ulong Hash, int Size, bool IsContainer );

    /// <summary>
    /// The items that have digests, and where the digests and the matches of item zero are.
    /// </summary>
    private readonly struct Alignment
    {
        public int Source { get; init; }
        public int Target { get; init; }
        public int Matches { get; init; }

        public int SourceStart { get; init; }
        public int SourceEnd { get; init; }
        public int TargetStart { get; init; }
        public int TargetEnd { get; init; }

        public bool OnlyValues { get; init; } // no item is an object or an array

        public bool Contains( int source, int target ) =>
            source >= SourceStart && source < SourceEnd && target >= TargetStart && target < TargetEnd;
    }

    private enum AnchorKind
    {
        Item,
        Child,
        None
    }

    private Alignment MatchItems( int source, int sourceCount, int target, int targetCount, int matches )
    {
        var (sourceStart, sourceEnd) = (0, sourceCount);
        var (targetStart, targetEnd) = (0, targetCount);

        // Most edits are far apart. When the next items are equal, then it is clear what happened to the current ones,
        // and there is no need for a digest. This is only for objects and arrays, because values are often repeated.

        while ( sourceStart < sourceEnd && targetStart < targetEnd )
        {
            if ( IsSameContainer( source + sourceStart + 1, target + targetStart + 1, source + sourceEnd, target + targetEnd ) )
                _matches[matches + sourceStart++] = targetStart++; // changed
            else if ( IsSameContainer( source + sourceStart, target + targetStart + 1, source + sourceEnd, target + targetEnd ) )
                targetStart++; // added
            else if ( IsSameContainer( source + sourceStart + 1, target + targetStart, source + sourceEnd, target + targetEnd ) )
                sourceStart++; // removed
            else
                break;

            while ( sourceStart < sourceEnd && targetStart < targetEnd && _reader.DeepEquals( _items[source + sourceStart], _items[target + targetStart] ) )
                _matches[matches + sourceStart++] = targetStart++ | IsEqual;
        }

        while ( sourceStart < sourceEnd && targetStart < targetEnd && _reader.DeepEquals( _items[source + sourceEnd - 1], _items[target + targetEnd - 1] ) )
            _matches[matches + --sourceEnd] = --targetEnd | IsEqual;

        sourceCount = sourceEnd - sourceStart;
        targetCount = targetEnd - targetStart;

        if ( sourceCount == 0 || targetCount == 0 )
            return default;

        if ( sourceCount == 1 && targetCount == 1 )
        {
            _matches[matches + sourceStart] = targetStart;
            return default;
        }

        var digests = _digests.Count;

        AddDigests( source + sourceStart, sourceCount );
        AddDigests( target + targetStart, targetCount );
        OrderChildren( digests );

        var onlyValues = true;

        for ( var index = digests; index < _digests.Count && onlyValues; index++ )
            onlyValues = _digests[index].Kind == NodeKind.Value;

        var alignment = new Alignment
        {
            Source = digests - sourceStart,
            Target = digests + sourceCount - targetStart,
            Matches = matches,
            SourceStart = sourceStart,
            SourceEnd = sourceEnd,
            TargetStart = targetStart,
            TargetEnd = targetEnd,
            OnlyValues = onlyValues
        };

        Align( alignment, sourceStart, sourceEnd, targetStart, targetEnd, AnchorKind.Item );

        return alignment;
    }

    private bool IsSameContainer( int source, int target, int sourceEnd, int targetEnd ) =>
        source < sourceEnd && target < targetEnd &&
        _reader.GetKind( _items[source] ) != NodeKind.Value &&
        _reader.DeepEquals( _items[source], _items[target] );

    private void Align( in Alignment alignment, int sourceStart, int sourceEnd, int targetStart, int targetEnd, AnchorKind anchors )
    {
        var (source, target, matches) = (alignment.Source, alignment.Target, alignment.Matches);

        while ( sourceStart < sourceEnd && targetStart < targetEnd && _digests[source + sourceStart].Hash == _digests[target + targetStart].Hash )
            _matches[matches + sourceStart++] = targetStart++;

        while ( sourceStart < sourceEnd && targetStart < targetEnd && _digests[source + sourceEnd - 1].Hash == _digests[target + targetEnd - 1].Hash )
            _matches[matches + --sourceEnd] = --targetEnd;

        if ( sourceStart == sourceEnd || targetStart == targetEnd )
            return;

        if ( GetWork( alignment, sourceStart, sourceEnd, targetStart, targetEnd ) <= MaxWork )
        {
            AlignWindow( alignment, sourceStart, sourceEnd, targetStart, targetEnd, sourceEnd, targetEnd );
            return;
        }

        if ( anchors == AnchorKind.None || (alignment.OnlyValues && anchors == AnchorKind.Child) )
        {
            AlignWindows( alignment, sourceStart, sourceEnd, targetStart, targetEnd );
            return;
        }

        // the ranges between the anchors, which can be the whole range

        AddAnchors( alignment, sourceStart, sourceEnd, targetStart, targetEnd, anchors );

        for ( var index = sourceStart; index <= sourceEnd; index++ )
        {
            var end = index == sourceEnd ? targetEnd : _matches[matches + index];

            if ( end < 0 )
                continue;

            Align( alignment, sourceStart, index, targetStart, end, anchors + 1 );

            sourceStart = index + 1;
            targetStart = end + 1;
        }
    }

    // The steps to align two ranges: one for each pair of items, and more when the items have children. For values,
    // one step compares a column with 64 rows.

    private long GetWork( in Alignment alignment, int sourceStart, int sourceEnd, int targetStart, int targetEnd )
    {
        var sourceCount = sourceEnd - sourceStart;
        var targetCount = targetEnd - targetStart;

        if ( alignment.OnlyValues )
            return (long) GetWords( sourceCount ) * targetCount;

        var sourceChildren = CountChildren( alignment.Source + sourceStart, alignment.Source + sourceEnd - 1 ) / sourceCount;
        var targetChildren = CountChildren( alignment.Target + targetStart, alignment.Target + targetEnd - 1 ) / targetCount;

        return (long) sourceCount * targetCount * (1 + Math.Min( sourceChildren, targetChildren ));
    }

    private int CountChildren( int first, int last ) =>
        _digests[last].ChildStart + _digests[last].ChildCount - _digests[first].ChildStart;

    // edit distance

    /// <summary>
    /// Aligns a window of two ranges, and returns where the alignment left the window.
    /// </summary>
    private (int Source, int Target) AlignWindow( in Alignment alignment, int sourceStart, int sourceEnd, int targetStart, int targetEnd, int sourceLimit, int targetLimit ) =>
        alignment.OnlyValues
            ? AlignValues( alignment, sourceStart, sourceEnd, targetStart, targetEnd, sourceLimit, targetLimit )
            : AlignTable( alignment, sourceStart, sourceEnd, targetStart, targetEnd, sourceLimit, targetLimit );

    private void AlignWindows( in Alignment alignment, int sourceStart, int sourceEnd, int targetStart, int targetEnd )
    {
        while ( sourceStart < sourceEnd && targetStart < targetEnd )
        {
            var sourceCount = sourceEnd - sourceStart;
            var targetCount = targetEnd - targetStart;

            var pairs = alignment.OnlyValues
                ? MaxWork * 64L
                : Math.Max( 4, MaxWork / (GetWork( alignment, sourceStart, sourceEnd, targetStart, targetEnd ) / ((long) sourceCount * targetCount)) );

            // a square, or longer when the other range is short

            var side = (long) Math.Sqrt( pairs );
            var height = (int) Math.Min( sourceCount, Math.Max( side, pairs / targetCount ) );
            var width = (int) Math.Min( targetCount, Math.Max( side, pairs / sourceCount ) );

            if ( alignment.OnlyValues )
                width = Math.Min( width, MaxWork );

            var (sourceNext, targetNext) = AlignWindow( alignment, sourceStart, sourceStart + height, targetStart, targetStart + width, sourceEnd, targetEnd );

            sourceStart = sourceNext;
            targetStart = targetNext;
        }
    }

    private (int Source, int Target) AlignTable( in Alignment alignment, int sourceStart, int sourceEnd, int targetStart, int targetEnd, int sourceLimit, int targetLimit )
    {
        const byte pair = 0;
        const byte remove = 1;
        const byte add = 2;

        var (source, target, matches) = (alignment.Source + sourceStart, alignment.Target + targetStart, alignment.Matches + sourceStart);

        var height = sourceEnd - sourceStart;
        var width = targetEnd - targetStart;

        var costArray = ArrayPool<long>.Shared.Rent( width + 1 );
        var costs = costArray.AsSpan( 0, width + 1 ); // the costs of one row
        var steps = ArrayPool<byte>.Shared.Rent( height * width ); // the last step to each cell

        // where to leave the window: the last cell, unless there is more to align

        var partial = sourceEnd < sourceLimit || targetEnd < targetLimit;
        var (best, row, column) = (long.MaxValue, height, width);

        costs[0] = 0;

        for ( var x = 1; x <= width; x++ )
            costs[x] = costs[x - 1] + OperationCost + _digests[target + x - 1].Size;

        var adds = partial ? ArrayPool<long>.Shared.Rent( width + 1 ) : null; // the cost to add all up to a column

        if ( partial )
            costs.CopyTo( adds );

        var targets = _digests.AsSpan( target, width );

        // what the loop needs of each target, close together

        var columnArray = ArrayPool<TargetColumn>.Shared.Rent( width );
        var columns = columnArray.AsSpan( 0, width );

        for ( var x = 0; x < width; x++ )
            columns[x] = new TargetColumn( targets[x] );

        for ( var y = 1; y <= height; y++ )
        {
            ref readonly var item = ref _digests[source + y - 1];

            var diagonal = costs[0];
            var left = diagonal + OperationCost;
            costs[0] = left;

            var line = steps.AsSpan( (y - 1) * width, width );
            var otherBits = ~item.ChildBits;

            for ( var index = 0; index < line.Length; index++ )
            {
                var x = index + 1;
                var above = costs[x];
                ref readonly var columnTarget = ref columns[index];

                // most pairs are clearly too different, and the bits show that without a look at the children

                var cost = diagonal + (CountBits( columnTarget.ChildBits & otherBits ) > columnTarget.MaxOtherBits
                    ? columnTarget.AddCost
                    : GetChangeCost( item, targets[index], out _ ));

                var step = pair;

                if ( above + OperationCost < cost )
                {
                    cost = above + OperationCost;
                    step = remove;
                }

                var addCost = left + columnTarget.AddCost;

                if ( addCost < cost )
                {
                    cost = addCost;
                    step = add;
                }

                line[index] = step;
                costs[x] = left = cost;
                diagonal = above;

                if ( !partial || (y < height && x < width) )
                    continue;

                // What is left is to add the other values, and to remove each item that has no target item to
                // become. The total of the values is the same for every cell, so subtract the ones that are done.

                var rest = -adds[x] + OperationCost * Math.Max( 0L, (long) (sourceLimit - sourceStart - y) - (targetLimit - targetStart - x) );

                if ( cost + rest < best )
                    (best, row, column) = (cost + rest, y, x);
            }
        }

        // follow the steps back to the start

        var (sourceNext, targetNext) = (sourceStart + row, targetStart + column);

        while ( row > 0 && column > 0 )
        {
            switch ( steps[(row - 1) * width + column - 1] )
            {
                case pair:
                    _matches[matches + --row] = targetStart + --column;
                    break;
                case remove:
                    row--;
                    break;
                default:
                    column--;
                    break;
            }
        }

        ArrayPool<long>.Shared.Return( costArray );
        ArrayPool<byte>.Shared.Return( steps );
        ArrayPool<TargetColumn>.Shared.Return( columnArray );

        if ( partial )
            ArrayPool<long>.Shared.Return( adds );

        return (sourceNext, targetNext);
    }

    private readonly struct TargetColumn( in ItemDigest target )
    {
        public readonly ulong ChildBits = target.ChildBits;

        // the cost to add the target, which is also the cost to replace another item with it
        public readonly long AddCost = OperationCost + target.Size;

        // with more bits than this that the source doesn't have, it is smaller to replace the source
        public readonly int MaxOtherBits = target.IsNew ? -1 : (int) Math.Min( 64, (OperationCost + (long) target.Size) / target.MinChildCost );
    }

    // the cost to turn one item into another, and whether it is to replace the item as a whole

    private long GetChangeCost( int source, int target, out bool replace ) =>
        GetChangeCost( _digests[source], _digests[target], out replace );

    [MethodImpl( MethodImplOptions.NoInlining )] // the loop over a table is faster without it
    private long GetChangeCost( in ItemDigest source, in ItemDigest target, out bool replace )
    {
        replace = false;

        if ( source.Hash == target.Hash )
            return 0;

        var limit = (long) OperationCost + target.Size;

        // most pairs are clearly too different, and the bits show that without a look at the children

        if ( source.Kind == target.Kind && source.Kind != NodeKind.Value && CountBits( target.ChildBits & ~source.ChildBits ) * (long) target.MinChildCost <= limit )
        {
            var cost = source.Kind == NodeKind.Object
                ? GetObjectCost( source, target, limit )
                : GetArrayCost( source, target );

            if ( cost <= limit )
                return cost;
        }

        replace = true;
        return limit;
    }

    private static int CountBits( ulong value )
    {
#if NETSTANDARD
        value -= (value >> 1) & 0x5555555555555555;
        value = (value & 0x3333333333333333) + ((value >> 2) & 0x3333333333333333);
        return (int) ((((value + (value >> 4)) & 0x0F0F0F0F0F0F0F0F) * 0x0101010101010101) >> 56);
#else
        return BitOperations.PopCount( value );
#endif
    }

    private long GetObjectCost( in ItemDigest source, in ItemDigest target, long limit )
    {
        var sources = _children.AsSpan( source.ChildStart, source.ChildCount );
        var targets = _children.AsSpan( target.ChildStart, target.ChildCount );

        // the children of both objects have the same order

        var (sourceIndex, targetIndex, cost) = (0, 0, 0L);

        while ( (sourceIndex < sources.Length || targetIndex < targets.Length) && cost <= limit )
        {
            if ( sourceIndex < sources.Length && targetIndex < targets.Length && sources[sourceIndex].Name == targets[targetIndex].Name )
            {
                cost += GetChildCost( sources[sourceIndex], targets[targetIndex] );
                sourceIndex++;
                targetIndex++;
            }
            else if ( targetIndex == targets.Length || (sourceIndex < sources.Length && sources[sourceIndex].Name < targets[targetIndex].Name) )
            {
                cost += OperationCost;
                sourceIndex++;
            }
            else
            {
                cost += OperationCost + targets[targetIndex].Size;
                targetIndex++;
            }
        }

        return cost;
    }

    private long GetArrayCost( in ItemDigest source, in ItemDigest target )
    {
        var sources = _children.AsSpan( source.ChildStart, source.ChildCount );
        var targets = _children.AsSpan( target.ChildStart, target.ChildCount );

        while ( sources.Length > 0 && targets.Length > 0 && sources[0].Hash == targets[0].Hash )
        {
            sources = sources[1..];
            targets = targets[1..];
        }

        while ( sources.Length > 0 && targets.Length > 0 && sources[^1].Hash == targets[^1].Hash )
        {
            sources = sources[..^1];
            targets = targets[..^1];
        }

        var cost = Math.Max( 0L, sources.Length - targets.Length ) * OperationCost;

        for ( var index = 0; index < targets.Length; index++ )
        {
            cost += index < sources.Length
                ? GetChildCost( sources[index], targets[index] )
                : OperationCost + targets[index].Size;
        }

        return cost;
    }

    private static long GetChildCost( in ChildDigest source, in ChildDigest target )
    {
        if ( source.Hash == target.Hash )
            return 0;

        return source.IsContainer ? GetMinCost( target ) : OperationCost + target.Size;
    }

    // two containers are likely to have something in common

    private static int GetMinCost( in ChildDigest child ) =>
        OperationCost + (child.IsContainer ? child.Size / 2 : child.Size);

    // anchors

    private void AddAnchors( in Alignment alignment, int sourceStart, int sourceEnd, int targetStart, int targetEnd, AnchorKind anchors )
    {
        // For each key, `First` has the source item and `Second` the target item, both plus one. Zero means that there
        // is no such item, and -1 that there is more than one.

        var (source, target) = (alignment.Source, alignment.Target);
        var sourceCount = sourceEnd - sourceStart;

        var keyCount = anchors == AnchorKind.Item ? sourceCount : CountChildren( source + sourceStart, source + sourceEnd - 1 );
        var keys = new KeyMap( keyCount );
        var candidates = ArrayPool<int>.Shared.Rent( sourceCount ); // a target index for each source item, or -1
        var slots = ArrayPool<int>.Shared.Rent( Math.Max( sourceCount, keyCount ) ); // the slot of each source key
        var slotCount = 0;

        for ( var index = sourceStart; index < sourceEnd; index++ )
        {
            for ( var (key, count) = (0, CountKeys( source + index, anchors )); key < count; key++ )
            {
                var slot = keys.GetOrAdd( GetKey( source + index, key, anchors ) );
                ref var item = ref keys[slot].First;

                item = item == 0 ? index + 1 : -1;
                slots[slotCount++] = slot;
            }
        }

        for ( var index = targetStart; index < targetEnd; index++ )
        {
            var newCost = 0L; // the cost of the children that no source item has

            for ( var (key, count) = (0, CountKeys( target + index, anchors )); key < count; key++ )
            {
                var slot = keys.Find( GetKey( target + index, key, anchors ) );

                if ( slot >= 0 )
                    keys[slot].Second = keys[slot].Second == 0 ? index + 1 : -1;
                else if ( anchors == AnchorKind.Child )
                    newCost += GetMinCost( _children[_digests[target + index].ChildStart + key] );
            }

            if ( newCost > OperationCost + (long) _digests[target + index].Size )
                _digests[target + index] = _digests[target + index] with { IsNew = true };
        }

        // each key that occurs once in both is a vote for a pair of items, and the pair with the most votes wins

        const int maxVotes = 16;
        Span<int> votes = stackalloc int[maxVotes];
        slotCount = 0;

        for ( var index = sourceStart; index < sourceEnd; index++ )
        {
            var voteCount = 0;

            for ( var count = CountKeys( source + index, anchors ); count > 0; count-- )
            {
                var slot = slots[slotCount++];

                if ( voteCount < maxVotes && keys[slot].First > 0 && keys[slot].Second > 0 )
                    votes[voteCount++] = keys[slot].Second - 1;
            }

            candidates[index - sourceStart] = GetMostFrequent( votes[..voteCount] );
        }

        var chain = ArrayPool<int>.Shared.Rent( sourceCount );
        var length = FindLongestIncrease( candidates.AsSpan( 0, sourceCount ), chain );

        AddBestAnchors( alignment, sourceStart, sourceEnd, targetStart, targetEnd, candidates, chain.AsSpan( 0, length ) );

        ArrayPool<int>.Shared.Return( chain );

        ArrayPool<int>.Shared.Return( candidates );
        ArrayPool<int>.Shared.Return( slots );
        keys.Dispose();
    }

    private int CountKeys( int digest, AnchorKind anchors ) =>
        anchors == AnchorKind.Item ? 1 : _digests[digest].ChildCount;

    private ulong GetKey( int digest, int key, AnchorKind anchors )
    {
        if ( anchors == AnchorKind.Item )
            return _digests[digest].Hash;

        ref readonly var child = ref _children[_digests[digest].ChildStart + key];
        return DigestHash.Mix( child.Name, child.Hash );
    }

    private static int GetMostFrequent( ReadOnlySpan<int> votes )
    {
        var (winner, most) = (-1, 0);

        for ( var index = 0; index < votes.Length && votes.Length - index > most; index++ )
        {
            var count = 0;

            foreach ( var vote in votes[index..] )
                count += vote == votes[index] ? 1 : 0;

            if ( count > most )
                (winner, most) = (votes[index], count);
        }

        return winner;
    }

    /// <summary>
    /// Finds the longest list of candidates where the target index goes up, because anchors can't cross.
    /// </summary>
    private static int FindLongestIncrease( ReadOnlySpan<int> candidates, int[] chain )
    {
        // for each length, `chain` has the source item that ends such a list with the lowest target index

        var previous = ArrayPool<int>.Shared.Rent( candidates.Length );
        var length = 0;

        for ( var index = 0; index < candidates.Length; index++ )
        {
            var candidate = candidates[index];

            if ( candidate < 0 )
                continue;

            var (low, high) = (0, length);

            while ( low < high )
            {
                var middle = (low + high) / 2;

                if ( candidates[chain[middle]] < candidate )
                    low = middle + 1;
                else
                    high = middle;
            }

            previous[index] = low == 0 ? -1 : chain[low - 1];
            chain[low] = index;

            if ( low == length )
                length++;
        }

        // replace the ends with the list that leads to the last one

        for ( var slot = length - 2; slot >= 0; slot-- )
            chain[slot] = previous[chain[slot + 1]];

        ArrayPool<int>.Shared.Return( previous );

        return length;
    }

    /// <summary>
    /// Adds the anchors that make the patch smaller.
    /// </summary>
    /// <remarks>
    /// An anchor saves the cost to replace its item. But when it moves the items by some places, then that many items
    /// before it are added instead of replaced, and the same number has to be removed somewhere else. A value that is
    /// in both arrays by chance can be far off, and would cost more than it saves.
    /// </remarks>
    private void AddBestAnchors( in Alignment alignment, int sourceStart, int sourceEnd, int targetStart, int targetEnd, int[] candidates, ReadOnlySpan<int> chain )
    {
        const int maxSkips = 64;

        // Node zero is the start, the last one is the end, and the others are the anchors. The cost of a path is half
        // of an operation for each place that it moves, and what the anchors that it skips would have saved.

        var last = chain.Length + 1;

        var moves = ArrayPool<int>.Shared.Rent( last + 1 ); // the target index minus the source index
        var saved = ArrayPool<long>.Shared.Rent( last + 1 ); // the total of the savings up to an anchor
        var costs = ArrayPool<long>.Shared.Rent( last + 1 );
        var previous = ArrayPool<int>.Shared.Rent( last + 1 );

        (moves[0], saved[0], costs[0]) = (targetStart - sourceStart, 0, 0);

        for ( var node = 1; node <= last; node++ )
        {
            if ( node == last )
            {
                (moves[node], saved[node]) = (targetEnd - sourceEnd, saved[node - 1]);
            }
            else
            {
                var source = sourceStart + chain[node - 1];
                var target = candidates[chain[node - 1]];

                var replaceCost = OperationCost + _digests[alignment.Target + target].Size;
                var saving = replaceCost - GetChangeCost( alignment.Source + source, alignment.Target + target, out _ );

                (moves[node], saved[node]) = (target - source, saved[node - 1] + saving);
            }

            costs[node] = long.MaxValue;

            for ( var from = node - 1; from >= 0; from-- )
            {
                var cost = costs[from] + Math.Abs( moves[node] - moves[from] ) * (OperationCost / 2L);

                if ( from < node - 1 )
                    cost += saved[node - 1] - saved[from];

                if ( cost < costs[node] )
                    (costs[node], previous[node]) = (cost, from);

                if ( from == node - 1 && moves[node] == moves[from] )
                    break; // no other path is better

                if ( node - from > maxSkips && from > 1 )
                    from = 1; // the start is always one of the choices
            }
        }

        for ( var node = previous[last]; node > 0; node = previous[node] )
            _matches[alignment.Matches + sourceStart + chain[node - 1]] = candidates[chain[node - 1]];

        ArrayPool<int>.Shared.Return( moves );
        ArrayPool<long>.Shared.Return( saved );
        ArrayPool<long>.Shared.Return( costs );
        ArrayPool<int>.Shared.Return( previous );
    }

    // digests

    private void AddDigests( int start, int count )
    {
        for ( var index = start; index < start + count; index++ )
            AddDigest( _items[index] );
    }

    private void AddDigest( TNode node )
    {
        var kind = _reader.GetKind( node );
        var start = _children.Count;

        var digest = kind == NodeKind.Value
            ? _reader.GetValueDigest( node )
            : GetContainerDigest( node, kind, keepChildren: true );

        var count = _children.Count - start;
        var (bits, minCost) = (0UL, int.MaxValue);

        foreach ( ref readonly var child in _children.AsSpan( start, count ) )
        {
            bits |= 1UL << (int) (DigestHash.Mix( child.Name, child.Hash ) >> 58);
            minCost = Math.Min( minCost, GetMinCost( child ) );
        }

        _digests.Add( new ItemDigest( digest.Hash, digest.Size, kind, start, count ) { ChildBits = bits, MinChildCost = minCost } );
    }

    /// <summary>
    /// Gives the children of the objects the same order, so that two objects can be compared from start to end.
    /// </summary>
    private void OrderChildren( int firstDigest )
    {
        // records usually have the same names in the same order already

        var digests = _digests.AsSpan( firstDigest, _digests.Count - firstDigest );
        ReadOnlySpan<ChildDigest> first = default;
        var sort = false;

        foreach ( ref readonly var digest in digests )
        {
            if ( digest.Kind != NodeKind.Object )
                continue;

            ReadOnlySpan<ChildDigest> children = _children.AsSpan( digest.ChildStart, digest.ChildCount );

            if ( first.IsEmpty )
                first = children;

            if ( !HasSameNames( first, children ) )
            {
                sort = true;
                break;
            }
        }

        if ( !sort )
            return;

        foreach ( ref readonly var digest in digests )
        {
            if ( digest.Kind == NodeKind.Object && digest.ChildCount > 1 )
                SortByName( digest.ChildStart, digest.ChildCount );
        }
    }

    private static bool HasSameNames( ReadOnlySpan<ChildDigest> left, ReadOnlySpan<ChildDigest> right )
    {
        if ( left.Length != right.Length )
            return false;

        for ( var index = 0; index < left.Length; index++ )
        {
            if ( left[index].Name != right[index].Name )
                return false;
        }

        return true;
    }

    private Digest GetContainerDigest( TNode node, NodeKind kind, bool keepChildren )
    {
        RuntimeHelpers.EnsureSufficientExecutionStack();

        var hash = kind == NodeKind.Object ? DigestHash.Object : DigestHash.Array;
        var size = 2L;

        if ( kind == NodeKind.Object )
        {
            var start = _properties.Count;
            _reader.AddProperties( node, ref _properties );
            var end = _properties.Count;

            for ( var index = start; index < end; index++ )
            {
                var name = _reader.GetNameDigest( _properties[index] );
                var child = GetChildDigest( _reader.GetValue( _properties[index] ), name.Hash, name.Size, keepChildren );

                hash += DigestHash.Mix( name.Hash, child.Hash ); // the order of the properties doesn't matter
                size += child.Size;
            }

            _properties.Truncate( start );
        }
        else
        {
            var start = _items.Count;
            _reader.AddItems( node, ref _items );
            var end = _items.Count;

            for ( var index = start; index < end; index++ )
            {
                var child = GetChildDigest( _items[index], 0, 1, keepChildren );

                hash = DigestHash.Mix( hash, child.Hash );
                size += child.Size;
            }

            _items.Truncate( start );
        }

        return new Digest( DigestHash.Mix( hash, (ulong) kind ), (int) Math.Min( size, int.MaxValue / 2 ) );
    }

    private Digest GetChildDigest( TNode node, ulong name, int nameSize, bool keep )
    {
        var kind = _reader.GetKind( node );

        var digest = kind == NodeKind.Value
            ? _reader.GetValueDigest( node )
            : GetContainerDigest( node, kind, keepChildren: false );

        var size = digest.Size + nameSize;

        if ( keep )
            _children.Add( new ChildDigest( name, digest.Hash, size, kind != NodeKind.Value ) );

        return new Digest( digest.Hash, size );
    }

    private void SortByName( int start, int count )
    {
        if ( count > 32 )
        {
            Array.Sort( _children.Array, start, count, NameComparer.Instance );
            return;
        }

        var children = _children.AsSpan( start, count );

        for ( var index = 1; index < children.Length; index++ )
        {
            var child = children[index];
            var slot = index;

            for ( ; slot > 0 && children[slot - 1].Name > child.Name; slot-- )
                children[slot] = children[slot - 1];

            children[slot] = child;
        }
    }

    private sealed class NameComparer : IComparer<ChildDigest>
    {
        public static readonly NameComparer Instance = new();

        public int Compare( ChildDigest x, ChildDigest y ) => x.Name.CompareTo( y.Name );
    }
}
