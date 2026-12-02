using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves native descendant planning retains original source objects and exact independent decisions before effects.</summary>
[TestClass]
public sealed class WindowsTransferDirectoryPlanningTests
{
    /// <summary>Matching directories merge implicitly under one root decision while absent subtrees are complete new plans.</summary>
    [TestMethod]
    public void PlanWhenNestedDirectoryTargetsMatchBuildsCompleteOriginalMapping()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.CreateDirectory("source/nested");
            _ = root.WriteFile("source/nested/file", "new");
            _ = root.CreateDirectory("source/new");
            _ = root.WriteFile("source/new/leaf", "new subtree");
            _ = root.CreateDirectory("target/nested");
            _ = root.WriteFile("target/nested/extra", "retained");
        });
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        TransferDirectoryPlan plan = PlanOf(fixture.Inspect(resolution));
        Assert.AreSame(fixture.Tree, plan.Source);
        Assert.AreSame(resolution.Find(fixture.Source.Path), plan.RootChoice);
        Assert.HasCount(5, plan.Entries);
        _ = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.MergedEntry>(plan.Root);
        _ = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.MergedEntry>(plan.Find(PathOf(fixture.Root.Resolve("source/nested"))));
        _ = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.NewEntry>(plan.Find(PathOf(fixture.Root.Resolve("source/new/leaf"))));
        Assert.AreEqual("retained", File.ReadAllText(fixture.Root.Resolve("target/nested/extra")));
        Assert.IsFalse(File.Exists(fixture.Root.Resolve("target/nested/file")));
        Assert.IsFalse(Directory.Exists(fixture.Root.Resolve("target/new")));
    }

    /// <summary>Root merge never grants overwrite; every existing leaf is independently disclosed in source order.</summary>
    [TestMethod]
    public void PlanWhenFilesConflictDisclosesQualifiedLeafChoicesWithoutEffects()
    {
        using WindowsDirectoryPlanningFixture fixture = TwoFiles();
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(resolution));
        Assert.HasCount(2, conflicts.Conflicts);
        Assert.AreEqual(fixture.Root.Resolve("source/a.txt"), conflicts.Conflicts[0].Source.Path.CanonicalText);
        Assert.AreEqual(fixture.Root.Resolve("source/b.txt"), conflicts.Conflicts[1].Source.Path.CanonicalText);
        foreach (TransferConflict conflict in conflicts.Conflicts)
        {
            Assert.IsNotNull(conflict.Target.OverwriteEvidence);
            Assert.IsNull(conflict.Target.MergeEvidence);
            Assert.AreSame(DeletionCapability.NotRequested, conflict.Source.DeletionCapability);
        }
        Assert.AreEqual("old a", File.ReadAllText(fixture.Root.Resolve("target/a.txt")));
        Assert.AreEqual("old b", File.ReadAllText(fixture.Root.Resolve("target/b.txt")));
    }

    /// <summary>The first answer cannot hide another original conflict or refresh its source tree.</summary>
    [TestMethod]
    public void PlanWhenOneFileWasChosenRetainsChoiceAndRediscoversOnlyUnansweredLeaf()
    {
        using WindowsDirectoryPlanningFixture fixture = TwoFiles();
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        ConflictSet first = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(resolution));
        resolution = resolution.Add(first, TransferConflictDecision.OverwriteContents, TransferConflictScope.Current);
        ConflictSet second = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(resolution));
        Assert.HasCount(1, second.Conflicts);
        Assert.AreEqual(fixture.Root.Resolve("source/b.txt"), second.Conflicts[0].Source.Path.CanonicalText);
        resolution = resolution.Add(second, TransferConflictDecision.Skip, TransferConflictScope.Current);
        TransferDirectoryPlan plan = PlanOf(fixture.Inspect(resolution));
        Assert.AreSame(fixture.Tree, plan.Source);
        TransferDirectoryPlanEntry overwrite = plan.Find(first.Conflicts[0].Source.Path)!;
        Assert.AreSame(resolution.Find(overwrite.Source.Entry.Path), overwrite.Choice);
        _ = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.OverwriteEntry>(overwrite);
        _ = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.RetainedEntry>(plan.Find(second.Conflicts[0].Source.Path));
        Assert.AreEqual("old a", File.ReadAllText(fixture.Root.Resolve("target/a.txt")));
    }

    /// <summary>KeepBoth reserves ordinary source names before allocating an alternate for an earlier conflicting child.</summary>
    [TestMethod]
    public void PlanWhenOrdinarySiblingUsesFirstAlternateReservesNextExactName()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/a.txt", "desired");
            _ = root.WriteFile("source/a (2).txt", "ordinary");
            _ = root.WriteFile("target/a.txt", "old");
        });
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(resolution));
        Assert.HasCount(1, conflicts.Conflicts);
        Assert.AreEqual(fixture.Root.Resolve("target/a (3).txt"), conflicts.Conflicts[0].KeepBothCandidate.CanonicalText);
        resolution = resolution.Add(conflicts, TransferConflictDecision.KeepBoth, TransferConflictScope.Current);
        TransferDirectoryPlan plan = PlanOf(fixture.Inspect(resolution));
        Assert.AreEqual(conflicts.Conflicts[0].KeepBothCandidate, plan.Find(conflicts.Conflicts[0].Source.Path)!.Target);
        Assert.AreEqual(fixture.Root.Resolve("target/a (2).txt"), plan.Find(PathOf(fixture.Root.Resolve("source/a (2).txt")))!.Target.CanonicalText);
        Assert.IsFalse(File.Exists(fixture.Root.Resolve("target/a (3).txt")));
    }

    /// <summary>Skipping a directory opposed by a file retains its entire source subtree without executable descendants.</summary>
    [TestMethod]
    public void PlanWhenDirectoryConflictIsSkippedOmitsItsDescendantEffects()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.CreateDirectory("source/nested");
            _ = root.WriteFile("source/nested/keep", "retained source");
            _ = root.WriteFile("target/nested", "retained target");
        });
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(resolution));
        Assert.IsNull(conflicts.Conflicts[0].Target.OverwriteEvidence);
        resolution = resolution.Add(conflicts, TransferConflictDecision.Skip, TransferConflictScope.Current);
        TransferDirectoryPlan plan = PlanOf(fixture.Inspect(resolution));
        Assert.HasCount(2, plan.Entries);
        _ = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.RetainedEntry>(plan.Entries[1]);
        Assert.IsNull(plan.Find(PathOf(fixture.Root.Resolve("source/nested/keep"))));
        Assert.AreEqual("retained source", File.ReadAllText(fixture.Root.Resolve("source/nested/keep")));
    }

    /// <summary>KeepBoth on a directory maps its complete descendants into the one explicitly reserved new parent.</summary>
    [TestMethod]
    public void PlanWhenDirectoryConflictChoosesKeepBothMapsWholeSubtree()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.CreateDirectory("source/nested.ext");
            _ = root.WriteFile("source/nested.ext/file", "desired");
            _ = root.WriteFile("target/nested.ext", "old");
        });
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(resolution));
        Assert.AreEqual(fixture.Root.Resolve("target/nested.ext (2)"), conflicts.Conflicts[0].KeepBothCandidate.CanonicalText);
        resolution = resolution.Add(conflicts, TransferConflictDecision.KeepBoth, TransferConflictScope.All);
        TransferDirectoryPlan plan = PlanOf(fixture.Inspect(resolution));
        Assert.HasCount(3, plan.Entries);
        Assert.AreEqual(fixture.Root.Resolve("target/nested.ext (2)/file"), plan.Entries[2].Target.CanonicalText);
        Assert.IsFalse(Directory.Exists(fixture.Root.Resolve("target/nested.ext (2)")));
    }

    /// <summary>Whole-root KeepBoth keeps original tree observations while every planned target is newly created.</summary>
    [TestMethod]
    public void PlanWhenRootChoosesKeepBothPlansCompleteExclusiveTree()
    {
        using WindowsDirectoryPlanningFixture fixture = TwoFiles();
        TransferDirectoryPlan plan = PlanOf(fixture.Inspect(fixture.DecideRoot(TransferConflictDecision.KeepBoth)));
        Assert.AreSame(fixture.Tree, plan.Source);
        Assert.HasCount(3, plan.Entries);
        foreach (TransferDirectoryPlanEntry entry in plan.Entries)
        {
            _ = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.NewEntry>(entry);
        }
        Assert.AreEqual(fixture.Root.Resolve("alternate/a.txt"), plan.Entries[1].Target.CanonicalText);
    }

    /// <summary>Root skip produces one existing skip entry without inventing a directory transfer plan.</summary>
    [TestMethod]
    public void PlanWhenRootIsSkippedProducesOnlyExplicitSkip()
    {
        using WindowsDirectoryPlanningFixture fixture = TwoFiles();
        TransferPreflightSucceeded result = Assert.IsInstanceOfType<TransferPreflightSucceeded>(fixture.Inspect(fixture.DecideRoot(TransferConflictDecision.Skip)));
        Assert.HasCount(1, result.Plan);
        Assert.AreSame(TransferDisposition.Skip, result.Plan[0].Disposition);
        Assert.IsNull(result.Plan[0].DirectoryPlan);
    }

    /// <summary>A new target can use the same complete plan shape without granting merge or overwrite.</summary>
    [TestMethod]
    public void PlanWhenRootIsUnconflictedUsesSameNewTreeModel()
    {
        using WindowsDirectoryPlanningFixture fixture = TwoFiles();
        WindowsTransferDirectoryPlanning planner = new(fixture.Tree, TransferResolution.None, new WindowsDriveBoundary());
        TransferDirectoryPlan plan = PlanOf(planner.Plan(fixture.Source, PathOf(fixture.Root.Resolve("new")), CancellationToken.None));
        Assert.IsNull(plan.RootChoice);
        Assert.IsNull(plan.Evidence);
        Assert.HasCount(3, plan.Entries);
    }

    private static WindowsDirectoryPlanningFixture TwoFiles()
    {
        return WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/a.txt", "new a");
            _ = root.WriteFile("source/b.txt", "new b");
            _ = root.WriteFile("target/a.txt", "old a");
            _ = root.WriteFile("target/b.txt", "old b");
        });
    }

    private static TransferDirectoryPlan PlanOf(TransferPreflightOutcome result)
    {
        return Assert.IsInstanceOfType<TransferDirectoryPlan>(Assert.IsInstanceOfType<TransferPreflightSucceeded>(result).Plan[0].DirectoryPlan);
    }

    private static WindowsLocalPath PathOf(string text)
    {
        return WindowsDirectoryPlanningFixture.PathOf(text);
    }
}
