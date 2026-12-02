using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves original batch observations are checked at capture and final disclosure, independently of later execution.</summary>
[TestClass]
public sealed class WindowsTransferBatchObservationBoundaryTests
{
    /// <summary>Original directory work must be rechecked before becoming a batch observation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CaptureWhenOriginalChildChangedRejectsWithoutRefreshingTree()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot source = Observed(fixture.Source, fixture.Tree, null);
        WindowsTransferBatchObservation batch = Batch(fixture, [source]);
        _ = fixture.Root.WriteFile("source/a", "changed original length");

        _ = Assert.ThrowsExactly<IOException>(() => batch.Capture(CancellationToken.None));

        Assert.IsEmpty(batch.SourceTrees);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    /// <summary>Execution plans cannot be reused as preflight observations and acquire fresh merge authority.</summary>
    [TestMethod]
    public async Task CaptureWhenSourceAlreadyResolvedRejectsPlan()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        WindowsTransferBatchObservation batch = Batch(fixture, [source]);

        IOException failure = Assert.ThrowsExactly<IOException>(() => batch.Capture(CancellationToken.None));

        Assert.AreEqual("Preflight requires original observed directory work, never an already resolved plan.", failure.Message);
        Assert.IsEmpty(batch.SourceTrees);
    }

    /// <summary>An equivalent recapture is not the same originally consented source tree.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CaptureWhenMergeChoiceReferencesDifferentTreeRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        TransferSourceTree recaptured = new WindowsTransferTreeObservation(new WindowsDriveBoundary()).CaptureSource(fixture.Source, CancellationToken.None);
        FileEntrySnapshot source = Observed(fixture.Source, recaptured, resolution.Find(fixture.Source.Path));
        WindowsTransferBatchObservation batch = Batch(fixture, [source]);

        IOException failure = Assert.ThrowsExactly<IOException>(() => batch.Capture(CancellationToken.None));

        Assert.AreEqual("The selected merge replaced its frozen source tree.", failure.Message);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    /// <summary>Final disclosure checks original source children again even when no execution plan exists yet.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void RequireFinalWhenSourceChildChangedAfterCaptureRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        WindowsTransferBatchObservation batch = Batch(fixture, [fixture.Source]);
        Assert.IsNull(batch.Capture(CancellationToken.None));
        Assert.IsTrue(batch.HasCompleteSources);
        _ = fixture.Root.WriteFile("source/a", "changed original length");

        _ = Assert.ThrowsExactly<IOException>(() => batch.RequireFinal([], [], CancellationToken.None));

        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    /// <summary>A separately selected file is part of the complete frozen batch even when another root caused the questions.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void RequireFinalWhenSeparateFileChangedAfterCaptureRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot separate = WindowsLocalOperationTestContext.LocalSnapshot(fixture.Root.WriteFile("separate", "original"));
        WindowsTransferBatchObservation batch = Batch(fixture, [fixture.Source, separate]);
        Assert.IsNull(batch.Capture(CancellationToken.None));
        _ = fixture.Root.WriteFile("separate", "changed original length");

        IOException failure = Assert.ThrowsExactly<IOException>(() => batch.RequireFinal([], [], CancellationToken.None));

        Assert.AreEqual("A selected source changed during complete batch observation.", failure.Message);
        Assert.IsFalse(File.Exists(fixture.Root.Resolve("destination/separate")));
    }

    /// <summary>Target observations are revalidated before presenting the original conflict, with no fresh baseline.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void RequireFinalWhenDisclosedTargetChangesRejectsOldConflict()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.TwoOverwrites();
        WindowsTransferBatchObservation batch = Batch(fixture, [fixture.Source]);
        Assert.IsNull(batch.Capture(CancellationToken.None));
        _ = fixture.Root.WriteFile("destination/source/a", "changed disclosed target length");

        _ = Assert.ThrowsExactly<IOException>(() => batch.RequireFinal([], [fixture.Conflict], CancellationToken.None));

        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }

    /// <summary>A newly appeared top-level target cannot alias any previously observed source object.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void RequireFinalWhenNewTargetAliasesSeparateSourceRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot separate = WindowsLocalOperationTestContext.LocalSnapshot(fixture.Root.WriteFile("separate", "original"));
        WindowsTransferBatchObservation batch = Batch(fixture, [fixture.Source, separate]);
        Assert.IsNull(batch.Capture(CancellationToken.None));
        _ = fixture.Root.CreateHardLink("destination/separate", "separate");

        IOException failure = Assert.ThrowsExactly<IOException>(() => batch.RequireFinal([], [], CancellationToken.None));

        Assert.AreEqual("A batch target aliases an original source or another target path.", failure.Message);
        Assert.AreEqual("original", File.ReadAllText(fixture.Root.Resolve("separate")));
    }

    /// <summary>A valid complete batch includes ordinary file roots and the original directory tree.</summary>
    [TestMethod]
    public void RequireFinalWhenSeparateFileAndTreeUnchangedAcceptsOriginalBatch()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot separate = WindowsLocalOperationTestContext.LocalSnapshot(fixture.Root.WriteFile("separate", "original"));
        WindowsTransferBatchObservation batch = Batch(fixture, [separate, fixture.Source]);

        Assert.IsNull(batch.Capture(CancellationToken.None));
        batch.RequireFinal([], [fixture.Conflict], CancellationToken.None);

        Assert.HasCount(1, batch.SourceTrees);
        Assert.AreEqual(fixture.Source.Path, batch.SourceTrees[0].Root.Entry.Path);
        Assert.AreEqual(fixture.Root.Resolve("destination/separate"), batch.Target(separate).CanonicalText);
        Assert.IsNull(batch.Merge(separate));
    }

    internal static FileEntrySnapshot Observed(FileEntrySnapshot source, TransferSourceTree tree, TransferConflictChoice? choice)
    {
        MethodInfo observe = Assert.IsInstanceOfType<MethodInfo>(typeof(TransferDirectoryWork).GetMethod("Observe", BindingFlags.Static | BindingFlags.NonPublic));
        TransferDirectoryWork work = Assert.IsInstanceOfType<TransferDirectoryWork>(observe.Invoke(null, [tree, TransferResolution.None]));
        MethodInfo annotate = Assert.IsInstanceOfType<MethodInfo>(typeof(FileEntrySnapshot).GetMethod("WithDirectoryWork", BindingFlags.Instance | BindingFlags.NonPublic));
        FileEntrySnapshot observed = Assert.IsInstanceOfType<FileEntrySnapshot>(annotate.Invoke(source, [work]));
        MethodInfo select = Assert.IsInstanceOfType<MethodInfo>(typeof(FileEntrySnapshot).GetMethod("WithConflictChoice", BindingFlags.Instance | BindingFlags.NonPublic));
        return Assert.IsInstanceOfType<FileEntrySnapshot>(select.Invoke(observed, [choice]));
    }

    private static WindowsTransferBatchObservation Batch(WindowsDirectoryPlanningFixture fixture, FileEntrySnapshot[] sources)
    {
        return new WindowsTransferBatchObservation(sources, (WindowsLocalPath)fixture.Target.Parent!, new WindowsDriveBoundary());
    }
}
