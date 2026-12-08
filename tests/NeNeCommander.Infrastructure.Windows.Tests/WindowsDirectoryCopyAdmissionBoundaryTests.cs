using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves original containers and completed target facts remain authoritative between native child steps.</summary>
[TestClass]
public sealed class WindowsDirectoryCopyAdmissionBoundaryTests
{
    /// <summary>A file copy cannot be recorded as complete if the target is a directory.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RecordWhenNewFileTargetChangedKindRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        admission.RequireInitial(CancellationToken.None);
        TransferDirectoryPlanEntry node = plan.Entries[1];
        _ = Directory.CreateDirectory(node.Target.CanonicalText);

        IOException failure = Assert.ThrowsExactly<IOException>(() => admission.Record(node, CancellationToken.None));
        Assert.AreEqual("A completed target changed its planned kind.", failure.Message);

        Assert.IsTrue(Directory.Exists(node.Target.CanonicalText));
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }

    /// <summary>A newly created directory must still be empty before child execution can be admitted.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RecordWhenCreatedDirectoryHasUnplannedChildRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(
            root => root.CreateDirectory("source/new"), "destination/source");
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        admission.RequireInitial(CancellationToken.None);
        TransferDirectoryPlanEntry node = plan.Entries[1];
        _ = Directory.CreateDirectory(node.Target.CanonicalText);
        _ = fixture.Root.WriteFile("destination/source/new/foreign", "foreign");

        IOException failure = Assert.ThrowsExactly<IOException>(() => admission.Record(node, CancellationToken.None));
        Assert.AreEqual("An exclusively created directory acquired unplanned children.", failure.Message);

        Assert.AreEqual("foreign", File.ReadAllText(fixture.Root.Resolve("destination/source/new/foreign")));
        Assert.IsTrue(Directory.Exists(fixture.Root.Resolve("source/new")));
    }

    /// <summary>An overwritten path must still address the exact originally consented target object.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RecordWhenOverwriteTargetObjectWasReplacedRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.TwoOverwrites();
        FileEntrySnapshot snapshot = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.OverwriteContents);
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(snapshot.DirectoryWork).Plan;
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        admission.RequireInitial(CancellationToken.None);
        TransferDirectoryPlanEntry node = plan.Entries[1];
        File.Move(node.Target.CanonicalText, fixture.Root.Resolve("retained-original"));
        File.WriteAllText(node.Target.CanonicalText, "replacement");

        IOException failure = Assert.ThrowsExactly<IOException>(() => admission.Record(node, CancellationToken.None));
        Assert.AreEqual("A completed target changed its planned kind.", failure.Message);

        Assert.AreEqual("old a", File.ReadAllText(fixture.Root.Resolve("retained-original")));
        Assert.AreEqual("replacement", File.ReadAllText(node.Target.CanonicalText));
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }

    /// <summary>Keeping the same child count does not hide a changed target name or kind.</summary>
    [TestMethod]
    [DataRow("name")]
    [DataRow("kind")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RequireBeforeWhenTargetMembershipChangesWithSameCountRejectsIt(string change)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.TwoOverwrites();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        admission.RequireInitial(CancellationToken.None);
        string retained = fixture.Root.Resolve("destination/source/a");
        string moved = fixture.Root.Resolve(change == "name" ? "destination/source/foreign" : "retained-original");
        File.Move(retained, moved);
        if (change == "kind")
        {
            _ = Directory.CreateDirectory(retained);
        }

        IOException failure = Assert.ThrowsExactly<IOException>(() => admission.RequireBefore(plan.Root, CancellationToken.None));
        Assert.AreEqual("A planned target child changed its name or kind.", failure.Message);

        Assert.AreEqual("old a", File.ReadAllText(moved));
        Assert.AreEqual("old b", File.ReadAllText(fixture.Root.Resolve("destination/source/b")));
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }

    /// <summary>A replacement container cannot inherit the original merge binding even while empty.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RequireBeforeWhenTargetContainerWasReplacedRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        admission.RequireInitial(CancellationToken.None);
        Directory.Move(fixture.Target.CanonicalText, fixture.Root.Resolve("retained-container"));
        _ = Directory.CreateDirectory(fixture.Target.CanonicalText);

        IOException failure = Assert.ThrowsExactly<IOException>(() => admission.RequireBefore(plan.Root, CancellationToken.None));
        Assert.AreEqual("An admitted target container was replaced.", failure.Message);

        Assert.IsTrue(Directory.Exists(fixture.Root.Resolve("retained-container")));
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }

    private static async Task<TransferDirectoryPlan> PlanAsync(WindowsDirectoryPlanningFixture fixture)
    {
        FileEntrySnapshot snapshot = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        return Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(snapshot.DirectoryWork).Plan;
    }
}
