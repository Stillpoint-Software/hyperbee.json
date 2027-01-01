using System.Buffers;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Hyperbee.Json.Patch;

/// <summary>
/// Limits how much the <c>copy</c> operations of one run can add to a document.
/// </summary>
/// <remarks>
/// Every other operation adds at most what the patch itself holds. A copy reads from the document, so a few
/// short operations can double it again and again.
/// </remarks>
internal struct CopyBudget( long size )
{
    // Cloning a node is recursive, so a value nested deeply enough would overflow the stack, which ends the
    // process. Utf8JsonWriter cannot write a document deeper than this with its default options either.
    private const int MaxDepth = 1000;

    private static readonly JsonWriterOptions WriterOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        MaxDepth = MaxDepth,
        SkipValidation = true
    };

    [ThreadStatic]
    private static Utf8JsonWriter _cachedWriter;

    private long _remaining = size;

    /// <summary>
    /// Takes the size of a value from the budget, in UTF-8 bytes of JSON text.
    /// </summary>
    public JsonPatchErrorKind Spend( JsonNode node )
    {
        if ( !TryGetSize( node, out var size ) )
            return JsonPatchErrorKind.CopyTooDeep;

        if ( size > _remaining )
            return JsonPatchErrorKind.CopyTooLarge;

        _remaining -= size;
        return JsonPatchErrorKind.None;
    }

    // Writes the value and drops the text. Walking the nodes instead would make System.Text.Json create every
    // one of them, where a value that was not read yet can be written, and cloned, straight from its text.
    private static bool TryGetSize( JsonNode node, out long size )
    {
        if ( node is null )
        {
            size = 4;
            return true;
        }

        // A converter can run while the value is written, and it can apply a patch too.
        var writer = _cachedWriter ?? new Utf8JsonWriter( new DiscardingWriter(), WriterOptions );
        _cachedWriter = null;

        try
        {
            node.WriteTo( writer );
            writer.Flush();
        }
        catch ( InvalidOperationException ) when ( writer.CurrentDepth >= MaxDepth )
        {
            size = 0;
            return false;
        }
        catch ( ArgumentException )
        {
            // A number such as NaN has no JSON text, but it can be copied. Count the text before it.
            size = writer.BytesCommitted + writer.BytesPending;
            return true;
        }

        size = writer.BytesCommitted;

        writer.Reset();
        _cachedWriter = writer;
        return true;
    }

    private sealed class DiscardingWriter : IBufferWriter<byte>
    {
        private readonly byte[] _buffer = new byte[4096]; // the writer asks for this much at a time

        public void Advance( int count )
        {
        }

        public Memory<byte> GetMemory( int sizeHint = 0 ) => sizeHint <= _buffer.Length ? _buffer : new byte[sizeHint];

        public Span<byte> GetSpan( int sizeHint = 0 ) => GetMemory( sizeHint ).Span;
    }
}
