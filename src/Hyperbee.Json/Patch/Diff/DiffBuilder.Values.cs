using System.Buffers;

namespace Hyperbee.Json.Patch.Diff;

// The edit distance of two ranges of values, where every operation costs one.
//
// This is the bit-parallel algorithm of Myers (1999), in the form that Hyyrö gave it in 2003. A table cell differs from
// the one above it by -1, 0, or 1, so one bit says whether a cell is one higher, and another bit whether it is one
// lower. A machine word then holds 64 rows, and a few instructions compute all of them.

internal sealed partial class DiffBuilder<TNode, TProperty, TReader>
{
    private static int GetWords( int count ) => (count + 63) >> 6;

    private (int Source, int Target) AlignValues( in Alignment alignment, int sourceStart, int sourceEnd, int targetStart, int targetEnd, int sourceLimit, int targetLimit )
    {
        var (source, target, matches) = (alignment.Source + sourceStart, alignment.Target + targetStart, alignment.Matches + sourceStart);

        var height = sourceEnd - sourceStart;
        var width = targetEnd - targetStart;
        var words = GetWords( height );

        // for each column, the words of the rows that are one higher than the row above, and then the ones that are
        // one lower

        var table = ArrayPool<ulong>.Shared.Rent( 2 * words * (width + 1) );
        var equal = ArrayPool<ulong>.Shared.Rent( words ); // the rows that are equal to the value of the column

        // the rows of each value: `First` has the last one plus one, and `next` the one before it plus one

        var rows = new KeyMap( height );
        var next = ArrayPool<int>.Shared.Rent( height );

        for ( var index = 0; index < height; index++ )
        {
            ref var first = ref rows[rows.GetOrAdd( _digests[source + index].Hash )].First;
            next[index] = first;
            first = index + 1;
        }

        equal.AsSpan( 0, words ).Clear();
        table.AsSpan( 0, words ).Fill( ulong.MaxValue ); // column zero is 0, 1, 2, and so on
        table.AsSpan( words, words ).Clear();

        // where to leave the window: the last cell, unless there is more to align

        var partial = sourceEnd < sourceLimit || targetEnd < targetLimit;
        var (best, row, column) = (long.MaxValue, height, width);

        var distance = (long) height; // the last row of the current column
        var lastRow = 1UL << ((height - 1) & 63);

        for ( var x = 1; x <= width; x++ )
        {
            var slot = rows.Find( _digests[target + x - 1].Hash );
            var equalRows = slot < 0 ? 0 : rows[slot].First;

            for ( var index = equalRows; index > 0; index = next[index - 1] )
                equal[(index - 1) >> 6] |= 1UL << ((index - 1) & 63);

            var previous = table.AsSpan( 2 * words * (x - 1), 2 * words );
            var current = table.AsSpan( 2 * words * x, 2 * words );

            var (higherIn, lowerIn) = (1UL, 0UL); // row zero is one higher in each column

            for ( var word = 0; word < words; word++ )
            {
                var (higher, lower, same) = (previous[word], previous[words + word], equal[word]);

                var vertical = same | lower;
                same |= lowerIn;

                var horizontal = (((same & higher) + higher) ^ higher) | same;
                var right = lower | ~(horizontal | higher);
                var left = higher & horizontal;

                if ( word == words - 1 )
                    distance += ((right & lastRow) != 0 ? 1 : 0) - ((left & lastRow) != 0 ? 1 : 0);

                var (higherOut, lowerOut) = (right >> 63, left >> 63);

                right = (right << 1) | higherIn;
                left = (left << 1) | lowerIn;

                current[word] = left | ~(vertical | right);
                current[words + word] = right & vertical;

                (higherIn, lowerIn) = (higherOut, lowerOut);
            }

            for ( var index = equalRows; index > 0; index = next[index - 1] )
                equal[(index - 1) >> 6] = 0;

            if ( partial )
                Leave( height, x, distance );
        }

        if ( partial )
        {
            // the cells of the last column, from the top

            var last = 2 * words * width;
            var cell = (long) width;

            for ( var y = 1; y < height; y++ )
            {
                cell += (long) ((table[last + ((y - 1) >> 6)] >> ((y - 1) & 63)) & 1);
                cell -= (long) ((table[last + words + ((y - 1) >> 6)] >> ((y - 1) & 63)) & 1);

                Leave( y, width, cell );
            }
        }

        // follow the steps back to the start

        var (sourceNext, targetNext) = (sourceStart + row, targetStart + column);

        while ( row > 0 && column > 0 )
        {
            var word = (row - 1) >> 6;
            var bit = 1UL << ((row - 1) & 63);

            if ( (table[2 * words * column + word] & bit) != 0 )
            {
                row--; // one higher than the cell above, so the item is removed
                continue;
            }

            column--;

            if ( (table[2 * words * column + words + word] & bit) != 0 )
                continue; // the cell to the left is lower than the diagonal one, so the item is added

            _matches[matches + --row] = targetStart + column;
        }

        ArrayPool<ulong>.Shared.Return( table );
        ArrayPool<ulong>.Shared.Return( equal );
        ArrayPool<int>.Shared.Return( next );
        rows.Dispose();

        return (sourceNext, targetNext);

        void Leave( int y, int x, long cost )
        {
            // what is left takes at least one operation for each item of the longer range

            cost += Math.Max( sourceLimit - sourceStart - y, targetLimit - targetStart - x );

            if ( cost < best )
                (best, row, column) = (cost, y, x);
        }
    }
}
