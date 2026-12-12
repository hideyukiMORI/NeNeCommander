namespace NeNeCommander.Infrastructure.Windows.Preview;

internal abstract record PreviewPngBodyPhase
{
    private PreviewPngBodyPhase()
    {
    }

    internal static PreviewPngBodyPhase Metadata { get; } = new MetadataCase();
    internal static PreviewPngBodyPhase Data { get; } = new DataCase();
    internal static PreviewPngBodyPhase End { get; } = new EndCase();

    private sealed record MetadataCase : PreviewPngBodyPhase;
    private sealed record DataCase : PreviewPngBodyPhase;
    private sealed record EndCase : PreviewPngBodyPhase;
}
