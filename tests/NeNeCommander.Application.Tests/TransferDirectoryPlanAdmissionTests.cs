using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves directory plan admission rejects partial, aliased and foreign execution mappings.</summary>
[TestClass]
public sealed class TransferDirectoryPlanAdmissionTests
{
    /// <summary>No omitted source, duplicate reservation, foreign source or reordered parent enters execution.</summary>
    [TestMethod]
    [DataRow("missing")]
    [DataRow("duplicate-source")]
    [DataRow("duplicate-target")]
    [DataRow("foreign-source")]
    [DataRow("wrong-root")]
    [DataRow("child-before-parent")]
    [DataRow("wrong-child-target")]
    [DataRow("foreign-merge")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenTreeMappingIsInvalidRejectsIt(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        IReadOnlyList<TransferDirectoryPlanEntry> nodes = DefectiveNodes(fixture, defect);

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence, fixture.Resolution, nodes));
    }

    /// <summary>Equal decision values from a different conflict never replace the exact accepted choice.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenDescendantChoiceWasNotSelectedRejectsForeignChoice()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferConflictChoice foreign = TransferConflictChoice.Create(fixture.NewConflict, TransferConflictDecision.KeepBoth);
        TransferDirectoryPlanEntry[] nodes = [.. fixture.Nodes];
        nodes[2] = TransferDirectoryPlanEntry.Copy(nodes[2].Source, foreign.KeepBothCandidate, foreign);

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence, fixture.Resolution, nodes));
    }

    /// <summary>An alternate target cannot occupy an original retained destination-only entry.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public void CreateWhenKeepBothCandidateIsAnExistingRetainedEntryRejectsIt()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferConflict occupied = DirectoryMergePlanTestContext.Conflict(fixture.Nodes[2].Source,
            fixture.NewConflict.Target, @"D:\destination\source\keep.txt");
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(fixture.Resolution, occupied, TransferConflictDecision.KeepBoth);
        TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(resolution.Find(occupied.Source.Path));
        TransferDirectoryPlanEntry[] nodes = [.. fixture.Nodes];
        nodes[2] = TransferDirectoryPlanEntry.Copy(nodes[2].Source, choice.KeepBothCandidate, choice);

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence, resolution, nodes));
    }

    /// <summary>Root consent cannot be omitted, changed to a different action or moved to another evidence owner.</summary>
    [TestMethod]
    [DataRow("unresolved")]
    [DataRow("other-decision")]
    [DataRow("foreign-evidence")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenRootAuthorityDoesNotMatchRejectsIt(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryMergeEvidence evidence = defect == "foreign-evidence"
            ? TransferDirectoryMergeEvidence.Create(fixture.Evidence.Source, fixture.Evidence.Directories) : fixture.Evidence;
        TransferResolution resolution = defect switch
        {
            "unresolved" => TransferResolution.None,
            "other-decision" => DirectoryMergePlanTestContext.Add(fixture.Resolution, fixture.RootConflict, TransferConflictDecision.KeepBoth),
            _ => fixture.Resolution,
        };

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(evidence, resolution, fixture.Nodes));
    }

    /// <summary>Explicitly skipped root descendants can never be executable nodes.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenSkippedRootStillContainsExecutableChildrenRejectsThem()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(fixture.Resolution, fixture.RootConflict, TransferConflictDecision.Skip);
        TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(resolution.Find(fixture.RootConflict.Source.Path));
        TransferDirectoryPlanEntry[] nodes = [.. fixture.Nodes];
        nodes[0] = TransferDirectoryPlanEntry.Skip(nodes[0].Source, choice);

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence, resolution, nodes));
    }

    /// <summary>A whole-root alternate cannot escape the original target's direct parent.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CreateWhenRootAlternateEscapesItsParentRejectsIt()
    {
        TransferConflict original = DirectoryMergeConflictTestContext.Conflict("empty");
        TransferDirectoryMergeEvidence evidence = Assert.IsInstanceOfType<TransferDirectoryMergeEvidence>(original.Target.MergeEvidence);
        TransferConflict escaped = TransferConflict.Create(original.Source, original.Target, GatewayTestContext.ParsePath(@"D:\outside\empty"));
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(TransferResolution.None, escaped, TransferConflictDecision.KeepBoth);
        TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(resolution.Find(escaped.Source.Path));
        TransferDirectoryEntry source = Assert.IsInstanceOfType<TransferDirectoryEntry>(evidence.Source.Find(original.Source.Path));
        TransferDirectoryPlanEntry root = TransferDirectoryPlanEntry.Copy(source, escaped.KeepBothCandidate, choice);

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(evidence, resolution, [root]));
    }

    private static IReadOnlyList<TransferDirectoryPlanEntry> DefectiveNodes(DirectoryMergePlanTestContext fixture, string defect)
    {
        TransferDirectoryPlanEntry[] nodes = [.. fixture.Nodes];
        return defect switch
        {
            "missing" => [nodes[0], nodes[1], nodes[2], nodes[3]],
            "duplicate-source" => [.. nodes, nodes[3]],
            "wrong-root" => [nodes[1], nodes[0], nodes[2], nodes[3], nodes[4]],
            "child-before-parent" => [nodes[0], nodes[4], nodes[1], nodes[2], nodes[3]],
            "duplicate-target" => [nodes[0], nodes[1], nodes[2], TransferDirectoryPlanEntry.Copy(nodes[3].Source, nodes[2].Target, null), nodes[4]],
            "wrong-child-target" => [nodes[0], nodes[1], nodes[2], TransferDirectoryPlanEntry.Copy(nodes[3].Source,
                GatewayTestContext.ParsePath(@"D:\destination\source\other.txt"), null), nodes[4]],
            "foreign-source" => [nodes[0], nodes[1], nodes[2], TransferDirectoryPlanEntry.Copy(
                TransferDirectoryEntry.Create(nodes[3].Source.Entry, nodes[3].Source.Kind), nodes[3].Target, null), nodes[4]],
            _ => [nodes[0], TransferDirectoryPlanEntry.Merge(nodes[1].Source,
                TransferMergeDirectory.Create(fixture.Evidence.Directories[1].Source, fixture.Evidence.Directories[1].Target)), nodes[2], nodes[3], nodes[4]],
        };
    }
}
