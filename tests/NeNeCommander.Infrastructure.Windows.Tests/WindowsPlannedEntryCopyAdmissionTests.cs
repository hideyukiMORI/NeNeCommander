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

/// <summary>Proves exclusive-copy admission and post-effect cancellation retain exact source and creation facts.</summary>
[TestClass]
public sealed class WindowsPlannedEntryCopyAdmissionTests
{
    /// <summary>A stale source snapshot refuses before the native copy callback is admitted.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task CopyAsyncWhenSourceChangesBeforeLeaseRefusesWithoutCreation()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlanEntry.NewEntry entry = Entry(fixture);
        int calls = 0;
        _ = fixture.Root.WriteFile("source/a", "changed source length");
        WindowsPlannedEntryCopy copy = new(new WindowsDriveBoundary(), new WindowsExclusiveFileCopy((_, _) => calls++));

        ProviderStepOutcome outcome = await copy.CopyAsync(entry, CancellationToken.None);

        Assert.AreEqual(FileOperationFailureKind.Copy, outcome.Failure);
        Assert.AreEqual(0, calls);
        Assert.IsEmpty(outcome.Receipt.Effects);
        Assert.IsFalse(File.Exists(entry.Target.CanonicalText));
    }

    /// <summary>The post-copy source check preserves an already completed target effect when original metadata changes.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task CopyAsyncWhenOriginalMetadataChangesDuringNativeCopyRetainsCreationAndRefuses()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlanEntry.NewEntry entry = Entry(fixture);
        WindowsExclusiveFileCopy native = new((source, target) =>
        {
            File.Copy(source.CanonicalText, target.CanonicalText);
            fixture.Root.SetLastWriteTimeUtc("source/a", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
        });

        ProviderStepOutcome outcome = await new WindowsPlannedEntryCopy(new WindowsDriveBoundary(), native).CopyAsync(entry, CancellationToken.None);

        Assert.AreEqual(FileOperationFailureKind.Copy, outcome.Failure);
        CollectionAssert.AreEqual(new[] { ProviderStepEffectKind.CopyTargetCreated }, outcome.Receipt.Effects.ToArray());
        Assert.AreEqual("new a", File.ReadAllText(entry.Target.CanonicalText));
        Assert.AreEqual("new a", File.ReadAllText(entry.Source.Entry.Path.CanonicalText));
    }

    /// <summary>Cancellation during native admission stops before exclusive creation, even after the initial cancellation check passed.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-011")]
    public async Task CopyAsyncWhenCancelledDuringSourceAdmissionDoesNotInvokeNativeCopy()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlanEntry.NewEntry entry = Entry(fixture);
        using CancellationTokenSource cancellation = new();
        int probes = 0;
        int copies = 0;
        WindowsDriveBoundary drives = new(_ =>
        {
            if (++probes == 3)
            {
                cancellation.Cancel();
            }
            return DriveType.Fixed;
        });

        ProviderStepOutcome outcome = await new WindowsPlannedEntryCopy(drives, new WindowsExclusiveFileCopy((_, _) => copies++)).CopyAsync(entry, cancellation.Token);

        Assert.AreEqual(ProviderStepCompletion.Cancelled, outcome.Completion);
        Assert.IsGreaterThanOrEqualTo(3, probes);
        Assert.AreEqual(0, copies);
        Assert.IsEmpty(outcome.Receipt.Effects);
        Assert.IsFalse(File.Exists(entry.Target.CanonicalText));
    }

    /// <summary>A directory creation observes already requested cancellation before creating its target.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-011")]
    public async Task CopyAsyncWhenDirectoryCreationAlreadyCancelledCreatesNothing()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryEntry original = fixture.Tree.Find(fixture.Source.Path)!;
        TransferDirectoryPlanEntry.NewEntry entry = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.NewEntry>(TransferDirectoryPlanEntry.Copy(
            original, WindowsDirectoryPlanningFixture.PathOf(fixture.Root.Resolve("destination/new")), null));
        WindowsExclusiveFileCopy native = new((_, _) => throw new AssertFailedException("Directory copy invoked the file callback."));

        ProviderStepOutcome outcome = await new WindowsPlannedEntryCopy(new WindowsDriveBoundary(), native).CopyAsync(entry, new CancellationToken(true));

        Assert.AreEqual(ProviderStepCompletion.Cancelled, outcome.Completion);
        Assert.IsEmpty(outcome.Receipt.Effects);
        Assert.IsFalse(Directory.Exists(entry.Target.CanonicalText));
    }

    /// <summary>A parent changed during source admission is rejected before native creation against the held original parent.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task CopyAsyncWhenTargetParentChangesDuringSourceAdmissionRejectsBeforeEffect()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlanEntry.NewEntry entry = Entry(fixture);
        int probes = 0;
        int copies = 0;
        WindowsDriveBoundary drives = new(_ =>
        {
            if (++probes == 3)
            {
                fixture.Root.SetLastWriteTimeUtc("destination/source", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
            }
            return DriveType.Fixed;
        });

        ProviderStepOutcome outcome = await new WindowsPlannedEntryCopy(drives, new WindowsExclusiveFileCopy((_, _) => copies++)).CopyAsync(entry, CancellationToken.None);

        Assert.AreEqual(FileOperationFailureKind.Copy, outcome.Failure);
        Assert.IsGreaterThanOrEqualTo(3, probes);
        Assert.AreEqual(0, copies);
        Assert.IsEmpty(outcome.Receipt.Effects);
        Assert.IsFalse(File.Exists(entry.Target.CanonicalText));
    }

    private static TransferDirectoryPlanEntry.NewEntry Entry(WindowsDirectoryPlanningFixture fixture)
    {
        TransferDirectoryEntry source = fixture.Tree.Find(WindowsDirectoryPlanningFixture.PathOf(fixture.Root.Resolve("source/a")))!;
        return Assert.IsInstanceOfType<TransferDirectoryPlanEntry.NewEntry>(TransferDirectoryPlanEntry.Copy(source,
            WindowsDirectoryPlanningFixture.PathOf(fixture.Root.Resolve("destination/source/a")), null));
    }
}
