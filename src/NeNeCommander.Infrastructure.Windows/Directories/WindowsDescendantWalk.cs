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
    private readonly Stack<WindowsDescendantFrame> _stack = new();
    private readonly HashSet<FileObjectIdentity> _ancestors = [];
    private readonly Stack<byte[]> _reuse = new();
    private readonly List<DescendantEntry> _entries = [];
    internal Action<DescendantListing> Publish { private get; init; } =
        static _ => throw new InvalidOperationException("A batch receiver is required.");
    private SelectionResultStatus _skipped = SelectionResultStatus.Complete;
    private int _units;
    private int _batchSize = 64;

    internal WindowsDescendantWalk(WindowsTransferPathLease root, HiddenItemVisibility visibility,
        Action<DescendantListing> publish, CancellationToken token)
        : this(root, visibility, WindowsFileIdentifier.ReadDirectoryPage, token)
    {
        Publish = publish;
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
        try
        {
            SelectionResultStatus status = Descend(null, _root.Path, _root.Baseline.ObjectIdentity);
            while (status == SelectionResultStatus.Complete && _stack.TryPeek(out WindowsDescendantFrame? frame))
            {
                _token.ThrowIfCancellationRequested();
                status = Advance(frame);
            }
            _root.Revalidate();
            _token.ThrowIfCancellationRequested();
            if (status == SelectionResultStatus.Complete && _skipped != SelectionResultStatus.Complete)
            {
                if (_entries.Count > 0)
                {
                    Flush();
                }
                return DescendantListing.Refused(_skipped);
            }
            return status == SelectionResultStatus.Complete
                ? DescendantListing.Capture(_root.Path, _entries) : DescendantListing.Refused(status);
        }
        finally
        {
            while (_stack.TryPop(out WindowsDescendantFrame? frame))
            {
                frame.Directory.Dispose();
            }
        }
    }

    private SelectionResultStatus Advance(WindowsDescendantFrame frame)
    {
        if (!frame.Page.HasMore && !ReadPage(frame))
        {
            frame.Directory.RequireOriginalDirectory();
            _ = _ancestors.Remove(frame.Directory.Baseline.ObjectIdentity);
            _ = _stack.Pop();
            frame.Directory.Dispose();
            if (_reuse.Count < 8)
            {
                _reuse.Push(frame.Buffer);
            }
            return SelectionResultStatus.Complete;
        }
        _token.ThrowIfCancellationRequested();
        if (!frame.Page.TryRead())
        {
            return SelectionResultStatus.TraversalFailed;
        }
        string name = frame.Page.Name;
        return name is "." or ".." || Excluded(frame.Page.Attributes)
            ? SelectionResultStatus.Complete : ObserveChild(frame.Directory, frame.Page, name);
    }

    private bool ReadPage(WindowsDescendantFrame frame)
    {
        try
        {
            return _readPage(frame.Directory.Handle, frame.Buffer, _token);
        }
        catch (IOException error) when (_stack.Count > 1 &&
            WindowsDescendantSearchPort.Refusal(error) == SelectionResultStatus.TraversalLimit)
        {
            _skipped = SelectionResultStatus.TraversalSkipped;
            return false;
        }
    }

    private SelectionResultStatus Descend(SafeFileHandle? parent, WindowsLocalPath path, FileObjectIdentity expected)
    {
        _token.ThrowIfCancellationRequested();
        if (!_ancestors.Add(expected))
        {
            return SelectionResultStatus.TraversalFailed;
        }
        WindowsTransferHeldEntry? held = WindowsTransferHeldEntry.Take(path,
            parent is null ? WindowsTransferEntryOpen.OpenListing(_root) :
                WindowsTransferEntryOpen.OpenFile(parent, (WindowsLocalPath)path.Parent!, path, FileAccess.Read));
        try
        {
            held.RequireOriginalDirectory();
            if (held.Baseline.ObjectIdentity != expected)
            {
                return SelectionResultStatus.TraversalFailed;
            }
            byte[] buffer = _reuse.TryPop(out byte[]? page) ? page : new byte[WindowsDirectoryPage.Capacity];
            _stack.Push(new WindowsDescendantFrame(held, buffer));
            held = null;
            return SelectionResultStatus.Complete;
        }
        finally
        {
            held?.Dispose();
        }
    }

    private SelectionResultStatus ObserveChild(WindowsTransferHeldEntry held, WindowsDirectoryPage page, string name)
    {
        PathParseOutcome parsed = held.Path.Child(name);
        if (parsed is PathParseFailure failure && failure.Kind == PathParseFailureKind.TooLong)
        {
            _skipped = SelectionResultStatus.TraversalSkipped;
            return SelectionResultStatus.Complete;
        }
        if (parsed is not PathParseSuccess { Path: WindowsLocalPath child } ||
            !string.Equals(child.CanonicalText, held.Path.CanonicalText.TrimEnd('\\') + "\\" + name, StringComparison.Ordinal))
        {
            return SelectionResultStatus.TraversalFailed;
        }
        string id = page.Identifier;
        if (id == "00000000000000000000000000000000")
        {
            return SelectionResultStatus.TraversalFailed;
        }
        FileObjectIdentity origin = _root.Baseline.ObjectIdentity;
        FileObjectIdentity identity = FileObjectIdentity.Create(origin.Value[..16] + id);
        DescendantEntry entry = (page.Attributes & FileAttributes.Directory) == 0
            ? DescendantEntry.CreateFile(_root.Path, child, origin, identity)
            : DescendantEntry.Create(_root.Path, child, origin, identity);
        _entries.Add(entry);
        _units += entry.RelativePath.Length;
        if (_entries.Count >= _batchSize || _units >= 131072)
        {
            Flush();
        }
        return entry.IsFile
            ? SelectionResultStatus.Complete : VisitChild(held, child, identity);
    }

    private SelectionResultStatus VisitChild(WindowsTransferHeldEntry parent, WindowsLocalPath path, FileObjectIdentity identity)
    {
        try
        {
            return Descend(parent.Handle, path, identity);
        }
        catch (UnauthorizedAccessException)
        {
            return SkipDenied(parent, identity);
        }
        catch (IOException failure)
        {
            if (WindowsDescendantSearchPort.Refusal(failure) != SelectionResultStatus.TraversalDenied)
            {
                _skipped = SelectionResultStatus.TraversalSkipped;
            }
            return SkipDenied(parent, identity);
        }
    }

    private SelectionResultStatus SkipDenied(WindowsTransferHeldEntry parent, FileObjectIdentity identity)
    {
        _token.ThrowIfCancellationRequested();
        parent.RequireOriginalDirectory();
        _ = _ancestors.Remove(identity);
        if (_skipped == SelectionResultStatus.Complete)
        {
            _skipped = SelectionResultStatus.TraversalDenied;
        }
        return SelectionResultStatus.Complete;
    }

    private void Flush()
    {
        _token.ThrowIfCancellationRequested();
        _root.Revalidate();
        DescendantListing batch = DescendantListing.Capture(_root.Path, _entries);
        if (batch.Status != SelectionResultStatus.Complete)
        {
            throw new IOException("Ambiguous descendant batch.");
        }
        Publish(batch);
        _entries.Clear();
        _units = 0;
        _batchSize = 512;
    }

    private bool Excluded(FileAttributes attributes)
    {
        return (attributes & FileAttributes.ReparsePoint) != 0 ||
            (_visibility == HiddenItemVisibility.Hidden && (attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0);
    }
}
