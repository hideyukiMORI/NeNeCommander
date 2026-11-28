using System.Collections.Generic;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Owns exact mixed-plan verification with a skipped source and preserved destination members.</summary>
internal sealed class VerifiedDirectoryTestContext
{
    internal VerifiedDirectoryTestContext()
    {
        Original = new DirectoryMergePlanTestContext();
        Plan = TransferDirectoryPlan.Create(Original.Evidence.Source, Original.Resolution, Original.Nodes);
        Nested = Directory(1, []);
        Renamed = Directory(2, []);
        TransferDirectoryPlanEntry file = Original.Nodes[3];
        Copied = VerifiedCopyEntry.File(file.Source.Entry, DirectoryMergeTestContext.File(file.Target.CanonicalText).Entry,
            ReceiptObservationTestContext.Content(3).Hash, FileVerificationRequirements.DefaultStream);
        Root = Directory(0, [Nested, Renamed, Copied]);
        Source = Original.RootConflict.Source.WithTransferTarget(Plan.Root.Target)
            .WithDirectoryWork(TransferDirectoryWork.Resolve(Plan));
    }

    internal DirectoryMergePlanTestContext Original { get; }
    internal TransferDirectoryPlan Plan { get; }
    internal VerifiedCopyEntry Nested { get; }
    internal VerifiedCopyEntry Renamed { get; }
    internal VerifiedCopyEntry Copied { get; }
    internal VerifiedCopyEntry Root { get; }
    internal FileEntrySnapshot Source { get; }

    internal VerifiedCopyEntry Directory(int index, IReadOnlyList<VerifiedCopyEntry> children)
    {
        TransferDirectoryPlanEntry node = Original.Nodes[index];
        VerifiedEntrySnapshot target = node is TransferDirectoryPlanEntry.MergedEntry merged
            ? merged.Binding.Target.Entry : DirectoryMergeTestContext.Directory(node.Target.CanonicalText).Entry;
        return VerifiedCopyEntry.Directory(node.Source.Entry, target, children, VerifiedDirectoryCoverage.FromPlan(Plan, node));
    }

    internal VerifiedDirectoryCoverage Coverage(int index)
    {
        return VerifiedDirectoryCoverage.FromPlan(Plan, Original.Nodes[index]);
    }
}
