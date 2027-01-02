using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Owns an existing transfer entry and its entire non-link directory chain until the attempt ends.</summary>
internal sealed class WindowsTransferPathLease : IDisposable
{
    private readonly List<WindowsTransferHeldEntry> _entries = [];
    private readonly WindowsDriveBoundary _driveBoundary;
    private readonly WindowsTransferLeaseAccess _access;
    private bool _disposed;

    private WindowsTransferPathLease(WindowsDriveBoundary driveBoundary, WindowsTransferLeaseAccess access)
    {
        _driveBoundary = driveBoundary;
        _access = access;
    }

    internal SafeFileHandle Handle => _entries[^1].Handle;
    internal WindowsLocalPath Path => _entries[^1].Path;
    internal VerifiedEntrySnapshot Baseline => _entries[^1].Baseline;
    internal SafeFileHandle ParentHandle => _entries[^2].Handle;
    internal WindowsLocalPath ParentPath => _entries[^2].Path;

    internal static WindowsTransferPathLease Open(WindowsLocalPath path, FileAccess access, WindowsDriveBoundary driveBoundary)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(driveBoundary);
        return path.Parent is null || access is not (FileAccess.Read or FileAccess.ReadWrite)
            ? throw new ArgumentException("A transfer lease requires a file path and read or read-write access.", nameof(path))
            : Open(path, access == FileAccess.Read ? WindowsTransferLeaseAccess.ReadFile : WindowsTransferLeaseAccess.WriteFile, driveBoundary);
    }

    internal static WindowsTransferPathLease Open(
        WindowsLocalPath path, WindowsTransferLeaseAccess access, WindowsDriveBoundary driveBoundary)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(access);
        ArgumentNullException.ThrowIfNull(driveBoundary);
        if (path.Parent is null && access != WindowsTransferLeaseAccess.Directory)
        {
            throw new ArgumentException("A file transfer lease requires a non-root entry.", nameof(path));
        }
        if (!driveBoundary.AdmitsLocal(path))
        {
            throw new WindowsDriveBoundaryRejectedException();
        }
        WindowsTransferPathLease lease = new(driveBoundary, access);
        try
        {
            lease.OpenEntries(path);
            lease.Revalidate();
            return lease;
        }
        catch
        {
            lease.Dispose();
            throw;
        }
    }

    internal bool ContainsAncestor(WindowsLocalPath path, FileObjectIdentity identity)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        for (int index = 0; index < _entries.Count - 1; index++)
        {
            WindowsTransferHeldEntry directory = _entries[index];
            if (string.Equals(directory.Path.CanonicalText, path.CanonicalText, StringComparison.Ordinal))
            {
                return directory.Baseline.ObjectIdentity == identity;
            }
        }
        return false;
    }

    internal void Revalidate()
    {
        RevalidateChain(() => _access.RequireOriginal(_entries[^1]));
    }

    /// <summary>Revalidates the SAME root, ancestors, path and stable object after content effects; it grants no original-content or shape admission.</summary>
    internal void RevalidateObject()
    {
        RevalidateChain(() => _access.RequireObject(_entries[^1]));
    }

    internal TransferDirectoryEntry ObserveChild(WindowsLocalPath path)
    {
        Revalidate();
        _entries[^1].RequireOriginalDirectory();
        using WindowsTransferHeldEntry child = WindowsTransferHeldEntry.Take(path,
            WindowsTransferEntryOpen.OpenEntryAttributes(Handle, Path, path));
        TransferDirectoryEntry observed = child.ObserveOriginal();
        Revalidate();
        return observed;
    }

    /// <summary>Observes one child after owned directory mutations, retaining exact current path and object checks without refreshing original metadata.</summary>
    internal TransferDirectoryEntry ObserveCurrentChild(WindowsLocalPath path)
    {
        RevalidateObject();
        _entries[^1].RequireMergeDirectory();
        using WindowsTransferHeldEntry child = WindowsTransferHeldEntry.Take(path,
            WindowsTransferEntryOpen.OpenEntryAttributes(Handle, Path, path));
        TransferDirectoryEntry observed = child.ObserveOriginal();
        RevalidateObject();
        return observed;
    }

    private void RevalidateChain(Action requireTerminal)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (!_driveBoundary.AdmitsLocal(_entries[^1].Path))
        {
            throw new WindowsDriveBoundaryRejectedException();
        }
        for (int index = 0; index < _entries.Count - 1; index++)
        {
            _entries[index].RequireDirectory();
        }
        requireTerminal();
        using SafeFileHandle root = WindowsTransferEntryOpen.OpenRoot(_entries[0].Path);
        if (WindowsFileIdentifier.ReadLocalFacts(root).ObjectIdentity != _entries[0].Baseline.ObjectIdentity)
        {
            throw new IOException("The transfer drive root mapping changed.");
        }
        WindowsTransferPathObservation.Require(root, _entries[0].Path);
    }

    private void OpenEntries(WindowsLocalPath path)
    {
        if (path.Parent is null)
        {
            AddEntry(path, () => WindowsTransferEntryOpen.OpenRoot(path));
            return;
        }
        Stack<WindowsLocalPath> ancestors = new();
        for (WindowsLocalPath? parent = path.Parent as WindowsLocalPath; parent is not null; parent = parent.Parent as WindowsLocalPath)
        {
            ancestors.Push(parent);
        }
        WindowsLocalPath root = ancestors.Pop();
        AddEntry(root, () => WindowsTransferEntryOpen.OpenRoot(root));
        while (ancestors.TryPop(out WindowsLocalPath? next))
        {
            WindowsTransferHeldEntry parent = _entries[^1];
            parent.RequireDirectory();
            AddEntry(next, () => WindowsTransferEntryOpen.OpenEntryAttributes(parent.Handle, parent.Path, next));
        }
        WindowsTransferHeldEntry directory = _entries[^1];
        directory.RequireDirectory();
        AddEntry(path, () => _access.Open(directory, path));
    }

    private void AddEntry(WindowsLocalPath path, Func<SafeFileHandle> open)
    {
        WindowsTransferHeldEntry entry = WindowsTransferHeldEntry.Take(path, open());
        try
        {
            _entries.Add(entry);
        }
        catch
        {
            entry.Dispose();
            throw;
        }
    }

    public void Dispose()
    {
        for (int index = _entries.Count - 1; index >= 0; index--)
        {
            _entries[index].Dispose();
        }
        _disposed = true;
    }
}
