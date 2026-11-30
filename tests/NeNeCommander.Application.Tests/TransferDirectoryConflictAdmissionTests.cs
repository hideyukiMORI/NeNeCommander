using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves descendant conflicts cannot escape original tree, parent or continuation ownership.</summary>
[TestClass]
public sealed class TransferDirectoryConflictAdmissionTests
{
    /// <summary>Changed source facts and unowned target/candidate mappings are refused before effects.</summary>
    [TestMethod]
    [DataRow("source-identity")]
    [DataRow("unrecorded-source")]
    [DataRow("target-parent")]
    [DataRow("target-name")]
    [DataRow("candidate-parent")]
    [DataRow("same-candidate")]
    [DataRow("source-target-annotation")]
    [DataRow("source-reservations-annotation")]
    [DataRow("source-capability")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void IsValidConflictSetWhenDescendantMappingIsForeignRefusesIt(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(TransferResolution.None, fixture.RootConflict, TransferConflictDecision.MergeContents);
        FileEntrySnapshot source = Root(fixture, resolution);
        TransferConflict conflict = ForeignConflict(fixture, defect);
        ConflictSet set = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([conflict]));

        bool valid = TransferPreflightValidation.IsValidConflictSet(set, [source], GatewayTestContext.ParsePath(@"D:\destination"), resolution);

        Assert.IsFalse(valid);
    }

    /// <summary>A skipped or renamed ancestor prevents questions about its original nested merge targets.</summary>
    [TestMethod]
    [DataRow("skip")]
    [DataRow("keep-both")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void IsValidConflictSetWhenAncestorIsNotSelectedForMergeRefusesNestedConflict(string decision)
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(TransferResolution.None, fixture.RootConflict, TransferConflictDecision.MergeContents);
        TransferConflict parent = DirectoryMergePlanTestContext.Conflict(fixture.Nodes[1].Source,
            DirectoryMergePlanTestContext.Target(@"D:\destination\source\child"), @"D:\destination\source\child (2)");
        resolution = DirectoryMergePlanTestContext.Add(resolution, parent,
            decision == "skip" ? TransferConflictDecision.Skip : TransferConflictDecision.KeepBoth);
        ConflictSet set = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([fixture.NestedConflict]));

        bool valid = TransferPreflightValidation.IsValidConflictSet(set, [Root(fixture, resolution)], GatewayTestContext.ParsePath(@"D:\destination"), resolution);

        Assert.IsFalse(valid);
    }

    /// <summary>The first folder disclosure can capture its tree; later attempts cannot substitute a freshly frozen tree.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void IsValidConflictSetWhenUnansweredRootTreeIsReplacedRefusesTheNewObservation()
    {
        DirectoryMergePlanTestContext fixture = new();
        FileEntrySnapshot source = Root(fixture, TransferResolution.None);
        TransferSourceTree foreign = TransferSourceTree.Create(fixture.Evidence.Source.Directories);
        TransferDirectoryMergeEvidence evidence = TransferDirectoryMergeEvidence.Create(foreign, fixture.Evidence.Directories);
        TransferConflict replacement = TransferConflict.Create(source, TransferConflictTarget.Create(fixture.RootConflict.ExistingTarget,
            fixture.RootConflict.Target.Overwrite, evidence), fixture.RootConflict.KeepBothCandidate);
        ConflictSet set = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([replacement]));

        bool valid = TransferPreflightValidation.IsValidConflictSet(set, [source], GatewayTestContext.ParsePath(@"D:\destination"), TransferResolution.None);

        Assert.IsFalse(valid);
    }

    /// <summary>After another decision, an original unobserved root cannot acquire a fresh merge tree silently.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void IsValidConflictSetWhenMergeWasNotOriginallyObservedRefusesLateQualification()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferConflict other = DirectoryMergeConflictTestContext.Conflict("other");
        TransferResolution later = DirectoryMergePlanTestContext.Add(TransferResolution.None, other, TransferConflictDecision.Skip);
        ConflictSet set = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([fixture.RootConflict]));

        bool initial = TransferPreflightValidation.IsValidConflictSet(set, [fixture.RootConflict.Source], GatewayTestContext.ParsePath(@"D:\destination"), TransferResolution.None);
        bool resumed = TransferPreflightValidation.IsValidConflictSet(set, [fixture.RootConflict.Source], GatewayTestContext.ParsePath(@"D:\destination"), later);

        Assert.IsTrue(initial);
        Assert.IsFalse(resumed);
    }

    /// <summary>A child requires root merge consent and cannot occur twice in the same disclosed set.</summary>
    [TestMethod]
    [DataRow("unselected-root")]
    [DataRow("duplicate-child")]
    [DataRow("already-skipped")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void IsValidConflictSetWhenDescendantScopeIsInvalidRefusesIt(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferResolution resolution = defect == "unselected-root" ? TransferResolution.None
            : DirectoryMergePlanTestContext.Add(TransferResolution.None, fixture.RootConflict, TransferConflictDecision.MergeContents);
        resolution = defect == "already-skipped"
            ? DirectoryMergePlanTestContext.Add(resolution, fixture.NestedConflict, TransferConflictDecision.Skip) : resolution;
        ConflictSet set = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted(defect == "duplicate-child"
            ? [fixture.NestedConflict, fixture.NestedConflict] : [fixture.NestedConflict]));

        bool valid = TransferPreflightValidation.IsValidConflictSet(set, [Root(fixture, resolution)], GatewayTestContext.ParsePath(@"D:\destination"), resolution);

        Assert.IsFalse(valid);
    }

    private static FileEntrySnapshot Root(DirectoryMergePlanTestContext fixture, TransferResolution resolution)
    {
        return fixture.RootConflict.Source.WithConflictChoice(resolution.Find(fixture.RootConflict.Source.Path))
            .WithDirectoryWork(TransferDirectoryWork.Observe(fixture.Evidence.Source, resolution));
    }

    private static TransferConflict ForeignConflict(DirectoryMergePlanTestContext fixture, string defect)
    {
        TransferConflict original = fixture.NestedConflict;
        FileSystemPath path = defect == "unrecorded-source" ? GatewayTestContext.ParsePath(@"C:\source\child\later.txt") : original.Source.Path;
        FileIdentity identity = defect == "source-identity" ? Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("changed")).Identity : original.Source.Identity;
        FileEntrySnapshot source = FileEntrySnapshot.Create(path, identity,
            defect == "source-capability" ? DeletionCapability.PermanentOnly : DeletionCapability.NotRequested);
        source = defect == "source-target-annotation" ? source.WithTransferTarget(original.ExistingTarget) : source;
        source = defect == "source-reservations-annotation" ? source.WithTransferReservations(TransferArtifactReservations.Empty) : source;
        FileSystemPath target = defect switch
        {
            "target-parent" => GatewayTestContext.ParsePath(@"D:\elsewhere\nested.txt"),
            "target-name" => GatewayTestContext.ParsePath(@"D:\destination\source\child\other.txt"),
            _ => original.ExistingTarget,
        };
        FileSystemPath candidate = defect switch
        {
            "candidate-parent" => GatewayTestContext.ParsePath(@"D:\elsewhere\nested (2).txt"),
            "same-candidate" => target,
            _ => original.KeepBothCandidate,
        };
        return TransferConflict.Create(source, TransferConflictTarget.Create(target, original.Target.Overwrite, null), candidate);
    }
}
