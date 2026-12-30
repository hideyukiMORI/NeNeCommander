using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed record PreviewIoRefused<T> : PreviewIoOutcome<T> where T : notnull
{
    private PreviewIoRefused(ContentPreviewReadOutcome outcome)
    {
        Outcome = outcome;
    }

    internal ContentPreviewReadOutcome Outcome { get; }

    internal static PreviewIoRefused<T> Create(ContentPreviewReadOutcome outcome)
    {
        return new PreviewIoRefused<T>(outcome);
    }
}
