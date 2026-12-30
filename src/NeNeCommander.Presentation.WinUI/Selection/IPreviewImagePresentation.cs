using System;

namespace NeNeCommander.Presentation.WinUI.Selection;

// The lane owns this prepared resource before Attach can reenter. Dispose detaches before release.
internal interface IPreviewImagePresentation : IDisposable
{
    public void Attach();
}
