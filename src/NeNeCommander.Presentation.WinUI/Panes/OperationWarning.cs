using System;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Presentation.WinUI.Panes;

/// <summary>Expires only a refusal with no completed effects, once per operation identity.</summary>
internal sealed class OperationWarning
{
    private WeakReference<OperationActivity>? _current;

    internal bool Active => _current is not null && !Hidden;

    internal bool Hidden { get; private set; }

    internal bool Observe(OperationActivity activity)
    {
        if (_current is not null && _current.TryGetTarget(out OperationActivity? previous) &&
            ReferenceEquals(activity, previous))
        {
            return false;
        }
        Hidden = false;
        _current = null;
        if (activity is OperationRequestRejected ||
            (activity is OperationCompleted result && result.Outcome.Completion == FileOperationCompletionKind.Rejected))
        {
            _current = new WeakReference<OperationActivity>(activity);
            return true;
        }
        return false;
    }

    internal void Expire()
    {
        Hidden = _current is not null;
    }
}
