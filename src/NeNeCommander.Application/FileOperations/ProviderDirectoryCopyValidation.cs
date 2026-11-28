using System.Collections.Generic;
using System.Linq;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Admits directory-copy success only after exact plan-order, complete child results and clean overwrite ownership are proved.</summary>
internal static class ProviderDirectoryCopyValidation
{
    internal static bool Matches(FileEntrySnapshot source, ProviderStepReceipt receipt)
    {
        return source.DirectoryWork is TransferDirectoryWork.ResolvedDirectory resolved
            ? Matches(resolved.Plan, receipt) : receipt.Children.Count == 0;
    }

    private static bool Matches(TransferDirectoryPlan plan, ProviderStepReceipt receipt)
    {
        if (receipt.Target is not null || receipt.Artifacts.Count != 0 || receipt.Children.Count != plan.Entries.Count ||
            !MatchesEffects(plan.Root, receipt.Effects) ||
            !ProviderDirectoryArtifactValidation.HasIndependentLiveArtifacts(plan, receipt.Children))
        {
            return false;
        }
        for (int index = 0; index < plan.Entries.Count; index++)
        {
            ProviderChildReceipt child = receipt.Children[index];
            if (!ReferenceEquals(child.Entry, plan.Entries[index]) || child.Outcome.Completion != ProviderStepCompletion.Succeeded ||
                !MatchesEffects(child.Entry, child.Outcome.Receipt.Effects) || !IsCleanCopy(child))
            {
                return false;
            }
        }
        return true;
    }

    private static bool MatchesEffects(TransferDirectoryPlanEntry entry, IReadOnlyList<ProviderStepEffectKind> effects)
    {
        return entry is TransferDirectoryPlanEntry.NewEntry
            ? effects.Count == 1 && effects[0] == ProviderStepEffectKind.CopyTargetCreated : effects.Count == 0;
    }

    private static bool IsCleanCopy(ProviderChildReceipt child)
    {
        ProviderStepReceipt receipt = child.Outcome.Receipt;
        return child.Entry is TransferDirectoryPlanEntry.OverwriteEntry
            ? receipt.Target is DesiredTargetContentVerified && receipt.Artifacts.All(artifact =>
                artifact is IdentifiedTransferArtifact identified && identified.Link == ArtifactLinkObservation.Removed)
            : receipt.Target is null && receipt.Artifacts.Count == 0;
    }
}
