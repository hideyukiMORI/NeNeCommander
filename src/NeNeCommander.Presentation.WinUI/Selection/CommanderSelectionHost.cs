using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Search;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Selection;

// The shared host coordinates owned work around CommanderSelectionCommands. It does not
// dispatch candidates itself, mirror Application state, or put decisions in the view.
internal sealed class CommanderSelectionHost
{
    private readonly CommanderSession _commander;
    private readonly AsyncWorkOwner _pane;
    private readonly SelectionHostRendering _rendering;
    private readonly SelectionWorkLanes _lanes;
    private readonly SelectionActionCoordinator _actions;
    private readonly SynchronizationContext _context;
    private Task<WorkDrainState>? _stop;

    internal CommanderSelectionHost(CommanderSession commander, AsyncWorkOwner pane,
        SelectionWorkContent content, SelectionHostRendering rendering)
    {
        _context = SynchronizationContext.Current ?? throw new InvalidOperationException("A serialized selection context is required.");
        _commander = commander;
        _pane = pane;
        _rendering = rendering;
        _lanes = new SelectionWorkLanes(commander.Selection, content,
            new SelectionHostRendering(PublishViewAsync, InvalidateView, rendering.Defect), IsContentCurrent);
        _actions = new SelectionActionCoordinator(commander, pane, _lanes,
            new SelectionActionCallbacks(() => _stop is not null, PublishViewAsync, Reconcile));
    }

    internal Exception? RankingFailure => _lanes.RankingFailure;
    internal Exception? PreviewFailure => _lanes.PreviewFailure;
    internal SelectionState State => _commander.Current.Scopes.Selection;
    internal SelectionResults? Results => _commander.Selection.CurrentSelectionResults;
    internal SelectionPreviewPublication? CurrentPreview =>
        _lanes.Preview is SelectionPreviewPublication publication && IsContentCurrent(publication.Request) ? publication : null;
    internal PanePreviewReceipt? CurrentPanePreview =>
        _lanes.PreviewRequest is PanePreviewRequest request && IsContentCurrent(request) ? request.Receipt : null;
    private bool WorkersAvailable => _stop is null && !_pane.HasOwnedWork && _pane.Fault is null && _lanes.Available;

    internal SelectionObservation Observe()
    {
        AssertContext();
        SelectionState state = State;
        SelectionQueryObservation query = new SelectionQueryInactive();
        if (state is SelectionPickerOpen open)
        {
            SelectionResults? results = Results;
            query = RankingFailure is not null ? new SelectionQueryWorkerFailed() :
                results is not null && ReferenceEquals(results.Query, open.Query) ? new SelectionQueryReady(results) :
                new SelectionQueryWaiting();
        }
        return new SelectionObservation(state, query, ObservePreview());
    }

    private SelectionPreviewObservation ObservePreview()
    {
        return _stop is not null
            ? new SelectionPreviewAbsent()
            : PreviewFailure is not null
            ? new SelectionPreviewWorkerFailed()
            : _lanes.PreviewRequest is not SelectionPreviewRequest request || !IsContentCurrent(request)
            ? new SelectionPreviewAbsent()
            : SelectionPreviewObservation.FromRead(CurrentPreview?.Content);
    }

    internal SelectionPickerOpen? Open(SelectionSourceKind kind, Func<SelectionSource, Func<SelectionCandidate, string>> labels)
    {
        AssertContext();
        Reconcile();
        if (!WorkersAvailable || State is not SelectionClosed ||
            _commander.Selection.OpenSelection(kind) is not SelectionPickerOpen open)
        {
            return null;
        }
        EndFollowing();
        try
        {
            _lanes.InvalidatePreview();
            // Retiring the previous publication can reenter Stop before ranking starts.
            if (_stop is not null || !ReferenceEquals(State, open))
            {
                return null;
            }
            if (!_lanes.Available)
            {
                CancelSource(open);
                return null;
            }
            SelectionRankingSource source = SelectionRankingSource.Create(open.Source, labels(open.Source));
            // Label callbacks can synchronously stop this host or replace its selection.
            if (_stop is not null || !ReferenceEquals(State, open))
            {
                CancelSource(open);
                return null;
            }
            _lanes.Start(open, source);
            return ReferenceEquals(State, open) ? open : null;
        }
        catch
        {
            CancelSource(open);
            throw;
        }
    }

