namespace NeNeCommander.Application.Panes;

/// <summary>Result of a clipboard advisory, independent of file effects.</summary>
internal abstract record PasteNotification
{
    private PasteNotification()
    {
    }

    internal static PasteNotification Delivered { get; } = new DeliveredCase();
    internal static PasteNotification Refused { get; } = new RefusedCase();
    internal static PasteNotification Uncertain { get; } = new UncertainCase();

    private sealed record DeliveredCase : PasteNotification;
    private sealed record RefusedCase : PasteNotification;
    private sealed record UncertainCase : PasteNotification;
}
