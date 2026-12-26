using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Drives;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Directories;

/// <summary>Supplies held directory records to the same bounded read operation used for ordinary navigation.</summary>
internal static class WindowsDescendantParentListing
{
    internal static DirectoryReadOutcome Read(DescendantParentReadRequest request, WindowsDriveBoundary drive, CancellationToken token)
    {
        try
        {
            return WindowsDescendantAccess.WithParent(request.Entry, WindowsDescendantAccess.FixedOnly(drive),
                directory => ReadHeld(request, directory, token), token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return DirectoryReadOutcome.Cancelled();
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

    private static DirectoryReadOutcome ReadHeld(DescendantParentReadRequest request, WindowsTransferPathLease directory,
        CancellationToken token)
    {
        using WindowsTransferHeldEntry held = WindowsTransferHeldEntry.Take(directory.Path,
            WindowsTransferEntryOpen.OpenFile(directory.ParentHandle, directory.ParentPath, directory.Path, FileAccess.Read));
        held.RequireOriginalDirectory();
        if (held.Baseline.ObjectIdentity != directory.Baseline.ObjectIdentity)
        {
            throw new IOException("The directory changed before enumeration.");
        }

        WindowsDirectoryReadOperation operation = new(
            () => Enumerate(held, token), WindowsDirectoryReadOperation.ClassifyByAttributes, static () => DriveKind.Fixed);
        DirectoryReadOutcome result = operation.Read(request, token);
        held.RequireOriginalDirectory();
        return result;
    }

    private static IEnumerable<WindowsDirectoryEntrySnapshot> Enumerate(WindowsTransferHeldEntry held, CancellationToken token)
    {
        byte[] buffer = new byte[WindowsDirectoryPage.Capacity];
        while (WindowsFileIdentifier.ReadDirectoryPage(held.Handle, buffer, token))
        {
            WindowsDirectoryPage page = new(buffer);
            foreach (WindowsDirectoryEntrySnapshot entry in page.DirectEntries(token))
            {
                yield return entry;
            }
        }
    }
}
