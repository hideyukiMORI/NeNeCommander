using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed record PreviewPngRefused<T> : PreviewPngOutcome<T> where T : notnull
{
    private PreviewPngRefused(ContentPreviewContent content)
    {
        Content = content;
    }

    internal ContentPreviewContent Content { get; }

    internal static PreviewPngRefused<T> Create(ContentPreviewContent content)
    {
        return new PreviewPngRefused<T>(content);
    }
}
