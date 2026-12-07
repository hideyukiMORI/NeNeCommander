using System;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Lifecycle;

// Serialized window rendering has one painter. Deferred requests stay joined to its outcome.
internal sealed class CommanderRenderCycle
{
    private readonly Func<CommanderSnapshot> _current;
    private readonly Func<bool> _stopped;
    private readonly Action _reconcile;
    private readonly Action<CommanderSnapshot> _paint;
    private bool _rendering;
    private bool _requested;
    private TaskCompletionSource? _deferred;
    private OperationCanceledException? _renderCancellation;

    internal CommanderRenderCycle(Func<CommanderSnapshot> current, Func<bool> stopped,
        Action reconcile, Action<CommanderSnapshot> paint)
    {
        _current = current;
        _stopped = stopped;
        _reconcile = reconcile;
        _paint = paint;
    }

    internal async Task RenderAsync()
    {
        if (_stopped())
        {
            return;
        }
        if (_rendering)
        {
            _deferred ??= new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            Task completion = _deferred.Task;
            Render();
            await completion;
            return;
        }
        Render();
    }

    internal void Render()
    {
        if (_stopped())
        {
            return;
        }
        _requested = true;
        if (_rendering)
        {
            return;
        }
        _rendering = true;
        try
        {
            Task invocation = ObservePaintAsync();
            Exception? failure = invocation.Exception?.InnerExceptions[0] ?? _renderCancellation;
            if (failure is not null)
            {
                _ = _deferred?.TrySetException(failure);
                ExceptionDispatchInfo.Capture(failure).Throw();
            }
            _ = _deferred?.TrySetResult();
        }
        finally
        {
            _rendering = false;
            _requested = false;
            _deferred = null;
            _renderCancellation = null;
        }
    }

    // The synchronous callback completes inside the Task exception boundary. Render rethrows
    // its original fault; the cancellation slot also keeps the exact OCE for that caller.
    private async Task ObservePaintAsync()
    {
        try
        {
            PaintRequested();
        }
        catch (OperationCanceledException cancellation)
        {
            _renderCancellation = cancellation;
        }
        await Task.CompletedTask;
    }

    private void PaintRequested()
    {
        while (_requested && !_stopped())
        {
            _requested = false;
            _reconcile();
            if (!_stopped())
            {
                _paint(_current());
            }
        }
    }
}
