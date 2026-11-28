using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves native planned verification preserves skipped sources, destination extras and confirmed alternate mappings.</summary>
[TestClass]
public sealed class WindowsDirectoryVerificationTests
{
    /// <summary>Complete selected native files and alternate directories produce one qualified immutable receipt.</summary>
    [TestMethod]
    public async Task VerifyWhenMixedPlanWasCopiedRetainsExactSelectedAndPreservedMembers()
    {
        using WindowsDirectoryPlanningFixture fixture = Mixed();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, Decide);
        Populate(source);
        WindowsWslFileSystem fileSystem = new();
        CopyVerified verified = Assert.IsInstanceOfType<CopyVerified>(fileSystem.VerifyCopy(source, fixture.Target));
        VerifiedCopyEntry.VerifiedDirectory root = Assert.IsInstanceOfType<VerifiedCopyEntry.VerifiedDirectory>(verified.Receipt.Root);
        Assert.HasCount(3, root.Children);
        Assert.HasCount(2, root.Coverage.PreservedTargets);
        Assert.AreSame(((TransferDirectoryWork.ResolvedDirectory)source.DirectoryWork!).Plan,
            Assert.IsInstanceOfType<VerifiedDirectoryCoverage.PlannedDirectory>(root.Coverage).Plan);
        Assert.AreEqual("skip source", File.ReadAllText(fixture.Root.Resolve("source/nested/skip")));
        Assert.AreEqual("skip target", File.ReadAllText(fixture.Root.Resolve("destination/source/nested/skip")));
        Assert.AreEqual("extra", File.ReadAllText(fixture.Root.Resolve("destination/source/extra")));
    }

    /// <summary>Undisclosed members, missing copied bytes or changed retained entries invalidate the entire root.</summary>
    [TestMethod]
    [DataRow("extra")]
    [DataRow("missing")]
    [DataRow("retained-source")]
    [DataRow("retained-target")]
    [DataRow("mapped-content")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public async Task VerifyWhenMembershipOrRetainedIdentityChangesRefusesReceipt(string defect)
    {
        using WindowsDirectoryPlanningFixture fixture = Mixed();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, Decide);
        Populate(source);
        string relative = defect switch
        {
            "extra" => "destination/source/undisclosed",
            "retained-source" => "source/nested/skip",
            "retained-target" => "destination/source/extra",
            _ => "destination/source/copied",
        };
        if (defect == "missing")
        {
            File.Delete(fixture.Root.Resolve(relative));
        }
        else
        {
            _ = fixture.Root.WriteFile(relative, "changed content and length");
        }
        CopyVerificationOutcome outcome = new WindowsWslFileSystem().VerifyCopy(source, fixture.Target);
        Assert.IsNotNull(outcome.Failure);
        Assert.IsTrue(File.Exists(fixture.Root.Resolve("source/copied")));
        Assert.IsTrue(Directory.Exists(fixture.Root.Resolve("source/nested")));
    }

    /// <summary>Cancelled planned verification returns no deletion receipt and leaves both trees untouched.</summary>
    [TestMethod]
    public async Task VerifyWhenCancelledProducesNoVerifiedReceipt()
    {
        using WindowsDirectoryPlanningFixture fixture = Mixed();
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, Decide);
        Populate(source);
        CopyVerificationOutcome outcome = new WindowsWslFileSystem().VerifyCopy(source, fixture.Target, new CancellationToken(canceled: true));
        Assert.IsNotNull(outcome.Failure);
        Assert.IsTrue(File.Exists(fixture.Root.Resolve("source/copied")));
    }

    internal static WindowsDirectoryPlanningFixture Mixed()
    {
        return WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/copied", "copied");
            _ = root.CreateDirectory("source/nested");
            _ = root.WriteFile("source/nested/skip", "skip source");
            _ = root.CreateDirectory("source/new");
            _ = root.CreateDirectory("destination/source/nested");
            _ = root.WriteFile("destination/source/nested/skip", "skip target");
            _ = root.WriteFile("destination/source/new", "existing file");
            _ = root.WriteFile("destination/source/extra", "extra");
        }, "destination/source");
    }

    internal static TransferConflictDecision Decide(TransferConflict conflict)
    {
        return conflict.Source.Path.CanonicalText.EndsWith("new", StringComparison.Ordinal)
            ? TransferConflictDecision.KeepBoth : TransferConflictDecision.Skip;
    }

    internal static void Populate(FileEntrySnapshot source)
    {
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(source.DirectoryWork).Plan;
        foreach (TransferDirectoryPlanEntry entry in plan.Entries)
        {
            if (entry is TransferDirectoryPlanEntry.NewEntry)
            {
                if (entry.Source.Kind == DirectoryEntryKind.Directory)
                {
                    _ = Directory.CreateDirectory(entry.Target.CanonicalText);
                }
                else
                {
                    File.Copy(entry.Source.Entry.Path.CanonicalText, entry.Target.CanonicalText, overwrite: false);
                }
            }
        }
    }
}
