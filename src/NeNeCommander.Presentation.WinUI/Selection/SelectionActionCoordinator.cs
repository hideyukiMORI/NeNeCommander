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
                await _lanes.DrainAsync();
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

    internal bool Escape(ICommanderProgressObserver observer)
    {
        return !_callbacks.Stopped() && EscapeCurrent(observer);
    }

    private bool EscapeCurrent(ICommanderProgressObserver observer)
    {
        return _ordinary is SelectionOrdinaryRequest ordinary
            ? _pane.TryStartIntent(UserIntent.Escape, token => InterruptOrdinaryAsync(ordinary, observer, token))
            : _pane.HasOwnedWork && State is SelectionClosed or CommandPaletteOpen
            ? InterruptPane(observer)
            : EscapeSelection(observer);
    }

    private bool InterruptPane(ICommanderProgressObserver observer)
    {
        return _pane.TryStartIntent(UserIntent.Escape,
            token => RenderActionAsync(() => _commander.HandleAsync(UserIntent.Escape, observer, token)));
    }

    private Task InterruptOrdinaryAsync(SelectionOrdinaryRequest ordinary, ICommanderProgressObserver observer,
        CancellationToken cancellationToken)
    {
        ordinary.Cancelled = true;
        return RenderActionAsync(() => _commander.HandleAsync(UserIntent.Escape, observer, cancellationToken));
    }

    private bool EscapeSelection(ICommanderProgressObserver observer)
    {
        return State switch
        {
            PendingSelectionAction pending => _pane.TryStartIntent(UserIntent.Escape, _ => CancelPendingAsync(pending)),
            SelectionPickerOpen open => _pane.TryStart(_ => CancelOpenAsync(open)),
            SelectionClosed or CommandPaletteOpen => Ordinary(UserIntent.Escape, observer),
            _ => false,
        };
    }

    private Task CancelPendingAsync(PendingSelectionAction pending)
    {
        _commander.Selection.CancelSelection(pending);
        return Task.CompletedTask;
    }

    private async Task CancelOpenAsync(SelectionPickerOpen open)
    {
        _commander.Selection.CancelSelection(open);
        try
        {
            await _lanes.DrainAsync();
        }
        finally
        {
            CompleteCancelled();
        }
    }

    private void CompleteCancelled()
    {
        if (State is SelectionCancelling cancelling)
        {
            _commander.Selection.CompleteSelectionCancellation(cancelling);
        }
    }

    internal bool Ordinary(UserIntent intent, ICommanderProgressObserver observer)
    {
        if (intent == UserIntent.Escape &&
            (_pane.HasOwnedWork || State is SelectionPickerOpen or PendingSelectionAction or SelectionCancelling))
        {
            return Escape(observer);
        }
        _callbacks.Reconcile();
        return !_callbacks.Stopped() && !_pane.HasOwnedWork && _pane.Fault is null && _lanes.Available &&
            State is SelectionClosed or CommandPaletteOpen && _pane.TryStartIntent(intent, token => OrdinaryAsync(intent, observer, token));
    }

    private async Task OrdinaryAsync(UserIntent intent, ICommanderProgressObserver observer, CancellationToken cancellationToken)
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
                    await _lanes.DrainAsync();
                    return;
                }
            }
            else
            {
                await _lanes.DrainAsync();
            }
            if (_callbacks.Stopped() || cancellationToken.IsCancellationRequested || pending.Cancelled ||
                !pending.Retains(_commander.Current))
            {
                return;
            }
            await RenderActionAsync(() => _commander.HandleAsync(intent, observer, cancellationToken));
        }
        finally
        {
            _ordinary = null;
        }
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
