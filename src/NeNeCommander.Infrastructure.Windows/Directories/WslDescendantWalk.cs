using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Paths;

namespace NeNeCommander.Infrastructure.Windows.Directories;

internal sealed class WslDescendantWalk
{
    private readonly WslPath _root;
    private readonly HiddenItemVisibility _visibility;
    private readonly Action<DescendantListing> _publish;
    private readonly CancellationToken _token;
    private readonly List<DescendantEntry> _batch = [];
    private readonly Stack<Frame> _stack = new();
    private readonly HashSet<FileObjectIdentity> _ancestors = [];
    private int _units;
    private int _size = 16;
    private bool _skipped;

    internal WslDescendantWalk(WslPath root, HiddenItemVisibility visibility, Action<DescendantListing> publish, CancellationToken token)
    {
        _root = root;
        _visibility = visibility;
        _publish = publish;
        _token = token;
    }

    internal Func<WslPath, IEnumerable<WindowsDirectoryEntrySnapshot>> List { private get; init; } =
        static path => new WindowsDirectoryEnumerator().Enumerate(WslWin32PathText.Resolve(path));
    internal Func<WslPath, CancellationToken, FileObjectIdentity> DirectoryIdentity { private get; init; } =
        WslDescendantSearch.DirectoryIdentity;
    internal Func<WslPath, (FileObjectIdentity Identity, FileAttributes Attributes)> Observe { private get; init; } =
        NeNeCommander.Infrastructure.Windows.FileOperations.WindowsWslFileSystem.ObserveSearchEntry;

    internal DescendantListing Capture()
    {
        try
        {
            _token.ThrowIfCancellationRequested();
            FileObjectIdentity origin = DirectoryIdentity(_root, _token);
            Push(_root, origin);
            while (_stack.TryPeek(out Frame? frame))
            {
                _token.ThrowIfCancellationRequested();
                Advance(frame, origin);
            }
            Flush(origin);
            return _skipped ? DescendantListing.Refused(SelectionResultStatus.TraversalSkipped)
                : DescendantListing.Capture(_root, []);
        }
        catch (UnauthorizedAccessException)
        {
            return DescendantListing.Refused(SelectionResultStatus.TraversalDenied);
        }
        catch (IOException)
        {
            return DescendantListing.Refused(SelectionResultStatus.TraversalFailed);
        }
        finally
        {
            while (_stack.TryPop(out Frame? pending))
            {
                pending.Rows.Dispose();
            }
        }
    }

    private void Advance(Frame frame, FileObjectIdentity origin)
    {
        if (!Next(frame))
        {
            _ = _stack.Pop();
            frame.Rows.Dispose();
            _ = _ancestors.Remove(frame.Identity);
            return;
        }
        WindowsDirectoryEntrySnapshot item = frame.Rows.Current;
        if (item.Attributes.HasFlag(FileAttributes.ReparsePoint) ||
            (_visibility == HiddenItemVisibility.Hidden && item.Name.StartsWith('.')))
        {
            return;
        }
        if (frame.Path.Child(item.Name) is not PathParseSuccess { Path: WslPath child } ||
            child.Parent != frame.Path || Blocked(child))
        {
            _skipped = true;
            return;
        }
        Add(child, origin);
        if (_batch.Count >= _size || _units >= 131072)
        {
            Flush(origin);
        }
    }

    private bool Next(Frame frame)
    {
        try
        {
            return frame.Rows.MoveNext();
        }
        catch (IOException)
        {
            _skipped = true;
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            _skipped = true;
            return false;
        }
    }

    private static bool Blocked(WslPath path)
    {
        return path.LinuxPath is "/proc" or "/sys" or "/dev" or "/run" or "/mnt";
    }

    private void Add(WslPath child, FileObjectIdentity origin)
    {
        try
        {
            (FileObjectIdentity identity, FileAttributes attributes) = Observe(child);
            DescendantEntry row = attributes.HasFlag(FileAttributes.Directory)
                ? DescendantEntry.Create(_root, child, origin, identity)
                : DescendantEntry.CreateFile(_root, child, origin, identity);
            _batch.Add(row);
            _units += row.RelativePath.Length;
            if (!row.IsFile)
            {
                Descend(child, identity);
            }
        }
        catch (IOException)
        {
            _skipped = true;
        }
        catch (UnauthorizedAccessException)
        {
            _skipped = true;
        }
    }

    private void Descend(WslPath child, FileObjectIdentity identity)
    {
        if (_ancestors.Contains(identity) || DirectoryIdentity(child, _token) != identity)
        {
            _skipped = true;
            return;
        }
        Push(child, identity);
    }

    private void Push(WslPath path, FileObjectIdentity identity)
    {
        _stack.Push(new Frame(path, identity, List(path).GetEnumerator()));
        _ = _ancestors.Add(identity);
    }

    private void Flush(FileObjectIdentity origin)
    {
        _token.ThrowIfCancellationRequested();
        if (DirectoryIdentity(_root, _token) != origin)
        {
            throw new IOException("The WSL search root changed.");
        }
        if (_batch.Count == 0)
        {
            return;
        }
        DescendantListing batch = DescendantListing.Capture(_root, _batch);
        if (batch.Status != SelectionResultStatus.Complete)
        {
            throw new IOException("Ambiguous WSL batch.");
        }
        _publish(batch);
        _batch.Clear();
        _units = 0;
        _size = 64;
    }

    private sealed class Frame
    {
        internal Frame(WslPath path, FileObjectIdentity identity, IEnumerator<WindowsDirectoryEntrySnapshot> rows)
        {
            Path = path;
            Identity = identity;
            Rows = rows;
        }

        internal WslPath Path { get; }
        internal FileObjectIdentity Identity { get; }
        internal IEnumerator<WindowsDirectoryEntrySnapshot> Rows { get; }
    }
}
