using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Rejects ambiguous root ownership and execution-state substitution before a descendant question is admitted.</summary>
[TestClass]
public sealed class TransferConflictTreeBoundaryTests
{
    /// <summary>Repeated selected roots, selected ancestor overlap and resolved effects-state cannot own a new question.</summary>
    [TestMethod]
    [DataRow("duplicate-root")]
    [DataRow("overlap")]
    [DataRow("resolved")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void IsValidConflictSetWhenSourceOwnershipIsAmbiguousRejectsIt(string defect)
    {
        VerifiedDirectoryTestContext fixture = new();
        FileEntrySnapshot original = fixture.Original.RootConflict.Source;
        FileEntrySnapshot observed = original.WithDirectoryWork(TransferDirectoryWork.Observe(fixture.Plan.Source, TransferResolution.None));
        FileEntrySnapshot child = FileEntrySnapshot.Create(fixture.Original.Nodes[1].Source.Entry.Path,
            fixture.Original.Nodes[1].Source.Entry.Identity, DeletionCapability.NotRequested);
        FileEntrySnapshot[] sources = defect switch
        {
            "duplicate-root" => [original, original],
            "overlap" => [child, observed],
            _ => [original.WithDirectoryWork(TransferDirectoryWork.Resolve(fixture.Plan))],
        };
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([fixture.Original.RootConflict]));
        Assert.IsFalse(TransferPreflightValidation.IsValidConflictSet(conflicts, sources,
            GatewayTestContext.ParsePath("D:/destination"), TransferResolution.None));
    }
}
