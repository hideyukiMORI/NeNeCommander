using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves the planned exclusive copy keeps native stream preservation and reports unresolved creation without invented ownership.</summary>
[TestClass]
public sealed class WindowsDirectoryNativeCopyTests
{
    /// <summary>Named streams survive the native copy and remain available after verified source removal.</summary>
    [TestMethod]
    [DataRow("")]
    [DataRow("zone and alternate content")]
    public async Task CopyAsyncWhenNewFileHasNamedStreamPreservesItThroughMove(string streamContent)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/file", "default bytes");
            _ = root.WriteFile("source/file:extra", streamContent);
        }, "destination/source");
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        ProviderStepOutcome copied = await WindowsDirectoryCopyTests.Steps().CopyAsync(source, fixture.Target.Parent!, CancellationToken.None);
        Assert.AreEqual(ProviderStepCompletion.Succeeded, copied.Completion);
        WindowsWslFileSystem fileSystem = new();
        CopyVerified verified = Assert.IsInstanceOfType<CopyVerified>(fileSystem.VerifyCopy(source, fixture.Target));
        ProviderStepOutcome removed = fileSystem.DeleteVerifiedSource(source, verified.Receipt);
        Assert.AreEqual(ProviderStepCompletion.Succeeded, removed.Completion);
        Assert.AreEqual("default bytes", File.ReadAllText(fixture.Root.Resolve("destination/source/file")));
        Assert.AreEqual(streamContent, File.ReadAllText(fixture.Root.Resolve("destination/source/file:extra")));
        Assert.IsFalse(Directory.Exists(fixture.Root.Resolve("source")));
    }

    /// <summary>Root KeepBoth returns the actual root-creation effect required by the shared gateway admission.</summary>
    [TestMethod]
    public async Task CopyAsyncWhenRootUsesKeepBothRetainsRootCreationAndExactAlternate()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip, TransferConflictDecision.KeepBoth);
        ProviderStepOutcome copied = await WindowsDirectoryCopyTests.Steps().CopyAsync(source, source.TransferTarget!.Parent!, CancellationToken.None);
        Assert.AreEqual(ProviderStepCompletion.Succeeded, copied.Completion);
        CollectionAssert.AreEqual(new[] { ProviderStepEffectKind.CopyTargetCreated }, copied.Receipt.Effects.ToArray());
        CollectionAssert.AreEqual(copied.Receipt.Effects.ToArray(), copied.Receipt.Children[0].Outcome.Receipt.Effects.ToArray());
        Assert.AreEqual(fixture.Conflict.KeepBothCandidate, source.TransferTarget);
        _ = Assert.IsInstanceOfType<CopyVerified>(new WindowsWslFileSystem().VerifyCopy(source, source.TransferTarget!));
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
        Assert.AreEqual("new a", File.ReadAllText(source.TransferTarget!.CanonicalText + "\\a"));
    }

    /// <summary>A native failure may leave a partial target; the exact child retains uncertainty and stops further work.</summary>
    [TestMethod]
    [DataRow("partial")]
    [DataRow("absent")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task CopyAsyncWhenNativeCopyFailsRetainsCreationUncertaintyWithoutInferringOwnership(string result)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        WindowsExclusiveFileCopy nativeCopy = new((_, target) =>
        {
            if (result == "partial")
            {
                File.WriteAllText(target.CanonicalText, "partial");
            }
            throw new IOException("Injected native copy failure with unknown creation state.");
        });
        ProviderStepOutcome outcome = await WindowsDirectoryCopyTests.Steps(exclusiveCopy: nativeCopy).CopyAsync(source, fixture.Target.Parent!, CancellationToken.None);
        Assert.IsNotNull(outcome.Failure);
        Assert.HasCount(2, outcome.Receipt.Children);
        CollectionAssert.AreEqual(new[] { ProviderStepEffectKind.CopyTargetCreationUncertain }, outcome.Receipt.Children[1].Outcome.Receipt.Effects.ToArray());
        Assert.AreEqual(result == "partial", File.Exists(fixture.Root.Resolve("destination/source/a")));
        Assert.IsFalse(File.Exists(fixture.Root.Resolve("destination/source/later")));
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }
}
