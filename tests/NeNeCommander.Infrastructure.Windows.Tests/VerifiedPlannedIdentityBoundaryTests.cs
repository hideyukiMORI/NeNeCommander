using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves planned evidence retains both full identities and the qualified native directory observation.</summary>
[TestClass]
public sealed class VerifiedPlannedIdentityBoundaryTests
{
    /// <summary>A later metadata change on either empty endpoint invalidates the final verified evidence.</summary>
    [TestMethod]
    [DataRow("source")]
    [DataRow("destination/source")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task MatchesWhenOnePlannedDirectoryIdentityChangesRejectsEvidence(string changed)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(_ => { }, "destination/source");
        VerifiedCopyEntry evidence = await EvidenceAsync(fixture);
        VerifiedTreeAccess access = new(new ScriptedWslFileSystem());
        Assert.IsTrue(VerifiedTreeEvidence.Matches(evidence, access));
        fixture.Root.SetLastWriteTimeUtc(changed, new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));

        Assert.IsFalse(VerifiedTreeEvidence.Matches(evidence, access));

        Assert.IsTrue(Directory.Exists(fixture.Source.Path.CanonicalText));
        Assert.IsTrue(Directory.Exists(fixture.Target.CanonicalText));
    }

    /// <summary>Planned source directory admission must complete before the opposite target is queried.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task MatchesWhenPlannedSourceListingDeniedRefusesBeforeTargetObservation()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(_ => { }, "destination/source");
        VerifiedCopyEntry evidence = await EvidenceAsync(fixture);
        _ = fixture.Root.DenyDirectoryListing("source");
        int targetQueries = 0;
        WindowsDriveBoundary drives = new(path =>
        {
            if (path == fixture.Target)
            {
                targetQueries++;
            }
            return DriveType.Fixed;
        });

        _ = Assert.ThrowsExactly<UnauthorizedAccessException>(() =>
            VerifiedTreeEvidence.Matches(evidence, new VerifiedTreeAccess(new ScriptedWslFileSystem(), drives)));

        Assert.AreEqual(0, targetQueries);
        Assert.IsTrue(Directory.Exists(fixture.Target.CanonicalText));
    }

    /// <summary>Planned directory recapture requires complete qualified membership, even if path identity alone is readable.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task CaptureDirectoryWhenPlannedTargetListingDeniedCannotUseIdentityOnly()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(_ => { }, "destination/source");
        VerifiedCopyEntry.VerifiedDirectory evidence = Assert.IsInstanceOfType<VerifiedCopyEntry.VerifiedDirectory>(await EvidenceAsync(fixture));
        VerifiedTreeAccess access = new(new ScriptedWslFileSystem());
        _ = fixture.Root.DenyDirectoryListing("destination/source");
        Assert.AreEqual(evidence.Target, access.Capture(fixture.Target));

        _ = Assert.ThrowsExactly<UnauthorizedAccessException>(() =>
            VerifiedTreeEvidence.CaptureDirectory(fixture.Target, evidence.Coverage, access));

        Assert.IsTrue(Directory.Exists(fixture.Source.Path.CanonicalText));
    }

    private static async Task<VerifiedCopyEntry> EvidenceAsync(WindowsDirectoryPlanningFixture fixture)
    {
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(source.DirectoryWork).Plan;
        return WindowsDirectoryVerification.Execute(plan, new VerifiedTreeAccess(new ScriptedWslFileSystem()));
    }
}
