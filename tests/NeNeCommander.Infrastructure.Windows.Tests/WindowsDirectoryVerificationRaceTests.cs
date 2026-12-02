using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves planned verification brackets current native observations with the original complete source and target facts.</summary>
[TestClass]
public sealed class WindowsDirectoryVerificationRaceTests
{
    /// <summary>A changed retained source is rejected before any target verification starts.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public async Task ExecuteWhenOriginalRetainedSourceChangedRefusesBeforeTargetObservation()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryVerificationTests.Mixed();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, WindowsDirectoryVerificationTests.Decide);
        WindowsDirectoryVerificationTests.Populate(source);
        TransferDirectoryPlan plan = Plan(source);
        _ = fixture.Root.WriteFile("source/nested/skip", "changed retained original");
        WindowsDriveBoundary drives = new(path => path.CanonicalText.StartsWith(fixture.Target.CanonicalText, StringComparison.Ordinal)
            ? throw new AssertFailedException("Invalid original source reached target verification.") : DriveType.Fixed);

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            WindowsDirectoryVerification.Execute(plan, new VerifiedTreeAccess(new ScriptedWslFileSystem(), drives)));

        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.AreEqual("copied", File.ReadAllText(fixture.Root.Resolve("destination/source/copied")));
    }

    /// <summary>The final source-tree check catches a change after the last per-directory source observation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public async Task ExecuteWhenSourceChangesDuringLastTargetCaptureRejectsReceipt()
    {
        using WindowsDirectoryPlanningFixture fixture = Empty();
        TransferDirectoryPlan plan = Plan(await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip));
        int targetVisits = 0;
        WindowsDriveBoundary drives = new(path =>
        {
            if (path == fixture.Target && ++targetVisits == 4)
            {
                fixture.Root.SetLastWriteTimeUtc("source", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
            }
            return DriveType.Fixed;
        });

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            WindowsDirectoryVerification.Execute(plan, new VerifiedTreeAccess(new ScriptedWslFileSystem(), drives)));

        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.AreEqual(6, targetVisits);
        Assert.IsTrue(Directory.Exists(fixture.Root.Resolve("source")));
    }

    /// <summary>A source change during initial target observation stops before another target readback is admitted.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public async Task ExecuteWhenSourceChangesDuringFirstTargetCaptureRefusesBeforeFinalTargetReadback()
    {
        using WindowsDirectoryPlanningFixture fixture = Empty();
        TransferDirectoryPlan plan = Plan(await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip));
        int targetVisits = 0;
        WindowsDriveBoundary drives = new(path =>
        {
            if (path == fixture.Target)
            {
                targetVisits++;
                if (targetVisits == 1)
                {
                    fixture.Root.SetLastWriteTimeUtc("source", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
                }
                Assert.IsLessThan(4, targetVisits, "Changed source reached final target readback.");
            }
            return DriveType.Fixed;
        });

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            WindowsDirectoryVerification.Execute(plan, new VerifiedTreeAccess(new ScriptedWslFileSystem(), drives)));

        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.AreEqual(3, targetVisits);
    }

    /// <summary>Final target readback checks both full metadata and complete membership after source readback.</summary>
    [TestMethod]
    [DataRow("metadata", "An original transfer entry changed.")]
    [DataRow("membership", "The original transfer directory membership changed.")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public async Task ExecuteWhenTargetChangesDuringSourceReadbackRejectsReceipt(string change, string reason)
    {
        using WindowsDirectoryPlanningFixture fixture = Empty();
        TransferDirectoryPlan plan = Plan(await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip));
        DateTime original = Directory.GetLastWriteTimeUtc(fixture.Target.CanonicalText);
        int targetVisits = 0;
        bool changed = false;
        WindowsDriveBoundary drives = new(path =>
        {
            if (path == fixture.Target)
            {
                targetVisits++;
            }
            if (!changed && targetVisits == 3 && path == fixture.Source.Path)
            {
                changed = true;
                ChangeTarget(fixture.Root, change, original);
            }
            return DriveType.Fixed;
        });

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            WindowsDirectoryVerification.Execute(plan, new VerifiedTreeAccess(new ScriptedWslFileSystem(), drives)));

        Assert.IsTrue(changed);
        Assert.AreEqual(reason, failure.Message);
        Assert.IsTrue(Directory.Exists(fixture.Root.Resolve("source")));
    }

    /// <summary>A replacement empty target cannot inherit the original merge authority.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public async Task ExecuteWhenMergeTargetObjectWasReplacedRejectsReceipt()
    {
        using WindowsDirectoryPlanningFixture fixture = Empty();
        TransferDirectoryPlan plan = Plan(await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip));
        Directory.Move(fixture.Target.CanonicalText, fixture.Root.Resolve("retained-target"));
        _ = fixture.Root.CreateDirectory("destination/source");

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            WindowsDirectoryVerification.Execute(plan, new VerifiedTreeAccess(new ScriptedWslFileSystem())));

        Assert.AreEqual("The admitted merge target directory was replaced.", failure.Message);
        Assert.IsTrue(Directory.Exists(fixture.Root.Resolve("retained-target")));
        Assert.IsTrue(Directory.Exists(fixture.Root.Resolve("source")));
    }

    private static void ChangeTarget(TestOwnedTemporaryRoot root, string change, DateTime original)
    {
        if (change == "membership")
        {
            _ = root.WriteFile("destination/source/foreign", "foreign");
        }
        root.SetLastWriteTimeUtc("destination/source", change == "membership" ? original :
            new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
    }

    private static WindowsDirectoryPlanningFixture Empty()
    {
        return WindowsDirectoryPlanningFixture.Create(_ => { }, "destination/source");
    }

    private static TransferDirectoryPlan Plan(FileEntrySnapshot source)
    {
        return Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(source.DirectoryWork).Plan;
    }
}
