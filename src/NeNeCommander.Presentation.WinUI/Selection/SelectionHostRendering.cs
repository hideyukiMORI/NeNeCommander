using System;
using System.Threading.Tasks;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class SelectionHostRendering
{
    internal SelectionHostRendering(Func<Task> publish, Action invalidate, Action<Exception> defect)
    {
        Publish = publish;
        Invalidate = invalidate;
        Defect = defect;
    }

    internal Func<Task> Publish { get; }
    internal Action Invalidate { get; }
    internal Action<Exception> Defect { get; }
}
