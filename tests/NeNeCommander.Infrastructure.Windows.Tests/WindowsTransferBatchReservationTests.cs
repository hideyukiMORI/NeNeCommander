using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves preparation names cannot occupy another selected root's future target.</summary>
[TestClass]
public sealed class WindowsTransferBatchReservationTests
{
    /// <summary>Ordinary local roots carry full and stable identity from the same native capture into the gateway snapshot.</summary>
    [TestMethod]
    [DataRow("file")]
    [DataRow("directory")]
    public async Task InspectAsyncWhenLocalRootIsAdmittedPreservesItsStableObject(string kind)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string text = kind == "file" ? root.WriteFile("source", "bytes") : root.CreateDirectory("source");
        NeNeCommander.Domain.Paths.WindowsLocalPath path = Assert.IsInstanceOfType<NeNeCommander.Domain.Paths.WindowsLocalPath>(WindowsDirectoryBatchTransferTests.PathOf(text));
        WindowsLocalFileOperationAdapter adapter = new(new DeterministicIdentifierSource());
        FileInspectionSucceeded inspected = Assert.IsInstanceOfType<FileInspectionSucceeded>(await adapter.InspectAsync(path, FileInspectionPurpose.IdentityOnly, CancellationToken.None));
        VerifiedEntrySnapshot current = WindowsLocalEntryIdentity.Capture(path, Assert.IsInstanceOfType<FileSystemInfo>(WindowsLocalEntryIdentity.Find(path)));
        Assert.AreEqual(current.Identity, inspected.Snapshot.Identity);
        Assert.AreEqual(current.ObjectIdentity, inspected.Snapshot.ObjectIdentity);
    }

    /// <summary>A stale leaf annotation cannot replace the explicit reservation owner supplied by the admitted directory batch.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public async Task CopyAsyncWhenLeafCarriesEmptyReservationsRetainsTheExplicitBatchScope()
    {
        using WindowsOverwritePreparationFixture fixture = WindowsOverwritePreparationFixture.Create("desired", "original");
        TransferOverwriteEvidence original = fixture.Pair.Evidence;
        FileEntrySnapshot source = FileEntrySnapshot.Create(original.Source.Observation.Entry.Path,
            original.Source.Observation.Entry.Identity, DeletionCapability.NotRequested);
        MethodInfo annotate = Assert.IsInstanceOfType<MethodInfo>(typeof(FileEntrySnapshot).GetMethod("WithTransferReservations", BindingFlags.Instance | BindingFlags.NonPublic));
        source = Assert.IsInstanceOfType<FileEntrySnapshot>(annotate.Invoke(source, [TransferArtifactReservations.Empty]));
        WindowsTransferArtifactNames names = WindowsTransferArtifactNames.Create(fixture.Pair.Target.Path,
            new DeterministicIdentifierSource().NextIdentifier());
        TransferArtifactReservations reservations = TransferArtifactReservations.Create([TransferPlanEntry.Transfer(source, names.PreparedContent)]);
        fixture.Pair.Dispose();
        WindowsOverwriteCopy copy = new(WindowsOverwriteDependencies.Native(new DeterministicIdentifierSource()), new WindowsDriveBoundary(), reservations);
        ProviderStepOutcome refused = await copy.CopyAsync(source, original, CancellationToken.None);
        Assert.IsNotNull(refused.Completion.Failure);
        Assert.IsEmpty(refused.Receipt.Artifacts);
        Assert.AreEqual("original", fixture.Read(original.Target.Observation.Entry.Path));
        Assert.AreEqual("desired", fixture.Read(source.Path));
    }

    /// <summary>A deterministic candidate collision refuses before artifacts or overwrite, including future directory roots.</summary>
    [TestMethod]
    [DataRow("recovery.txt", "file")]
    [DataRow("original.bin", "file")]
    [DataRow("prepared.bin", "file")]
    [DataRow("recovery.txt", "directory")]
    [DataRow("original.bin", "directory")]
    [DataRow("prepared.bin", "directory")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public async Task ResumeAsyncWhenPreparationNamesAnotherPlannedRootRefusesBeforeEffects(string suffix, string kind)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source");
        _ = root.CreateDirectory("destination");
        _ = root.WriteFile("source/file", "desired");
        _ = root.WriteFile("destination/file", "original");
        string name = "NeNeCommander-00000000000000000000000000000001-" + suffix;
        string other = "source/" + name;
        if (kind == "directory")
        {
            _ = root.CreateDirectory(other);
            _ = root.WriteFile(other + "/child", "retained source");
        }
        else
        {
            _ = root.WriteFile(other, "retained source");
        }
        using FileOperationGateway gateway = WindowsDirectoryBatchTransferTests.Gateway();
        FileOperationOutcome paused = await WindowsDirectoryBatchTransferTests.StartCopyAsync(gateway, root, ["source/file", other]);
        FileOperationOutcome refused = await WindowsDirectoryBatchTransferTests.ContinueAsync(gateway, paused, TransferConflictDecision.OverwriteContents);
        Assert.AreSame(FileOperationCompletionKind.Rejected, refused.Completion);
        Assert.AreEqual("original", File.ReadAllText(root.Resolve("destination/file")));
        Assert.AreEqual("desired", File.ReadAllText(root.Resolve("source/file")));
        string[] destinationEntries = Directory.GetFileSystemEntries(root.Resolve("destination"));
        Assert.HasCount(1, destinationEntries);
        Assert.AreEqual(root.Resolve("destination/file"), destinationEntries[0]);
        Assert.IsTrue(kind == "directory" ? Directory.Exists(root.Resolve(other)) : File.Exists(root.Resolve(other)));
        Assert.IsEmpty(refused.Effects);
        Assert.IsEmpty(refused.ProviderSteps[0].Receipt.Artifacts);
    }
}
