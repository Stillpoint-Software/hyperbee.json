using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Hyperbee.Json.Query;

/// <summary>One selector of a segment.</summary>
[DebuggerDisplay( "{Value}, SelectorKind = {SelectorKind}" )]
public record SelectorDescriptor
{
    /// <summary>The kind of the selector.</summary>
    public SelectorKind SelectorKind { get; internal set; }
    /// <summary>The text of the selector: a name without quotes, or an index, a slice or a filter as written.</summary>
    public string Value { get; init; }

    internal FilterExpression Filter { get; init; } // the parsed filter, when the selector is a filter
    internal object Evaluator { get; set; } // the filter bound to a node type: FilterNode<TNode>

    /// <summary>Deconstructs the selector.</summary>
    /// <param name="value">The text of the selector.</param>
    /// <param name="selectorKind">The kind of the selector.</param>
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public void Deconstruct( out string value, out SelectorKind selectorKind )
    {
        value = Value;
        selectorKind = SelectorKind;
    }
}

/// <summary>One segment of a parsed query, linked to the segment after it.</summary>
[DebuggerTypeProxy( typeof( SegmentDebugView ) )]
[DebuggerDisplay( "First = {Selectors.Length == 0 ? null : Selectors[0].Value}, IsSingular = {IsSingular}, Count = {Selectors.Length}" )]
public class JsonSegment : IEnumerable<JsonSegment>
{
    internal static readonly JsonSegment Final = new(); // special end node

    private readonly SelectorDescriptor[] _selectors;

    /// <summary>True for the marker that ends the list of segments.</summary>
    public bool IsFinal
    {
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        get => Next == null;
    }

    // singular is true when the selector resolves to one and only one element
    /// <summary>True when the segment has one selector, and it selects at most one node.</summary>
    public bool IsSingular
    {
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        get;
    }

    /// <summary>The next segment.</summary>
    public JsonSegment Next
    {
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        get;

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        set;
    }

    /// <summary>The selectors of the segment.</summary>
    public SelectorDescriptor[] Selectors
    {
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        get => _selectors ?? [];
    }

    private JsonSegment()
    {
        IsSingular = false;
    }

    /// <summary>Creates a segment with one selector.</summary>
    /// <param name="next">The segment after this one.</param>
    /// <param name="selector">The text of the selector.</param>
    /// <param name="kind">The kind of the selector.</param>
    public JsonSegment( JsonSegment next, string selector, SelectorKind kind )
    {
        Next = next;
        _selectors = [new SelectorDescriptor { SelectorKind = kind, Value = selector }];
        IsSingular = SetIsSingular();
    }

    /// <summary>Creates a segment with many selectors.</summary>
    /// <param name="selectors">The selectors.</param>
    public JsonSegment( SelectorDescriptor[] selectors )
    {
        _selectors = selectors;

        IsSingular = SetIsSingular();
    }

    /// <summary>Creates a segment that comes before this one.</summary>
    /// <param name="selector">The text of the selector.</param>
    /// <param name="kind">The kind of the selector.</param>
    /// <returns>The new segment.</returns>
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public JsonSegment Prepend( string selector, SelectorKind kind )
    {
        return new JsonSegment( this, selector, kind );
    }

    /// <summary>True when this segment and every segment after it select at most one node.</summary>
    public bool IsNormalized
    {
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        get
        {
            var current = this;

            while ( current != Final )
            {
                if ( !current.IsSingular )
                    return false;

                current = current.Next;
            }

            return true;
        }
    }

    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    private bool SetIsSingular()
    {
        // the segment is singular, when there is only one selector
        // and it is SelectorKind.Singular

        if ( Selectors.Length != 1 )
            return false;

        return (Selectors[0].SelectorKind & SelectorKind.Singular) == SelectorKind.Singular;
    }

    /// <summary>Deconstructs the segment.</summary>
    /// <param name="singular">True when the segment selects at most one node.</param>
    /// <param name="selectors">The selectors of the segment.</param>
    [MethodImpl( MethodImplOptions.AggressiveInlining )]
    public void Deconstruct( out bool singular, out SelectorDescriptor[] selectors )
    {
        singular = IsSingular;
        selectors = Selectors;
    }

    internal static JsonQuery LinkSegments( ReadOnlySpan<char> query, IList<JsonSegment> segments )
    {
        if ( segments == null || segments.Count == 0 )
            return new JsonQuery( query.ToString(), Final, false );

        // link the segments

        for ( var index = 0; index < segments.Count; index++ )
        {
            var segment = segments[index];

            segment.Next = index == segments.Count - 1
                ? Final
                : segments[index + 1];
        }

        var rootSegment = segments.First(); // first segment is the root
        var normalized = rootSegment.IsNormalized;

        return new JsonQuery( query.ToString(), rootSegment, normalized );
    }

    /// <summary>Enumerates this segment and the segments after it.</summary>
    /// <returns>The enumerator.</returns>
    public IEnumerator<JsonSegment> GetEnumerator()
    {
        var current = this;

        while ( current != Final )
        {
            yield return current;

            current = current.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    internal class SegmentDebugView( JsonSegment instance )
    {
        [DebuggerBrowsable( DebuggerBrowsableState.RootHidden )]
        public SelectorDescriptor[] Selectors => instance.Selectors;

        [DebuggerBrowsable( DebuggerBrowsableState.Collapsed )]
        public JsonSegment Next => instance.Next;
    }
}
