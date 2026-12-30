using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal abstract record PreviewIoOutcome<T>
    where T : notnull
{
    private protected PreviewIoOutcome()
    {
    }

    internal static PreviewIoOutcome<T> Succeeded(T value)
    {
        return PreviewIoSucceeded<T>.Create(value);
    }

    internal static PreviewIoOutcome<T> Refused(ContentPreviewReadOutcome outcome)
    {
        return PreviewIoRefused<T>.Create(outcome);
    }
}
