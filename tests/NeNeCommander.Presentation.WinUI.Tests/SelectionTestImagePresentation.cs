using System;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

internal sealed class SelectionTestImagePresentation : IPreviewImagePresentation
{
    internal Action Attached { get; set; } = static () => { };
    internal Action Retired { get; set; } = static () => { };
    internal int Attachments { get; private set; }
    internal int Disposals { get; private set; }

    public void Attach()
    {
        Attachments++;
        Attached();
    }

    public void Dispose()
    {
        Disposals++;
        if (Disposals == 1)
        {
            Retired();
        }
    }
}
