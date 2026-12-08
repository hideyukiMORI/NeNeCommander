using System;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves a resumed native plan cannot refresh original evidence or downgrade exact leaf consent.</summary>
[TestClass]
public sealed class WindowsTransferDirectoryPlanningRefusalTests
{
    /// <summary>A changed original source or target remains a rejection even when the planner is reconstructed for another answer.</summary>
    [TestMethod]
    [DataRow("source/file")]
    [DataRow("target/new-member")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void PlanWhenOriginalChildChangesDoesNotRefreshEvidence(string changed)
    {
        using WindowsDirectoryPlanningFixture fixture = OneFile();
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        _ = fixture.Root.WriteFile(changed, "different length");
        _ = Assert.Throws<IOException>(() => fixture.Inspect(resolution));
        _ = Assert.Throws<IOException>(() => fixture.Inspect(resolution));
        Assert.AreEqual(2, fixture.Tree.EntryCount);
        Assert.IsFalse(File.Exists(fixture.Root.Resolve("target/file (2)")));
    }

    /// <summary>Overwrite consent cannot survive a new hardlink even if content metadata and directory membership remain unchanged.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void PlanWhenConfirmedOverwriteTargetGainsAliasRefusesDowngrade()
    {
        using WindowsDirectoryPlanningFixture fixture = OneFile();
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(resolution));
        resolution = resolution.Add(conflicts, TransferConflictDecision.OverwriteContents, TransferConflictScope.Current);
        _ = fixture.Root.CreateHardLink("alias", "target/file");
        _ = Assert.Throws<IOException>(() => fixture.Inspect(resolution));
        Assert.AreEqual("old", File.ReadAllText(fixture.Root.Resolve("target/file")));
        Assert.AreEqual("old", File.ReadAllText(fixture.Root.Resolve("alias")));
    }

    /// <summary>A hardlinked source cannot be offered overwrite merely because its parent qualified for merge.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void PlanWhenSourceFileIsHardlinkedDisclosesOnlySafeLeafChoices()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/file", "desired");
            _ = root.CreateHardLink("alias", "source/file");
            _ = root.WriteFile("target/file", "old");
        });
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(fixture.DecideRoot(TransferConflictDecision.MergeContents)));
        Assert.IsNull(conflicts.Conflicts[0].Target.OverwriteEvidence);
        Assert.AreSame(TransferOverwriteUnavailableReason.MultipleLinks,
            Assert.IsInstanceOfType<TransferOverwriteCapability.UnavailableOverwrite>(conflicts.Conflicts[0].Target.Overwrite).Reason);
        Assert.IsNull(conflicts.Conflicts[0].Target.MergeEvidence);
    }

    /// <summary>Skipped subtrees remain part of original source preflight and cannot hide an inserted source entry.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-018")]
    public void PlanWhenSkippedSubtreeChangesStillRejectsWholeAttempt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.CreateDirectory("source/nested");
            _ = root.WriteFile("target/nested", "old");
        });
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(resolution));
        resolution = resolution.Add(conflicts, TransferConflictDecision.Skip, TransferConflictScope.Current);
        _ = fixture.Root.WriteFile("source/nested/late", "keep");
        _ = Assert.Throws<IOException>(() => fixture.Inspect(resolution));
        Assert.AreEqual("keep", File.ReadAllText(fixture.Root.Resolve("source/nested/late")));
        Assert.AreEqual("old", File.ReadAllText(fixture.Root.Resolve("target/nested")));
    }

    /// <summary>An occupied confirmed whole-root alternate is never implicitly merged or replaced.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void PlanWhenWholeRootAlternateWasTakenRefusesWithoutEffects()
    {
        using WindowsDirectoryPlanningFixture fixture = OneFile();
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.KeepBoth);
        string path = fixture.Root.CreateDirectory("alternate");
        _ = fixture.Root.WriteFile("alternate/foreign", "retained");
        _ = Assert.Throws<IOException>(() => fixture.Inspect(resolution));
        Assert.AreEqual("retained", File.ReadAllText(System.IO.Path.Join(path, "foreign")));
        Assert.IsFalse(File.Exists(System.IO.Path.Join(path, "file")));
    }

    /// <summary>Cancellation before native traversal produces no plan or filesystem effects.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-011")]
    public void PlanWhenAlreadyCancelledDoesNotIssueAPlan()
    {
        using WindowsDirectoryPlanningFixture fixture = OneFile();
        WindowsTransferDirectoryPlanning planner = new(fixture.Tree, fixture.DecideRoot(TransferConflictDecision.MergeContents), new WindowsDriveBoundary());
        _ = Assert.Throws<OperationCanceledException>(() => planner.Plan(fixture.Source, fixture.Target, new CancellationToken(true)));
        Assert.AreEqual("old", File.ReadAllText(fixture.Root.Resolve("target/file")));
    }

    /// <summary>The immutable source tree cannot be attached to a substituted root at native plan admission.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void PlanWhenSourceRootWasSubstitutedRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = OneFile();
        WindowsTransferDirectoryPlanning planner = new(fixture.Tree, fixture.DecideRoot(TransferConflictDecision.MergeContents), new WindowsDriveBoundary());
        FileEntrySnapshot other = WindowsLocalOperationTestContext.LocalSnapshot(fixture.Target.CanonicalText);
        _ = Assert.Throws<ArgumentException>(() => planner.Plan(other, fixture.Target, CancellationToken.None));
        Assert.AreEqual("old", File.ReadAllText(fixture.Root.Resolve("target/file")));
    }

    /// <summary>Reusing a completed planner cannot silently append a second copy of its entries or conflicts.</summary>
    [TestMethod]
    public void PlanWhenAttemptWasAlreadyConsumedRefusesReentry()
    {
        using WindowsDirectoryPlanningFixture fixture = OneFile();
        WindowsTransferDirectoryPlanning planner = new(fixture.Tree, fixture.DecideRoot(TransferConflictDecision.MergeContents), new WindowsDriveBoundary());
        _ = Assert.IsInstanceOfType<ConflictSet>(planner.Plan(fixture.Source, fixture.Target, CancellationToken.None));
        _ = Assert.Throws<ArgumentException>(() => planner.Plan(fixture.Source, fixture.Target, CancellationToken.None));
    }

    private static WindowsDirectoryPlanningFixture OneFile()
    {
        return WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/file", "desired");
            _ = root.WriteFile("target/file", "old");
        });
    }
}