    internal SelectionPickerOpen? SwitchSource(SelectionPickerOpen expected, SelectionSourceKind kind,
        Func<SelectionSource, Func<SelectionCandidate, string>> labels)
    {
        AssertContext();
        Reconcile();
        if (!WorkersAvailable || !_lanes.QueryAvailable || !ReferenceEquals(expected.Source, _lanes.Source?.Source) ||
            _commander.Selection.SwitchSelectionSource(expected, kind) is not SelectionPickerOpen next)
        {
            return null;
        }
        try
        {
            // Bind the replacement before retiring a preview can synchronously repaint the picker.
            SelectionRankingSource source = SelectionRankingSource.Create(next.Source, labels(next.Source));
            if (ReferenceEquals(State, next))
            {
                _lanes.InvalidateSource();
            }
            if (_stop is null && ReferenceEquals(State, next) && _lanes.ReplaceSource(next, source))
            {
                return ReferenceEquals(State, next) ? next : null;
            }
            CancelSource(next);
            return null;
        }
        catch
        {
            CancelSource(next);
            throw;
        }
    }

    private void CancelSource(SelectionPickerOpen expected)
    {
        if (State is SelectionPickerOpen current && ReferenceEquals(current.Source, expected.Source))
        {
            _commander.Selection.CancelSelection(current);
        }
        Reconcile();
    }

    internal SelectionPickerOpen? Query(SelectionPickerOpen expected, string text)
    {
        AssertContext();
        if (_stop is not null || _pane.HasOwnedWork || !ReferenceEquals(State, expected) ||
            !ReferenceEquals(expected.Source, _lanes.Source?.Source))
        {
            return null;
        }
        if (_commander.Selection.ChangeSelectionQuery(expected, text) is not SelectionPickerOpen next)
        {
            Reconcile();
            return null;
        }
        _lanes.InvalidatePreview();
        if (!ReferenceEquals(State, next) || _stop is not null)
        {
            return null;
        }
        if (!_lanes.QueryAvailable)
        {
            CancelSource(next);
            return null;
        }
        return _lanes.OfferQuery(next) && ReferenceEquals(State, next) ? next : null;
    }

    internal bool SelectPreview(SelectionPickerOpen open, SelectionResults results, SelectionCandidate candidate)
    {
        AssertContext();
        if (_stop is not null || _pane.HasOwnedWork ||
            !ReferenceEquals(open.Source, _lanes.Source?.Source) || !_lanes.QueryAvailable)
        {
            return false;
        }
        if (!_commander.Selection.CanPreviewSelection(open, results, candidate))
        {
            if (candidate is DescendantSelectionCandidate && _commander.Selection.CanBeginSelection(open, results, candidate))
            {
                _lanes.InvalidatePreview();
            }
            return false;
        }
        return OfferPickerPreview(open, results, candidate);
    }

    private bool OfferPickerPreview(SelectionPickerOpen open, SelectionResults results, SelectionCandidate candidate)
    {
        if (_lanes.PreviewRequest is PickerPreviewRequest existing && existing.Retains(open, candidate))
        {
            return true;
        }
        PickerPreviewRequest request = new(open, results, candidate);
        return _lanes.OfferPreview(request) && IsContentCurrent(request);
    }

    internal PaneSide ActiveSide => _commander.Current.Panes.ActiveSide;

    internal bool FollowingPreview { get; private set; }

    internal void ToggleFollowingPreview()
    {
        AssertContext();
        if (FollowingPreview)
        {
            EndFollowing();
            if (_lanes.PreviewRequest is PanePreviewRequest)
            {
                _lanes.InvalidatePreview();
            }
            return;
        }
        _pane.CompleteSuccessfulRun();
        if (WorkersAvailable && _commander.Selection.PanePreviewContextAvailable)
        {
            FollowingPreview = true;
            _pane.Settled += OnPaneSettled;
            RefreshFollowingPreview();
        }
    }

    private void EndFollowing()
    {
        FollowingPreview = false;
        _pane.Settled -= OnPaneSettled;
    }

    private void OnPaneSettled()
    {
        if (FollowingPreview && _stop is null)
        {
            SelectionWorkFaults faults = new();
            faults.Capture(InvalidateView);
            if (faults.HasFailures)
            {
                EndFollowing();
                _rendering.Defect(faults.CreateFailure());
            }
        }
    }

    internal void RefreshFollowingPreview()
    {
        AssertContext();
        if (FollowingPreview && CurrentPanePreview is null)
        {
            _ = OfferPanePreview();
        }
    }

