namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>The only global OLE boundary. A returned unique COM wrapper belongs to the calling apartment.</summary>
internal interface IWindowsClipboardSource
{
    public uint RegisterPreference();
    public int Publish(INativeWindowsFileOffer data);
    public int IsCurrent(INativeWindowsFileOffer data);
    public int Acquire(out INativeWindowsFileOffer? data);
}
