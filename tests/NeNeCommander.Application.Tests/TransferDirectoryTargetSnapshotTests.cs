using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves separately disclosed child observations cannot alter approved container or membership authority.</summary>
[TestClass]
public sealed class TransferDirectoryTargetSnapshotTests
{
    /// <summary>A fresh child decision updates only that preserved child; original source and container evidence remain exact.</summary>
    [TestMethod]
    public void CreateWhenChildWasRedisclosedRetainsFreshDecisionAndOriginalContainers()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryEntry observed = Refreshed(fixture, DirectoryEntryKind.File);
        TransferDirectoryPlan plan = WithNested(fixture, observed);
        TransferDirectoryPlanEntry.MergedEntry nested = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.MergedEntry>(plan.Entries[1]);
        TransferDirectorySnapshot target = plan.TargetDirectory(nested);
        VerifiedDirectoryCoverage coverage = VerifiedDirectoryCoverage.FromPlan(plan, nested);
        Assert.AreSame(fixture.Evidence.Source, plan.Source);
        Assert.AreSame(fixture.Evidence, plan.Evidence);
        Assert.AreSame(nested.Binding.Target.Entry, target.Entry);
        Assert.AreSame(observed, target.Children.Single(child => child.Entry.Path == observed.Entry.Path));
        Assert.AreSame(observed, coverage.PreservedTargets.Single(child => child.Entry.Path == observed.Entry.Path));
        Assert.AreNotEqual(observed.Entry.Identity, nested.Binding.Target.Children[0].Entry.Identity);
        Assert.HasCount(nested.Binding.Target.Children.Count, target.Children);
    }

    /// <summary>A disclosed child cannot change a member's original kind, even when its path is unchanged.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenRedisclosedMemberHasDifferentKindRejectsPlan()
    {
        DirectoryMergePlanTestContext fixture = new();
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => WithNested(fixture, Refreshed(fixture, DirectoryEntryKind.Directory)));
        StringAssert.Contains(rejected.Message, "original target membership or kind");
    }

    /// <summary>A full target observation at another path cannot enter the conflict that authorizes a child decision.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenObservationHasForeignPathRejectsConflictTarget()
    {
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferConflictTarget.Create(GatewayTestContext.ParsePath(@"D:\target\file"),
            TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Unconfirmed), null,
            DirectoryMergeTestContext.File(@"D:\target\other")));
        StringAssert.Contains(rejected.Message, "same exact observation");
    }

    /// <summary>A qualified merge capability cannot be paired with another full observation or a file kind.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenObservationDisagreesWithMergeEvidenceRejectsConflictTarget()
    {
        TransferConflictTarget target = DirectoryMergeConflictTestContext.Conflict("empty").Target;
        TransferDirectoryEntry wrong = TransferDirectoryEntry.Create(target.ObservedTarget!.Entry, DirectoryEntryKind.File);
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferConflictTarget.Create(target.Path, target.Overwrite, target.MergeEvidence, wrong));
        Assert.AreSame(DirectoryEntryKind.Directory, target.ObservedTarget.Kind);
    }

    /// <summary>Value-equal foreign plan nodes cannot obtain target observations owned by another plan.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void TargetDirectoryWhenNodeIsForeignRejectsIt()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(fixture.Evidence.Source, fixture.Resolution, fixture.Nodes);
        TransferDirectoryPlanEntry.MergedEntry root = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.MergedEntry>(plan.Root);
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => plan.TargetDirectory(root with { }));
        StringAssert.Contains(rejected.Message, "exact merged node from this plan");
        TransferConflictTestContext.AssertNullParameter(() => plan.TargetDirectory(null!), "directory");
    }

    private static TransferDirectoryEntry Refreshed(DirectoryMergePlanTestContext fixture, DirectoryEntryKind kind)
    {
        VerifiedEntrySnapshot original = fixture.Evidence.Directories[1].Target.Children[0].Entry;
        FileIdentity identity = Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("fresh child")).Identity;
        return TransferDirectoryEntry.Create(VerifiedEntrySnapshot.Create(original.Path, identity, original.ObjectIdentity), kind);
    }

    private static TransferDirectoryPlan WithNested(DirectoryMergePlanTestContext fixture, TransferDirectoryEntry observed)
    {
        TransferConflict prior = fixture.NestedConflict;
        TransferConflict fresh = TransferConflict.Create(prior.Source, TransferConflictTarget.Create(prior.ExistingTarget,
            TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Unconfirmed), null, observed), prior.KeepBothCandidate);
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(fixture.Resolution, fresh, TransferConflictDecision.Skip);
        TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(resolution.Find(prior.Source.Path));
        TransferDirectoryPlanEntry[] nodes = [.. fixture.Nodes];
        nodes[4] = TransferDirectoryPlanEntry.Skip(nodes[4].Source, choice);
        return TransferDirectoryPlan.Create(fixture.Evidence.Source, resolution, nodes);
    }
}
