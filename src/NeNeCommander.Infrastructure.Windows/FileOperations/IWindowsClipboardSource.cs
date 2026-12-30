namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>The only global OLE boundary. A returned unique COM wrapper belongs to the calling apartment.</summary>
internal interface IWindowsClipboardSource
{
    // A path list cannot bind a later consumer to the original file. Only isolated transports may exercise Move.
    public bool IsIsolatedMoveTrial => false;

    // Sample on the owning STA. Zero or a change can veto acquisition or a positive publication or close observation, never authorize an operation.
    public uint ReadSequence();
    public uint RegisterPreference();
    public uint RegisterLocalCut()
    {
        return 0;
    }

    public int Publish(INativeWindowsFileOffer data);
    public int IsCurrent(INativeWindowsFileOffer data);
    public int Acquire(out INativeWindowsFileOffer? data);
}
