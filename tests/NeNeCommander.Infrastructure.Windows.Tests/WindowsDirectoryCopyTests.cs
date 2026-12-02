using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves planned native copy preserves exact mappings, independent overwrites and earlier effects on failure.</summary>
[TestClass]
public sealed class WindowsDirectoryCopyTests
{
    /// <summary>Mixed native plans copy only selected entries and retain destination-only files and skipped source content.</summary>
    [TestMethod]
    public async Task CopyAsyncWhenPlanContainsNewMergedSkippedAndAlternateEntriesVerifiesSamePlan()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryVerificationTests.Mixed();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, WindowsDirectoryVerificationTests.Decide);
        ProviderStepOutcome outcome = await Steps().CopyAsync(source, fixture.Target.Parent!, CancellationToken.None);
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(source.DirectoryWork).Plan;
        Assert.AreEqual(ProviderStepCompletion.Succeeded, outcome.Completion);
        Assert.HasCount(plan.Entries.Count, outcome.Receipt.Children);
        Assert.IsEmpty(outcome.Receipt.Effects);
        _ = Assert.IsInstanceOfType<CopyVerified>(new WindowsWslFileSystem().VerifyCopy(source, fixture.Target));
        Assert.AreEqual("copied", File.ReadAllText(fixture.Root.Resolve("destination/source/copied")));
        Assert.AreEqual("skip source", File.ReadAllText(fixture.Root.Resolve("source/nested/skip")));
        Assert.AreEqual("skip target", File.ReadAllText(fixture.Root.Resolve("destination/source/nested/skip")));
        Assert.AreEqual("extra", File.ReadAllText(fixture.Root.Resolve("destination/source/extra")));
    }

    /// <summary>Two existing leaves retain two separate desired-content and removed-preparation receipts.</summary>
    [TestMethod]
    public async Task CopyAsyncWhenTwoFilesOverwriteRetainsBothIndependentReceipts()
    {
        using WindowsDirectoryPlanningFixture fixture = TwoOverwrites();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.OverwriteContents);
        ProviderStepOutcome outcome = await Steps().CopyAsync(source, fixture.Target.Parent!, CancellationToken.None);
        Assert.AreEqual(ProviderStepCompletion.Succeeded, outcome.Completion);
        Assert.HasCount(3, outcome.Receipt.Children);
        foreach (ProviderChildReceipt child in outcome.Receipt.Children.Skip(1))
        {
            _ = Assert.IsInstanceOfType<DesiredTargetContentVerified>(child.Outcome.Receipt.Target);
            Assert.HasCount(3, child.Outcome.Receipt.Artifacts);
            Assert.IsTrue(child.Outcome.Receipt.Artifacts.All(artifact => artifact is IdentifiedTransferArtifact identified && identified.Link == ArtifactLinkObservation.Removed));
        }
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("destination/source/a")));
        Assert.AreEqual("new b", File.ReadAllText(fixture.Root.Resolve("destination/source/b")));
        _ = Assert.IsInstanceOfType<CopyVerified>(new WindowsWslFileSystem().VerifyCopy(source, fixture.Target));
        Assert.HasCount(2, Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    /// <summary>Cancellation after exclusive creation retains that effect and never starts the next child.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-011")]
    public async Task CopyAsyncWhenCancelledAfterNativeCopyRetainsCreatedTargetAndStops()
    {
        using WindowsDirectoryPlanningFixture fixture = NewFiles();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        using CancellationTokenSource cancellation = new();
        WindowsExclusiveFileCopy nativeCopy = new((from, to) =>
        {
            File.Copy(from.CanonicalText, to.CanonicalText, overwrite: false);
            cancellation.Cancel();
        });
        ProviderStepOutcome outcome = await Steps(exclusiveCopy: nativeCopy).CopyAsync(source, fixture.Target.Parent!, cancellation.Token);
        Assert.AreEqual(ProviderStepCompletion.Cancelled, outcome.Completion);
        Assert.HasCount(2, outcome.Receipt.Children);
        Assert.AreEqual(ProviderStepCompletion.Cancelled, outcome.Receipt.Children[1].Outcome.Completion);
        CollectionAssert.AreEqual(new[] { ProviderStepEffectKind.CopyTargetCreated }, outcome.Receipt.Children[1].Outcome.Receipt.Effects.ToArray());
        Assert.IsTrue(File.Exists(fixture.Root.Resolve("destination/source/a")));
        Assert.IsFalse(File.Exists(fixture.Root.Resolve("destination/source/later")));
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }

    /// <summary>A late occupied target stops with the earlier creation receipt and never overwrites the new occupant.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task CopyAsyncWhenLaterTargetAppearsRetainsEarlierReceiptAndForeignBytes()
    {
        using WindowsDirectoryPlanningFixture fixture = NewFiles();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        WindowsExclusiveFileCopy nativeCopy = new((from, to) =>
        {
            File.Copy(from.CanonicalText, to.CanonicalText, overwrite: false);
            _ = fixture.Root.WriteFile("destination/source/later", "foreign");
        });
        ProviderStepOutcome outcome = await Steps(exclusiveCopy: nativeCopy).CopyAsync(source, fixture.Target.Parent!, CancellationToken.None);
        Assert.IsNotNull(outcome.Failure);
        Assert.HasCount(2, outcome.Receipt.Children);
        CollectionAssert.AreEqual(new[] { ProviderStepEffectKind.CopyTargetCreated }, outcome.Receipt.Children[1].Outcome.Receipt.Effects.ToArray());
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("destination/source/a")));
        Assert.AreEqual("foreign", File.ReadAllText(fixture.Root.Resolve("destination/source/later")));
        Assert.AreEqual("new later", File.ReadAllText(fixture.Root.Resolve("source/later")));
    }

    /// <summary>A changed original member refuses before the first child receipt or effect.</summary>
    [TestMethod]
    [DataRow("source/a")]
    [DataRow("destination/source/a")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public async Task CopyAsyncWhenOriginalMemberChangedRefusesBeforeEffects(string path)
    {
        using WindowsDirectoryPlanningFixture fixture = TwoOverwrites();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.OverwriteContents);
        _ = fixture.Root.WriteFile(path, "changed original and length");
        ProviderStepOutcome outcome = await Steps().CopyAsync(source, fixture.Target.Parent!, CancellationToken.None);
        Assert.IsNotNull(outcome.Failure);
        Assert.IsEmpty(outcome.Receipt.Children);
        Assert.AreEqual("old b", File.ReadAllText(fixture.Root.Resolve("destination/source/b")));
    }

    internal static WindowsDirectoryPlanningFixture TwoOverwrites()
    {
        return WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/a", "new a");
            _ = root.WriteFile("source/b", "new b");
            _ = root.WriteFile("destination/source/a", "old a");
            _ = root.WriteFile("destination/source/b", "old b");
        }, "destination/source");
    }

    internal static WindowsDirectoryPlanningFixture NewFiles()
    {
        return WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/a", "new a");
            _ = root.WriteFile("source/later", "new later");
        }, "destination/source");
    }

    internal static WindowsOverwriteDependencies Dependencies(WindowsTransferContentIo io)
    {
        return new WindowsOverwriteDependencies(new DeterministicIdentifierSource(), io,
            WindowsTransferArtifactQueries.Native, WindowsTransferArtifactRemoval.Native);
    }

    internal static WindowsLocalOperationSteps Steps(WindowsOverwriteDependencies? dependencies = null, WindowsExclusiveFileCopy? exclusiveCopy = null)
    {
        return new WindowsLocalOperationSteps(new WindowsWslFileSystem(), new WindowsDriveBoundary(),
            dependencies ?? WindowsOverwriteDependencies.Native(new DeterministicIdentifierSource()), exclusiveCopy);
    }
}
