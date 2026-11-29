using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Preserves strict per-file requirements and nested plan ownership in selected directory evidence.</summary>
[TestClass]
public sealed class VerifiedDirectoryBindingTests
{
    /// <summary>A selected overwrite must preserve the strict requirement and the original target object.</summary>
    [TestMethod]
    [DataRow("strict")]
    [DataRow("default")]
    [DataRow("other-object")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public void DirectoryWhenOverwriteProofIsChangedAdmitsOnlyStrictOriginalEvidence(string proof)
    {
        TransferDirectoryPlan plan = ProviderDirectoryReceiptTestContext.Overwrites();
        List<VerifiedCopyEntry> children = [];
        foreach (TransferDirectoryPlanEntry.OverwriteEntry overwrite in plan.Entries.OfType<TransferDirectoryPlanEntry.OverwriteEntry>())
        {
            children.Add(FileProof(overwrite, proof));
        }
        VerifiedDirectoryCoverage coverage = VerifiedDirectoryCoverage.FromPlan(plan, plan.Root);
        if (proof == "strict")
        {
            VerifiedCopyEntry result = VerifiedCopyEntry.Directory(plan.Root.Source.Entry, plan.Evidence!.Root.Target.Entry, children, coverage);
            Assert.HasCount(2, Assert.IsInstanceOfType<VerifiedCopyEntry.VerifiedDirectory>(result).Children);
        }
        else
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => VerifiedCopyEntry.Directory(
                plan.Root.Source.Entry, plan.Evidence!.Root.Target.Entry, children, coverage));
        }
    }

    /// <summary>A new copy cannot claim overwrite requirements, and directory nodes cannot masquerade as files.</summary>
    [TestMethod]
    [DataRow("new-overwrite")]
    [DataRow("directory-as-file")]
    [DataRow("file-as-directory")]
    [DataRow("exact-nested")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public void DirectoryWhenChildKindOrCoverageIsSubstitutedRejectsIt(string defect)
    {
        VerifiedDirectoryTestContext fixture = new();
        VerifiedCopyEntry[] children = [fixture.Nested, fixture.Renamed, fixture.Copied];
        int index = defect is "directory-as-file" or "exact-nested" ? 0 : 2;
        VerifiedCopyEntry original = children[index];
        children[index] = defect is "file-as-directory" or "exact-nested"
            ? VerifiedCopyEntry.Directory(original.Source, original.Target, [])
            : VerifiedCopyEntry.File(original.Source, original.Target, ReceiptObservationTestContext.Content(3).Hash,
                defect == "new-overwrite" ? FileVerificationRequirements.OverwriteContents : FileVerificationRequirements.DefaultStream);
        _ = Assert.ThrowsExactly<ArgumentException>(() => fixture.Directory(0, children));
    }

    private static VerifiedCopyEntry FileProof(TransferDirectoryPlanEntry.OverwriteEntry node, string proof)
    {
        VerifiedEntrySnapshot original = node.Choice.Target.OverwriteEvidence!.Target.Observation.Entry;
        VerifiedEntrySnapshot target = proof == "other-object"
            ? VerifiedEntrySnapshot.Create(original.Path, original.Identity, FileObjectIdentity.Create("different")) : original;
        return VerifiedCopyEntry.File(node.Source.Entry, target, ReceiptObservationTestContext.Content(3).Hash,
            proof == "default" ? FileVerificationRequirements.DefaultStream : FileVerificationRequirements.OverwriteContents);
    }

}
