using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Executes one frozen directory mapping and retains every completed or uncertain child before any subsequent admission can fail.</summary>
internal sealed class WindowsDirectoryCopy
{
    private readonly TransferDirectoryPlan _plan;
    private readonly WindowsDriveBoundary _drives;
    private readonly WindowsDirectoryCopyDependencies _dependencies;
    private readonly WindowsDirectoryCopyAdmission _admission;
    private readonly WindowsOverwriteCopy _overwrite;
    private readonly List<ProviderChildReceipt> _children = [];

    internal WindowsDirectoryCopy(TransferDirectoryPlan plan, WindowsDriveBoundary drives, WindowsDirectoryCopyDependencies dependencies, TransferArtifactReservations? reservations = null)
    {
        _plan = plan;
        _drives = drives;
        _dependencies = dependencies;
        _admission = new WindowsDirectoryCopyAdmission(plan, drives);
        _overwrite = new WindowsOverwriteCopy(dependencies.Overwrite, drives, reservations ?? TransferArtifactReservations.Create(
            [TransferPlanEntry.Transfer(FileEntrySnapshot.Create(plan.Source.Root.Entry.Path, plan.Source.Root.Entry.Identity,
                DeletionCapability.NotRequested), plan.Root.Target, plan)]));
    }

    internal async Task<ProviderStepOutcome> CopyAsync(CancellationToken cancellationToken)
    {
        try
        {
            _admission.RequireInitial(cancellationToken);
            return await CopyEntriesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return Complete(ProviderStepCompletion.Cancelled);
        }
        catch (WindowsDriveBoundaryRejectedException)
        {
            return Complete(ProviderStepCompletion.Failed(FileOperationFailureKind.ProviderUnavailable));
        }
        catch (UnauthorizedAccessException exception)
        {
            return Failed(exception.HResult);
        }
        catch (IOException exception)
        {
            return Failed(exception.HResult);
        }
    }

    private async Task<ProviderStepOutcome> CopyEntriesAsync(CancellationToken cancellationToken)
    {
        foreach (TransferDirectoryPlanEntry node in _plan.Entries)
        {
            _admission.RequireBefore(node, cancellationToken);
            ProviderStepOutcome outcome = await CopyEntryAsync(node, cancellationToken).ConfigureAwait(false);
            _children.Add(ProviderChildReceipt.Create(node, outcome));
            if (outcome.Completion != ProviderStepCompletion.Succeeded)
            {
                return Complete(outcome.Completion);
            }
            _admission.Record(node, cancellationToken);
        }
        cancellationToken.ThrowIfCancellationRequested();
        return Complete(ProviderStepCompletion.Succeeded);
    }

    private Task<ProviderStepOutcome> CopyEntryAsync(TransferDirectoryPlanEntry node, CancellationToken cancellationToken)
    {
        return node switch
        {
            TransferDirectoryPlanEntry.NewEntry created => new WindowsPlannedEntryCopy(_drives, _dependencies.Exclusive).CopyAsync(created, cancellationToken),
            TransferDirectoryPlanEntry.OverwriteEntry overwrite => _overwrite.CopyAsync(overwrite.Choice.SourceSnapshot,
                overwrite.Choice.Target.OverwriteEvidence ?? throw new IOException("An overwrite plan lost its original consent."), cancellationToken),
            TransferDirectoryPlanEntry.MergedEntry or TransferDirectoryPlanEntry.RetainedEntry =>
                Task.FromResult(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty)),
            _ => throw new InvalidOperationException("The directory plan action is not executable."),
        };
    }

    private ProviderStepOutcome Failed(int hresult)
    {
        return Complete(ProviderStepCompletion.Failed(WindowsLocalFileOperationAdapter.Normalize(hresult, FileOperationFailureKind.Copy)));
    }

    private ProviderStepOutcome Complete(ProviderStepCompletion completion)
    {
        IReadOnlyList<ProviderStepEffectKind> rootEffects = _children.Count == 0 ? [] : _children[0].Outcome.Receipt.Effects;
        return ProviderStepOutcome.Create(completion, ProviderStepReceipt.Create(rootEffects, null, [], _children));
    }
}
