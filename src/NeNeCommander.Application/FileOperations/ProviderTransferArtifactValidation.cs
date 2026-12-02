using System.Collections.Generic;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Admits preparations against the complete batch and this receipt while preserving all reported facts on refusal.</summary>
internal sealed class ProviderTransferArtifactValidation
{
    private readonly TransferArtifactReservations _reservations;
    private readonly HashSet<FileSystemPath> _reportedPaths = new(FileSystemPathIdentityComparer.Instance);
    private readonly HashSet<FileObjectIdentity> _reportedObjects = [];
    private readonly HashSet<FileSystemPath> _artifactPaths = new(FileSystemPathIdentityComparer.Instance);
    private readonly HashSet<FileObjectIdentity> _artifactObjects = [];

    private ProviderTransferArtifactValidation(TransferArtifactReservations reservations)
    {
        _reservations = reservations;
    }

    internal static bool Matches(TransferArtifactReservations reservations, ProviderStepReceipt receipt)
    {
        ProviderTransferArtifactValidation validation = new(reservations);
        validation.ReserveTarget(receipt);
        foreach (ProviderChildReceipt child in receipt.Children)
        {
            validation.Reserve(child.Entry.Source.Entry);
            _ = validation._reportedPaths.Add(child.Target);
            validation.ReserveTarget(child.Outcome.Receipt);
        }
        if (!validation.CheckArtifacts(receipt))
        {
            return false;
        }
        foreach (ProviderChildReceipt child in receipt.Children)
        {
            if (!validation.CheckArtifacts(child.Outcome.Receipt))
            {
                return false;
            }
        }
        return true;
    }

    private bool CheckArtifacts(ProviderStepReceipt receipt)
    {
        foreach (TransferArtifactReceipt artifact in receipt.Artifacts)
        {
            if (artifact is IdentifiedTransferArtifact identified && !AdmitsArtifact(identified))
            {
                return false;
            }
        }
        return true;
    }

    private bool AdmitsArtifact(IdentifiedTransferArtifact artifact)
    {
        return !_reservations.ContainsArtifact(artifact.Artifact) &&
            !_reportedPaths.Contains(artifact.Artifact.Path) && !_reportedObjects.Contains(artifact.Artifact.ObjectIdentity) &&
            (artifact.Link == ArtifactLinkObservation.Removed ||
                (_artifactPaths.Add(artifact.Artifact.Path) && _artifactObjects.Add(artifact.Artifact.ObjectIdentity)));
    }

    private void ReserveTarget(ProviderStepReceipt receipt)
    {
        if (receipt.Target is ProviderTargetObservation target)
        {
            Reserve(target.Target.Entry);
        }
    }

    private void Reserve(VerifiedEntrySnapshot entry)
    {
        _ = _reportedPaths.Add(entry.Path);
        _ = _reportedObjects.Add(entry.ObjectIdentity);
    }
}
