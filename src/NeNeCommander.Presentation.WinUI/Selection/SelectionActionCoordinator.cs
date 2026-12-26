using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class SelectionActionCoordinator
{
    private readonly CommanderSession _commander;
    private readonly AsyncWorkOwner _pane;
    private readonly SelectionWorkLanes _lanes;
    private readonly SelectionActionCallbacks _callbacks;
    private SelectionOrdinaryRequest? _ordinary;

    internal SelectionActionCoordinator(CommanderSession commander, AsyncWorkOwner pane,
        SelectionWorkLanes lanes, SelectionActionCallbacks callbacks)
    {
        _commander = commander;
        _pane = pane;
        _lanes = lanes;
        _callbacks = callbacks;
    }

    private SelectionState State => _commander.Current.Scopes.Selection;

    internal bool Submit(SelectionPickerOpen open, SelectionResults results,
        SelectionCandidate candidate, ICommanderProgressObserver observer)
    {
        if (_callbacks.Stopped() || !_commander.Selection.CanBeginSelection(open, results, candidate))
        {
            return false;
        }
        bool admitted = false;
        bool started = _pane.TryStart(async token =>
        {
            PendingSelectionAction? pending = _commander.Selection.BeginSelection(open, results, candidate);
            if (pending is null)
            {
                return;
            }
            admitted = true;
            try
            {
                WorkDrainState state = await _lanes.DrainAsync();
                if (state == WorkDrainState.TaskDefectObserved)
                {
                    _commander.Selection.CancelSelection(pending);
                    CompleteCancelled();
                    return;
                }
                await RenderActionAsync(() => _commander.CompleteSelectionAsync(pending, observer, token));
            }
            catch
            {
                _commander.Selection.CancelSelection(pending);
                CompleteCancelled();
                throw;
            }
        });
        return started && admitted;
    }

    internal bool Escape(Func<CancellationToken, Task> dispatch)
    {
        return !_callbacks.Stopped() && EscapeCurrent(dispatch);
    }

    private bool EscapeCurrent(Func<CancellationToken, Task> dispatch)
    {
        return _ordinary is SelectionOrdinaryRequest ordinary
            ? _pane.TryStartIntent(UserIntent.Escape, token => InterruptOrdinaryAsync(ordinary, dispatch, token))
            : _pane.HasOwnedWork && State is SelectionClosed or CommandPaletteOpen
            ? InterruptPane(dispatch)
            : EscapeSelection(dispatch);
    }

    private bool InterruptPane(Func<CancellationToken, Task> dispatch)
    {
        return _pane.TryStartIntent(UserIntent.Escape,
            token => DispatchAsync(dispatch, token));
    }

    private static Task InterruptOrdinaryAsync(SelectionOrdinaryRequest ordinary, Func<CancellationToken, Task> dispatch,
        CancellationToken cancellationToken)
    {
        ordinary.Cancelled = true;
        return DispatchAsync(dispatch, cancellationToken);
    }

    private bool EscapeSelection(Func<CancellationToken, Task> dispatch)
    {
        return State switch
        {
            PendingSelectionAction pending => _pane.TryStartIntent(UserIntent.Escape, _ => CancelPendingAsync(pending)),
            SelectionPickerOpen open => _pane.TryStart(_ => CancelOpenAsync(open)),
            SelectionClosed or CommandPaletteOpen => Ordinary(UserIntent.Escape, dispatch),
            _ => false,
        };
    }

    private Task CancelPendingAsync(PendingSelectionAction pending)
    {
        _commander.Selection.CancelSelection(pending);
        // The pending identity check can outlive Escape. Publish cancellation while that work still drains.
        return _callbacks.Render();
    }

    private async Task CancelOpenAsync(SelectionPickerOpen open)
    {
        _commander.Selection.CancelSelection(open);
        try
        {
            _ = await _lanes.DrainAsync();
        }
        finally
        {
            CompleteCancelled();
        }
        await _callbacks.Render();
    }

    private void CompleteCancelled()
    {
        if (State is SelectionCancelling cancelling)
        {
            _commander.Selection.CompleteSelectionCancellation(cancelling);
        }
    }

    internal bool Ordinary(UserIntent intent, Func<CancellationToken, Task> dispatch)
    {
        if (intent == UserIntent.Escape &&
            (_pane.HasOwnedWork || State is SelectionPickerOpen or PendingSelectionAction or SelectionCancelling))
        {
            return Escape(dispatch);
        }
        _callbacks.Reconcile();
        return !_callbacks.Stopped() && !_pane.HasOwnedWork && _pane.Fault is null && _lanes.Available &&
            State is SelectionClosed or CommandPaletteOpen && _pane.TryStartIntent(intent, token => OrdinaryAsync(intent, dispatch, token));
    }

    private async Task OrdinaryAsync(UserIntent intent, Func<CancellationToken, Task> dispatch, CancellationToken cancellationToken)
    {
        SelectionOrdinaryRequest pending = new(_commander.Current);
        _ordinary = pending;
        try
        {
            if (IsPaneMovement(intent))
            {
                _lanes.InvalidatePreview();
                if (!_lanes.Available)
                {
                    _ = await _lanes.DrainAsync();
                    return;
                }
            }
            else
            {
                WorkDrainState state = await _lanes.DrainAsync();
                if (state == WorkDrainState.TaskDefectObserved)
                {
                    return;
                }
            }
            if (_callbacks.Stopped() || cancellationToken.IsCancellationRequested || pending.Cancelled ||
                !pending.Retains(_commander.Current))
            {
                return;
            }
            await DispatchAsync(dispatch, cancellationToken);
        }
        finally
        {
            _ordinary = null;
        }
    }

    // The original host callback retains filter completion, pointer receipts and rendering.
    // This wrapper owns its whole task, including all fault objects and ordinary cancellation.
    private static async Task DispatchAsync(Func<CancellationToken, Task> dispatch, CancellationToken cancellationToken)
    {
        Task work = dispatch(cancellationToken);
        ArgumentNullException.ThrowIfNull(work);
        await work.ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext | ConfigureAwaitOptions.SuppressThrowing);
        if (work.Exception is AggregateException failure)
        {
            throw failure;
        }
        await work;
    }

    private bool IsPaneMovement(UserIntent intent)
    {
        return _commander.Selection.PanePreviewContextAvailable &&
            (intent == UserIntent.MoveNext || intent == UserIntent.MovePrevious || intent == UserIntent.FocusFirst ||
             intent == UserIntent.FocusLast || intent == UserIntent.MoveHalfPageDown ||
             intent == UserIntent.MoveHalfPageUp || intent == UserIntent.ActivateOtherPane);
    }

    private async Task RenderActionAsync(Func<Task<CommanderSnapshot>> start)
    {
        Task<CommanderSnapshot> work = start();
        _ = await CommanderRenderWork.AwaitAsync(work, _callbacks.Render);
        await _callbacks.Render();
    }
}
