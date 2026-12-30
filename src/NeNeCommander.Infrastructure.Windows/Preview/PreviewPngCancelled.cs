namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed record PreviewPngCancelled<T> : PreviewPngOutcome<T> where T : notnull;
