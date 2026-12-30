namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed record PreviewIoSucceeded<T> : PreviewIoOutcome<T> where T : notnull
{
    private PreviewIoSucceeded(T value)
    {
        Value = value;
    }

    internal T Value { get; }

    internal static PreviewIoSucceeded<T> Create(T value)
    {
        return new PreviewIoSucceeded<T>(value);
    }
}
