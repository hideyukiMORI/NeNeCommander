using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves one original source tree and its exact decisions survive transfer annotations.</summary>
[TestClass]
public sealed class TransferDirectoryWorkTests
{
    /// <summary>Targets and root choices cannot discard the original descendant observations.</summary>
    [TestMethod]
    public void WithDirectoryWorkWhenOtherAnnotationsChangeRetainsOriginalSourceAndChoices()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryWork work = TransferDirectoryWork.Observe(fixture.Evidence.Source, fixture.Resolution);
        TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(fixture.Resolution.Find(fixture.RootConflict.Source.Path));

        FileEntrySnapshot result = fixture.RootConflict.Source.WithDirectoryWork(work).WithConflictChoice(choice)
            .WithTransferTarget(fixture.RootConflict.ExistingTarget);

        Assert.AreSame(work, result.DirectoryWork);
        Assert.AreSame(choice, result.ConflictChoice);
        Assert.AreSame(fixture.RootConflict.ExistingTarget, result.TransferTarget);
        Assert.AreEqual(fixture.RootConflict.Source.Identity, result.Identity);
        Assert.AreSame(fixture.Evidence.Source, work.Source);
        Assert.AreSame(fixture.Resolution, Assert.IsInstanceOfType<TransferDirectoryWork.ObservedDirectory>(work).Resolution);
        Assert.IsNull(fixture.RootConflict.Source.DirectoryWork);
    }

    /// <summary>Source annotation refuses a different root path or full identity.</summary>
    [TestMethod]
    [DataRow("path")]
    [DataRow("identity")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void WithDirectoryWorkWhenSourceRootIsForeignRejectsIt(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryWork work = TransferDirectoryWork.Observe(fixture.Evidence.Source, fixture.Resolution);
        FileSystemPath path = defect == "path" ? GatewayTestContext.ParsePath(@"C:\other") : fixture.RootConflict.Source.Path;
        FileIdentity identity = defect == "identity"
            ? Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("different")).Identity : fixture.RootConflict.Source.Identity;
        FileEntrySnapshot source = FileEntrySnapshot.Create(path, identity, DeletionCapability.NotRequested);

        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => source.WithDirectoryWork(work));
        StringAssert.Contains(rejected.Message, "original source root");
    }

    /// <summary>Another selected root's decision must not enter this root's continuation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void ObserveWhenResolutionContainsForeignSourcesRejectsIt()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferConflict foreign = DirectoryMergeConflictTestContext.Conflict("other");
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(fixture.Resolution, foreign, TransferConflictDecision.Skip);

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryWork.Observe(fixture.Evidence.Source, resolution));
    }

    /// <summary>Same-path choices from a changed source identity cannot enter an original tree.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void ObserveWhenChoiceSourceIdentityChangedRejectsIt()
    {
        DirectoryMergePlanTestContext fixture = new();
        FileEntrySnapshot changed = FileEntrySnapshot.Create(fixture.NewConflict.Source.Path,
            Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("changed")).Identity, DeletionCapability.NotRequested);
        TransferConflict foreign = TransferConflict.Create(changed, fixture.NewConflict.Target, fixture.NewConflict.KeepBothCandidate);
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(fixture.Resolution, foreign, TransferConflictDecision.Skip);

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryWork.Observe(fixture.Evidence.Source, resolution));
    }

    /// <summary>Tree projection preserves latest exact choice references while excluding other roots.</summary>
    [TestMethod]
    public void ForTreeWhenOtherRootsHaveDecisionsRetainsOnlyOwnedChoiceHistory()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferConflict foreign = DirectoryMergeConflictTestContext.Conflict("other");
        TransferResolution all = DirectoryMergePlanTestContext.Add(fixture.Resolution, foreign, TransferConflictDecision.Skip);
        all = DirectoryMergePlanTestContext.Add(all, fixture.NewConflict, TransferConflictDecision.Skip);

        TransferResolution projected = all.ForTree(fixture.Evidence.Source);
        TransferDirectoryWork work = TransferDirectoryWork.Observe(fixture.Evidence.Source, projected);

        Assert.HasCount(4, projected.Choices);
        Assert.IsNull(projected.Find(foreign.Source.Path));
        Assert.AreSame(all.Find(fixture.NewConflict.Source.Path), projected.Find(fixture.NewConflict.Source.Path));
        Assert.AreSame(TransferConflictDecision.Skip, projected.Find(fixture.NewConflict.Source.Path)?.Decision);
        Assert.AreSame(fixture.Resolution.Choices[0], projected.Choices[0]);
        Assert.AreSame(projected, Assert.IsInstanceOfType<TransferDirectoryWork.ObservedDirectory>(work).Resolution);
    }

    /// <summary>An exclusive whole-tree target uses the same plan without inventing a conflict or merge capability.</summary>
    [TestMethod]
    public void ResolveWhenWholeTargetIsNewRetainsTheSameCompleteSourceTree()
    {
        TransferDirectoryEntry child = DirectoryMergeTestContext.File(@"C:\source\child.txt");
        TransferSourceTree source = TransferSourceTree.Create([DirectoryMergeTestContext.Contents(@"C:\source", child)]);
        TransferDirectoryEntry root = Assert.IsInstanceOfType<TransferDirectoryEntry>(source.Find(source.Root.Entry.Path));
        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(source, TransferResolution.None,
            [TransferDirectoryPlanEntry.Copy(root, GatewayTestContext.ParsePath(@"D:\target\source"), null),
                TransferDirectoryPlanEntry.Copy(child, GatewayTestContext.ParsePath(@"D:\target\source\child.txt"), null)]);

        TransferDirectoryWork work = TransferDirectoryWork.Resolve(plan);

        Assert.AreSame(source, work.Source);
        Assert.AreSame(plan, Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(work).Plan);
        Assert.IsNull(plan.RootChoice);
        Assert.IsNull(plan.Evidence);
        Assert.HasCount(2, plan.Entries);
    }

    /// <summary>Equal repeated answers retain the newly issued decision reference required by continuation ownership.</summary>
    [TestMethod]
    public void FindWhenTheSameDecisionIsRepeatedReturnsTheLatestIssuedReference()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferConflictChoice original = Assert.IsInstanceOfType<TransferConflictChoice>(fixture.Resolution.Find(fixture.RootConflict.Source.Path));

        TransferResolution repeated = DirectoryMergePlanTestContext.Add(fixture.Resolution, fixture.RootConflict, TransferConflictDecision.MergeContents);

        Assert.AreEqual(original, repeated.Choices[^1]);
        Assert.AreNotSame(original, repeated.Choices[^1]);
        Assert.AreSame(repeated.Choices[^1], repeated.Find(fixture.RootConflict.Source.Path));
        Assert.AreSame(repeated.Choices[^1], repeated.ForTree(fixture.Evidence.Source).Find(fixture.RootConflict.Source.Path));
    }

    /// <summary>Required work and lookup facts cannot be absent.</summary>
    [TestMethod]
    public void CreateWhenDirectoryWorkFactsAreAbsentRejectsThem()
    {
        DirectoryMergePlanTestContext fixture = new();

        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryWork.Observe(null!, fixture.Resolution), "source");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryWork.Observe(fixture.Evidence.Source, null!), "resolution");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryWork.Resolve(null!), "plan");
        TransferConflictTestContext.AssertNullParameter(() => fixture.RootConflict.Source.WithDirectoryWork(null!), "directoryWork");
        TransferConflictTestContext.AssertNullParameter(() => fixture.Resolution.Find(null!), "source");
        TransferConflictTestContext.AssertNullParameter(() => fixture.Resolution.ForTree(null!), "tree");
    }
}
