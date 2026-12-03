using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed record WindowsPreviewImageRequest
{
    private WindowsPreviewImageRequest(PreviewPngShape shape, ContentPreviewPolicy policy)
    {
        Shape = shape;
        Policy = policy;
    }

    internal PreviewPngShape Shape { get; }
    internal ContentPreviewPolicy Policy { get; }

    internal static WindowsPreviewImageRequest Create(PreviewPngShape shape, ContentPreviewPolicy policy)
    {
        return new WindowsPreviewImageRequest(shape, policy);
    }
}
