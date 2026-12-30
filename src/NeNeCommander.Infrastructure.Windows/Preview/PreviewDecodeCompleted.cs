using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed record PreviewDecodeCompleted : PreviewDecodeOutcome
{
    private PreviewDecodeCompleted(ContentPreviewContent content)
    {
        Content = content;
    }

    internal ContentPreviewContent Content { get; }

    internal static PreviewDecodeCompleted Create(ContentPreviewContent content)
    {
        return new PreviewDecodeCompleted(content);
    }
}
