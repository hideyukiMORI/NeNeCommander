namespace NeNeCommander.Application.FileOperations;

/// <summary>Admits source-removal success only for all and exactly the selected removable original plan nodes.</summary>
internal static class ProviderDirectoryRemovalValidation
{
    internal static bool Matches(FileEntrySnapshot source, ProviderStepReceipt receipt)
    {
        return source.DirectoryWork is TransferDirectoryWork.ResolvedDirectory resolved
            ? Matches(resolved.Plan, receipt) : receipt.Children.Count == 0;
    }

    private static bool Matches(TransferDirectoryPlan plan, ProviderStepReceipt receipt)
    {
        if (receipt.Target is not null || receipt.Artifacts.Count != 0 || !MatchesRootEffects(plan, receipt))
        {
            return false;
        }
        int removed = 0;
        for (int index = plan.Entries.Count - 1; index >= 0; index--)
        {
            TransferDirectoryPlanEntry entry = plan.Entries[index];
            if (plan.RetainsSource(entry))
            {
                continue;
            }
            if (removed >= receipt.Children.Count || !MatchesChild(entry, receipt.Children[removed]))
            {
                return false;
            }
            removed++;
        }
        return removed == receipt.Children.Count;
    }

    private static bool MatchesRootEffects(TransferDirectoryPlan plan, ProviderStepReceipt receipt)
    {
        return plan.RetainsSource(plan.Root) && receipt.Children.Count != 0
            ? receipt.Effects.Count == 1 && receipt.Effects[0] == ProviderStepEffectKind.SourcePartiallyDeleted
            : receipt.Effects.Count == 0;
    }

    private static bool MatchesChild(TransferDirectoryPlanEntry entry, ProviderChildReceipt child)
    {
        ProviderStepReceipt receipt = child.Outcome.Receipt;
        return ReferenceEquals(entry, child.Entry) && child.Outcome.Completion == ProviderStepCompletion.Succeeded &&
            receipt.Target is null && receipt.Artifacts.Count == 0 && receipt.Effects.Count == 1 &&
            receipt.Effects[0] == ProviderStepEffectKind.SourceEntryRemoved;
    }
}
