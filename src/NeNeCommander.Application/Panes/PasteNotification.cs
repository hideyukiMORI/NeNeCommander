namespace NeNeCommander.Application.Panes;

/// <summary>Result of a clipboard advisory, independent of file effects.</summary>
public abstract record PasteNotification
{
    /// <summary>Restricts concrete outcomes to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    private PasteNotification()
    {
    }

    /// <summary>Gets the acknowledgment for an accepted advisory.</summary>
    public static PasteNotification Delivered { get; } = new DeliveredCase();

    /// <summary>Gets a known refusal with no delivery.</summary>
    public static PasteNotification Refused { get; } = new RefusedCase();

    /// <summary>Gets an indeterminate delivery that must not be retried.</summary>
    public static PasteNotification Uncertain { get; } = new UncertainCase();

    private sealed record DeliveredCase : PasteNotification
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record RefusedCase : PasteNotification
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record UncertainCase : PasteNotification
    {
        private protected override void RestrictDerivation()
        {
        }
    }
}
