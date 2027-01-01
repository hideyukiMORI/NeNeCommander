using System;
using NeNeCommander.Presentation.WinUI.Lifecycle;
using System.Threading;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation.Collections;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.App.Views;

// One window-local owner. Only reference identity can qualify an internal drag.
internal sealed class PaneDragHost
{
    private const string Marker = "NeNeCommander.CurrentGesture";
    private bool _stopped;
    private readonly CommanderDragCommands _commands;
    private readonly Func<PaneDrop, Func<CancellationToken, Task>, bool> _ordinary;
    private readonly Func<PaneDrop, CancellationToken, Task> _render;
    private PropertySet? _marker;

    internal PaneDragHost(CommanderDragCommands commands, Func<PaneDrop, Func<CancellationToken, Task>, bool> ordinary,
        Func<PaneDrop, CancellationToken, Task> render, Action<Exception> defectObserver)
    {
        Work = new AsyncWorkOwner(defectObserver);
        _commands = commands;
        _ordinary = ordinary;
        _render = render;
    }

    internal AsyncWorkOwner Work { get; }
    internal DualPaneSnapshot? Current => _stopped ? null : _commands.Current;
    internal PaneDrag? Origin { get; private set; }

    internal async Task<bool> StartAsync(PaneSide side, NeNeCommander.Application.Directories.DirectoryEntry row, DataPackage data, CancellationToken token)
    {
        if (Current is null || _marker is not null)
        {
            return false;
        }
        PropertySet marker = [];
        _marker = marker;
        PaneDrag? origin = await _commands.PrepareDragAsync(side, row, token);
        if (origin is null || token.IsCancellationRequested ||
            !await WindowsDragStorage.PublishAsync(origin, data, token) ||
            Current is not DualPaneSnapshot current || !origin.Matches(current) || !ReferenceEquals(marker, _marker))
        {
            origin?.Retire();
            Retire();
            return false;
        }
        data.Properties[Marker] = marker;
        Origin = origin;
        return true;
    }

    internal bool Admits(DataPackageView data, DualPaneSnapshot current)
    {
        return _marker is null
            ? data.Contains(StandardDataFormats.StorageItems)
            : Origin is not null && Origin.Matches(current) &&
                data.Properties.TryGetValue(Marker, out object? value) && ReferenceEquals(_marker, value);
    }

    internal async Task<bool> DropAsync(DataPackageView data, PaneDropTarget target, OperationKind kind, CancellationToken token)
    {
        PaneDrop? intent = Origin is not null
            ? PaneDrop.Local(Origin, target, kind)
            : await WindowsDragStorage.ReadAsync(data, target, token);
        return intent is not null && Current is not null && await SubmitDropAsync(intent);
    }

    private Task<bool> SubmitDropAsync(PaneDrop intent)
    {
        TaskCompletionSource<bool> result = new(TaskCreationOptions.RunContinuationsAsynchronously);
        return _ordinary(intent, token => CompleteAsync(intent, result, token)) ? result.Task : Task.FromResult(false);
    }

    private async Task CompleteAsync(PaneDrop intent, TaskCompletionSource<bool> result, CancellationToken token)
    {
        OperationActivity? before = Current?.Operation;
        bool completed = false;
        try
        {
            await _render(intent, token);
            completed = Current?.Operation is OperationCompleted after &&
                !ReferenceEquals(before, after) && after.Kind == intent.Kind &&
                after.Outcome.Completion == NeNeCommander.Application.FileOperations.FileOperationCompletionKind.Succeeded;
        }
        finally
        {
            _ = result.TrySetResult(completed);
        }
    }

    internal void Retire()
    {
        Origin?.Retire();
        Origin = null;
        _marker = null;
    }

    internal async Task<WorkDrainState> StopAsync(Func<Task<WorkDrainState>> stop)
    {
        _stopped = true;
        Retire();
        Task<WorkDrainState> pending = Work.StopAsync();
        return WorkDrainState.Combine(await stop(), await pending);
    }
}
