using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Application.Panes;

/// <summary>Owns the gateway attempt, exact conflict continuation and optional paste lifetime for one dual pane.</summary>
internal sealed class PaneOperationSession
{
    private static readonly Action CancelNothingAction = CancelNothing;
    private readonly FileOperationGateway _gateway;
    private readonly Func<DualPaneSnapshot> _snapshot;
    private readonly Action<OperationActivity> _publish;
    private readonly Func<FileOperationRequest, FileOperationOutcome, CancellationToken, Task> _refresh;
    private Action _cancelRunningOperation = CancelNothingAction;
    private PasteAttempt? _paste;
    private PublishedCut? _cut;
    private Task? _clipboardDrain;

    internal PaneOperationSession(
        FileOperationGateway gateway,
        Func<DualPaneSnapshot> snapshot,
        Action<OperationActivity> publish,
        Func<FileOperationRequest, FileOperationOutcome, CancellationToken, Task> refresh)
    {
        ArgumentNullException.ThrowIfNull(gateway);
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(publish);
        ArgumentNullException.ThrowIfNull(refresh);
        _gateway = gateway;
        _snapshot = snapshot;
        _publish = publish;
        _refresh = refresh;
    }

    private DualPaneSnapshot Current => _snapshot();

    // The window has drained admitted pane tasks. A conflict can still hold an uncompleted
    // offer between tasks. Cancel through the original gateway continuation before port teardown.
    internal Task StopClipboardAsync()
    {
        if (_clipboardDrain is not null)
        {
            return _clipboardDrain;
        }

        _cut = null;
        if (_paste is not PasteAttempt paste || Current.Operation is not OperationAwaitingConflict pending)
        {
            _clipboardDrain = Task.CompletedTask;
            return _clipboardDrain;
        }

        // Release can call back into close before StopAsync returns its task. Publish the join first.
        TaskCompletionSource<Task> drain = new(TaskCreationOptions.RunContinuationsAsynchronously);
        _clipboardDrain = drain.Task.Unwrap();
        drain.SetResult(paste.StopAsync(pending));
        return _clipboardDrain;
    }

    internal void Cancel()
    {
        _cancelRunningOperation();
    }

    internal Task<DualPaneSnapshot> ResolveConflictAsync(
        OperationAwaitingConflict awaiting,
        UserIntent intent,
        IDualPaneProgressObserver observer,
        CancellationToken cancellationToken)
    {
        TransferConflictResponse? response = intent == UserIntent.Escape
            ? CancelConflict()
            : intent is ConflictDecisionSubmission submission && ReferenceEquals(submission.ExpectedState, awaiting)
            ? TransferConflictResponse.Create(submission.Decision, submission.Scope)
            : null;
        return response is null
            ? Task.FromResult(Current)
            : _paste is PasteAttempt paste
            ? paste.ResumeAsync(awaiting, response, observer, cancellationToken)
            : RunCancellableAsync(awaiting.Continuation.Request,
                token => ContinueAsync(awaiting, response, observer, token), observer, cancellationToken);
    }

    private static TransferConflictResponse CancelConflict()
    {
        return TransferConflictResponse.Create(TransferConflictDecision.Cancel, TransferConflictScope.Current);
    }

    private async Task<OperationActivity> ContinueAsync(
        OperationAwaitingConflict awaiting,
        TransferConflictResponse response,
        IDualPaneProgressObserver observer,
        CancellationToken cancellationToken)
    {
        _publish(new OperationRunning(
            awaiting.Kind,
            FileOperationProgress.Create(0, awaiting.Continuation.Sources.Count)));
        FileOperationOutcome outcome = await _gateway.ResumeAsync(
            awaiting.Continuation, response, new ProgressRelay(this, awaiting.Kind, observer), cancellationToken);
        return Result(awaiting.Kind, awaiting.Continuation.Request, outcome);
    }

