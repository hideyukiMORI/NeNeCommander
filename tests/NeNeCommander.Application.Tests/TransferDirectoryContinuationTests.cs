using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves descendant questions stay inside the original gateway continuation and frozen source tree.</summary>
[TestClass]
public sealed class TransferDirectoryContinuationTests
{
    /// <summary>A merge decision can disclose child conflicts without rereading or replacing the original tree.</summary>
    [TestMethod]
    public async Task ResumeAsyncWhenMergeRevealsDescendantConflictsRetainsOriginalTreeAndNoEffects()
    {
        using DirectoryContinuationTestContext fixture = new();
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([fixture.Model.NestedConflict, fixture.Model.NewConflict]));
        FileOperationOutcome root = await fixture.StartAsync();

        FileOperationOutcome children = await fixture.ContinueAsync(root, TransferConflictDecision.MergeContents);

        _ = Assert.IsInstanceOfType<TransferContinuation>(children.Continuation);
        Assert.AreSame(fixture.Model.NestedConflict, children.Conflicts?.Conflicts[0]);
        Assert.AreSame(fixture.Model.NewConflict, children.Conflicts?.Conflicts[1]);
        Assert.IsEmpty(children.Effects);
        Assert.IsEmpty(children.ProviderSteps);
        Assert.IsEmpty(children.NotTransferred);
        TransferDirectoryWork.ObservedDirectory work = Assert.IsInstanceOfType<TransferDirectoryWork.ObservedDirectory>(fixture.Attempts[1][0].DirectoryWork);
        Assert.AreSame(fixture.Model.Evidence.Source, work.Source);
        Assert.AreSame(fixture.Attempts[1][0].ConflictChoice, work.Resolution.Find(fixture.Model.RootConflict.Source.Path));
        Assert.HasCount(1, fixture.Port.Calls.Where(call => call.StartsWith("Inspect:", System.StringComparison.Ordinal)).ToArray());
        Assert.IsFalse(fixture.Port.Calls.Any(call => call.StartsWith("Copy:", System.StringComparison.Ordinal)));
    }

    /// <summary>Each later answer preserves earlier exact decisions and the originally captured tree.</summary>
    [TestMethod]
    public async Task ResumeAsyncWhenDescendantsNeedMultipleAnswersRetainsAllOriginalDecisionOwners()
    {
        using DirectoryContinuationTestContext fixture = new();
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([fixture.Model.NestedConflict, fixture.Model.NewConflict]));
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([fixture.Model.NewConflict]));
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Rejected(FileOperationFailureKind.IdentityChanged));
        FileOperationOutcome root = await fixture.StartAsync();
        FileOperationOutcome first = await fixture.ContinueAsync(root, TransferConflictDecision.MergeContents);
        FileOperationOutcome second = await fixture.ContinueAsync(first, TransferConflictDecision.Skip);

        FileOperationOutcome stopped = await fixture.ContinueAsync(second, TransferConflictDecision.KeepBoth);

        TransferDirectoryWork.ObservedDirectory original = Assert.IsInstanceOfType<TransferDirectoryWork.ObservedDirectory>(fixture.Attempts[1][0].DirectoryWork);
        TransferDirectoryWork.ObservedDirectory final = Assert.IsInstanceOfType<TransferDirectoryWork.ObservedDirectory>(fixture.Attempts[3][0].DirectoryWork);
        Assert.AreSame(original.Source, final.Source);
        Assert.AreSame(original.Resolution.Choices[0], final.Resolution.Choices[0]);
        Assert.AreSame(fixture.Model.NestedConflict.Target, final.Resolution.Find(fixture.Model.NestedConflict.Source.Path)?.Target);
        Assert.AreSame(TransferConflictDecision.Skip, final.Resolution.Find(fixture.Model.NestedConflict.Source.Path)?.Decision);
        Assert.AreSame(fixture.Model.NewConflict.Target, final.Resolution.Find(fixture.Model.NewConflict.Source.Path)?.Target);
        Assert.AreSame(TransferConflictDecision.KeepBoth, final.Resolution.Find(fixture.Model.NewConflict.Source.Path)?.Decision);
        Assert.AreSame(FileOperationFailureKind.IdentityChanged, stopped.Failure);
        Assert.IsEmpty(stopped.Effects);
        Assert.IsEmpty(stopped.ProviderSteps);
        Assert.HasCount(1, fixture.Port.Calls.Where(call => call.StartsWith("Inspect:", System.StringComparison.Ordinal)).ToArray());
    }
}
