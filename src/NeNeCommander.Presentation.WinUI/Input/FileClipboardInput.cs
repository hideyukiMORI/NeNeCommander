using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Lifecycle;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>Retains one preview owner and submits mapped clipboard input through the window's pane work.</summary>
internal sealed class FileClipboardInput
{
    private readonly CommanderSession _session;
    private readonly IFileClipboardPort _port;
    private readonly ICommanderProgressObserver _observer;
    private readonly Action<OperationStatus> _report;
    private PanePresentation? _pressed;

    internal FileClipboardInput(CommanderSession session, IFileClipboardPort port,
        ICommanderProgressObserver observer, Action<OperationStatus> report)
    {
        _session = session;
        _port = port;
        _observer = observer;
        _report = report;
    }

    // Capture before scroll-host focus restoration. A native editor, composition or deactivation clears it.
    internal void ObservePreview(KeyboardInput input, PanePresentation? focusedList)
    {
        _pressed = input.Context == KeyboardContext.FileList && input.Key == KeyboardKey.Other &&
            input.Modifier == KeyboardModifier.Control && input.RepeatState == KeyRepeatState.Initial &&
            focusedList is not null && _session.CanUseFileClipboard(focusedList.SourceSnapshot)
                ? focusedList : null;
    }

    internal void Reset()
    {
        _pressed = null;
    }

    internal PanePresentation? TakeFocus(PanePresentation? focusedList)
    {
        PanePresentation? pressed = _pressed;
        Reset();
        return ReferenceEquals(pressed, focusedList) ? pressed : null;
    }

    // A rejected start must not consume the character or consult the clipboard.
    internal bool TryStart(MappedFileClipboardAction action, AsyncWorkOwner owner,
        Func<Task<CommanderSnapshot>, Task> renderAfter)
    {
        return _session.CanUseFileClipboard(action.Expected) &&
            owner.TryStart(token => ExecuteAsync(action, renderAfter, token));
    }

    private async Task ExecuteAsync(MappedFileClipboardAction action, Func<Task<CommanderSnapshot>, Task> renderAfter,
        CancellationToken cancellationToken)
    {
        // The owner has reserved the slot. Cancel the prefix before the port can reenter input.
        action.OnAdmitted();
        if (action.Binding == FileClipboardBinding.Paste)
        {
            await renderAfter(SnapshotAfterAsync(_session.PasteFilesAsync(action.Expected, _port, _observer, cancellationToken)));
            return;
        }

        OperationKind preference = action.Binding == FileClipboardBinding.Cut ? OperationKind.Move : OperationKind.Copy;
        Task<FileClipboardPublication> publication = _session.PublishFilesAsync(action.Expected, _port, preference, cancellationToken);
        // Publication restores the earlier pane activity. Render that snapshot before reporting the new result.
        await renderAfter(SnapshotAfterAsync(publication));
        _report(OperationStatus.ForPublication(preference, await publication));
    }

    private async Task<CommanderSnapshot> SnapshotAfterAsync(Task work)
    {
        await work;
        return _session.Current;
    }
}
