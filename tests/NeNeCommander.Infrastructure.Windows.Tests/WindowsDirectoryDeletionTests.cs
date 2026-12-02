using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves the existing deletion engine removes only verified selected children and preserves precise partial outcomes.</summary>
[TestClass]
public sealed class WindowsDirectoryDeletionTests
{
    /// <summary>Skipped children and required original directories remain while selected files and empty directories are removed.</summary>
    [TestMethod]
    public async Task DeleteVerifiedSourceWhenPlanIsSelectivePreservesSkippedAncestorsAndDestinationOnlyEntries()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryVerificationTests.Mixed();
        VerifiedCopyReceipt receipt = await ReceiptAsync(fixture, WindowsDirectoryVerificationTests.Decide);
        ProviderStepOutcome outcome = new WindowsWslFileSystem().DeleteVerifiedSource(receipt.Source, receipt);
        Assert.AreSame(ProviderStepCompletion.Succeeded, outcome.Completion);
        Assert.HasCount(2, outcome.Receipt.Children);
        Assert.AreSame(ProviderStepEffectKind.SourcePartiallyDeleted, outcome.Receipt.Effects[0]);
        Assert.IsFalse(File.Exists(fixture.Root.Resolve("source/copied")));
        Assert.IsFalse(Directory.Exists(fixture.Root.Resolve("source/new")));
        Assert.AreEqual("skip source", File.ReadAllText(fixture.Root.Resolve("source/nested/skip")));
        Assert.AreEqual("skip target", File.ReadAllText(fixture.Root.Resolve("destination/source/nested/skip")));
        Assert.AreEqual("extra", File.ReadAllText(fixture.Root.Resolve("destination/source/extra")));
        Assert.AreEqual("copied", File.ReadAllText(fixture.Root.Resolve("destination/source/copied")));
        Assert.IsTrue(Directory.Exists(fixture.Root.Resolve("source")));
        Assert.IsTrue(outcome.Receipt.Children.All(child => child.Outcome.Receipt.Effects.Single() == ProviderStepEffectKind.SourceEntryRemoved));
    }

    /// <summary>When every source is selected, the same engine removes the now-empty root without touching target-only children.</summary>
    [TestMethod]
    public async Task DeleteVerifiedSourceWhenAllChildrenWereVerifiedRemovesOnlyOriginalSourceTree()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.CreateDirectory("source/nested");
            _ = root.WriteFile("source/nested/file", "copied");
            _ = root.CreateDirectory("destination/source/nested");
            _ = root.WriteFile("destination/source/nested/extra", "kept");
        }, "destination/source");
        VerifiedCopyReceipt receipt = await ReceiptAsync(fixture, _ => throw new AssertFailedException("No file conflict was expected."));
        ProviderStepOutcome outcome = new WindowsWslFileSystem().DeleteVerifiedSource(receipt.Source, receipt);
        Assert.AreSame(ProviderStepCompletion.Succeeded, outcome.Completion);
        Assert.HasCount(3, outcome.Receipt.Children);
        Assert.IsEmpty(outcome.Receipt.Effects);
        Assert.IsFalse(Directory.Exists(fixture.Root.Resolve("source")));
        Assert.AreEqual("kept", File.ReadAllText(fixture.Root.Resolve("destination/source/nested/extra")));
        Assert.AreEqual("copied", File.ReadAllText(fixture.Root.Resolve("destination/source/nested/file")));
        Assert.AreEqual(receipt.Source.Path, outcome.Receipt.Children[^1].Source);
    }

    /// <summary>All-skipped moves have no source deletion and no fabricated effect.</summary>
    [TestMethod]
    public async Task DeleteVerifiedSourceWhenAllChildrenWereSkippedReturnsZeroRemovalEvidence()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/skip", "source");
            _ = root.WriteFile("destination/source/skip", "target");
        }, "destination/source");
        VerifiedCopyReceipt receipt = await ReceiptAsync(fixture, _ => TransferConflictDecision.Skip);
        ProviderStepOutcome outcome = new WindowsWslFileSystem().DeleteVerifiedSource(receipt.Source, receipt);
        Assert.AreSame(ProviderStepCompletion.Succeeded, outcome.Completion);
        Assert.IsEmpty(outcome.Receipt.Effects);
        Assert.IsEmpty(outcome.Receipt.Children);
        Assert.AreEqual("source", File.ReadAllText(fixture.Root.Resolve("source/skip")));
        Assert.AreEqual("target", File.ReadAllText(fixture.Root.Resolve("destination/source/skip")));
    }

    /// <summary>Changes after final verification invalidate fixed evidence before the first selected removal.</summary>
    [TestMethod]
    [DataRow("retained-source")]
    [DataRow("retained-target")]
    [DataRow("new-source")]
    [DataRow("new-target")]
    [DataRow("copied-target")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public async Task DeleteVerifiedSourceWhenFinalEvidenceChangesRefusesEveryRemoval(string change)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryVerificationTests.Mixed();
        VerifiedCopyReceipt receipt = await ReceiptAsync(fixture, WindowsDirectoryVerificationTests.Decide);
        string path = change switch
        {
            "retained-source" => "source/nested/skip",
            "retained-target" => "destination/source/extra",
            "new-source" => "source/late",
            "new-target" => "destination/source/late",
            _ => "destination/source/copied",
        };
        _ = fixture.Root.WriteFile(path, "late change");
        ProviderStepOutcome outcome = new WindowsWslFileSystem().DeleteVerifiedSource(receipt.Source, receipt);
        Assert.IsNotNull(outcome.Failure);
        Assert.IsEmpty(outcome.Receipt.Children);
        Assert.IsEmpty(outcome.Receipt.Effects);
        Assert.IsTrue(File.Exists(fixture.Root.Resolve("source/copied")));
        Assert.IsTrue(Directory.Exists(fixture.Root.Resolve("source/new")));
    }

    /// <summary>Cancellation at deletion admission reports no removals and retains both trees.</summary>
    [TestMethod]
    public async Task DeleteVerifiedSourceWhenAlreadyCancelledRetainsAllSources()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryVerificationTests.Mixed();
        VerifiedCopyReceipt receipt = await ReceiptAsync(fixture, WindowsDirectoryVerificationTests.Decide);
        ProviderStepOutcome outcome = new WindowsWslFileSystem().DeleteVerifiedSource(receipt.Source, receipt, new CancellationToken(canceled: true));
        Assert.AreSame(ProviderStepCompletion.Cancelled, outcome.Completion);
        Assert.IsEmpty(outcome.Receipt.Children);
        Assert.IsEmpty(outcome.Receipt.Effects);
        Assert.IsTrue(File.Exists(fixture.Root.Resolve("source/copied")));
    }

    internal static async Task<VerifiedCopyReceipt> ReceiptAsync(WindowsDirectoryPlanningFixture fixture,
        Func<TransferConflict, TransferConflictDecision> decide)
    {
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, decide);
        WindowsDirectoryVerificationTests.Populate(source);
        return Assert.IsInstanceOfType<CopyVerified>(new WindowsWslFileSystem().VerifyCopy(source, fixture.Target)).Receipt;
    }
}
