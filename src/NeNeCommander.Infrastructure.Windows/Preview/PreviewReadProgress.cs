namespace NeNeCommander.Infrastructure.Windows.Preview;

internal abstract record PreviewReadProgress
{
    private PreviewReadProgress()
    {
    }

    internal static PreviewReadProgress Continue { get; } = new ContinueCase();
    internal static PreviewReadProgress Eof { get; } = new EofCase();
    internal static PreviewReadProgress ByteCap { get; } = new ByteCapCase();

    private sealed record ContinueCase : PreviewReadProgress;
    private sealed record EofCase : PreviewReadProgress;
    private sealed record ByteCapCase : PreviewReadProgress;
}
