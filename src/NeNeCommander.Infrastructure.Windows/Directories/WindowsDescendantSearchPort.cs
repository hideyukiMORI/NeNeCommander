using System;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Directories;

/// <summary>Walks fixed NTFS and running WSL directories without following links or opening file content.</summary>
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
        _drive = WindowsDescendantAccess.FixedOnly(drive);
    }

    /// <inheritdoc/>
    public Task<DescendantListing> CaptureAsync(FileSystemPath root, HiddenItemVisibility visibility, Action<DescendantListing> publish, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(visibility);
        ArgumentNullException.ThrowIfNull(publish);
        return root switch
        {
            WindowsLocalPath local => _execution.ExecuteAsync(() => Capture(local, visibility, publish, cancellationToken)),
            WslPath wsl => WslDescendantSearch.CaptureAsync(wsl, visibility, publish, (cancellationToken, _execution)),
            _ => Task.FromResult(DescendantListing.Refused(SelectionResultStatus.TraversalUnsupported))
        };
    }

    private DescendantListing Capture(WindowsLocalPath root, HiddenItemVisibility visibility, Action<DescendantListing> publish, CancellationToken token)
    {
        try
        {
            token.ThrowIfCancellationRequested();
            if (_drive.ReadType(root) != DriveType.Fixed)
            {
                return DescendantListing.Refused(SelectionResultStatus.TraversalUnsupported);
            }
            using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(root, WindowsTransferLeaseAccess.Directory, _drive);
            return new WindowsDescendantWalk(lease, visibility, publish, token).Capture();
        }
        catch (UnauthorizedAccessException)
        {
            return DescendantListing.Refused(SelectionResultStatus.TraversalDenied);
        }
        catch (IOException error)
        {
            return DescendantListing.Refused(Refusal(error));
        }
    }

    // Attribute queries carry HRESULTs. Relative opens preserve a native error as the cause.
    internal static SelectionResultStatus Refusal(IOException error)
    {
        return error switch
        {
            WindowsOverwriteRefusalException refused when refused.Reason == TransferOverwriteUnavailableReason.UnsupportedLocation =>
                SelectionResultStatus.TraversalUnsupported,
            { HResult: unchecked((int)0x80070005) } or { InnerException: Win32Exception { NativeErrorCode: 5 } } =>
                SelectionResultStatus.TraversalDenied,
            { HResult: unchecked((int)0x800700CE) } or { InnerException: Win32Exception { NativeErrorCode: 206 } } =>
                SelectionResultStatus.TraversalLimit,
            _ => SelectionResultStatus.TraversalFailed
        };
    }

    /// <inheritdoc/>
    public Task<bool> IsCurrentAsync(DescendantEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return entry.Root is WslPath
            ? WslDescendantSearch.IsCurrentAsync(entry, _execution, cancellationToken)
            : _execution.ExecuteAsync(() => IsCurrent(entry, cancellationToken));
    }

    private bool IsCurrent(DescendantEntry entry, CancellationToken token)
    {
        try
        {
            return WindowsDescendantAccess.WithParent(entry, _drive, static _ => true, token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return false;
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
