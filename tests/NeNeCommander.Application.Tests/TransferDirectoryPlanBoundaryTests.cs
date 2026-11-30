using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves root and child mappings consume only the exact selected decision under the admitted parent.</summary>
[TestClass]
public sealed class TransferDirectoryPlanBoundaryTests
{
    /// <summary>A value-equal merge root from another binding cannot replace the disclosed owner.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenMergeRootBindingIsForeignRejectsIt()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryPlanEntry[] nodes = [.. fixture.Nodes];
        nodes[0] = TransferDirectoryPlanEntry.Merge(nodes[0].Source,
            TransferMergeDirectory.Create(fixture.Evidence.Root.Source, fixture.Evidence.Root.Target));
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence.Source, fixture.Resolution, nodes));
    }

    /// <summary>A skipped root requires the exact selected Skip, even when another choice has equal values.</summary>
    [TestMethod]
    [DataRow("missing")]
    [DataRow("foreign")]
    [DataRow("keep-both")]
    public void CreateWhenRetainedRootChoiceIsNotSelectedRejectsIt(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferConflictChoice choice = TransferConflictChoice.Create(fixture.RootConflict, TransferConflictDecision.Skip);
        TransferDirectoryPlanEntry root = TransferDirectoryPlanEntry.Skip(fixture.Nodes[0].Source, choice);
        TransferResolution resolution = defect == "missing" ? TransferResolution.None
            : DirectoryMergePlanTestContext.Add(TransferResolution.None, fixture.RootConflict,
                defect == "keep-both" ? TransferConflictDecision.KeepBoth : TransferConflictDecision.Skip);
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence.Source, resolution, [root]));
    }

    /// <summary>An absent ordinary target cannot inherit a fabricated conflict choice or a silent alternate mapping.</summary>
    [TestMethod]
    [DataRow("skip")]
    [DataRow("keep-both")]
    [DataRow("unselected")]
    [DataRow("unanswered")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenUnconflictedChildHasConflictAuthorityRejectsIt(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryPlanEntry[] nodes = [.. fixture.Nodes];
        TransferConflict conflict = DirectoryMergePlanTestContext.Conflict(nodes[3].Source,
            DirectoryMergePlanTestContext.Target(nodes[3].Target.CanonicalText), "D:/destination/source/file (2).txt");
        TransferConflictDecision decision = defect == "skip" ? TransferConflictDecision.Skip : TransferConflictDecision.KeepBoth;
        TransferResolution selected = DirectoryMergePlanTestContext.Add(fixture.Resolution, conflict, decision);
        TransferConflictChoice choice = selected.Find(conflict.Source.Path)!;
        nodes[3] = defect == "unanswered" ? nodes[3] : defect == "skip"
            ? TransferDirectoryPlanEntry.Skip(nodes[3].Source, choice)
            : TransferDirectoryPlanEntry.Copy(nodes[3].Source, conflict.KeepBothCandidate, choice);
        TransferResolution resolution = defect == "unselected" ? fixture.Resolution : selected;
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence.Source, resolution, nodes));
    }

    /// <summary>An implicit nested merge cannot ignore a later explicit Skip on that directory.</summary>
    [TestMethod]
    public void CreateWhenMergedChildWasExplicitlySkippedRejectsTheOldMapping()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferConflict conflict = DirectoryMergePlanTestContext.Conflict(fixture.Nodes[1].Source,
            DirectoryMergePlanTestContext.Target(fixture.Nodes[1].Target.CanonicalText), "D:/destination/source/child (2)");
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(fixture.Resolution, conflict, TransferConflictDecision.Skip);
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence.Source, resolution, fixture.Nodes));
    }

    /// <summary>A selected alternate still refers to the original ordinary conflict name.</summary>
    [TestMethod]
    public void CreateWhenChildChoiceNamesAnotherConflictRejectsIt()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryPlanEntry[] nodes = [.. fixture.Nodes];
        TransferConflict conflict = DirectoryMergePlanTestContext.Conflict(nodes[2].Source,
            DirectoryMergePlanTestContext.Target("D:/destination/source/different"), nodes[2].Target.CanonicalText);
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(fixture.Resolution, conflict, TransferConflictDecision.KeepBoth);
        nodes[2] = TransferDirectoryPlanEntry.Copy(nodes[2].Source, nodes[2].Target, resolution.Find(conflict.Source.Path));
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence.Source, resolution, nodes));
    }
}
