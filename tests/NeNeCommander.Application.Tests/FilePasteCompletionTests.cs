using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Checks whole-offer facts without acquiring or notifying any clipboard.</summary>
[TestClass]
public sealed class FilePasteCompletionTests
{
    private static readonly FileSystemPath First = GatewayTestContext.ParsePath(@"C:\one");
    private static readonly FileSystemPath Second = GatewayTestContext.ParsePath(@"C:\two");
    private static readonly FileSystemPath Destination = GatewayTestContext.ParsePath(@"D:\target");

    /// <summary>Selected children can be the only effects of a merged copy.</summary>
    [TestMethod]
    public void CopyWhenMergeHasNoRootEffectsAcceptsEmptyAndChildOnlySuccess()
    {
        FileOperationRequest request = Assert.IsInstanceOfType<FileOperationRequestAccepted>(CopyRequest.Create([First], Destination)).Request;
        Assert.IsTrue(FilePasteCompletion.IsComplete(request, Success()));
        Assert.IsTrue(FilePasteCompletion.IsComplete(request, Success(Child())));
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, Success(Deleted(First))));
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, FileOperationOutcome.Succeeded(FileOperationEffectSummary.Create([], [Child().Source], []))));
    }

    /// <summary>Terminal effects can arrive in a different order and spelling.</summary>
    [TestMethod]
    public void MoveWhenEveryRootIsAccountedForAcceptsMixedRoutes()
    {
        FileOperationEffect atomic = FileOperationEffect.Create(GatewayTestContext.ParsePath(@"C:\TWO"), FileOperationEffectKind.AtomicallyMoved);
        Assert.IsTrue(FilePasteCompletion.IsComplete(Move(), Success(atomic, Child(), FileOperationEffect.Create(First, FileOperationEffectKind.Verified), Deleted(First))));
    }

    /// <summary>Linux path components retain their case-sensitive identity.</summary>
    [TestMethod]
    public void MoveWhenLinuxCaseDiffersRefusesCompletion()
    {
        FileSystemPath original = GatewayTestContext.ParsePath(@"\\wsl.localhost\Ubuntu\home\Folder");
        FileSystemPath other = GatewayTestContext.ParsePath(@"\\wsl.localhost\Ubuntu\home\folder");
        FileOperationRequest request = Assert.IsInstanceOfType<FileOperationRequestAccepted>(MoveRequest.Create([original], Destination)).Request;
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, Success(Deleted(other))));
        Assert.IsTrue(FilePasteCompletion.IsComplete(request, Success(Deleted(original))));
    }

    /// <summary>Counts and child work cannot stand in for an exact source set.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public void MoveWhenTerminalSetDiffersRefusesCompletion()
    {
        FileOperationRequest request = Move();
        FileOperationEffect first = Deleted(First);
        FileOperationEffect second = Deleted(Second);
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, Success(first, Child())));
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, Success(first, first, second)));
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, Success(first, Deleted(Destination))));
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, Success(first, second, FileOperationEffect.Create(First, FileOperationEffectKind.SourcePartiallyDeleted))));
    }

    /// <summary>Even complete root effects cannot override non-success or skipped descendants.</summary>
    [TestMethod]
    public void MoveWhenSkippedCancelledOrFailedPreservesIncompleteStatus()
    {
        FileOperationRequest request = Move();
        FileOperationEffectSummary summary = FileOperationEffectSummary.Create([Deleted(First), Deleted(Second)], [], []);
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, Skipped()));
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, FileOperationOutcome.Cancelled(summary)));
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, FileOperationOutcome.Failed(summary, FileOperationFailureKind.Conflict)));
    }

    private static FileOperationRequest Move()
    {
        return Assert.IsInstanceOfType<FileOperationRequestAccepted>(MoveRequest.Create([First, Second], Destination)).Request;
    }

    private static FileOperationEffect Child()
    {
        return FileOperationEffect.Create(GatewayTestContext.ParsePath(@"C:\one\child"), FileOperationEffectKind.Copied);
    }

    private static FileOperationEffect Deleted(FileSystemPath source)
    {
        return FileOperationEffect.Create(source, FileOperationEffectKind.SourceDeleted);
    }

    private static FileOperationOutcome Success(params FileOperationEffect[] effects)
    {
        return FileOperationOutcome.Succeeded(FileOperationEffectSummary.Create(effects, [], []));
    }

    private static FileOperationOutcome Skipped()
    {
        return FileOperationOutcome.Succeeded(FileOperationEffectSummary.Create([Deleted(First), Deleted(Second)], [Child().Source], []));
    }
}
