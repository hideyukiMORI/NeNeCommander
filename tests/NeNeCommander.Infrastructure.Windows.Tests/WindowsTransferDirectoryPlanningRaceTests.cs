using System;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves native planning brackets target disclosure with the original source and final target observations.</summary>
[TestClass]
public sealed class WindowsTransferDirectoryPlanningRaceTests
{
    /// <summary>An invalid original source must stop before the first target observation can be attempted.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void PlanWhenOriginalSourceChangedRefusesBeforeTargetObservation()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        _ = fixture.Root.WriteFile("source/a", "changed original bytes and length");
        WindowsDriveBoundary drives = new(path => path == fixture.Target
            ? throw new AssertFailedException("Invalid original source reached target planning.") : DriveType.Fixed);
        WindowsTransferDirectoryPlanning planner = new(fixture.Tree, fixture.DecideRoot(TransferConflictDecision.MergeContents), drives);

        IOException failure = Assert.ThrowsExactly<IOException>(() => planner.Plan(fixture.Source, fixture.Target, CancellationToken.None));

        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
        Assert.AreEqual("changed original bytes and length", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }

    /// <summary>The final complete source check rejects a source change caused during the first target capture.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void PlanWhenSourceChangesDuringTargetCaptureRejectsBeforePublishingPlan()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(_ => { }, "destination/source");
        bool changed = false;
        WindowsDriveBoundary drives = new(path =>
        {
            if (!changed && path == fixture.Target)
            {
                changed = true;
                fixture.Root.SetLastWriteTimeUtc("source", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
            }
            return DriveType.Fixed;
        });
        WindowsTransferDirectoryPlanning planner = new(fixture.Tree, fixture.DecideRoot(TransferConflictDecision.MergeContents), drives);

        IOException failure = Assert.ThrowsExactly<IOException>(() => planner.Plan(fixture.Source, fixture.Target, CancellationToken.None));

        Assert.IsTrue(changed);
        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
        Assert.IsTrue(Directory.Exists(fixture.Source.Path.CanonicalText));
    }

    /// <summary>The final target check rejects a target change after target disclosure while the source is revalidated.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void PlanWhenTargetChangesDuringFinalSourceCaptureRejectsBeforePublishingPlan()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(_ => { }, "destination/source");
        bool targetObserved = false;
        bool changed = false;
        WindowsDriveBoundary drives = new(path =>
        {
            if (path == fixture.Target)
            {
                targetObserved = true;
            }
            if (!changed && targetObserved && path == fixture.Source.Path)
            {
                changed = true;
                fixture.Root.SetLastWriteTimeUtc("destination/source", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
            }
            return DriveType.Fixed;
        });
        WindowsTransferDirectoryPlanning planner = new(fixture.Tree, fixture.DecideRoot(TransferConflictDecision.MergeContents), drives);

        IOException failure = Assert.ThrowsExactly<IOException>(() => planner.Plan(fixture.Source, fixture.Target, CancellationToken.None));

        Assert.IsTrue(changed);
        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
        Assert.IsTrue(Directory.Exists(fixture.Source.Path.CanonicalText));
    }
}