    internal async Task<FileClipboardPublication> PublishAsync(
        IFileClipboardPort port, OperationKind preference, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(port);
        DualPaneSnapshot snapshot = Current;
        if (_clipboardDrain is not null || cancellationToken.IsCancellationRequested ||
            FileClipboardOffer.Capture(snapshot, preference) is not FileClipboardOffer offer)
        {
            return FileClipboardPublication.Refused;
        }

        using CancellationTokenSource owned = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _cancelRunningOperation = owned.Cancel;
        _publish(OperationActivity.ClipboardPending);
        _cut = null;
        try
        {
            FileCutSnapshot snapshotAtCut = offer.Preference == OperationKind.Move
                ? await _gateway.CaptureCutAsync(offer.Sources, owned.Token)
                : FileCutSnapshot.Empty;
            if (offer.Preference == OperationKind.Move && snapshotAtCut.IsEmpty)
            {
                return FileClipboardPublication.Refused;
            }
            PublishedCut? pending = snapshotAtCut.IsEmpty ? null : new PublishedCut(port, snapshotAtCut);
            FileClipboardPublication result = await port.PublishAsync(offer.Sources, offer.Preference, owned.Token, pending?.Origin);
            return CompletePublication(pending, result, owned.Token);
        }
        catch (OperationCanceledException) when (owned.IsCancellationRequested)
        {
            // Once the port has started, cancellation alone does not establish non-delivery.
            return FileClipboardPublication.Uncertain;
        }
        finally
        {
            _cancelRunningOperation = CancelNothingAction;
            _publish(snapshot.Operation);
        }
    }

