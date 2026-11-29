using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves each closed descendant action retains exactly its source and consent facts.</summary>
[TestClass]
public sealed class TransferDirectoryPlanEntryTests
{
    /// <summary>Overwrite keeps the original per-file consent without changing its strict verification obligations.</summary>
    [TestMethod]
    public void OverwriteWhenConsentMatchesRetainsExactSourceAndTarget()
    {
        TransferOverwriteGatewayFixture fixture = new();
        TransferOverwriteEvidence evidence = Assert.IsInstanceOfType<TransferOverwriteEvidence>(fixture.Conflict.Target.OverwriteEvidence);
        TransferDirectoryEntry source = TransferDirectoryEntry.Create(evidence.Source.Observation.Entry, DirectoryEntryKind.File);
        TransferConflictChoice choice = TransferConflictChoice.Create(fixture.Conflict, TransferConflictDecision.OverwriteContents);

        TransferDirectoryPlanEntry result = TransferDirectoryPlanEntry.Overwrite(source, choice);

        _ = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.OverwriteEntry>(result);
        Assert.AreSame(source, result.Source);
        Assert.AreSame(choice, result.Choice);
        Assert.AreSame(choice.Target.Path, result.Target);
        Assert.AreSame(fixture.Conflict.Source, choice.SourceSnapshot);
    }

    /// <summary>The original full and object identities and file kind all constrain descendant overwrite.</summary>
    [TestMethod]
    [DataRow("object")]
    [DataRow("identity")]
    [DataRow("kind")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void OverwriteWhenOriginalFileObservationChangesRejectsIt(string defect)
    {
        TransferOverwriteGatewayFixture fixture = new();
        VerifiedEntrySnapshot original = Assert.IsInstanceOfType<TransferOverwriteEvidence>(fixture.Conflict.Target.OverwriteEvidence).Source.Observation.Entry;
        FileIdentity identity = defect == "identity" ? Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("changed")).Identity : original.Identity;
        FileObjectIdentity objectIdentity = defect == "object" ? FileObjectIdentity.Create("changed") : original.ObjectIdentity;
        TransferDirectoryEntry source = TransferDirectoryEntry.Create(VerifiedEntrySnapshot.Create(original.Path, identity, objectIdentity),
            defect == "kind" ? DirectoryEntryKind.Directory : DirectoryEntryKind.File);
        TransferConflictChoice choice = TransferConflictChoice.Create(fixture.Conflict, TransferConflictDecision.OverwriteContents);

        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlanEntry.Overwrite(source, choice));
        StringAssert.Contains(rejected.Message, defect == "identity" ? "original source" : "original qualified file object");
    }

    /// <summary>Merge nodes cannot substitute an equal-named different source observation or a file kind.</summary>
    [TestMethod]
    [DataRow("object")]
    [DataRow("identity")]
    [DataRow("kind")]
    [DataRow("path")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void MergeWhenSourceDirectoryDoesNotMatchRejectsIt(string defect)
    {
        DirectoryMergeEvidenceTestContext fixture = new();
        VerifiedEntrySnapshot original = fixture.SourceRoot.Entry;
        FileSystemPath path = defect == "path" ? GatewayTestContext.ParsePath(@"C:\other") : original.Path;
        FileIdentity identity = defect == "identity" ? Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("changed")).Identity : original.Identity;
        FileObjectIdentity objectIdentity = defect == "object" ? FileObjectIdentity.Create("changed") : original.ObjectIdentity;
        TransferDirectoryEntry source = TransferDirectoryEntry.Create(VerifiedEntrySnapshot.Create(path, identity, objectIdentity),
            defect == "kind" ? DirectoryEntryKind.File : DirectoryEntryKind.Directory);

        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlanEntry.Merge(source, fixture.Root));
        StringAssert.Contains(rejected.Message, "exact source-directory observation");
    }

    /// <summary>KeepBoth carries the exact accepted name, not permission to allocate another name at execution.</summary>
    [TestMethod]
    public void CopyWhenCandidateWasReallocatedRejectsTheDifferentName()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(fixture.Nodes[2].Choice);

        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlanEntry.Copy(fixture.Nodes[2].Source,
            GatewayTestContext.ParsePath(@"D:\destination\source\new (3)"), choice));
        StringAssert.Contains(rejected.Message, "exact confirmed alternate");
    }

    /// <summary>A different decision or original source cannot authorize an exclusive-copy node.</summary>
    [TestMethod]
    [DataRow("decision")]
    [DataRow("path")]
    [DataRow("identity")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CopyWhenDecisionDoesNotAddressOriginalSourceRejectsIt(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryEntry original = fixture.Nodes[2].Source;
        FileSystemPath path = defect == "path" ? GatewayTestContext.ParsePath(@"C:\source\other") : original.Entry.Path;
        FileIdentity identity = defect == "identity" ? Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("changed")).Identity : original.Entry.Identity;
        TransferDirectoryEntry source = TransferDirectoryEntry.Create(VerifiedEntrySnapshot.Create(path, identity, original.Entry.ObjectIdentity), original.Kind);
        TransferConflictChoice choice = TransferConflictChoice.Create(fixture.NewConflict,
            defect == "decision" ? TransferConflictDecision.Skip : TransferConflictDecision.KeepBoth);

        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlanEntry.Copy(source, fixture.NewConflict.KeepBothCandidate, choice));
        StringAssert.Contains(rejected.Message, "required decision");
    }

    /// <summary>Required source, target, binding and decision values cannot be absent.</summary>
    [TestMethod]
    public void CreateWhenActionFactsAreAbsentRejectsThem()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryEntry source = fixture.Nodes[2].Source;
        TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(fixture.Nodes[2].Choice);

        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlanEntry.Copy(null!, fixture.Nodes[2].Target, choice), "source");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlanEntry.Copy(source, null!, choice), "target");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlanEntry.Skip(null!, choice), "source");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlanEntry.Skip(source, null!), "choice");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlanEntry.Overwrite(null!, choice), "source");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlanEntry.Overwrite(source, null!), "choice");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlanEntry.Merge(null!, fixture.Evidence.Root), "source");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryPlanEntry.Merge(source, null!), "binding");
    }
}
