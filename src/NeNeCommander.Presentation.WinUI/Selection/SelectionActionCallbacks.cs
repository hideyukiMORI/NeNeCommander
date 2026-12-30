using System;
using System.Threading.Tasks;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class SelectionActionCallbacks
{
    internal SelectionActionCallbacks(Func<bool> stopped, Func<Task> render, Action reconcile)
    {
        Stopped = stopped;
        Render = render;
        Reconcile = reconcile;
    }

    internal Func<bool> Stopped { get; }
    internal Func<Task> Render { get; }
    internal Action Reconcile { get; }
}
