using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves selected descendant coverage and immutable decision/target ownership.</summary>
[TestClass]
public sealed class TransferDirectoryPlanTests
{
    /// <summary>A mixed complete tree retains each exact plan mapping and the original destination extras.</summary>
    [TestMethod]
    public void CreateWhenMergePlanIsCompleteRetainsSelectionsAndOriginalEvidence()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryPlanEntry[] supplied = [.. fixture.Nodes];

        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(fixture.Evidence.Source, fixture.Resolution, supplied);
        supplied[0] = fixture.Nodes[1];

        Assert.AreSame(fixture.Evidence, plan.Evidence);
        Assert.AreSame(fixture.Nodes[0], plan.Root);
        Assert.HasCount(5, plan.Entries);
        Assert.AreSame(fixture.Resolution.Find(fixture.RootConflict.Source.Path), plan.RootChoice);
        Assert.AreSame(fixture.Nodes[2], plan.Find(GatewayTestContext.ParsePath(@"c:\SOURCE\NEW")));
        Assert.AreSame(fixture.NewConflict.KeepBothCandidate, plan.Entries[2].Target);
        _ = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.RetainedEntry>(plan.Entries[4]);
        Assert.AreEqual(@"D:\destination\source\keep.txt", Assert.IsInstanceOfType<TransferDirectoryMergeEvidence>(plan.Evidence).Root.Target.Children[1].Entry.Path.CanonicalText);
        Assert.IsNull(plan.Find(GatewayTestContext.ParsePath(@"C:\source\later.txt")));
        IList storage = Assert.IsInstanceOfType<IList>(Assert.IsInstanceOfType<ICollection>(plan.Entries).SyncRoot);
        _ = Assert.ThrowsExactly<NotSupportedException>(storage.Clear);
    }

    /// <summary>A skipped source directory is represented once and none of its children can execute.</summary>
    [TestMethod]
    public void CreateWhenDirectoryIsSkippedOmitsItsDescendantsAndRetainsOriginalTree()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferConflict conflict = DirectoryMergePlanTestContext.Conflict(fixture.Source(@"C:\source\child"),
            DirectoryMergePlanTestContext.Target(@"D:\destination\source\child"), @"D:\destination\source\child (2)");
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(fixture.Resolution, conflict, TransferConflictDecision.Skip);
        TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(resolution.Find(conflict.Source.Path));
        TransferDirectoryPlanEntry skipped = TransferDirectoryPlanEntry.Skip(fixture.Source(@"C:\source\child"), choice);

        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(fixture.Evidence.Source, resolution,
            [fixture.Nodes[0], skipped, fixture.Nodes[2], fixture.Nodes[3]]);

        Assert.HasCount(4, plan.Entries);
        Assert.IsNull(plan.Find(fixture.NestedConflict.Source.Path));
        Assert.AreSame(fixture.Evidence.Source.Find(fixture.NestedConflict.Source.Path), plan.Source.Find(fixture.NestedConflict.Source.Path));
        Assert.AreSame(choice, plan.Entries[1].Choice);
    }

    /// <summary>A whole-root KeepBoth plan exclusively creates every target under the confirmed alternate.</summary>
    [TestMethod]
    public void CreateWhenRootUsesKeepBothRequiresEveryDescendantAtItsNewTarget()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(TransferResolution.None, fixture.RootConflict, TransferConflictDecision.KeepBoth);
        TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(resolution.Find(fixture.RootConflict.Source.Path));
        TransferDirectoryPlanEntry root = TransferDirectoryPlanEntry.Copy(fixture.Nodes[0].Source, choice.KeepBothCandidate, choice);
        IReadOnlyList<TransferDirectoryPlanEntry> nodes = [root,
            NewChild(fixture.Nodes[1].Source, @"D:\destination\source (2)\child"),
            NewChild(fixture.Nodes[2].Source, @"D:\destination\source (2)\new"),
            NewChild(fixture.Nodes[3].Source, @"D:\destination\source (2)\file.txt"),
            NewChild(fixture.Nodes[4].Source, @"D:\destination\source (2)\child\nested.txt")];

        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(fixture.Evidence.Source, resolution, nodes);

        Assert.AreSame(choice, plan.RootChoice);
        Assert.IsTrue(plan.Entries.All(entry => entry is TransferDirectoryPlanEntry.NewEntry));
        Assert.HasCount(fixture.Evidence.Source.EntryCount, plan.Entries);
        Assert.AreEqual(@"D:\destination\source (2)\child\nested.txt", plan.Entries[4].Target.CanonicalText);
    }

    /// <summary>A changing input enumeration is consumed exactly once before it becomes deletion authority.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenInputChangesOnEnumerationRetainsTheOneValidatedSkippedRoot()
    {
        TransferConflict conflict = DirectoryMergeConflictTestContext.Conflict("empty");
        TransferDirectoryMergeEvidence evidence = Assert.IsInstanceOfType<TransferDirectoryMergeEvidence>(conflict.Target.MergeEvidence);
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(TransferResolution.None, conflict, TransferConflictDecision.Skip);
        TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(resolution.Find(conflict.Source.Path));
        TransferDirectoryEntry source = Assert.IsInstanceOfType<TransferDirectoryEntry>(evidence.Source.Find(conflict.Source.Path));
        TransferDirectoryPlanEntry skipped = TransferDirectoryPlanEntry.Skip(source, choice);
        ChangingReceiptCollection<TransferDirectoryPlanEntry> supplied = new(skipped, null!);

        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(evidence.Source, resolution, supplied);

        Assert.AreSame(skipped, plan.Root);
        Assert.HasCount(1, plan.Entries);
        Assert.AreSame(choice.SourceSnapshot, conflict.Source);
    }

    /// <summary>Required evidence and mappings cannot be replaced with absent values or an empty plan.</summary>
    [TestMethod]
    public void CreateWhenRequiredFactsAreAbsentRejectsThem()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(fixture.Evidence.Source, fixture.Resolution, fixture.Nodes);

        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlan.Create(null!, fixture.Resolution, fixture.Nodes), "source");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlan.Create(fixture.Evidence.Source, null!, fixture.Nodes), "resolution");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlan.Create(fixture.Evidence.Source, fixture.Resolution, null!), "entries");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlan.Create(fixture.Evidence.Source, fixture.Resolution, [null!]), "entry");
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence.Source, fixture.Resolution, []));
        TransferConflictTestContext.AssertNullParameter(() => plan.Find(null!), "source");
    }

    private static TransferDirectoryPlanEntry NewChild(TransferDirectoryEntry source, string target)
    {
        return TransferDirectoryPlanEntry.Copy(source, GatewayTestContext.ParsePath(target), null);
    }
}
