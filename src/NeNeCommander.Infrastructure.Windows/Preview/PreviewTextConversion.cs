using System;
using System.Text;
using System.Threading;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class PreviewTextConversion
{
    private readonly PreviewTextEncoding _encoding;
    private readonly PreviewTextDisplay _display;
    private readonly PreviewTextScalars _scalars;
    private readonly ContentPreviewReadEnd _end;
    internal PreviewTextConversion(PreviewTextEncoding encoding, PreviewTextDisplay display, ContentPreviewReadEnd end)
    {
        _encoding = encoding;
        _display = display;
        _scalars = new PreviewTextScalars(display);
        _end = end;
    }

    internal PreviewDecodeOutcome Decode(ReadOnlySpan<byte> bytes, CancellationToken cancellationToken)
    {
        try
        {
            return Convert(bytes, cancellationToken);
        }
        catch (DecoderFallbackException)
        {
            return PreviewDecodeOutcome.Completed(ContentPreviewContent.TextInvalid);
        }
    }

    private PreviewDecodeOutcome Convert(ReadOnlySpan<byte> bytes, CancellationToken cancellationToken)
    {
        Span<char> decoded = stackalloc char[256];
        int offset = 0;
        while (true)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return PreviewDecodeOutcome.Cancelled;
            }

            int count = Math.Min(256, bytes.Length - offset);
            bool flush = _end == ContentPreviewReadEnd.Eof && offset + count == bytes.Length;
            _encoding.Decoder.Convert(bytes.Slice(offset, count), decoded, flush, out int used, out int written, out bool completed);
            if (used == 0 && written == 0 && !completed)
            {
                throw new InvalidOperationException("No decoder progress.");
            }

            offset += used;
            _scalars.Accept(decoded[..written]);
            if (offset == bytes.Length && completed)
            {
                return Finish(cancellationToken);
            }
        }
    }

    private PreviewDecodeOutcome Finish(CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return PreviewDecodeOutcome.Cancelled;
        }

        _scalars.Complete();
        if (_scalars.ContainsBinary)
        {
            return PreviewDecodeOutcome.Completed(ContentPreviewContent.TextBinary);
        }

        _display.Finish(_end);
        return PreviewDecodeOutcome.Completed(ContentPreviewContent.Text(_display.Text, _encoding.Encoding, _display.End));
    }
}
