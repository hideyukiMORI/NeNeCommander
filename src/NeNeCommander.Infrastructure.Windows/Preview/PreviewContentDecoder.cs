using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class PreviewContentDecoder
{
    private readonly WindowsPreviewImageDecoder _image;
    private static ReadOnlySpan<byte> PngSignature => [137, 80, 78, 71, 13, 10, 26, 10];

    internal PreviewContentDecoder(WindowsPreviewNativeApi native)
    {
        _image = new WindowsPreviewImageDecoder(native);
    }

    internal Task<PreviewDecodeOutcome> DecodeAsync(ReadOnlyMemory<byte> bytes, ContentPreviewReadEnd end, ContentPreviewPolicy policy, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromResult(PreviewDecodeOutcome.Cancelled);
        }

        ArgumentOutOfRangeException.ThrowIfGreaterThan(bytes.Length, policy.MaximumInputBytes);
        byte[] owned = bytes.ToArray();
        return owned.Length is > 0 and < 8 && PngSignature.StartsWith(owned) ? Task.FromResult(PreviewDecodeOutcome.Completed(ContentPreviewContent.IncompleteSignature)) : owned.AsSpan().StartsWith(PngSignature) ? end == ContentPreviewReadEnd.ByteCap ? Task.FromResult(PreviewDecodeOutcome.Completed(ContentPreviewContent.ImageInputLimit)) : _image.DecodeAsync(owned, policy, cancellationToken) : Task.FromResult(PreviewTextDecoder.Decode(owned, end, policy, cancellationToken));
    }
}
