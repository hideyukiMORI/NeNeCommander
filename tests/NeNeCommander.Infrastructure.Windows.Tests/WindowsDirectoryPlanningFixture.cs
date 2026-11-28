using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Owns actual source/target trees and original native evidence for the directory preflight planner.</summary>
internal sealed class WindowsDirectoryPlanningFixture : IDisposable
{
    private WindowsDirectoryPlanningFixture(TestOwnedTemporaryRoot root, FileEntrySnapshot source,
        TransferSourceTree tree, TransferConflict conflict)
    {
        Root = root;
        Source = source;
        Tree = tree;
        Conflict = conflict;
    }

    internal TestOwnedTemporaryRoot Root { get; }
    internal FileEntrySnapshot Source { get; }
    internal TransferSourceTree Tree { get; }
    internal TransferConflict Conflict { get; }
    internal WindowsLocalPath Target => (WindowsLocalPath)Conflict.ExistingTarget;

    internal static WindowsDirectoryPlanningFixture Create(Action<TestOwnedTemporaryRoot> arrange, string targetPath = "target")
    {
        TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        try
        {
            string sourcePath = root.CreateDirectory("source");
            WindowsLocalPath target = PathOf(root.CreateDirectory(targetPath));
            arrange(root);
            FileEntrySnapshot source = WindowsLocalOperationTestContext.LocalSnapshot(sourcePath);
            WindowsTransferTreeObservation observer = new(new WindowsDriveBoundary());
            TransferSourceTree tree = observer.CaptureSource(source, CancellationToken.None);
            TransferDirectoryMergeEvidence evidence = observer.CaptureMerge(tree, target, CancellationToken.None);
            TransferConflict conflict = TransferConflict.Create(source, TransferConflictTarget.Create(target,
                TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Folder), evidence), Assert.IsInstanceOfType<PathParseSuccess>(target.Parent!.Child("alternate")).Path);
            return new WindowsDirectoryPlanningFixture(root, source, tree, conflict);
        }
        catch
        {
            root.Dispose();
            throw;
        }
    }

    internal TransferResolution DecideRoot(TransferConflictDecision decision)
    {
        return TransferResolution.None.Add(Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([Conflict])), decision, TransferConflictScope.Current);
    }

    internal TransferPreflightOutcome Inspect(TransferResolution resolution)
    {
        WindowsTransferDirectoryPlanning planner = new(Tree, resolution, new WindowsDriveBoundary());
        WindowsLocalPath target = resolution.Find(Source.Path)?.Decision == TransferConflictDecision.KeepBoth
            ? (WindowsLocalPath)Conflict.KeepBothCandidate : Target;
        return planner.Plan(Source, target, CancellationToken.None);
    }

    internal static WindowsLocalPath PathOf(string text)
    {
        return Assert.IsInstanceOfType<WindowsLocalPath>(WindowsLocalOperationTestContext.ParsePath(text));
    }

    public void Dispose()
    {
        Root.Dispose();
    }
}
