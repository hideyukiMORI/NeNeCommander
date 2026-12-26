namespace NeNeCommander.Infrastructure.Windows.Preview;

internal abstract record WindowsPreviewNativeStatus
{
    private WindowsPreviewNativeStatus()
    {
    }

    internal static WindowsPreviewNativeStatus Accepted { get; } = new AcceptedCase();
    internal static WindowsPreviewNativeStatus Refused { get; } = new RefusedCase();

    private sealed record AcceptedCase : WindowsPreviewNativeStatus;
    private sealed record RefusedCase : WindowsPreviewNativeStatus;
}
