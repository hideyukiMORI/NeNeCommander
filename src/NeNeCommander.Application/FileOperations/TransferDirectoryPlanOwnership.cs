namespace NeNeCommander.Application.FileOperations;

/// <summary>Rejects provider plans that replace the gateway's original directory tree or any exact accepted choice.</summary>
internal static class TransferDirectoryPlanOwnership
{
    internal static bool Matches(FileEntrySnapshot source, TransferPlanEntry entry)
    {
        return source.DirectoryWork is null
            ? entry.DirectoryPlan is null
            : source.DirectoryWork is TransferDirectoryWork.ObservedDirectory original &&
                (entry.Disposition == TransferDisposition.Skip
                    ? entry.DirectoryPlan is null
                    : entry.DirectoryPlan is TransferDirectoryPlan plan && ReferenceEquals(plan.Source, original.Source) &&
                        ReferenceEquals(plan.RootChoice, source.ConflictChoice) && ReferenceEquals(plan.RootChoice, original.Resolution.Find(source.Path)) &&
                        MatchesDescendantChoices(plan, original.Resolution));
    }

    private static bool MatchesDescendantChoices(TransferDirectoryPlan plan, TransferResolution resolution)
    {
        for (int index = 1; index < plan.Entries.Count; index++)
        {
            TransferDirectoryPlanEntry entry = plan.Entries[index];
            if (!ReferenceEquals(entry.Choice, resolution.Find(entry.Source.Entry.Path)))
            {
                return false;
            }
        }
        return true;
    }
}
