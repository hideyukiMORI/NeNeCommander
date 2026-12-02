using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves later preparation failures and candidate collisions cannot hide earlier outcomes or overwrite reserved entries.</summary>
[TestClass]
public sealed class WindowsDirectoryCopyRefusalTests
{
    /// <summary>Failure while preparing the second overwrite preserves the first success and all independent preparations.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task CopyAsyncWhenSecondOverwritePreparationFailsRetainsFirstSuccessAndSecondArtifacts()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.TwoOverwrites();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.OverwriteContents);
        DeterministicIdentifierSource identifiers = new();
        WindowsTransferContentIo io = new(RandomAccess.ReadAsync, (handle, buffer, offset, token) =>
        {
            return identifiers.IssuedCount == 2 ? ValueTask.FromException(new IOException("Injected second preparation write failure."))
                : RandomAccess.WriteAsync(handle, buffer, offset, token);
        }, RandomAccess.SetLength, RandomAccess.FlushToDisk);
        WindowsOverwriteDependencies dependencies = new(identifiers, io, WindowsTransferArtifactQueries.Native, WindowsTransferArtifactRemoval.Native);
        ProviderStepOutcome outcome = await WindowsDirectoryCopyTests.Steps(dependencies).CopyAsync(source, fixture.Target.Parent!, CancellationToken.None);
        Assert.IsNotNull(outcome.Failure);
        Assert.HasCount(3, outcome.Receipt.Children);
        ProviderStepReceipt first = outcome.Receipt.Children[1].Outcome.Receipt;
        ProviderStepReceipt second = outcome.Receipt.Children[2].Outcome.Receipt;
        _ = Assert.IsInstanceOfType<DesiredTargetContentVerified>(first.Target);
        Assert.AreEqual(ProviderStepCompletion.Succeeded, outcome.Receipt.Children[1].Outcome.Completion);
        Assert.IsNotNull(outcome.Receipt.Children[2].Outcome.Failure);
        Assert.HasCount(3, first.Artifacts);
        Assert.HasCount(3, second.Artifacts);
        Assert.IsTrue(first.Artifacts.All(artifact => artifact is IdentifiedTransferArtifact identified && identified.Link == ArtifactLinkObservation.Removed));
        Assert.IsTrue(second.Artifacts.All(artifact => artifact is IdentifiedTransferArtifact identified && identified.Link == ArtifactLinkObservation.Retained));
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("destination/source/a")));
        Assert.AreEqual("old b", File.ReadAllText(fixture.Root.Resolve("destination/source/b")));
        Assert.HasCount(5, Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    /// <summary>All three preparation candidates must avoid not-yet-created targets before the first artifact exists.</summary>
    [TestMethod]
    [DataRow("recovery.txt")]
    [DataRow("original.bin")]
    [DataRow("prepared.bin")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task CopyAsyncWhenPreparationNameIsReservedRefusesBeforeCreatingArtifacts(string suffix)
    {
        string candidate = "NeNeCommander-00000000000000000000000000000001-" + suffix;
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/a", "new a");
            _ = root.WriteFile("destination/source/a", "old a");
            _ = root.WriteFile("source/" + candidate, "reserved source");
        }, "destination/source");
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.OverwriteContents);
        ProviderStepOutcome outcome = await WindowsDirectoryCopyTests.Steps().CopyAsync(source, fixture.Target.Parent!, CancellationToken.None);
        Assert.IsNotNull(outcome.Failure);
        Assert.HasCount(2, outcome.Receipt.Children);
        Assert.IsEmpty(outcome.Receipt.Children[1].Outcome.Receipt.Artifacts);
        _ = Assert.IsInstanceOfType<UntouchedTransferTarget>(outcome.Receipt.Children[1].Outcome.Receipt.Target);
        Assert.AreEqual("old a", File.ReadAllText(fixture.Root.Resolve("destination/source/a")));
        Assert.AreEqual("reserved source", File.ReadAllText(fixture.Root.Resolve("source/" + candidate)));
        Assert.HasCount(1, Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    /// <summary>The provider never atomically moves a selected directory plan or writes it into a different destination.</summary>
    [TestMethod]
    public async Task CopyAsyncWhenDestinationDiffersRefusesAndAtomicMoveRemainsUnsupported()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        WindowsLocalOperationSteps steps = WindowsDirectoryCopyTests.Steps();
        ProviderStepOutcome copy = await steps.CopyAsync(source, fixture.Root.Path, CancellationToken.None);
        Assert.AreEqual(FileOperationFailureKind.ProviderUnavailable, copy.Failure);
        Assert.IsEmpty(copy.Receipt.Children);
        Assert.AreEqual(AtomicMoveCapabilityOutcome.Unsupported, steps.AtomicMoveCapability(source, fixture.Target.Parent!));
        Assert.AreEqual(FileOperationFailureKind.ProviderUnavailable, steps.Move(source, fixture.Target.Parent!).Failure);
        Assert.IsTrue(Directory.Exists(source.Path.CanonicalText));
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }
}
