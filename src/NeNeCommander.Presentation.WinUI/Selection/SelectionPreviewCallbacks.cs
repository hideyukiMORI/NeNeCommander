using System;
using System.Threading.Tasks;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class SelectionPreviewCallbacks
{
    internal SelectionPreviewCallbacks(Func<SelectionPreviewRequest, bool> isCurrent, Func<Task> published, Action retired)
    {
        IsCurrent = isCurrent;
        Published = published;
        Retired = retired;
    }

    internal Func<SelectionPreviewRequest, bool> IsCurrent { get; }
    internal Func<Task> Published { get; }
    internal Action Retired { get; }
}
