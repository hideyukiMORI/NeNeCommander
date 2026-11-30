using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves the sole gateway and native adapter execute complete directory plans and truthful selective moves.</summary>
[TestClass]
public sealed class WindowsDirectoryBatchTransferTests
{
    /// <summary>Native merge move removes verified selected files and retains skipped descendants and destination-only content.</summary>
    [TestMethod]
    public async Task ResumeAsyncWhenMergeMoveSkipsLeafRetainsOnlyRequiredSourceDirectories()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source/nested");
        _ = root.CreateDirectory("destination/source/nested");
        _ = root.WriteFile("source/copied", "desired");
        _ = root.WriteFile("source/nested/skip", "source retained");
        _ = root.WriteFile("destination/source/nested/skip", "target retained");
        _ = root.WriteFile("destination/source/extra", "destination only");
        FileSystemPath source = PathOf(root.Resolve("source"));
        FileSystemPath destination = PathOf(root.Resolve("destination"));
        using FileOperationGateway gateway = Gateway();
        MoveRequest request = Assert.IsInstanceOfType<MoveRequest>(Assert.IsInstanceOfType<FileOperationRequestAccepted>(MoveRequest.Create([source], destination)).Request);
        FileOperationOutcome first = await gateway.ExecuteAsync(request, IgnoredFileOperationProgress.Create(), CancellationToken.None);
        Assert.IsNotNull(first.Conflicts!.Conflicts[0].Target.MergeEvidence);
        Assert.HasCount(1, first.Conflicts.SourceTrees);
        FileOperationOutcome leaf = await ContinueAsync(gateway, first, TransferConflictDecision.MergeContents);
        Assert.AreEqual(root.Resolve("source/nested/skip"), leaf.Conflicts!.Conflicts[0].Source.Path.CanonicalText);
        Assert.IsEmpty(leaf.Effects);
        FileOperationOutcome moved = await ContinueAsync(gateway, leaf, TransferConflictDecision.Skip);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, moved.Completion);
        Assert.IsFalse(File.Exists(root.Resolve("source/copied")));
        Assert.AreEqual("desired", File.ReadAllText(root.Resolve("destination/source/copied")));
        Assert.AreEqual("source retained", File.ReadAllText(root.Resolve("source/nested/skip")));
        Assert.AreEqual("target retained", File.ReadAllText(root.Resolve("destination/source/nested/skip")));
        Assert.AreEqual("destination only", File.ReadAllText(root.Resolve("destination/source/extra")));
        CollectionAssert.AreEqual(new[] { PathOf(root.Resolve("source/nested/skip")) }, moved.NotTransferred.ToArray());
        Assert.IsTrue(moved.Effects.Any(effect => effect.Kind == FileOperationEffectKind.SourcePartiallyDeleted));
        Assert.IsFalse(moved.Effects.Any(effect => effect.Kind == FileOperationEffectKind.SourceDeleted));
        Assert.IsTrue(moved.ProviderSteps.SelectMany(step => step.Receipt.Children)
            .Any(child => child.Outcome.Receipt.Effects.Contains(ProviderStepEffectKind.SourceEntryRemoved)));
    }

    /// <summary>An exact independently answered overwrite reaches the existing preparation and verification route through native batch preflight.</summary>
    [TestMethod]
    public async Task ResumeAsyncWhenMergeLeafIsOverwrittenPreservesDestinationExtraAndOriginalSource()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source");
        _ = root.CreateDirectory("destination/source");
        _ = root.WriteFile("source/file", "desired");
        _ = root.WriteFile("destination/source/file", "old");
        _ = root.WriteFile("destination/source/extra", "retained");
        using FileOperationGateway gateway = Gateway();
        FileOperationOutcome first = await StartCopyAsync(gateway, root, ["source"]);
        FileOperationOutcome leaf = await ContinueAsync(gateway, first, TransferConflictDecision.MergeContents);
        Assert.IsNotNull(leaf.Conflicts!.Conflicts[0].Target.OverwriteEvidence);
        FileOperationOutcome copied = await ContinueAsync(gateway, leaf, TransferConflictDecision.OverwriteContents);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, copied.Completion);
        Assert.AreEqual("desired", File.ReadAllText(root.Resolve("destination/source/file")));
        Assert.AreEqual("desired", File.ReadAllText(root.Resolve("source/file")));
        Assert.AreEqual("retained", File.ReadAllText(root.Resolve("destination/source/extra")));
        ProviderChildReceipt overwritten = copied.ProviderSteps.SelectMany(step => step.Receipt.Children)
            .Single(child => child.Entry is TransferDirectoryPlanEntry.OverwriteEntry);
        Assert.HasCount(3, overwritten.Outcome.Receipt.Artifacts);
        _ = Assert.IsInstanceOfType<DesiredTargetContentVerified>(overwritten.Outcome.Receipt.Target);
    }

    /// <summary>All selected ordinary names are reserved before the first root's alternate is displayed or executed.</summary>
    [TestMethod]
    public async Task ResumeAsyncWhenLaterRootUsesFirstAlternatePreservesItsOrdinaryName()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source");
        _ = root.CreateDirectory("destination/source");
        _ = root.WriteFile("source/file", "first");
        _ = root.CreateDirectory("source (2)");
        _ = root.WriteFile("source (2)/file", "second");
        _ = root.WriteFile("destination/source/extra", "retained");
        using FileOperationGateway gateway = Gateway();
        FileOperationOutcome first = await StartCopyAsync(gateway, root, ["source", "source (2)"]);
        Assert.HasCount(2, first.Conflicts!.SourceTrees);
        Assert.AreEqual(root.Resolve("destination/source (3)"), first.Conflicts.Conflicts[0].KeepBothCandidate.CanonicalText);
        FileOperationOutcome copied = await ContinueAsync(gateway, first, TransferConflictDecision.KeepBoth);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, copied.Completion);
        Assert.AreEqual("first", File.ReadAllText(root.Resolve("destination/source (3)/file")));
        Assert.AreEqual("second", File.ReadAllText(root.Resolve("destination/source (2)/file")));
        Assert.AreEqual("retained", File.ReadAllText(root.Resolve("destination/source/extra")));
    }

    internal static FileOperationGateway Gateway()
    {
        return new FileOperationGateway(new WindowsLocalFileOperationAdapter(new DeterministicIdentifierSource()));
    }

    internal static Task<FileOperationOutcome> StartCopyAsync(FileOperationGateway gateway, TestOwnedTemporaryRoot root, IReadOnlyList<string> sources)
    {
        FileSystemPath[] paths = [.. sources.Select(path => PathOf(root.Resolve(path)))];
        CopyRequest request = Assert.IsInstanceOfType<CopyRequest>(Assert.IsInstanceOfType<FileOperationRequestAccepted>(CopyRequest.Create(paths, PathOf(root.Resolve("destination")))).Request);
        return gateway.ExecuteAsync(request, IgnoredFileOperationProgress.Create(), CancellationToken.None);
    }

    internal static Task<FileOperationOutcome> ContinueAsync(FileOperationGateway gateway, FileOperationOutcome paused, TransferConflictDecision decision)
    {
        return gateway.ResumeAsync(Assert.IsInstanceOfType<TransferContinuation>(paused.Continuation),
            TransferConflictResponse.Create(decision, TransferConflictScope.Current), IgnoredFileOperationProgress.Create(), CancellationToken.None);
    }

    internal static FileSystemPath PathOf(string path)
    {
        return WindowsLocalOperationTestContext.ParsePath(path);
    }
}
