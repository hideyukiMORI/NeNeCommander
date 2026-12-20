namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>The only global reads. A returned unique COM wrapper belongs to the calling apartment.</summary>
internal interface IWindowsClipboardSource
{
    public uint RegisterPreference();
    public int Acquire(out INativeWindowsFileOffer? data);
}
