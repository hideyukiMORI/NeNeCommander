using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class WindowsPreviewImageDecoder
{
    private readonly WindowsPreviewNativeApi _native;
    internal WindowsPreviewImageDecoder(WindowsPreviewNativeApi native)
    {
        _native = native;
    }

    internal Task<PreviewDecodeOutcome> DecodeAsync(byte[] input, ContentPreviewPolicy policy, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromResult(PreviewDecodeOutcome.Cancelled);
        }

        if (input.Length > policy.MaximumInputBytes)
        {
            return Task.FromResult(PreviewDecodeOutcome.Completed(ContentPreviewContent.ImageInputLimit));
        }

        byte[] owned = (byte[])input.Clone();
        PreviewPngOutcome<PreviewPngShape> inspection = PreviewPngValidator.Inspect(owned, policy, cancellationToken);
        if (inspection is PreviewPngCancelled<PreviewPngShape>)
        {
            return Task.FromResult(PreviewDecodeOutcome.Cancelled);
        }

        if (inspection is PreviewPngRefused<PreviewPngShape> refused)
        {
            return Task.FromResult(PreviewDecodeOutcome.Completed(refused.Content));
        }

        PreviewPngShape shape = ((PreviewPngAccepted<PreviewPngShape>)inspection).Value;
        return new WindowsPreviewImageRead(WindowsPreviewImageRequest.Create(shape, policy), owned, _native, cancellationToken).RunAsync();
    }
}
