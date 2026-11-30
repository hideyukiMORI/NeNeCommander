using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves complete native batches reject changed or aliased members before executing any root.</summary>
[TestClass]
public sealed class WindowsDirectoryBatchRefusalTests
{
    /// <summary>A nonconflicting source root cannot be refreshed while another selected root awaits merge consent.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task ResumeAsyncWhenUnconflictedSourceChildChangesRefusesWholeBatch()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("new");
        _ = root.WriteFile("new/file", "original");
        _ = root.CreateDirectory("source");
        _ = root.CreateDirectory("destination/source");
        _ = root.WriteFile("source/file", "desired");
        _ = root.WriteFile("destination/source/extra", "retained");
        using FileOperationGateway gateway = WindowsDirectoryBatchTransferTests.Gateway();
        FileOperationOutcome first = await WindowsDirectoryBatchTransferTests.StartCopyAsync(gateway, root, ["new", "source"]);
        Assert.HasCount(2, first.Conflicts!.SourceTrees);
        _ = root.WriteFile("new/file", "changed after disclosure");
        FileOperationOutcome stopped = await WindowsDirectoryBatchTransferTests.ContinueAsync(gateway, first, TransferConflictDecision.MergeContents);
        Assert.IsNotNull(stopped.Failure);
        Assert.IsNull(stopped.Continuation);
        Assert.IsEmpty(stopped.Effects);
        Assert.IsEmpty(stopped.ProviderSteps);
        Assert.IsFalse(Directory.Exists(root.Resolve("destination/new")));
        Assert.IsFalse(File.Exists(root.Resolve("destination/source/file")));
    }

    /// <summary>A merge target child cannot alias a separate selected source, regardless of batch ordering.</summary>
    [TestMethod]
    [DataRow("file-first")]
    [DataRow("folder-first")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public async Task ExecuteAsyncWhenTargetAliasesAnotherSelectedSourceRefusesBeforeQuestions(string order)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.WriteFile("separate", "source bytes");
        _ = root.CreateDirectory("source");
        _ = root.CreateDirectory("destination/source");
        _ = root.WriteFile("source/file", "desired");
        _ = root.CreateDirectory("destination/source");
        _ = root.CreateHardLink("destination/source/file", "separate");
        using FileOperationGateway gateway = WindowsDirectoryBatchTransferTests.Gateway();
        FileOperationOutcome stopped = await WindowsDirectoryBatchTransferTests.StartCopyAsync(gateway, root,
            order == "file-first" ? ["separate", "source"] : ["source", "separate"]);
        Assert.IsNotNull(stopped.Failure);
        Assert.IsNull(stopped.Continuation);
        Assert.IsEmpty(stopped.Effects);
        Assert.AreEqual("source bytes", File.ReadAllText(root.Resolve("separate")));
        Assert.AreEqual("source bytes", File.ReadAllText(root.Resolve("destination/source/file")));
        Assert.IsFalse(File.Exists(root.Resolve("destination/separate")));
    }

    /// <summary>A selected descendant cannot execute again as another root of the same qualified directory batch.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public async Task PreflightTransferAsyncWhenSelectedRootsOverlapRefusesBoth()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source/nested");
        _ = root.WriteFile("source/nested/file", "desired");
        _ = root.CreateDirectory("destination/source");
        WindowsLocalFileOperationAdapter adapter = new(new DeterministicIdentifierSource());
        FileEntrySnapshot first = WindowsLocalOperationTestContext.LocalSnapshot(root.Resolve("source"));
        FileEntrySnapshot second = WindowsLocalOperationTestContext.LocalSnapshot(root.Resolve("source/nested"));
        TransferPreflightOutcome stopped = await adapter.PreflightTransferAsync([first, second],
            WindowsDirectoryBatchTransferTests.PathOf(root.Resolve("destination")), CancellationToken.None);
        Assert.IsNotNull(stopped.Failure);
        Assert.IsNotInstanceOfType<ConflictSet>(stopped);
        Assert.IsFalse(Directory.Exists(root.Resolve("destination/source/nested")));
    }

    /// <summary>A source-directory scan observes cancellation between native entry admissions and creates no target.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-011")]
    public void InspectWhenCancelledDuringNativeTreeObservationStopsWithoutPlan()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source/nested");
        _ = root.WriteFile("source/nested/file", "desired");
        _ = root.CreateDirectory("destination/source");
        using CancellationTokenSource cancellation = new();
        int observations = 0;
        WindowsDriveBoundary drives = new(_ =>
        {
            observations++;
            if (observations == 5)
            {
                cancellation.Cancel();
            }
            return DriveType.Fixed;
        });
        FileEntrySnapshot source = WindowsLocalOperationTestContext.LocalSnapshot(root.Resolve("source"));
        _ = Assert.Throws<System.OperationCanceledException>(() => WindowsLocalTransferPreflight.Inspect([source],
            WindowsDirectoryBatchTransferTests.PathOf(root.Resolve("destination")), drives, cancellation.Token));
        Assert.IsTrue(observations >= 5);
        Assert.IsFalse(Directory.Exists(root.Resolve("destination/source/nested")));
    }
}