    private FileClipboardPublication CompletePublication(
        PublishedCut? pending, FileClipboardPublication result, CancellationToken cancellationToken)
    {
        if (pending is not null && result == FileClipboardPublication.Published)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return FileClipboardPublication.CutNotRetained;
            }
            _cut = pending;
        }
        return result;
    }

    internal Task PrepareDragAsync(PaneDrag drag, CancellationToken cancellationToken)
    {
        return drag.PrepareAsync(_gateway, cancellationToken);
    }

    internal Task<DualPaneSnapshot> PasteAsync(
        IFileClipboardPort port, IDualPaneProgressObserver observer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(port);
        ArgumentNullException.ThrowIfNull(observer);
        if (_clipboardDrain is not null || cancellationToken.IsCancellationRequested ||
            FilePasteDestination.Capture(Current) is not FilePasteDestination target)
        {
            return Task.FromResult(Current);
        }
        _paste = new PasteAttempt(this, target, observer, cancellationToken);
        return _paste.BeginAsync(port);
    }

    internal Task<DualPaneSnapshot> StartAsync(
        OperationKind kind,
        FileOperationRequestCreation creation,
        IDualPaneProgressObserver observer,
        CancellationToken cancellationToken)
    {
        if (creation is FileOperationRequestRejected rejected)
        {
            _publish(new OperationRequestRejected(kind, rejected.Kind));
            return Task.FromResult(Current);
        }

        FileOperationRequest request = ((FileOperationRequestAccepted)creation).Request;
        return RunCancellableAsync(request,
            token => ExecuteAsync(kind, request, observer, token), observer, cancellationToken);
    }

    private async Task<OperationActivity> ExecuteAsync(
        OperationKind kind,
        FileOperationRequest request,
        IDualPaneProgressObserver observer,
        CancellationToken cancellationToken)
    {
        _publish(new OperationRunning(kind, FileOperationProgress.Create(0, request.Sources.Count)));
        FileOperationOutcome outcome = await _gateway.ExecuteAsync(
            request, new ProgressRelay(this, kind, observer), cancellationToken);
        return Result(kind, request, outcome);
    }

    private static OperationActivity Result(OperationKind kind, FileOperationRequest request, FileOperationOutcome outcome)
    {
        return request is DeleteRequest unconfirmed && outcome.Failure == FileOperationFailureKind.ConfirmationRequired
            ? new OperationAwaitingConfirmation(unconfirmed)
            : outcome.Conflicts is ConflictSet conflicts && outcome.Continuation is TransferContinuation continuation
                ? new OperationAwaitingConflict(kind, conflicts, continuation)
                : new OperationCompleted(kind, outcome);
    }

    // Ordinary operations own Escape until the decision can be published. Paste owns it through refresh.
    private async Task<DualPaneSnapshot> RunCancellableAsync(
        FileOperationRequest request,
        Func<CancellationToken, Task<OperationActivity>> attempt,
        IDualPaneProgressObserver observer,
        CancellationToken cancellationToken)
    {
        using CancellationTokenSource owned = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        OperationActivity result;
        try
        {
            _cancelRunningOperation = owned.Cancel;
            result = await attempt(owned.Token);
            if (owned.IsCancellationRequested)
            {
                result = result switch
                {
                    OperationAwaitingConfirmation => OperationActivity.Idle,
                    OperationAwaitingConflict pending => await ContinueAsync(pending, CancelConflict(), observer, owned.Token),
                    _ => result
                };
            }
        }
        catch
        {
            _publish(OperationActivity.Idle);
            throw;
        }
        finally
        {
            _cancelRunningOperation = CancelNothingAction;
        }
        _publish(result);
        if (result is OperationCompleted completed)
        {
            await _refresh(request, completed.Outcome, cancellationToken);
        }
        return Current;
    }

    // Wait for each task in order on the pane owner, even after a defect. Only then propagate
    // the result. A single apartment failure can reach both notification and release.
    internal static async Task CompletePhaseAsync(Task phase, Func<Task> retire)
    {
        const ConfigureAwaitOptions observe = ConfigureAwaitOptions.ContinueOnCapturedContext | ConfigureAwaitOptions.SuppressThrowing;
        await phase.ConfigureAwait(observe);
        Task cleanup = retire();
        await cleanup.ConfigureAwait(observe);
        if (phase.Exception is AggregateException first && cleanup.Exception is AggregateException last)
        {
            Exception[] faults = [.. first.Flatten().InnerExceptions.Concat(last.Flatten().InnerExceptions)
                .Distinct<Exception>(ReferenceEqualityComparer.Instance)];
            if (faults.Length > 1)
            {
                throw new AggregateException(faults);
            }
        }
        await Task.WhenAll(phase, cleanup);
    }

    private static void CancelNothing()
    {
    }

    private sealed class PublishedCut
    {
        private readonly IFileClipboardPort _port;
        private readonly FileCutSnapshot _snapshot;

        internal PublishedCut(IFileClipboardPort port, FileCutSnapshot snapshot)
        {
            _port = port;
            _snapshot = snapshot;
        }

        internal FileCutOrigin Origin { get; } = FileCutOrigin.Create();

        internal static FileOperationRequestCreation Bind(PublishedCut? cut, IFileClipboardPort port, IFilePasteOffer offer)
        {
            FileOperationRequestCreation creation = offer.Creation;
            return creation switch
            {
                FileOperationRequestAccepted { Request: MoveRequest move } when cut is not null &&
                    ReferenceEquals(port, cut._port) && ReferenceEquals(offer.CutOrigin, cut.Origin) =>
                    move.BindCut(cut._snapshot),
                FileOperationRequestAccepted { Request: MoveRequest } => FilePasteRequest.InvalidOffer,
                _ => creation,
            };
        }
    }

    // Only the session can dispatch or resume. The acquired object never enters an immutable UI snapshot.
    private sealed class PasteAttempt
    {
        private readonly PaneOperationSession _owner;
        private readonly IDualPaneProgressObserver _observer;
        private readonly FilePasteDestination _target;
        private readonly CancellationToken _original;
        private bool _retiring;
        private IFilePasteOffer? _offer;
        private FileOperationRequest? _request;

        internal PasteAttempt(
            PaneOperationSession owner, FilePasteDestination target, IDualPaneProgressObserver observer, CancellationToken original)
        {
            _owner = owner;
            _target = target;
            _observer = observer;
            _original = original;
        }

        // Capture even a synchronous start failure in the task shared by all close callers.
        internal async Task StopAsync(OperationAwaitingConflict pending)
        {
            _retiring = true;
            _ = await _owner.ResolveConflictAsync(pending, UserIntent.Escape, _observer, CancellationToken.None);
        }

        internal Task<DualPaneSnapshot> ResumeAsync(
            OperationAwaitingConflict pending,
            TransferConflictResponse response,
            IDualPaneProgressObserver observer,
            CancellationToken cancellationToken)
        {
            return RunAsync(token => _owner.ContinueAsync(
                pending, TryKeepConflict(pending, token) ? response : CancelConflict(), observer, token), cancellationToken);
        }

        // A decision belongs to the original listing even after repeated conflict rounds.
        // Retire through gateway cancellation without refreshing a replacement pane.
        private bool TryKeepConflict(OperationAwaitingConflict pending, CancellationToken cancellationToken)
        {
            if (!ReferenceEquals(pending.Continuation.Request, _request))
            {
                throw new InvalidOperationException("The continuation lost its original paste request.");
            }
            if (!_target.Matches(_owner.Current, pending.Continuation.Request, cancellationToken))
            {
                _retiring = true;
            }
            return !_retiring;
        }

        internal Task<DualPaneSnapshot> BeginAsync(IFileClipboardPort port)
        {
            PublishedCut? cut = _owner._cut;
            _owner._cut = null;
            _owner._publish(OperationActivity.ClipboardPending);
            return RunAsync(async token =>
            {
                _offer = await port.AcquireAsync(_target.Location, token);
                FileOperationRequestCreation creation = PublishedCut.Bind(cut, port, _offer);
                if (creation is FileOperationRequestAccepted accepted && _target.Matches(_owner.Current, accepted.Request, token))
                {
                    _request = accepted.Request;
                    OperationKind kind = _request is MoveRequest ? OperationKind.Move : OperationKind.Copy;
                    return await _owner.ExecuteAsync(kind, _request, _observer, token);
                }
                return !token.IsCancellationRequested && creation is FileOperationRequestRejected rejected
                    ? new OperationRequestRejected(OperationKind.Paste, rejected.Kind) : OperationActivity.Idle;
            }, _original);
        }

        private async Task<DualPaneSnapshot> RunAsync(
            Func<CancellationToken, Task<OperationActivity>> action, CancellationToken cancellationToken)
        {
            // Both callers own the lifetime. Escape during transfer or notification must not
            // pre-cancel the refresh that reconciles any effects already on disk (ADR-0018).
            using CancellationTokenSource refresh = CancellationTokenSource.CreateLinkedTokenSource(_original, cancellationToken);
            using CancellationTokenSource owned = CancellationTokenSource.CreateLinkedTokenSource(refresh.Token);
            _owner._cancelRunningOperation = owned.Cancel;
            OperationActivity terminal = OperationActivity.Idle;
            await CompletePhaseAsync(DispatchAsync(), RetireAsync);
            return _owner.Current;

            async Task DispatchAsync()
            {
                OperationActivity result = await action(owned.Token);
                if (result is OperationAwaitingConflict pending)
                {
                    if (TryKeepConflict(pending, owned.Token))
                    {
                        // Transfer Escape to the decision in this turn. Later cleanup cannot touch its successor.
                        terminal = pending;
                        _owner._cancelRunningOperation = CancelNothingAction;
                        _owner._publish(pending);
                        return;
                    }
                    result = await _owner.ContinueAsync(pending, CancelConflict(), _observer, owned.Token);
                }
                terminal = result;
                _owner._publish(OperationActivity.ClipboardPending);
                if (!_retiring && terminal is OperationCompleted completed && _request is FileOperationRequest request)
                {
                    await CompletePhaseAsync(RecordAsync(completed, request), async () =>
                    {
                        _owner._cancelRunningOperation = refresh.Cancel;
                        await _owner._refresh(request, completed.Outcome, refresh.Token);
                    });
                }
            }

            async Task RecordAsync(OperationCompleted completed, FileOperationRequest request)
            {
                PasteNotification? notification = await NotifyAsync(completed, request, owned.Token);
                terminal = completed.AsPasteResult(notification);
            }

            async Task RetireAsync()
            {
                if (terminal is not OperationAwaitingConflict)
                {
                    _owner._cancelRunningOperation = CancelNothingAction;
                    await ReleaseAsync(terminal);
                }
            }
        }

        private async Task<PasteNotification?> NotifyAsync(
            OperationCompleted completed, FileOperationRequest request, CancellationToken cancellationToken)
        {
            try
            {
                if (_offer is not null && !cancellationToken.IsCancellationRequested &&
                    FilePasteCompletion.IsComplete(request, completed.Outcome))
                {
                    return await _offer.NotifyAsync(cancellationToken);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // The recipient may already have acted. Cancellation cannot undo a verified transfer.
                return PasteNotification.Uncertain;
            }
            return null;
        }

        private async Task ReleaseAsync(OperationActivity terminal)
        {
            _owner._publish(OperationActivity.ClipboardPending);
            try
            {
                if (_offer is not null)
                {
                    await _offer.DisposeAsync();
                }
            }
            finally
            {
                _owner._paste = null;
                _owner._publish(terminal);
            }
        }
    }

    private sealed class ProgressRelay : IFileOperationProgressObserver
    {
        private readonly OperationKind _kind;
        private readonly IDualPaneProgressObserver _observer;
        private readonly PaneOperationSession _session;

        internal ProgressRelay(PaneOperationSession session, OperationKind kind, IDualPaneProgressObserver observer)
        {
            _session = session;
            _kind = kind;
            _observer = observer;
        }

        public void Report(FileOperationProgress progress)
        {
            _session._publish(new OperationRunning(_kind, progress));
            _observer.OperationProgressed(_session.Current);
        }
    }
}
