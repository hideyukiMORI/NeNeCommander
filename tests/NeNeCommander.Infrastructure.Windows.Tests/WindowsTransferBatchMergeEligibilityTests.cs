using System.IO;
using System.Reflection;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves merge capability is first-observation authority, never a fresh source scan after an unrelated answer.</summary>
[TestClass]
public sealed class WindowsTransferBatchMergeEligibilityTests
{
    /// <summary>A skipped directory is not recaptured as a new merge candidate.</summary>
    [TestMethod]
    public void CaptureWhenRootSkippedDoesNotCreateMergeObservation()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot source = Select(fixture.Source, fixture.DecideRoot(TransferConflictDecision.Skip).Find(fixture.Source.Path)!);
        WindowsTransferBatchObservation batch = new([source], (WindowsLocalPath)fixture.Target.Parent!, new WindowsDriveBoundary());

        Assert.IsNull(batch.Capture(CancellationToken.None));

        Assert.IsNull(batch.Merge(source));
        Assert.IsFalse(batch.HasCompleteSources);
        Assert.IsEmpty(batch.SourceTrees);
    }

    /// <summary>One already answered root prevents fresh merge disclosure for a directory lacking original complete work.</summary>
    [TestMethod]
    [DataRow("file-first")]
    [DataRow("directory-first")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CaptureWhenAnotherRootAlreadyAnsweredDoesNotRefreshUnobservedDirectory(string order)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot file = WindowsLocalOperationTestContext.LocalSnapshot(fixture.Root.WriteFile("other", "source"));
        WindowsLocalPath target = WindowsDirectoryPlanningFixture.PathOf(fixture.Root.WriteFile("destination/other", "target"));
        TransferConflict conflict = TransferConflict.Create(file, TransferConflictTarget.Create(target,
            TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Unconfirmed), null),
            WindowsDirectoryPlanningFixture.PathOf(fixture.Root.Resolve("destination/other (2)")));
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([conflict]));
        FileEntrySnapshot answered = Select(file, TransferResolution.None.Add(conflicts, TransferConflictDecision.Skip, TransferConflictScope.Current).Find(file.Path)!);
        FileEntrySnapshot[] sources = order == "file-first" ? [answered, fixture.Source] : [fixture.Source, answered];
        WindowsTransferBatchObservation batch = new(sources, (WindowsLocalPath)fixture.Target.Parent!, new WindowsDriveBoundary());

        Assert.IsNull(batch.Capture(CancellationToken.None));

        Assert.IsNull(batch.Merge(fixture.Source));
        Assert.IsEmpty(batch.SourceTrees);
    }

    /// <summary>Retained source work itself marks continuation, even before any root-level choice is attached.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CaptureWhenAnotherRootHasOriginalWorkDoesNotGrantFreshMerge()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot other = WindowsLocalOperationTestContext.LocalSnapshot(fixture.Root.CreateDirectory("other"));
        TransferSourceTree original = new WindowsTransferTreeObservation(new WindowsDriveBoundary()).CaptureSource(other, CancellationToken.None);
        other = WindowsTransferBatchObservationBoundaryTests.Observed(other, original, null);
        WindowsTransferBatchObservation batch = new([fixture.Source, other], (WindowsLocalPath)fixture.Target.Parent!, new WindowsDriveBoundary());

        Assert.IsNull(batch.Capture(CancellationToken.None));

        Assert.IsNull(batch.Merge(fixture.Source));
        Assert.HasCount(2, batch.SourceTrees);
        Assert.IsTrue(batch.HasCompleteSources);
    }

    /// <summary>An original tree already owned by this root remains eligible without replacement during continuation.</summary>
    [TestMethod]
    public void CaptureWhenRootRetainsOriginalTreeUsesThatExactInstance()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot observed = WindowsTransferBatchObservationBoundaryTests.Observed(fixture.Source, fixture.Tree, null);
        WindowsTransferBatchObservation batch = new([observed], (WindowsLocalPath)fixture.Target.Parent!, new WindowsDriveBoundary());

        Assert.IsNull(batch.Capture(CancellationToken.None));

        Assert.AreSame(fixture.Tree, batch.Merge(observed)!.Source);
        Assert.AreSame(fixture.Tree, batch.SourceTrees[0]);
    }

    /// <summary>A supported maximum-length file name must retain its exact ordinary target without rejecting the endpoint.</summary>
    [TestMethod]
    public void CaptureWhenRootNameHas255CharactersPreservesOrdinaryTarget()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string name = new string('a', 251) + ".txt";
        FileEntrySnapshot source = WindowsLocalOperationTestContext.LocalSnapshot(root.WriteFile(name, "source"));
        WindowsLocalPath destination = WindowsDirectoryPlanningFixture.PathOf(root.CreateDirectory("destination"));
        WindowsTransferBatchObservation batch = new([source], destination, new WindowsDriveBoundary());

        Assert.IsNull(batch.Capture(CancellationToken.None));

        Assert.AreEqual(root.Resolve("destination/" + name), batch.Target(source).CanonicalText);
        Assert.IsFalse(batch.HasCompleteSources);
    }

    /// <summary>Unsafe or unreadable target membership cannot publish a qualified merge capability.</summary>
    [TestMethod]
    [DataRow("junction")]
    [DataRow("unreadable")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-018")]
    public void CaptureWhenTargetCannotBeObservedDoesNotAdvertiseMerge(string obstruction)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        _ = fixture.Root.CreateDirectory("foreign");
        _ = fixture.Root.WriteFile("foreign/keep", "untouched");
        _ = obstruction == "junction" ? fixture.Root.CreateJunction("destination/source/link", "foreign")
            : fixture.Root.DenyDirectoryListing("destination/source");
        WindowsTransferBatchObservation batch = new([fixture.Source], (WindowsLocalPath)fixture.Target.Parent!, new WindowsDriveBoundary());

        Assert.IsNull(batch.Capture(CancellationToken.None));

        Assert.IsNull(batch.Merge(fixture.Source));
        Assert.IsFalse(batch.HasCompleteSources);
        Assert.AreEqual("untouched", File.ReadAllText(fixture.Root.Resolve("foreign/keep")));
    }

    private static FileEntrySnapshot Select(FileEntrySnapshot source, TransferConflictChoice choice)
    {
        MethodInfo select = Assert.IsInstanceOfType<MethodInfo>(typeof(FileEntrySnapshot).GetMethod("WithConflictChoice", BindingFlags.Instance | BindingFlags.NonPublic));
        return Assert.IsInstanceOfType<FileEntrySnapshot>(select.Invoke(source, [choice]));
    }
}
