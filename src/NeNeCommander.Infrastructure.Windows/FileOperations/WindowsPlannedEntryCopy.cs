using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Owns one exclusive planned creation and preserves native-copy uncertainty without inferring ownership from an occupied path.</summary>
internal sealed class WindowsPlannedEntryCopy
{
    private readonly WindowsDriveBoundary _drives;
    private readonly WindowsExclusiveFileCopy _copy;
    private ProviderStepReceipt _receipt = ProviderStepReceipt.Empty;

    internal WindowsPlannedEntryCopy(WindowsDriveBoundary drives, WindowsExclusiveFileCopy copy)
    {
        _drives = drives;
        _copy = copy;
    }

    internal Task<ProviderStepOutcome> CopyAsync(TransferDirectoryPlanEntry.NewEntry entry, CancellationToken cancellationToken)
    {
        return Task.FromResult(Copy(entry, cancellationToken));
    }

    private ProviderStepOutcome Copy(TransferDirectoryPlanEntry.NewEntry entry, CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            WindowsLocalPath target = entry.Target as WindowsLocalPath ?? throw new IOException("A planned target must remain local.");
            WindowsLocalPath parent = target.Parent as WindowsLocalPath ?? throw new IOException("A planned target cannot be a volume root.");
            using WindowsTransferPathLease targetParent = WindowsTransferPathLease.Open(parent, WindowsTransferLeaseAccess.Directory, _drives);
            if (entry.Source.Kind == DirectoryEntryKind.Directory)
            {
                WindowsTreeCopyAccess access = new(path => path.CanonicalText, item => WindowsLocalTreeCopy.InspectLocalSource(item, _drives), _drives);
                ProviderStepOutcome creation = WindowsLocalTreeCopy.CreateDirectoryEntry(target, access);
                _receipt = creation.Receipt;
                return creation;
            }
            CopyFile(entry, targetParent, cancellationToken);
            return ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, _receipt);
        }
        catch (OperationCanceledException)
        {
            return ProviderStepOutcome.Create(ProviderStepCompletion.Cancelled, _receipt);
        }
        catch (WindowsDriveBoundaryRejectedException)
        {
            return ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.ProviderUnavailable), _receipt);
        }
        catch (UnauthorizedAccessException exception)
        {
            return Failure(exception.HResult);
        }
        catch (IOException exception)
        {
            return Failure(exception.HResult);
        }
    }

    private void CopyFile(TransferDirectoryPlanEntry.NewEntry entry,
        WindowsTransferPathLease targetParent, CancellationToken cancellationToken)
    {
        WindowsLocalPath source = entry.Source.Entry.Path as WindowsLocalPath ?? throw new IOException("A planned source must remain local.");
        WindowsLocalPath target = (WindowsLocalPath)entry.Target;
        using WindowsTransferPathLease sourceLease = WindowsTransferPathLease.Open(source, FileAccess.Read, _drives);
        WindowsTransferDirectoryObservation.RequireEntry(entry.Source.Entry, sourceLease.Baseline);
        cancellationToken.ThrowIfCancellationRequested();
        targetParent.Revalidate();
        CopyExclusive(source, target);
        cancellationToken.ThrowIfCancellationRequested();
        sourceLease.Revalidate();
        TransferDirectoryEntry observed = targetParent.ObserveCurrentChild(target);
        if (observed.Kind != DirectoryEntryKind.File)
        {
            throw new IOException("The exclusively copied target is no longer a regular file.");
        }
    }

    private void CopyExclusive(WindowsLocalPath source, WindowsLocalPath target)
    {
        _receipt = ProviderStepReceipt.Create([ProviderStepEffectKind.CopyTargetCreationUncertain], null, []);
        try
        {
            _copy.Copy(source, target);
        }
        catch (IOException exception) when (exception.HResult is unchecked((int)0x80070050) or unchecked((int)0x800700B7))
        {
            _receipt = ProviderStepReceipt.Empty;
            throw;
        }
        _receipt = ProviderStepReceipt.Create([ProviderStepEffectKind.CopyTargetCreated], null, []);
    }

    private ProviderStepOutcome Failure(int hresult)
    {
        FileOperationFailureKind failure = _receipt.Effects.Count == 0 && hresult is unchecked((int)0x80070050) or unchecked((int)0x800700B7)
            ? FileOperationFailureKind.Conflict : WindowsLocalFileOperationAdapter.Normalize(hresult, FileOperationFailureKind.Copy);
        return ProviderStepOutcome.Create(ProviderStepCompletion.Failed(failure), _receipt);
    }
}
