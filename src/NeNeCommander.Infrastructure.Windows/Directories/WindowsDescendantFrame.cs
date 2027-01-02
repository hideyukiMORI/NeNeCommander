using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Directories;

internal sealed class WindowsDescendantFrame
{
    internal WindowsDescendantFrame(WindowsTransferHeldEntry directory, byte[] buffer)
    {
        Directory = directory;
        Buffer = buffer;
        Page = new WindowsDirectoryPage(buffer);
    }

    internal WindowsTransferHeldEntry Directory { get; }
    internal byte[] Buffer { get; }
    internal WindowsDirectoryPage Page { get; }
}
