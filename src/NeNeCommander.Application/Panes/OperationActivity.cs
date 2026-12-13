namespace NeNeCommander.Application.Panes;

/// <summary>
/// Represents the closed file-operation activity of the dual-pane session: nothing in progress,
/// an operation running, or the typed result of the most recent operation.
/// </summary>
public abstract record OperationActivity
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    private protected OperationActivity()
    {
    }

    /// <summary>Gets the activity when no operation is running and none has been reported.</summary>
    public static OperationActivity Idle { get; } = new OperationIdle();

    internal bool IsRunning => this is OperationRunning || this == ClipboardPending;

    internal static OperationActivity ClipboardPending { get; } = new PendingClipboard();

    private sealed record PendingClipboard : OperationActivity
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record OperationIdle : OperationActivity
    {
        private protected override void RestrictDerivation()
        {
        }
    }
}
