using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves final batch disclosure checks current selected plans and newly observed leaf aliases.</summary>
[TestClass]
public sealed class WindowsDirectoryFinalDisclosureTests
{
    /// <summary>Resolved plans and unresolved leaf questions both retain their exact current target observations.</summary>
    [TestMethod]
    [DataRow("plan")]
    [DataRow("conflicts")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RequireFinalWhenSelectedTargetChangesRejectsDisclosure(string stage)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.TwoOverwrites();
        WindowsTransferBatchObservation batch = Batch(fixture, [fixture.Source]);
        Assert.IsNull(batch.Capture(CancellationToken.None));
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(source.DirectoryWork).Plan;
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(fixture.DecideRoot(TransferConflictDecision.MergeContents)));
        _ = fixture.Root.WriteFile("destination/source/a", "changed after disclosure");

        IOException failure = Assert.ThrowsExactly<IOException>(() => batch.RequireFinal(
            stage == "plan" ? [TransferPlanEntry.Transfer(fixture.Source, fixture.Target, plan)] : [],
            stage == "conflicts" ? conflicts.Conflicts : [], CancellationToken.None));

        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }

    /// <summary>A freshly disclosed leaf cannot alias an independently selected source in either final form.</summary>
    [TestMethod]
    [DataRow("plan")]
    [DataRow("conflicts")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public async Task RequireFinalWhenFreshTargetAliasesSeparateSourceRejectsDisclosure(string stage)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.TwoOverwrites();
        FileEntrySnapshot separate = WindowsLocalOperationTestContext.LocalSnapshot(fixture.Root.WriteFile("separate", "separate source"));
        WindowsTransferBatchObservation batch = Batch(fixture, [fixture.Source, separate]);
        Assert.IsNull(batch.Capture(CancellationToken.None));
        DateTime modified = Directory.GetLastWriteTimeUtc(fixture.Target.CanonicalText);
        File.Move(fixture.Root.Resolve("destination/source/a"), fixture.Root.Resolve("retained-target"));
        _ = fixture.Root.CreateHardLink("destination/source/a", "separate");
        fixture.Root.SetLastWriteTimeUtc("destination/source", modified);
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(fixture.DecideRoot(TransferConflictDecision.MergeContents)));
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(source.DirectoryWork).Plan;

        IOException failure = Assert.ThrowsExactly<IOException>(() => batch.RequireFinal(
            stage == "plan" ? [TransferPlanEntry.Transfer(fixture.Source, fixture.Target, plan)] : [],
            stage == "conflicts" ? conflicts.Conflicts : [], CancellationToken.None));

        Assert.AreEqual("A batch target aliases an original source or another target path.", failure.Message);
        Assert.AreEqual("separate source", File.ReadAllText(fixture.Root.Resolve("separate")));
        Assert.AreEqual("old a", File.ReadAllText(fixture.Root.Resolve("retained-target")));
    }

    private static WindowsTransferBatchObservation Batch(WindowsDirectoryPlanningFixture fixture, FileEntrySnapshot[] sources)
    {
        return new WindowsTransferBatchObservation(sources, (WindowsLocalPath)fixture.Target.Parent!, new WindowsDriveBoundary());
    }
}
