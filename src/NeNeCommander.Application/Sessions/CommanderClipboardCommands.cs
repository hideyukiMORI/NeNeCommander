using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Sessions;

/// <summary>Rechecks the owning session and its exact displayed list before each clipboard operation.</summary>
public sealed class CommanderClipboardCommands
{
    private readonly DualPaneSession _panes;
    private readonly Func<bool> _anotherScopeOwnsInput;

    internal CommanderClipboardCommands(DualPaneSession panes, Func<bool> anotherScopeOwnsInput)
    {
        _panes = panes;
        _anotherScopeOwnsInput = anotherScopeOwnsInput;
    }

    /// <summary>Checks session ownership before mapping. Native list focus and IME ownership remain with the host.</summary>
    /// <param name="expected">The exact snapshot rendered by the focused file list.</param>
    /// <returns>Whether this list currently owns input. Publication and acquisition recheck it on entry.</returns>
    public bool CanUseFileClipboard(PaneSnapshot expected)
    {
        ArgumentNullException.ThrowIfNull(expected);
        DualPaneSnapshot panes = _panes.Current;
        return !_anotherScopeOwnsInput() && panes.CanInteractWithPanes &&
            ReferenceEquals(panes.Of(panes.ActiveSide), expected) && expected.Content is PaneContentListed;
    }

    /// <summary>Publishes through the sole pane owner after rechecking the displayed list.</summary>
    /// <param name="expected">The exact active listing captured by the input mapper.</param>
    /// <param name="port">The session's clipboard transport.</param>
    /// <param name="preference">Copy or session-local Cut. Neither authorizes source removal.</param>
    /// <param name="cancellationToken">Cancels pending work without undoing a submission.</param>
    /// <returns>The publication outcome, including refusal for a displaced input owner.</returns>
    public Task<FileClipboardPublication> PublishFilesAsync(
        PaneSnapshot expected, IFileClipboardPort port, OperationKind preference, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(port);
        ArgumentNullException.ThrowIfNull(preference);
        return CanUseFileClipboard(expected)
            ? _panes.PublishAsync(port, preference, cancellationToken)
            : Task.FromResult(FileClipboardPublication.Refused);
    }

    /// <summary>Acquires once for the displayed active destination and delegates transfer to the gateway.</summary>
    /// <param name="expected">The exact active listing captured by the input mapper.</param>
    /// <param name="port">The session's clipboard transport.</param>
    /// <param name="observer">Receives progress on the owning session.</param>
    /// <param name="cancellationToken">Cancels pending acquisition or transfer without rolling back effects.</param>
    /// <returns>The pane decision, or the current panes without acquisition if ownership changed.</returns>
    public Task<DualPaneSnapshot> PasteFilesAsync(
        PaneSnapshot expected, IFileClipboardPort port, ICommanderProgressObserver observer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(port);
        ArgumentNullException.ThrowIfNull(observer);
        return CanUseFileClipboard(expected)
            ? _panes.PasteAsync(port, observer, cancellationToken)
            : Task.FromResult(_panes.Current);
    }
}
