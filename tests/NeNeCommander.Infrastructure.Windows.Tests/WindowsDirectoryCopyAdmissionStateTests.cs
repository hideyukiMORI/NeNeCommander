using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves each native copy admission boundary against the original and completed filesystem facts.</summary>
[TestClass]
public sealed class WindowsDirectoryCopyAdmissionStateTests
{
    /// <summary>Initial admission independently checks both original trees before any child effect.</summary>
    [TestMethod]
    [DataRow("source/a")]
    [DataRow("destination/source/a")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RequireInitialWhenOriginalChildChangesRejectsIt(string path)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.TwoOverwrites();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        _ = fixture.Root.WriteFile(path, "changed original length");

        _ = Assert.ThrowsExactly<IOException>(() => admission.RequireInitial(CancellationToken.None));

        Assert.AreEqual("old b", File.ReadAllText(fixture.Root.Resolve("destination/source/b")));
    }

    /// <summary>Each child step rechecks its original source independently of initial admission.</summary>
    [TestMethod]
    [DataRow("file")]
    [DataRow("directory")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RequireBeforeWhenOriginalSourceChangesRejectsIt(string kind)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.CreateDirectory("source/nested");
            _ = root.WriteFile("source/nested/a", "original");
        }, "destination/source");
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        admission.RequireInitial(CancellationToken.None);
        TransferDirectoryPlanEntry node = plan.Entries.Single(entry => entry.Source.Entry.Path.CanonicalText ==
            fixture.Root.Resolve(kind == "file" ? "source/nested/a" : "source/nested"));
        _ = fixture.Root.WriteFile("source/nested/a", "changed original length");

        _ = Assert.ThrowsExactly<IOException>(() => admission.RequireBefore(node, CancellationToken.None));

        Assert.IsFalse(Directory.Exists(fixture.Root.Resolve("destination/source/nested")));
    }

    /// <summary>Completed files remain fully identity-bound before the next child is admitted.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RequireBeforeWhenCompletedFileChangesRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        admission.RequireInitial(CancellationToken.None);
        TransferDirectoryPlanEntry first = plan.Entries[1];
        File.Copy(first.Source.Entry.Path.CanonicalText, first.Target.CanonicalText);
        admission.Record(first, CancellationToken.None);
        File.WriteAllText(first.Target.CanonicalText, "changed completed target length");

        _ = Assert.ThrowsExactly<IOException>(() => admission.RequireBefore(plan.Entries[2], CancellationToken.None));

        Assert.IsFalse(File.Exists(plan.Entries[2].Target.CanonicalText));
        Assert.AreEqual("new a", File.ReadAllText(first.Source.Entry.Path.CanonicalText));
    }

    /// <summary>Recorded descendants may change their own container timestamp without losing its original object binding.</summary>
    [TestMethod]
    public async Task RequireBeforeWhenCreatedDirectoryHasRecordedChildrenAcceptsSameObject()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.CreateDirectory("source/new");
            _ = root.WriteFile("source/new/a", "first");
            _ = root.WriteFile("source/new/b", "second");
        }, "destination/source");
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        admission.RequireInitial(CancellationToken.None);
        TransferDirectoryPlanEntry directory = plan.Entries[1];
        TransferDirectoryPlanEntry first = plan.Entries[2];
        _ = Directory.CreateDirectory(directory.Target.CanonicalText);
        admission.Record(directory, CancellationToken.None);
        File.Copy(first.Source.Entry.Path.CanonicalText, first.Target.CanonicalText);
        admission.Record(first, CancellationToken.None);
        fixture.Root.SetLastWriteTimeUtc("destination/source/new", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));

        admission.RequireBefore(plan.Entries[3], CancellationToken.None);

        Assert.AreEqual("first", File.ReadAllText(first.Target.CanonicalText));
        Assert.IsFalse(File.Exists(plan.Entries[3].Target.CanonicalText));
    }

    /// <summary>A target file that caused a source directory to be skipped remains fully frozen during other child steps.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RequireBeforeWhenRetainedDirectoryTargetChangesRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.CreateDirectory("source/retained");
            _ = root.WriteFile("destination/source/retained", "retained target");
            _ = root.WriteFile("source/later", "later");
        }, "destination/source");
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        admission.RequireInitial(CancellationToken.None);
        _ = fixture.Root.WriteFile("destination/source/retained", "changed retained target length");

        _ = Assert.ThrowsExactly<IOException>(() => admission.RequireBefore(plan.Root, CancellationToken.None));

        Assert.IsFalse(File.Exists(fixture.Root.Resolve("destination/source/later")));
    }

    /// <summary>Unrecorded membership must be rejected even when all previously known children remain unchanged.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RequireBeforeWhenExtraTargetAppearsRejectsMembershipChange()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        admission.RequireInitial(CancellationToken.None);
        _ = fixture.Root.WriteFile("destination/source/foreign", "untouched");

        IOException failure = Assert.ThrowsExactly<IOException>(() => admission.RequireBefore(plan.Root, CancellationToken.None));

        Assert.AreEqual("A planned target container acquired an unrecorded membership change.", failure.Message);
        Assert.AreEqual("untouched", File.ReadAllText(fixture.Root.Resolve("destination/source/foreign")));
    }

    /// <summary>Recording a completed step observes cancellation before retaining any new native target fact.</summary>
    [TestMethod]
    public async Task RecordWhenAlreadyCancelledRejectsBeforeObservingTarget()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();

        OperationCanceledException failure = Assert.ThrowsExactly<OperationCanceledException>(() => admission.Record(plan.Root, cancellation.Token));

        Assert.AreEqual(cancellation.Token, failure.CancellationToken);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    private static async Task<TransferDirectoryPlan> PlanAsync(WindowsDirectoryPlanningFixture fixture)
    {
        FileEntrySnapshot snapshot = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        return Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(snapshot.DirectoryWork).Plan;
    }
}
