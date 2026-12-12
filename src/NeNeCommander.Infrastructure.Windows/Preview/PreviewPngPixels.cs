using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal static class PreviewPngPixels
{
    internal static PreviewPngOutcome<PreviewPngShape> Validate(PreviewPngShape shape, IReadOnlyList<ReadOnlyMemory<byte>> segments, CancellationToken cancellationToken)
    {
        using PreviewPngCompressedInput input = new(segments, cancellationToken);
        using ZLibStream zlib = new(input, CompressionMode.Decompress, true);
        try
        {
            return Validate(zlib, input, shape, cancellationToken);
        }
        catch (InvalidDataException)
        {
            return PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageInvalid);
        }
        catch (OperationCanceledException failure) when (cancellationToken.IsCancellationRequested && failure.CancellationToken == cancellationToken)
        {
            return PreviewPngOutcome<PreviewPngShape>.Cancelled;
        }
    }

    private static PreviewPngOutcome<PreviewPngShape> Validate(ZLibStream zlib, PreviewPngCompressedInput input, PreviewPngShape shape, CancellationToken cancellationToken)
    {
        Span<byte> scratch = stackalloc byte[4096];
        long observed = 0;
        while (true)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return PreviewPngOutcome<PreviewPngShape>.Cancelled;
            }

            int requested = (int)Math.Min(scratch.Length, shape.RawBytes + 1 - observed);
            int read = zlib.Read(scratch[..requested]);
            if (read == 0)
            {
                break;
            }

            if (read > shape.RawBytes - observed || !ValidFilters(scratch[..read], observed, shape.RowBytes))
            {
                return PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageInvalid);
            }

            observed += read;
        }

        return observed == shape.RawBytes && input.Exhausted ? PreviewPngOutcome<PreviewPngShape>.Accepted(shape) : PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageInvalid);
    }

    private static bool ValidFilters(ReadOnlySpan<byte> bytes, long observed, long row)
    {
        for (int index = 0; index < bytes.Length; index++)
        {
            if ((observed + index) % row == 0 && bytes[index] > 4)
            {
                return false;
            }
        }

        return true;
    }
}
