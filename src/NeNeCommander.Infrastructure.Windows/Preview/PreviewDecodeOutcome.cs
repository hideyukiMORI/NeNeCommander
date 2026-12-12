using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal abstract record PreviewDecodeOutcome
{
    private protected PreviewDecodeOutcome()
    {
    }

    internal static PreviewDecodeOutcome Completed(ContentPreviewContent content)
    {
        return PreviewDecodeCompleted.Create(content);
    }

    internal static PreviewDecodeOutcome Cancelled { get; } = new PreviewDecodeCancelled();
}
