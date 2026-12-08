using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves selective removal cannot claim skipped sources, retained parents or a fabricated complete-root deletion.</summary>
[TestClass]
public sealed class ProviderDirectoryRemovalValidationTests
{
    /// <summary>Only skipped nodes and their necessary original ancestors remain at the source.</summary>
    [TestMethod]
    public void RetainsSourceWhenDescendantIsSkippedKeepsOnlyItsAncestors()
    {
        VerifiedDirectoryTestContext fixture = new();
        Assert.IsTrue(fixture.Plan.RetainsSource(fixture.Plan.Root));
        Assert.IsTrue(fixture.Plan.RetainsSource(fixture.Original.Nodes[1]));
        Assert.IsTrue(fixture.Plan.RetainsSource(fixture.Original.Nodes[4]));
        Assert.IsFalse(fixture.Plan.RetainsSource(fixture.Original.Nodes[2]));
        Assert.IsFalse(fixture.Plan.RetainsSource(fixture.Original.Nodes[3]));
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => fixture.Plan.RetainsSource(null!));
        _ = Assert.ThrowsExactly<ArgumentException>(() => fixture.Plan.RetainsSource(new VerifiedDirectoryTestContext().Plan.Root));
    }

    /// <summary>Every selected source removal is required in bottom-up plan order, while all-skipped work has zero effects.</summary>
    [TestMethod]
    public void MatchesWhenRemovalIsCompleteOrAllSkippedAcceptsExactEffects()
    {
        TransferDirectoryPlan complete = ProviderDirectoryReceiptTestContext.Overwrites();
        ProviderStepReceipt removed = ProviderDirectoryReceiptTestContext.Removed(complete);
        Assert.HasCount(3, removed.Children);
        Assert.AreSame(complete.Root, removed.Children[^1].Entry);
        Assert.IsTrue(ProviderDirectoryRemovalValidation.Matches(ProviderDirectoryReceiptTestContext.Source(complete), removed));
        TransferDirectoryPlan skipped = ProviderDirectoryReceiptTestContext.AllSkipped();
        ProviderStepReceipt none = ProviderDirectoryReceiptTestContext.Removed(skipped);
        Assert.IsEmpty(none.Children);
        Assert.IsFalse(none.HasReportedEffects);
        Assert.IsTrue(ProviderDirectoryRemovalValidation.Matches(ProviderDirectoryReceiptTestContext.Source(skipped), none));
    }

    /// <summary>Successful selective deletion leaves the root unreported as deleted and exposes the original skipped path.</summary>
    [TestMethod]
    public async Task MoveAsyncWhenOnlySelectedChildrenAreRemovedKeepsRootAndReportsSkippedPath()
    {
        DirectoryTransferExecutionTestContext context = new();
        ProviderStepReceipt receipt = ProviderDirectoryReceiptTestContext.Removed(context.Fixture.Plan);
        FileOperationOutcome outcome = await context.MoveAsync(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, receipt));
        Assert.AreSame(FileOperationCompletionKind.Succeeded, outcome.Completion);
        Assert.IsNull(outcome.Failure);
        Assert.HasCount(2, receipt.Children);
        Assert.HasCount(2, outcome.Effects.Where(effect => effect.Kind == FileOperationEffectKind.Copied));
        Assert.HasCount(2, outcome.Effects.Where(effect => effect.Kind == FileOperationEffectKind.Verified));
        Assert.IsFalse(outcome.Effects.Any(effect => effect.Source == context.Fixture.Original.Nodes[4].Source.Entry.Path));
        Assert.HasCount(1, outcome.NotTransferred);
        Assert.AreSame(context.Fixture.Original.Nodes[4].Source.Entry.Path, outcome.NotTransferred[0]);
        Assert.IsTrue(outcome.Effects.Any(effect => effect.Kind == FileOperationEffectKind.SourcePartiallyDeleted));
        Assert.IsFalse(outcome.Effects.Any(effect => effect.Kind == FileOperationEffectKind.SourceDeleted));
        Assert.AreSame(receipt, outcome.ProviderSteps[^1].Receipt);
    }

    /// <summary>A provider cannot replace the complete selected removal proof with an empty, reordered or foreign inventory.</summary>
    [TestMethod]
    [DataRow("empty")]
    [DataRow("reverse")]
    [DataRow("foreign")]
    [DataRow("retained-parent")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public async Task MoveAsyncWhenRemovalClaimsAreInvalidRetainsFactsWithoutRootDeleted(string defect)
    {
        DirectoryTransferExecutionTestContext context = new();
        ProviderStepReceipt original = ProviderDirectoryReceiptTestContext.Removed(context.Fixture.Plan);
        ProviderStepReceipt invalid = defect switch
        {
            "empty" => ProviderStepReceipt.Empty,
            "reverse" => ProviderStepReceipt.Create(original.Effects, null, [], original.Children.Reverse().ToList()),
            "foreign" => ProviderDirectoryReceiptTestContext.Removed(new VerifiedDirectoryTestContext().Plan),
            _ => ProviderStepReceipt.Create(original.Effects, null, [], [.. original.Children,
                ProviderChildReceipt.Create(context.Fixture.Plan.Root, ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded,
                    ProviderStepReceipt.Create([ProviderStepEffectKind.SourceEntryRemoved], null, [])))]),
        };
        FileOperationOutcome outcome = await context.MoveAsync(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, invalid));
        Assert.AreSame(FileOperationFailureKind.Verification, outcome.Failure);
        Assert.AreSame(invalid, outcome.ProviderSteps[^1].Receipt);
        Assert.IsFalse(outcome.Effects.Any(effect => effect.Kind == FileOperationEffectKind.SourceDeleted));
    }

    /// <summary>A late failure or cancellation retains precisely the confirmed child removal.</summary>
    [TestMethod]
    [DataRow("failure")]
    [DataRow("cancelled")]
    public async Task MoveAsyncWhenRemovalStopsKeepsConfirmedPartialChildEvidence(string stop)
    {
        DirectoryTransferExecutionTestContext context = new();
        ProviderStepReceipt original = ProviderDirectoryReceiptTestContext.Removed(context.Fixture.Plan);
        ProviderStepReceipt partial = ProviderStepReceipt.Create([ProviderStepEffectKind.SourcePartiallyDeleted], null, [], [original.Children[0]]);
        ProviderStepCompletion completion = stop == "failure" ? ProviderStepCompletion.Failed(FileOperationFailureKind.Delete) : ProviderStepCompletion.Cancelled;
        FileOperationOutcome outcome = await context.MoveAsync(ProviderStepOutcome.Create(completion, partial));
        Assert.AreSame(partial, outcome.ProviderSteps[^1].Receipt);
        Assert.IsFalse(outcome.Effects.Any(effect => effect.Kind == FileOperationEffectKind.SourceDeleted));
        Assert.IsTrue(outcome.Effects.Any(effect => effect.Kind == FileOperationEffectKind.SourcePartiallyDeleted));
    }
}
