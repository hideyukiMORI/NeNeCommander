using System;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Directories;

/// <summary>Walks held fixed NTFS directories without following links or opening file content.</summary>
public sealed class WindowsDescendantSearchPort : IDescendantSearchPort
{
    private readonly WindowsLocalIoExecutionBoundary _execution;
    private readonly WindowsDriveBoundary _drive;

    /// <summary>Uses the shared local I/O scheduler.</summary>
    public WindowsDescendantSearchPort(WindowsLocalIoExecutionBoundary execution) : this(execution, new WindowsDriveBoundary()) { }

    internal WindowsDescendantSearchPort(WindowsLocalIoExecutionBoundary execution, WindowsDriveBoundary drive)
    {
        ArgumentNullException.ThrowIfNull(execution);
        ArgumentNullException.ThrowIfNull(drive);
        _execution = execution;
        // Keep the fixed-only policy on every lease probe, including parent and root revalidation.
        _drive = new WindowsDriveBoundary(path => drive.ReadType(path) == DriveType.Fixed ? DriveType.Fixed : DriveType.Unknown);
    }

    /// <inheritdoc/>
    public Task<DescendantListing> CaptureAsync(WindowsLocalPath root, HiddenItemVisibility visibility, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(visibility);
        return _execution.ExecuteAsync(() => Capture(root, visibility, cancellationToken));
    }

    private DescendantListing Capture(WindowsLocalPath root, HiddenItemVisibility visibility, CancellationToken token)
    {
        try
        {
            token.ThrowIfCancellationRequested();
            if (root.Parent is null || _drive.ReadType(root) != DriveType.Fixed)
            {
                return DescendantListing.Refused(SelectionResultStatus.TraversalUnsupported);
            }
            using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(root, WindowsTransferLeaseAccess.Directory, _drive);
            return new WindowsDescendantWalk(lease, visibility, token).Capture();
        }
        catch (UnauthorizedAccessException)
        {
            return DescendantListing.Refused(SelectionResultStatus.TraversalDenied);
        }
        catch (IOException error)
        {
            return DescendantListing.Refused(error.HResult == unchecked((int)0x80070005) || error.InnerException is Win32Exception { NativeErrorCode: 5 }
                ? SelectionResultStatus.TraversalDenied : SelectionResultStatus.TraversalFailed);
        }
    }

    /// <inheritdoc/>
    public Task<bool> IsCurrentAsync(DescendantEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return _execution.ExecuteAsync(() => IsCurrent(entry, cancellationToken));
    }

    private bool IsCurrent(DescendantEntry entry, CancellationToken token)
    {
        try
        {
            if (token.IsCancellationRequested || _drive.ReadType(entry.Root) != DriveType.Fixed ||
                entry.Path.Parent is not WindowsLocalPath parent)
            {
                return false;
            }
            using WindowsTransferPathLease root = WindowsTransferPathLease.Open(entry.Root, WindowsTransferLeaseAccess.Directory, _drive);
            using WindowsTransferPathLease directory = WindowsTransferPathLease.Open(parent, WindowsTransferLeaseAccess.Directory, _drive);
            using WindowsTransferHeldEntry target = WindowsTransferHeldEntry.Take(entry.Path,
                WindowsTransferEntryOpen.OpenEntryAttributes(directory.Handle, parent, entry.Path));
            directory.Revalidate();
            root.Revalidate();
            return !token.IsCancellationRequested && root.Baseline.ObjectIdentity == entry.RootIdentity &&
                target.Baseline.ObjectIdentity == entry.Identity;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
        catch (IOException)
        {
            return false;
        }
    }
}
