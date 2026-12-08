using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves newly created native directories acquire the same membership and object obligations as original containers.</summary>
[TestClass]
public sealed class WindowsCreatedDirectoryAdmissionTests
{
    /// <summary>After creation is recorded, unplanned membership cannot be hidden by mutable directory metadata.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RequireBeforeWhenRecordedDirectoryAcquiresForeignChildRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = Fixture();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        _ = Directory.CreateDirectory(plan.Entries[1].Target.CanonicalText);
        admission.Record(plan.Entries[1], CancellationToken.None);
        _ = fixture.Root.WriteFile("destination/source/new/foreign", "foreign");

        IOException failure = Assert.ThrowsExactly<IOException>(() => admission.RequireBefore(plan.Entries[2], CancellationToken.None));

        Assert.AreEqual("A planned target container acquired an unrecorded membership change.", failure.Message);
        Assert.AreEqual("foreign", File.ReadAllText(fixture.Root.Resolve("destination/source/new/foreign")));
        Assert.IsFalse(File.Exists(plan.Entries[2].Target.CanonicalText));
    }

    /// <summary>Mutable timestamps do not allow a replacement directory to inherit a completed target's object identity.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RequireBeforeWhenRecordedDirectoryObjectIsReplacedRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = Fixture();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        string path = plan.Entries[1].Target.CanonicalText;
        _ = Directory.CreateDirectory(path);
        admission.Record(plan.Entries[1], CancellationToken.None);
        Directory.Move(path, fixture.Root.Resolve("retained-created"));
        _ = Directory.CreateDirectory(path);

        IOException failure = Assert.ThrowsExactly<IOException>(() => admission.RequireBefore(plan.Root, CancellationToken.None));

        Assert.AreEqual("An admitted target container was replaced.", failure.Message);
        Assert.IsTrue(Directory.Exists(fixture.Root.Resolve("retained-created")));
        Assert.IsFalse(File.Exists(plan.Entries[2].Target.CanonicalText));
    }

    /// <summary>A completed directory must still match the parent-observed identity when its own lease begins.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RecordWhenDirectoryChangesAfterParentObservationRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = Fixture();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        string path = plan.Entries[1].Target.CanonicalText;
        _ = Directory.CreateDirectory(path);
        bool armed = true;
        WindowsDriveBoundary drives = new(candidate =>
        {
            if (armed && candidate.CanonicalText == path)
            {
                armed = false;
                fixture.Root.SetLastWriteTimeUtc("destination/source/new", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
            }
            return DriveType.Fixed;
        });
        WindowsDirectoryCopyAdmission admission = new(plan, drives);

        IOException failure = Assert.ThrowsExactly<IOException>(() => admission.Record(plan.Entries[1], CancellationToken.None));

        Assert.IsFalse(armed);
        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.IsEmpty(Directory.GetFileSystemEntries(path));
    }

    /// <summary>Pre-existing cancellation is reported before a now missing source is opened.</summary>
    [TestMethod]
    public async Task RequireBeforeWhenAlreadyCancelledRejectsBeforeMissingSource()
    {
        using WindowsDirectoryPlanningFixture fixture = Fixture();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        File.Delete(plan.Entries[2].Source.Entry.Path.CanonicalText);
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();

        OperationCanceledException failure = Assert.ThrowsExactly<OperationCanceledException>(() =>
            admission.RequireBefore(plan.Entries[2], cancellation.Token));

        Assert.AreEqual(cancellation.Token, failure.CancellationToken);
        Assert.IsFalse(Directory.Exists(plan.Entries[1].Target.CanonicalText));
    }

    private static WindowsDirectoryPlanningFixture Fixture()
    {
        return WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.CreateDirectory("source/new");
            _ = root.WriteFile("source/new/a", "original");
        }, "destination/source");
    }

    private static async Task<TransferDirectoryPlan> PlanAsync(WindowsDirectoryPlanningFixture fixture)
    {
        FileEntrySnapshot snapshot = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        return Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(snapshot.DirectoryWork).Plan;
    }
}
