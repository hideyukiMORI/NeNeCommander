namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed record PreviewPngAccepted<T> : PreviewPngOutcome<T> where T : notnull
{
    private PreviewPngAccepted(T value)
    {
        Value = value;
    }

    internal T Value { get; }

    internal static PreviewPngAccepted<T> Create(T value)
    {
        return new PreviewPngAccepted<T>(value);
    }
}
