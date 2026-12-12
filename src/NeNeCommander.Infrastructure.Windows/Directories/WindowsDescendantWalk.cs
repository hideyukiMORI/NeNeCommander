using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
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
        byte[] buffer = new byte[65536];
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

    // FILE_ID_EXTD_DIR_INFO: byte counts and offsets precede a 128-bit id and UTF-16 name.
    private SelectionResultStatus ReadPage(WindowsTransferHeldEntry held, byte[] buffer, int depth)
    {
        int offset = 0;
        while (true)
        {
            _token.ThrowIfCancellationRequested();
            ReadOnlySpan<byte> row = buffer.AsSpan(offset);
            if (row.Length < 90)
            {
                return SelectionResultStatus.TraversalFailed;
            }
            int next = BitConverter.ToInt32(row);
            int length = BitConverter.ToInt32(row[60..]);
            if (!IsRecordBounded(row.Length, length, next))
            {
                return SelectionResultStatus.TraversalFailed;
            }
            string name = new(MemoryMarshal.Cast<byte, char>(row.Slice(88, length)));
            SelectionResultStatus status = Observe(held, row, name, depth);
            if (next == 0 || status != SelectionResultStatus.Complete)
            {
                return status;
            }
            offset += next;
        }
    }

    private static bool IsRecordBounded(int available, int length, int next)
    {
        return length > 0 && length % 2 == 0 && length <= available - 88 &&
            (next == 0 || (next >= 88 + length && next < available && next % 8 == 0));
    }

    private SelectionResultStatus Observe(WindowsTransferHeldEntry held, ReadOnlySpan<byte> row, string name, int depth)
    {
        if (name is "." or "..")
        {
            return SelectionResultStatus.Complete;
        }
        if (++_observations > DescendantListing.MaximumCount)
        {
            return SelectionResultStatus.TraversalLimit;
        }
        FileAttributes attributes = (FileAttributes)BitConverter.ToUInt32(row[56..]);
        if (Excluded(attributes))
        {
            return SelectionResultStatus.Complete;
        }
        if (held.Path.Child(name) is not PathParseSuccess { Path: WindowsLocalPath child } ||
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
        return Retain(held, child, row, depth);
    }

    private bool Excluded(FileAttributes attributes)
    {
        return (attributes & FileAttributes.ReparsePoint) != 0 ||
            (_visibility == HiddenItemVisibility.Hidden && (attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0);
    }

    private SelectionResultStatus Retain(WindowsTransferHeldEntry held, WindowsLocalPath child, ReadOnlySpan<byte> row, int depth)
    {
        FileAttributes attributes = (FileAttributes)BitConverter.ToUInt32(row[56..]);
        FileObjectIdentity origin = _root.Baseline.ObjectIdentity;
        string id = Convert.ToHexString(row.Slice(72, 16));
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
