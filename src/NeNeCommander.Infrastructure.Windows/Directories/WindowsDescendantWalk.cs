using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Directories;

internal sealed class WindowsDescendantWalk
{
    private readonly WindowsTransferPathLease _root;
    private readonly HiddenItemVisibility _visibility;
    private readonly CancellationToken _token;
    private readonly Func<SafeFileHandle, byte[], CancellationToken, bool> _readPage;
    // A suspended ancestor still owns its page. Only siblings at the same depth can reuse it.
    private readonly byte[]?[] _pages = new byte[DescendantListing.MaximumDepth + 1][];
    private readonly List<DescendantEntry> _entries = [];
    private readonly HashSet<FileObjectIdentity> _directories = [];
    private int _remaining = DescendantListing.MaximumUnits;
    private int _observations;

    internal WindowsDescendantWalk(WindowsTransferPathLease root, HiddenItemVisibility visibility, CancellationToken token)
        : this(root, visibility, WindowsFileIdentifier.ReadDirectoryPage, token)
    {
    }

    internal WindowsDescendantWalk(WindowsTransferPathLease root, HiddenItemVisibility visibility,
        Func<SafeFileHandle, byte[], CancellationToken, bool> readPage, CancellationToken token)
    {
        _readPage = readPage;
        _root = root;
        _visibility = visibility;
        _token = token;
    }

    internal DescendantListing Capture()
    {
        SelectionResultStatus status = Visit(_root.ParentHandle, _root.Path, _root.Baseline.ObjectIdentity, 0);
        _root.Revalidate();
        _token.ThrowIfCancellationRequested();
        return status == SelectionResultStatus.Complete
            ? DescendantListing.Capture(_root.Path, _entries) : DescendantListing.Refused(status);
    }

    private SelectionResultStatus Visit(SafeFileHandle parent, WindowsLocalPath path,
        FileObjectIdentity expected, int depth)
    {
        _token.ThrowIfCancellationRequested();
        if (!_directories.Add(expected) || path.Parent is not WindowsLocalPath container)
        {
            return SelectionResultStatus.TraversalFailed;
        }
        using WindowsTransferHeldEntry held = WindowsTransferHeldEntry.Take(path,
            WindowsTransferEntryOpen.OpenFile(parent, container, path, FileAccess.Read));
        held.RequireOriginalDirectory();
        if (held.Baseline.ObjectIdentity != expected)
        {
            return SelectionResultStatus.TraversalFailed;
        }
        byte[] buffer = _pages[depth] ??= new byte[WindowsDirectoryPage.Capacity];
        while (_readPage(held.Handle, buffer, _token))
        {
            SelectionResultStatus status = ReadPage(held, buffer, depth);
            if (status != SelectionResultStatus.Complete)
            {
                return status;
            }
        }
        held.RequireOriginalDirectory();
        return SelectionResultStatus.Complete;
    }

    private SelectionResultStatus ReadPage(WindowsTransferHeldEntry held, byte[] buffer, int depth)
    {
        WindowsDirectoryPage page = new(buffer);
        do
        {
            _token.ThrowIfCancellationRequested();
            if (!page.TryRead())
            {
                return SelectionResultStatus.TraversalFailed;
            }
            SelectionResultStatus status = Observe(held, page, page.Name, depth);
            if (status != SelectionResultStatus.Complete)
            {
                return status;
            }
        } while (page.HasMore);
        return SelectionResultStatus.Complete;
    }

    private SelectionResultStatus Observe(WindowsTransferHeldEntry held, WindowsDirectoryPage page, string name, int depth)
    {
        if (name is "." or "..")
        {
            return SelectionResultStatus.Complete;
        }
        if (++_observations > DescendantListing.MaximumCount)
        {
            return SelectionResultStatus.TraversalLimit;
        }
        FileAttributes attributes = page.Attributes;
        return Excluded(attributes)
            ? SelectionResultStatus.Complete : ObserveChild(held, page, name, depth);
    }

    private SelectionResultStatus ObserveChild(WindowsTransferHeldEntry held, WindowsDirectoryPage page, string name, int depth)
    {
        PathParseOutcome parsed = held.Path.Child(name);
        if (parsed is PathParseFailure failure && failure.Kind == PathParseFailureKind.TooLong)
        {
            return SelectionResultStatus.TraversalLimit;
        }
        if (parsed is not PathParseSuccess { Path: WindowsLocalPath child } ||
            !string.Equals(child.CanonicalText, held.Path.CanonicalText + "\\" + name, StringComparison.Ordinal))
        {
            return SelectionResultStatus.TraversalFailed;
        }
        int units = child.CanonicalText.Length - _root.Path.CanonicalText.Length - 1;
        if (units > _remaining || depth >= DescendantListing.MaximumDepth)
        {
            return SelectionResultStatus.TraversalLimit;
        }
        _remaining -= units;
        return Retain(held, child, page, depth);
    }

    private bool Excluded(FileAttributes attributes)
    {
        return (attributes & FileAttributes.ReparsePoint) != 0 ||
            (_visibility == HiddenItemVisibility.Hidden && (attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0);
    }

    private SelectionResultStatus Retain(WindowsTransferHeldEntry held, WindowsLocalPath child, WindowsDirectoryPage page, int depth)
    {
        FileAttributes attributes = page.Attributes;
        FileObjectIdentity origin = _root.Baseline.ObjectIdentity;
        string id = page.Identifier;
        if (id == "00000000000000000000000000000000")
        {
            return SelectionResultStatus.TraversalFailed;
        }
        FileObjectIdentity identity = FileObjectIdentity.Create(origin.Value[..16] + id);
        _entries.Add(DescendantEntry.Create(_root.Path, child, origin, identity));
        return (attributes & FileAttributes.Directory) == 0
            ? SelectionResultStatus.Complete : Visit(held.Handle, child, identity, depth + 1);
    }
}
