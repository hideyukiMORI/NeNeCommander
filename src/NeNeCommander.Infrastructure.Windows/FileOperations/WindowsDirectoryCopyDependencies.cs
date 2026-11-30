using System;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Supplies the existing exclusive-copy and qualified-overwrite boundaries to one planned directory traversal.</summary>
internal sealed class WindowsDirectoryCopyDependencies
{
    internal WindowsDirectoryCopyDependencies(WindowsOverwriteDependencies overwrite, WindowsExclusiveFileCopy exclusive)
    {
        ArgumentNullException.ThrowIfNull(overwrite);
        ArgumentNullException.ThrowIfNull(exclusive);
        Overwrite = overwrite;
        Exclusive = exclusive;
    }

    internal WindowsOverwriteDependencies Overwrite { get; }
    internal WindowsExclusiveFileCopy Exclusive { get; }
}
