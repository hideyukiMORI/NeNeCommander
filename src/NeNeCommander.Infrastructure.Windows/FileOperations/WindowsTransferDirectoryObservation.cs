using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Brackets one complete membership read with native directory identity and observes children through that held parent.</summary>
internal static class WindowsTransferDirectoryObservation
{
    internal static TransferDirectorySnapshot Capture(
        WindowsLocalPath path, WindowsDriveBoundary driveBoundary, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(path, WindowsTransferLeaseAccess.Directory, driveBoundary);
        List<TransferDirectoryEntry> children = [];
        foreach (string text in Directory.EnumerateFileSystemEntries(path.CanonicalText))
        {
            cancellationToken.ThrowIfCancellationRequested();
            WindowsLocalPath child = path.Child(System.IO.Path.GetFileName(text)) is PathParseSuccess { Path: WindowsLocalPath local }
                ? local : throw new IOException("A transfer child name cannot be represented.");
            children.Add(lease.ObserveChild(child));
        }
        cancellationToken.ThrowIfCancellationRequested();
        lease.Revalidate();
        children.Sort(Compare);
        cancellationToken.ThrowIfCancellationRequested();
        return TransferDirectorySnapshot.Create(lease.Baseline, children);
    }

    internal static void RequireMatch(TransferDirectorySnapshot original, TransferDirectorySnapshot current)
    {
        RequireEntry(original.Entry, current.Entry);
        if (original.Children.Count != current.Children.Count)
        {
            throw new IOException("The original transfer directory membership changed.");
        }
        Dictionary<FileSystemPath, TransferDirectoryEntry> children = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectoryEntry child in current.Children)
        {
            children.Add(child.Entry.Path, child);
        }
        foreach (TransferDirectoryEntry child in original.Children)
        {
            if (!children.TryGetValue(child.Entry.Path, out TransferDirectoryEntry? observed) || child.Kind != observed.Kind)
            {
                throw new IOException("An original transfer child changed its name or kind.");
            }
            RequireEntry(child.Entry, observed.Entry);
        }
    }

    internal static void RequireEntry(VerifiedEntrySnapshot original, VerifiedEntrySnapshot current)
    {
        if (!FileSystemPathIdentityComparer.Instance.Equals(original.Path, current.Path) ||
            original.Identity != current.Identity || original.ObjectIdentity != current.ObjectIdentity)
        {
            throw new IOException("An original transfer entry changed.");
        }
    }

    private static int Compare(TransferDirectoryEntry left, TransferDirectoryEntry right)
    {
        return StringComparer.OrdinalIgnoreCase.Compare(left.Entry.Path.CanonicalText, right.Entry.Path.CanonicalText);
    }
}
