using System;
using System.IO;
using System.Threading;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Drives;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Directories;

/// <summary>Uses the normal read operation under a verified fixed-drive directory lease.</summary>
internal static class WindowsAddressListing
{
    internal static DirectoryReadOutcome Read(DirectoryReadRequest request, WindowsDriveBoundary drive,
        IWindowsDirectoryEnumerator enumerator, CancellationToken token)
    {
        if (token.IsCancellationRequested)
        {
            return DirectoryReadOutcome.Cancelled();
        }
        try
        {
            if (request.Location is not WindowsLocalPath parent)
            {
                return DirectoryReadOutcome.Failed(NeNeCommander.Application.FileOperations.FileOperationFailureKind.ProviderUnavailable);
            }
            using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(
                parent, WindowsTransferLeaseAccess.Directory, WindowsDescendantAccess.FixedOnly(drive));
            WindowsDirectoryReadOperation operation = new(
                () => enumerator.Enumerate(parent.CanonicalText), WindowsDirectoryReadOperation.ClassifyByAttributes, static () => DriveKind.Fixed);
            DirectoryReadOutcome outcome = operation.Read(request, token);
            lease.Revalidate();
            return outcome;
        }
        catch (UnauthorizedAccessException denied)
        {
            return DirectoryReadOutcome.Failed(WindowsFileFailureNormalizer.Normalize(denied.HResult));
        }
        catch (IOException error)
        {
            return DirectoryReadOutcome.Failed(WindowsDirectoryReadOperation.NormalizeEnumerationFailure(error.HResult));
        }
    }
}
