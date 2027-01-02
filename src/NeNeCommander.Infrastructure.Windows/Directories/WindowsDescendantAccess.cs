using System;
using System.IO;
using System.Threading;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Directories;

/// <summary>Holds the same no-follow evidence for identity checks and the intervening direct parent read.</summary>
internal static class WindowsDescendantAccess
{
    internal static WindowsDriveBoundary FixedOnly(WindowsDriveBoundary drive)
    {
        return new WindowsDriveBoundary(path => drive.ReadType(path) == DriveType.Fixed ? DriveType.Fixed : DriveType.Unknown);
    }

    internal static T WithParent<T>(DescendantEntry entry, WindowsDriveBoundary drive,
        Func<WindowsTransferPathLease, T> observe, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (entry.Root is not WindowsLocalPath origin || entry.Path is not WindowsLocalPath path ||
            drive.ReadType(origin) != DriveType.Fixed || path.Parent is not WindowsLocalPath parent)
        {
            throw new IOException("The descendant is outside the admitted drive.");
        }

        using WindowsTransferPathLease root = WindowsTransferPathLease.Open(origin, WindowsTransferLeaseAccess.Directory, drive);
        token.ThrowIfCancellationRequested();
        using WindowsTransferPathLease directory = WindowsTransferPathLease.Open(parent, WindowsTransferLeaseAccess.Directory, drive);
        token.ThrowIfCancellationRequested();
        using WindowsTransferHeldEntry target = WindowsTransferHeldEntry.Take(path,
            WindowsTransferEntryOpen.OpenEntryAttributes(directory.Handle, parent, path));
        if (root.Baseline.ObjectIdentity != entry.RootIdentity || target.Baseline.ObjectIdentity != entry.Identity)
        {
            throw new IOException("The selected descendant or its root changed.");
        }

        token.ThrowIfCancellationRequested();
        T result = observe(directory);
        directory.Revalidate();
        root.Revalidate();
        token.ThrowIfCancellationRequested();
        return result;
    }
}
