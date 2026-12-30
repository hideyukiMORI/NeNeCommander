using System;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Request delayed formats from our own OLE exporter. Never borrow bytes or write clipboard data.</summary>
internal interface IWindowsClipboardRenderSource : IWindowsClipboardSource
{
    public IntPtr ReadLocalOwner();
    public bool TryOpen();
    public bool TryRequest(uint format);
    public bool TryClose();
}
