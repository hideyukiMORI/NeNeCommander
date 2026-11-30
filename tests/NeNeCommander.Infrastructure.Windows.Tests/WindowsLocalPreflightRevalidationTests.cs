using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves ordinary-source revalidation and exact batch reservations remain distinct from complete merge observation.</summary>
[TestClass]
public sealed class WindowsLocalPreflightRevalidationTests
{
    /// <summary>Cancellation before preflight must not probe the destination or any source.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-011")]
    public void InspectWhenAlreadyCancelledRefusesBeforeDriveObservation()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileEntrySnapshot source = WindowsLocalOperationTestContext.LocalSnapshot(root.WriteFile("source", "original"));
        WindowsLocalPath destination = WindowsDirectoryPlanningFixture.PathOf(root.CreateDirectory("destination"));
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        WindowsDriveBoundary drives = new(_ => throw new AssertFailedException("Cancelled preflight must not probe a drive."));

        OperationCanceledException failure = Assert.ThrowsExactly<OperationCanceledException>(() =>
            WindowsLocalTransferPreflight.Inspect([source], destination, drives, cancellation.Token));

        Assert.AreEqual(cancellation.Token, failure.CancellationToken);
        Assert.IsEmpty(Directory.GetFileSystemEntries(destination.CanonicalText));
        Assert.AreEqual("original", File.ReadAllText(source.Path.CanonicalText));
    }

    /// <summary>Reading a later ordinary source cannot make an earlier changed source eligible through its stale root capture.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void InspectWhenEarlierFileChangesDuringLaterRootCaptureRejectsBeforePlan()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileEntrySnapshot first = WindowsLocalOperationTestContext.LocalSnapshot(root.WriteFile("first", "original"));
        FileEntrySnapshot second = WindowsLocalOperationTestContext.LocalSnapshot(root.WriteFile("second", "second"));
        WindowsLocalPath destination = WindowsDirectoryPlanningFixture.PathOf(root.CreateDirectory("destination"));
        bool changed = false;
        WindowsDriveBoundary drives = new(path =>
        {
            if (!changed && path == second.Path)
            {
                changed = true;
                _ = root.WriteFile("first", "changed after its root capture");
            }
            return DriveType.Fixed;
        });

        TransferPreflightOutcome outcome = WindowsLocalTransferPreflight.Inspect([first, second], destination, drives);

        Assert.IsTrue(changed);
        Assert.AreEqual(FileOperationFailureKind.IdentityChanged, outcome.Failure);
        Assert.IsNotInstanceOfType<ConflictSet>(outcome);
        Assert.IsEmpty(Directory.GetFileSystemEntries(destination.CanonicalText));
        Assert.AreEqual("changed after its root capture", File.ReadAllText(first.Path.CanonicalText));
        Assert.AreEqual("second", File.ReadAllText(second.Path.CanonicalText));
    }

    /// <summary>Only the first root can offer merge into a shared ordinary target; a later root receives reservation refusal.</summary>
    [TestMethod]
    [DataRow("forward")]
    [DataRow("reverse")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void InspectWhenTwoDirectoriesReserveSameTargetOffersMergeOnlyToFirstRoot(string order)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileEntrySnapshot first = WindowsLocalOperationTestContext.LocalSnapshot(root.CreateDirectory("one/source"));
        FileEntrySnapshot second = WindowsLocalOperationTestContext.LocalSnapshot(root.CreateDirectory("two/source"));
        _ = root.CreateDirectory("destination/source");
        WindowsLocalPath destination = WindowsDirectoryPlanningFixture.PathOf(root.Resolve("destination"));
        FileEntrySnapshot[] sources = order == "forward" ? [first, second] : [second, first];

        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(
            WindowsLocalTransferPreflight.Inspect(sources, destination, new WindowsDriveBoundary()));

        Assert.HasCount(2, conflicts.Conflicts);
        Assert.HasCount(2, conflicts.SourceTrees);
        Assert.AreEqual(sources[0].Path, conflicts.Conflicts[0].Source.Path);
        Assert.IsNotNull(conflicts.Conflicts[0].Target.MergeEvidence);
        Assert.IsNull(conflicts.Conflicts[1].Target.MergeEvidence);
        Assert.AreEqual(TransferOverwriteUnavailableReason.ReservedTarget,
            Assert.IsInstanceOfType<TransferOverwriteCapability.UnavailableOverwrite>(conflicts.Conflicts[1].Target.Overwrite).Reason);
        Assert.AreNotEqual(conflicts.Conflicts[0].KeepBothCandidate, conflicts.Conflicts[1].KeepBothCandidate);
        Assert.IsEmpty(Directory.GetFileSystemEntries(root.Resolve("destination/source")));
        Assert.IsTrue(Directory.Exists(first.Path.CanonicalText));
        Assert.IsTrue(Directory.Exists(second.Path.CanonicalText));
    }

    /// <summary>Denied ordinary-source enumeration is normalized by the adapter without publishing a transfer plan.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task PreflightTransferAsyncWhenOrdinarySourceListingIsDeniedReportsAccessDenied()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source");
        _ = root.WriteFile("source/file", "original");
        WindowsLocalPath destination = WindowsDirectoryPlanningFixture.PathOf(root.CreateDirectory("destination"));
        _ = root.DenyDirectoryListing("source");
        FileEntrySnapshot source = WindowsLocalOperationTestContext.LocalSnapshot(root.Resolve("source"));
        WindowsLocalFileOperationAdapter adapter = new(new WindowsLocalIoExecutionBoundary(), new DeterministicIdentifierSource());

        TransferPreflightOutcome outcome = await adapter.PreflightTransferAsync([source], destination, CancellationToken.None);

        Assert.AreEqual(FileOperationFailureKind.AccessDenied, outcome.Failure);
        Assert.IsNotInstanceOfType<ConflictSet>(outcome);
        Assert.IsEmpty(Directory.GetFileSystemEntries(destination.CanonicalText));
        Assert.AreEqual("original", File.ReadAllText(root.Resolve("source/file")));
    }
}
