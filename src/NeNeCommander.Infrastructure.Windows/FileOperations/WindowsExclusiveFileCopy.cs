using System;
using System.IO;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Owns the existing exclusive native file copy, including alternate streams and the platform's metadata behavior.</summary>
internal sealed class WindowsExclusiveFileCopy
{
    private readonly Action<WindowsLocalPath, WindowsLocalPath> _copy;

    internal WindowsExclusiveFileCopy(Action<WindowsLocalPath, WindowsLocalPath> copy)
    {
        ArgumentNullException.ThrowIfNull(copy);
        _copy = copy;
    }

    internal static WindowsExclusiveFileCopy Native { get; } = new((source, target) =>
        File.Copy(source.CanonicalText, target.CanonicalText, overwrite: false));

    internal void Copy(WindowsLocalPath source, WindowsLocalPath target)
    {
        _copy(source, target);
    }
}
