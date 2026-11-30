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

/// <summary>Proves copy-time object admission and the native copy/verification/selective-removal boundary.</summary>
[TestClass]
public sealed class WindowsDirectoryCopyBoundaryTests
{
    /// <summary>Real native copying feeds the original verifier and removes only selected source entries.</summary>
    [TestMethod]
    public async Task CopyAsyncWhenSelectivePlanSucceedsVerifiesAndDeletesOnlySelectedSources()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryVerificationTests.Mixed();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, WindowsDirectoryVerificationTests.Decide);
        ProviderStepOutcome copied = await WindowsDirectoryCopyTests.Steps().CopyAsync(source, fixture.Target.Parent!, CancellationToken.None);
        Assert.AreEqual(ProviderStepCompletion.Succeeded, copied.Completion);
        WindowsWslFileSystem fileSystem = new();
        CopyVerified verified = Assert.IsInstanceOfType<CopyVerified>(fileSystem.VerifyCopy(source, fixture.Target));
        ProviderStepOutcome removed = fileSystem.DeleteVerifiedSource(source, verified.Receipt);
        Assert.AreEqual(ProviderStepCompletion.Succeeded, removed.Completion);
        Assert.HasCount(2, removed.Receipt.Children);
        Assert.AreEqual(ProviderStepEffectKind.SourcePartiallyDeleted, removed.Receipt.Effects[0]);
        Assert.IsFalse(File.Exists(fixture.Root.Resolve("source/copied")));
        Assert.IsFalse(Directory.Exists(fixture.Root.Resolve("source/new")));
        Assert.AreEqual("skip source", File.ReadAllText(fixture.Root.Resolve("source/nested/skip")));
        Assert.AreEqual("skip target", File.ReadAllText(fixture.Root.Resolve("destination/source/nested/skip")));
        Assert.AreEqual("copied", File.ReadAllText(fixture.Root.Resolve("destination/source/copied")));
        Assert.AreEqual("extra", File.ReadAllText(fixture.Root.Resolve("destination/source/extra")));
    }

    /// <summary>A completed overwrite cannot replace its original target object with the current occupant.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task RecordWhenOverwriteTargetWasReplacedRejectsNewOccupant()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.TwoOverwrites();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.OverwriteContents);
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(source.DirectoryWork).Plan;
        WindowsDirectoryCopyAdmission admission = new(plan, new WindowsDriveBoundary());
        admission.RequireInitial(CancellationToken.None);
        File.Move(fixture.Root.Resolve("destination/source/a"), fixture.Root.Resolve("original-a"));
        _ = fixture.Root.WriteFile("destination/source/a", "replacement");
        _ = Assert.Throws<IOException>(() => admission.Record(plan.Entries[1], CancellationToken.None));
        Assert.AreEqual("old a", File.ReadAllText(fixture.Root.Resolve("original-a")));
        Assert.AreEqual("replacement", File.ReadAllText(fixture.Root.Resolve("destination/source/a")));
    }

    /// <summary>Owned sibling creation can be observed through the same parent object without refreshing its original identity.</summary>
    [TestMethod]
    public void ObserveCurrentChildWhenParentChangedRetainsOriginalBaselineAndRejectsStrictObservation()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath parent = WindowsDirectoryPlanningFixture.PathOf(root.CreateDirectory("parent"));
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(parent, WindowsTransferLeaseAccess.Directory, new WindowsDriveBoundary());
        VerifiedEntrySnapshot original = lease.Baseline;
        WindowsLocalPath child = WindowsDirectoryPlanningFixture.PathOf(root.WriteFile("parent/child", "created"));
        root.SetLastWriteTimeUtc("parent", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
        TransferDirectoryEntry observed = lease.ObserveCurrentChild(child);
        Assert.AreEqual(child, observed.Entry.Path);
        Assert.AreSame(original, lease.Baseline);
        _ = Assert.Throws<IOException>(() => lease.ObserveChild(child));
        Assert.AreEqual("created", File.ReadAllText(child.CanonicalText));
    }

    /// <summary>A volume root is admitted only as a directory parent, never as a file lease.</summary>
    [TestMethod]
    public void OpenWhenVolumeRootIsDirectoryRetainsObjectAndRejectsFileAccess()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileSystemPath path = root.Path;
        while (path.Parent is FileSystemPath parent)
        {
            path = parent;
        }
        WindowsLocalPath volume = Assert.IsInstanceOfType<WindowsLocalPath>(path);
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(volume, WindowsTransferLeaseAccess.Directory, new WindowsDriveBoundary());
        Assert.AreEqual(volume, lease.Path);
        lease.RevalidateObject();
        _ = Assert.Throws<ArgumentException>(() => WindowsTransferPathLease.Open(volume, FileAccess.Read, new WindowsDriveBoundary()));
        _ = Assert.Throws<ArgumentException>(() => WindowsTransferPathLease.Open(volume, WindowsTransferLeaseAccess.WriteFile, new WindowsDriveBoundary()));
    }
}
