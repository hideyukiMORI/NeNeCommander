using System;
using System.Threading;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal static class PreviewTextDecoder
{
    private static readonly byte[][] Signatures = [[0xef, 0xbb, 0xbf], [0xff, 0xfe], [0xfe, 0xff], [0xff, 0xfe, 0, 0], [0, 0, 0xfe, 0xff]];
    internal static PreviewDecodeOutcome Decode(ReadOnlySpan<byte> bytes, ContentPreviewReadEnd end, ContentPreviewPolicy limits, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return PreviewDecodeOutcome.Cancelled;
        }

        if (bytes.Length > limits.MaximumInputBytes)
        {
            throw new ArgumentOutOfRangeException(nameof(bytes));
        }

        if (bytes.StartsWith(Signatures[3]) || bytes.StartsWith(Signatures[4]))
        {
            return PreviewDecodeOutcome.Completed(ContentPreviewContent.TextUnsupportedEncoding);
        }

        if (end == ContentPreviewReadEnd.ByteCap && IsIncompleteSignature(bytes))
        {
            return PreviewDecodeOutcome.Completed(ContentPreviewContent.IncompleteSignature);
        }

        PreviewTextEncoding encoding = PreviewTextEncoding.Detect(bytes);
        ReadOnlySpan<byte> payload = bytes[encoding.PrefixLength..];
        if (end == ContentPreviewReadEnd.ByteCap && encoding.Encoding == TextPreviewEncoding.Utf16Be && !CanCompleteBigEndianPrefix(payload))
        {
            return PreviewDecodeOutcome.Completed(ContentPreviewContent.TextInvalid);
        }

        PreviewTextDisplay display = new(Math.Min(limits.Text.MaximumCharacters, payload.Length), limits.Text.MaximumLines);
        return new PreviewTextConversion(encoding, display, end).Decode(payload, cancellationToken);
    }

    private static bool IsIncompleteSignature(ReadOnlySpan<byte> bytes)
    {
        foreach (byte[] signature in Signatures)
        {
            if (bytes.Length < signature.Length && signature.AsSpan().StartsWith(bytes))
            {
                return true;
            }
        }

        return false;
    }

    private static bool CanCompleteBigEndianPrefix(ReadOnlySpan<byte> payload)
    {
        if (payload.Length % 2 == 0)
        {
            return true;
        }

        bool precedingHigh = payload.Length >= 3 && payload[^3] is >= 0xd8 and <= 0xdb;
        bool trailingLowPrefix = payload[^1] is >= 0xdc and <= 0xdf;
        return precedingHigh ? trailingLowPrefix : !trailingLowPrefix;
    }
}
