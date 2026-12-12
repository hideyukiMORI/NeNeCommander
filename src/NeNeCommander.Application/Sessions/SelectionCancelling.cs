namespace NeNeCommander.Application.Sessions;
/// <summary>Retains the original picker and any admitted action until cancellation drain completes.</summary>
public sealed record SelectionCancelling : SelectionState
{
    private SelectionCancelling(SelectionPickerOpen open, PendingSelectionAction? pending = null) { Open = open; Pending = pending; }
    internal static SelectionCancelling Create(SelectionPickerOpen open, PendingSelectionAction? pending = null)
    {
        return new SelectionCancelling(open, pending);
    }
    /// <summary>Gets the immutable source identity retained while owned work drains.</summary>
    public SelectionSource Source => Open.Source;

    internal SelectionPickerOpen Open { get; }
    internal PendingSelectionAction? Pending { get; }
    private protected override void RestrictDerivation() { }
}
