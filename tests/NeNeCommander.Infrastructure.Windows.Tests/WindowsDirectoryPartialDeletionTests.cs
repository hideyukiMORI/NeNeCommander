using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Injects late changes immediately after an owned selected removal and checks exact retained partial evidence.</summary>
[TestClass]
public sealed class WindowsDirectoryPartialDeletionTests
{
    /// <summary>A remap, cancellation or changed source/target cannot refresh authority for remaining original sources.</summary>
    [TestMethod]
    [DataRow("remap")]
    [DataRow("cancel")]
    [DataRow("new-source")]
    [DataRow("retained-target")]
    [DataRow("source-rewrite")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task DeleteVerifiedSourceWhenLateChangeOccursPreservesOneConfirmedRemovalAndStops(string change)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryVerificationTests.Mixed();
        VerifiedCopyReceipt receipt = await WindowsDirectoryDeletionTests.ReceiptAsync(fixture, WindowsDirectoryVerificationTests.Decide);
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(receipt.Source.DirectoryWork).Plan;
        TransferDirectoryPlanEntry first = plan.Entries.Reverse().First(entry => !plan.RetainsSource(entry));
        using CancellationTokenSource cancellation = new();
        bool changed = false;
        WindowsDriveBoundary drives = new(_ =>
        {
            if (!changed && !File.Exists(first.Source.Entry.Path.CanonicalText) && !Directory.Exists(first.Source.Entry.Path.CanonicalText))
            {
                changed = true;
                ApplyChange(fixture, cancellation, change);
            }
            return changed && change == "remap" ? DriveType.Network : DriveType.Fixed;
        });
        ProviderStepOutcome outcome = new WindowsWslFileSystem(drives).DeleteVerifiedSource(receipt.Source, receipt, cancellation.Token);
        Assert.IsTrue(changed);
        Assert.AreNotSame(ProviderStepCompletion.Succeeded, outcome.Completion);
        Assert.HasCount(1, outcome.Receipt.Children);
        Assert.AreSame(first, outcome.Receipt.Children[0].Entry);
        Assert.AreSame(ProviderStepEffectKind.SourceEntryRemoved, outcome.Receipt.Children[0].Outcome.Receipt.Effects[0]);
        Assert.AreSame(ProviderStepEffectKind.SourcePartiallyDeleted, outcome.Receipt.Effects[0]);
        Assert.IsTrue(File.Exists(fixture.Root.Resolve("source/copied")));
        Assert.IsTrue(File.Exists(fixture.Root.Resolve("source/nested/skip")));
        Assert.AreEqual("copied", File.ReadAllText(fixture.Root.Resolve("destination/source/copied")));
    }

    private static void ApplyChange(WindowsDirectoryPlanningFixture fixture, CancellationTokenSource cancellation, string change)
    {
        if (change == "cancel")
        {
            cancellation.Cancel();
        }
        else if (change != "remap")
        {
            string path = change switch
            {
                "new-source" => "source/late",
                "retained-target" => "destination/source/extra",
                _ => "source/copied",
            };
            _ = fixture.Root.WriteFile(path, "late unverified change");
        }
    }
}
