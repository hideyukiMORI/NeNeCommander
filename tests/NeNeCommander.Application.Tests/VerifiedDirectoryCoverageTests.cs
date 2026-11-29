using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves planned verification covers exact selected and retained memberships without weakening ordinary copies.</summary>
[TestClass]
public sealed class VerifiedDirectoryCoverageTests
{
    /// <summary>Mapped, skipped and destination-only members remain separate immutable observations.</summary>
    [TestMethod]
    public void FromPlanWhenMixedMergeDerivesBothCompleteRetentionSets()
    {
        VerifiedDirectoryTestContext fixture = new();
        VerifiedDirectoryCoverage.PlannedDirectory root = Assert.IsInstanceOfType<VerifiedDirectoryCoverage.PlannedDirectory>(fixture.Coverage(0));
        Assert.AreSame(fixture.Plan, root.Plan);
        Assert.AreSame(fixture.Plan.Root, root.Directory);
        Assert.IsEmpty(root.RetainedSources);
        Assert.HasCount(2, root.PreservedTargets);
        VerifiedDirectoryCoverage nested = fixture.Coverage(1);
        Assert.HasCount(1, nested.RetainedSources);
        Assert.AreSame(fixture.Original.Nodes[4].Source, nested.RetainedSources[0]);
        Assert.HasCount(2, nested.PreservedTargets);
        _ = Assert.ThrowsExactly<NotSupportedException>(() => ((IList<TransferDirectoryEntry>)nested.RetainedSources).Clear());
        _ = Assert.ThrowsExactly<NotSupportedException>(() => ((IList<TransferDirectoryEntry>)root.PreservedTargets).Clear());
        Assert.IsEmpty(fixture.Coverage(2).PreservedTargets);
        Assert.IsEmpty(VerifiedDirectoryCoverage.ExactCopy.RetainedSources);
        Assert.IsEmpty(VerifiedDirectoryCoverage.ExactCopy.PreservedTargets);
    }

    /// <summary>A receipt retains the exact resolved plan and cannot substitute an equal foreign plan.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenPlanIsForeignRefusesReceiptButAcceptsItsExactOwner()
    {
        VerifiedDirectoryTestContext fixture = new();
        VerifiedTreeBoundary boundary = VerifiedTreeBoundary.Create([], []);
        VerifiedCopyReceipt receipt = VerifiedCopyReceipt.Create(fixture.Source, fixture.Root, boundary);
        Assert.AreSame(fixture.Root, receipt.Root);
        VerifiedDirectoryTestContext foreign = new();
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => VerifiedCopyReceipt.Create(fixture.Source, foreign.Root, boundary));
        StringAssert.Contains(rejected.Message, "frozen source and target");
        _ = Assert.ThrowsExactly<ArgumentException>(() => VerifiedCopyReceipt.Create(fixture.Original.RootConflict.Source, fixture.Root, boundary));
    }

    /// <summary>A file, skipped node or equal-valued directory outside the plan cannot mint directory coverage.</summary>
    [TestMethod]
    [DataRow(3)]
    [DataRow(4)]
    public void FromPlanWhenNodeIsNotASelectedDirectoryRejectsIt(int node)
    {
        VerifiedDirectoryTestContext fixture = new();
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => fixture.Coverage(node));
        StringAssert.Contains(rejected.Message, "exact selected directory node");
    }

    /// <summary>Original node identity is required even for a structurally equal plan.</summary>
    [TestMethod]
    public void FromPlanWhenNodeIsForeignOrMissingRejectsIt()
    {
        VerifiedDirectoryTestContext fixture = new();
        VerifiedDirectoryTestContext foreign = new();
        _ = Assert.ThrowsExactly<ArgumentException>(() => VerifiedDirectoryCoverage.FromPlan(fixture.Plan, foreign.Plan.Root));
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => VerifiedDirectoryCoverage.FromPlan(null!, fixture.Plan.Root));
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => VerifiedDirectoryCoverage.FromPlan(fixture.Plan, null!));
    }

    /// <summary>A selected child may not disappear, be duplicated or be replaced by an unrelated child.</summary>
    [TestMethod]
    [DataRow("missing")]
    [DataRow("duplicate")]
    [DataRow("foreign")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void DirectoryWhenMappingsDoNotCoverExactPlanRejectsThem(string defect)
    {
        VerifiedDirectoryTestContext fixture = new();
        VerifiedCopyEntry replacement = defect == "duplicate" ? fixture.Nested : new VerifiedDirectoryTestContext().Nested;
        IReadOnlyList<VerifiedCopyEntry> children = defect == "missing" ? [fixture.Nested, fixture.Renamed]
            : defect == "duplicate" ? [replacement, fixture.Nested, fixture.Copied] : [replacement, fixture.Renamed, fixture.Copied];
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => fixture.Directory(0, children));
        StringAssert.Contains(rejected.Message, defect == "missing" ? "cover every original source child" : "complete exact plan mappings");
    }

    /// <summary>Retained source entries cannot be smuggled into copied-file evidence.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public void DirectoryWhenSkippedChildClaimsVerificationRejectsIt()
    {
        VerifiedDirectoryTestContext fixture = new();
        TransferDirectoryPlanEntry skipped = fixture.Original.Nodes[4];
        VerifiedCopyEntry child = VerifiedCopyEntry.File(skipped.Source.Entry, DirectoryMergeTestContext.File(skipped.Target.CanonicalText).Entry,
            ReceiptObservationTestContext.Content(3).Hash, FileVerificationRequirements.DefaultStream);
        _ = Assert.ThrowsExactly<ArgumentException>(() => fixture.Directory(1, [child]));
    }

    /// <summary>Ordinary complete-copy roots cannot embed selective coverage without its admitted plan.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public void DirectoryWhenOrdinaryParentContainsPlannedChildRejectsIt()
    {
        VerifiedDirectoryTestContext fixture = new();
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => VerifiedCopyEntry.Directory(fixture.Root.Source, fixture.Root.Target, [fixture.Nested]));
        StringAssert.Contains(rejected.Message, "cannot contain qualified subset coverage");
    }

    /// <summary>The original source identity, admitted target object and selected exact target path are all required.</summary>
    [TestMethod]
    [DataRow("source")]
    [DataRow("target-object")]
    [DataRow("target-path")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void DirectoryWhenRootBindingChangesRejectsIt(string defect)
    {
        VerifiedDirectoryTestContext fixture = new();
        VerifiedEntrySnapshot alternate = DirectoryMergeTestContext.Directory("D:/other").Entry;
        VerifiedEntrySnapshot source = defect == "source" ? alternate : fixture.Root.Source;
        VerifiedEntrySnapshot target = defect == "target-object"
            ? VerifiedEntrySnapshot.Create(fixture.Root.Target.Path, fixture.Root.Target.Identity, alternate.ObjectIdentity)
            : defect == "target-path" ? alternate : fixture.Root.Target;
        _ = Assert.ThrowsExactly<ArgumentException>(() => VerifiedCopyEntry.Directory(source, target,
            [fixture.Nested, fixture.Renamed, fixture.Copied], fixture.Coverage(0)));
    }
}