    internal bool RequestPanePreview()
    {
        AssertContext();
        _pane.CompleteSuccessfulRun();
        Reconcile();
        if (!OfferPanePreview())
        {
            return false;
        }
        EndFollowing();
        return true;
    }

    private bool OfferPanePreview()
    {
        if (!WorkersAvailable || _commander.Selection.CapturePanePreview() is not PanePreviewReceipt receipt)
        {
            return false;
        }
        PanePreviewRequest request = new(receipt);
        return _lanes.OfferPreview(request) && IsContentCurrent(request);
    }

    internal bool DismissPanePreview(PanePreviewReceipt expected)
    {
        AssertContext();
        ArgumentNullException.ThrowIfNull(expected);
        if (_stop is not null || _lanes.PreviewRequest is not PanePreviewRequest request ||
            !ReferenceEquals(request.Receipt, expected))
        {
            return false;
        }
        EndFollowing();
        _lanes.InvalidatePreview();
        return true;
    }

    private bool IsContentCurrent(SelectionPreviewRequest request)
    {
        return _stop is null && (request is not PanePreviewRequest || !_pane.HasOwnedWork) &&
            request.IsCurrent(_commander.Selection);
    }

    internal bool Submit(SelectionPickerOpen open, SelectionResults results,
        SelectionCandidate candidate, ICommanderProgressObserver observer)
    {
        AssertContext();
        return _actions.Submit(open, results, candidate, observer);
    }

    internal bool Ordinary(UserIntent intent, Func<CancellationToken, Task> dispatch)
    {
        AssertContext();
        ArgumentNullException.ThrowIfNull(dispatch);
        return _actions.Ordinary(intent, dispatch);
    }

    internal bool Escape(Func<CancellationToken, Task> dispatch)
    {
        AssertContext();
        ArgumentNullException.ThrowIfNull(dispatch);
        return _actions.Escape(dispatch);
    }

    internal void Reconcile()
    {
        AssertContext();
        if (State is not SelectionPickerOpen open || !ReferenceEquals(open.Source, _lanes.Source?.Source) || _stop is not null)
        {
            _lanes.RetireProjection();
        }
        if (_stop is not null)
        {
            return;
        }
        if (_lanes.PreviewRequest is SelectionPreviewRequest request && !IsContentCurrent(request))
        {
            _lanes.InvalidatePreview();
        }
        if (_stop is not null)
        {
            return;
        }
        if (State is SelectionClosed)
        {
            _lanes.RequestRankStop();
        }
        if (_commander.Selection.ReconcileSelection() is SelectionCancelling cancelling)
        {
            _lanes.RequestStop();
            _ = _pane.TryStart(_ => CompleteCancellationAsync(cancelling));
        }
    }

    private async Task CompleteCancellationAsync(SelectionCancelling cancelling)
    {
        try
        {
            _ = await _lanes.DrainAsync();
        }
        finally
        {
            _commander.Selection.CompleteSelectionCancellation(cancelling);
        }
        await PublishViewAsync();
    }

    internal Task<WorkDrainState> StopAsync(Func<Task> finalize)
    {
        AssertContext();
        if (_stop is not null)
        {
            return _stop;
        }
        SelectionWorkFaults faults = new();
        TaskCompletionSource<Task<WorkDrainState>> admitted = new(TaskCreationOptions.RunContinuationsAsynchronously);
        _stop = StopCoreAsync(admitted.Task, faults, finalize);
        EndFollowing();
        _commander.Selection.StopSelection();
        _lanes.RetireProjection();
        admitted.SetResult(faults.DrainAsync(_pane.StopAsync, _lanes.DrainAsync));
        return _stop;
    }

    private static async Task<WorkDrainState> StopCoreAsync(
        Task<Task<WorkDrainState>> admitted, SelectionWorkFaults faults, Func<Task> finalize)
    {
        WorkDrainState state = await await admitted;
        await faults.ObserveAsync(finalize);
        faults.ThrowIfAny();
        return state;
    }

    private async Task PublishViewAsync()
    {
        if (_stop is not null)
        {
            return;
        }
        Reconcile();
        if (_stop is null)
        {
            await SelectionWorkFaults.AwaitCallbackAsync(_rendering.Publish);
        }
    }

    private void InvalidateView()
    {
        if (_stop is null)
        {
            Reconcile();
            if (_stop is null)
            {
                _rendering.Invalidate();
            }
        }
    }

    private void AssertContext()
    {
        if (!ReferenceEquals(SynchronizationContext.Current, _context))
        {
            throw new InvalidOperationException("Selection host requires its owning context.");
        }
    }
}
