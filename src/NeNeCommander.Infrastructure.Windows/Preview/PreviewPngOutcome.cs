using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal abstract record PreviewPngOutcome<T>
    where T : notnull
{
    private protected PreviewPngOutcome()
    {
    }

    internal static PreviewPngOutcome<T> Accepted(T value)
    {
        return PreviewPngAccepted<T>.Create(value);
    }

    internal static PreviewPngOutcome<T> Refused(ContentPreviewContent content)
    {
        return PreviewPngRefused<T>.Create(content);
    }

    internal static PreviewPngOutcome<T> Cancelled { get; } = new PreviewPngCancelled<T>();
}
