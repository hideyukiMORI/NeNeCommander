using System.Collections.Generic;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Checks live preparation ownership against every original, retained and reserved plan member without discarding facts.</summary>
internal sealed class ProviderDirectoryArtifactValidation
{
    private readonly HashSet<FileSystemPath> _reservedPaths = new(FileSystemPathIdentityComparer.Instance);
    private readonly HashSet<FileObjectIdentity> _reservedObjects = [];
    private readonly HashSet<FileSystemPath> _artifactPaths = new(FileSystemPathIdentityComparer.Instance);
    private readonly HashSet<FileObjectIdentity> _artifactObjects = [];

    private ProviderDirectoryArtifactValidation(TransferDirectoryPlan plan)
    {
        foreach (TransferDirectorySnapshot source in plan.Source.Directories)
        {
            Reserve(source);
        }
        foreach (TransferDirectoryPlanEntry node in plan.Entries)
        {
            _ = _reservedPaths.Add(node.Target);
            if (node.Choice?.Target.ObservedTarget is TransferDirectoryEntry observed)
            {
                Reserve(observed.Entry);
            }
        }
        if (plan.Evidence is TransferDirectoryMergeEvidence evidence)
        {
            foreach (TransferMergeDirectory binding in evidence.Directories)
            {
                Reserve(binding.Target);
            }
        }
    }

    internal static bool HasIndependentLiveArtifacts(TransferDirectoryPlan plan, IReadOnlyList<ProviderChildReceipt> children)
    {
        ProviderDirectoryArtifactValidation validation = new(plan);
        foreach (ProviderChildReceipt child in children)
        {
            validation.Reserve(child.Entry.Source.Entry);
            _ = validation._reservedPaths.Add(child.Target);
            if (child.Outcome.Receipt.Target is ProviderTargetObservation target)
            {
                validation.Reserve(target.Target.Entry);
            }
        }
        return validation.CheckArtifacts(children);
    }

    private bool CheckArtifacts(IReadOnlyList<ProviderChildReceipt> children)
    {
        foreach (ProviderChildReceipt child in children)
        {
            foreach (TransferArtifactReceipt artifact in child.Outcome.Receipt.Artifacts)
            {
                if (artifact is IdentifiedTransferArtifact identified && identified.Link != ArtifactLinkObservation.Removed && !AddLiveArtifact(identified))
                {
                    return false;
                }
            }
        }
        return true;
    }

    private bool AddLiveArtifact(IdentifiedTransferArtifact artifact)
    {
        return !_reservedPaths.Contains(artifact.Artifact.Path) && !_reservedObjects.Contains(artifact.Artifact.ObjectIdentity) &&
            _artifactPaths.Add(artifact.Artifact.Path) && _artifactObjects.Add(artifact.Artifact.ObjectIdentity);
    }

    private void Reserve(TransferDirectorySnapshot directory)
    {
        Reserve(directory.Entry);
        foreach (TransferDirectoryEntry entry in directory.Children)
        {
            Reserve(entry.Entry);
        }
    }

    private void Reserve(VerifiedEntrySnapshot entry)
    {
        _ = _reservedPaths.Add(entry.Path);
        _ = _reservedObjects.Add(entry.ObjectIdentity);
    }
}
