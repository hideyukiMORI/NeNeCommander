using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves changed undecided targets are redisclosed without refreshing approved source or container authority.</summary>
[TestClass]
public sealed class WindowsDirectoryTargetContinuationTests
{
    /// <summary>Each final choice uses the freshly disclosed target through native copy and full planned verification.</summary>
    [TestMethod]
    [DataRow("Overwrite")]
    [DataRow("KeepBoth")]
    [DataRow("Skip")]
    public async Task CopyAsyncWhenUndecidedFileChangedUsesFreshExactChoice(string answer)
    {
        using WindowsDirectoryPlanningFixture fixture = OneFile();
        TransferDirectoryEntry original = fixture.Conflict.Target.MergeEvidence!.Root.Target.Children[0];
        _ = fixture.Root.WriteFile("destination/source/file", "freshly disclosed original");
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, conflict =>
        {
            Assert.AreNotEqual(original.Entry.Identity, conflict.Target.ObservedTarget!.Entry.Identity);
            return Decision(answer);
        });
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(source.DirectoryWork).Plan;
        ProviderStepOutcome copied = await WindowsDirectoryCopyTests.Steps().CopyAsync(source, fixture.Target.Parent!, CancellationToken.None);
        Assert.AreEqual(ProviderStepCompletion.Succeeded, copied.Completion);
        _ = Assert.IsInstanceOfType<CopyVerified>(new WindowsWslFileSystem().VerifyCopy(source, fixture.Target));
        Assert.AreSame(fixture.Tree, plan.Source);
        Assert.AreSame(fixture.Conflict.Target.MergeEvidence, plan.Evidence);
        Assert.AreEqual(answer == "Overwrite" ? "desired" : "freshly disclosed original", File.ReadAllText(fixture.Root.Resolve("destination/source/file")));
        Assert.AreEqual("desired", File.ReadAllText(fixture.Root.Resolve("source/file")));
        if (answer == "KeepBoth")
        {
            Assert.AreEqual("desired", File.ReadAllText(plan.Entries[1].Target.CanonicalText));
        }
        else
        {
            Assert.HasCount(1, Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
        }
    }

    /// <summary>Changed approved overwrite and skip targets refuse the complete attempt instead of issuing replacement consent.</summary>
    [TestMethod]
    [DataRow("Overwrite")]
    [DataRow("Skip")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void PlanWhenApprovedLeafChangedRefusesNewBaseline(string answer)
    {
        using WindowsDirectoryPlanningFixture fixture = OneFile();
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(resolution));
        resolution = resolution.Add(conflicts, Decision(answer), TransferConflictScope.Current);
        _ = fixture.Root.WriteFile("destination/source/file", "changed after approval");
        _ = Assert.Throws<IOException>(() => fixture.Inspect(resolution));
        Assert.AreEqual("desired", File.ReadAllText(fixture.Root.Resolve("source/file")));
        Assert.AreEqual("changed after approval", File.ReadAllText(fixture.Root.Resolve("destination/source/file")));
    }

    /// <summary>A changed target after KeepBoth requires a new displayed target decision even while its alternate remains absent.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void PlanWhenKeepBothTargetChangesRedisclosesBeforeResolvedPlan()
    {
        using WindowsDirectoryPlanningFixture fixture = OneFile();
        TransferResolution resolution = fixture.DecideRoot(TransferConflictDecision.MergeContents);
        ConflictSet first = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(resolution));
        resolution = resolution.Add(first, TransferConflictDecision.KeepBoth, TransferConflictScope.Current);
        _ = fixture.Root.WriteFile("destination/source/file", "changed original");
        ConflictSet second = Assert.IsInstanceOfType<ConflictSet>(fixture.Inspect(resolution));
        Assert.HasCount(1, second.Conflicts);
        Assert.AreNotEqual(first.Conflicts[0].Target.ObservedTarget, second.Conflicts[0].Target.ObservedTarget);
        Assert.AreEqual(first.Conflicts[0].KeepBothCandidate, second.Conflicts[0].KeepBothCandidate);
        resolution = resolution.Add(second, TransferConflictDecision.KeepBoth, TransferConflictScope.Current);
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferPreflightSucceeded>(fixture.Inspect(resolution)).Plan[0].DirectoryPlan!;
        TransferDirectoryPlanEntry.MergedEntry root = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.MergedEntry>(plan.Root);
        Assert.AreSame(second.Conflicts[0].Target.ObservedTarget, plan.TargetDirectory(root).Children.Single());
        Assert.IsFalse(File.Exists(plan.Entries[1].Target.CanonicalText));
    }

    /// <summary>Destination-only children remain fixed because no independently disclosed conflict can authorize their replacement.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void PlanWhenRetainedDestinationOnlyChildChangedRefusesIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/file", "desired");
            _ = root.WriteFile("target/extra", "preserved");
        });
        _ = fixture.Root.WriteFile("target/extra", "changed retained content");
        _ = Assert.Throws<IOException>(() => fixture.Inspect(fixture.DecideRoot(TransferConflictDecision.MergeContents)));
        Assert.IsFalse(File.Exists(fixture.Root.Resolve("target/file")));
    }

    /// <summary>A target that changes again after the fresh approval stops native copy before any receipt or effect.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task CopyAsyncWhenFreshlyApprovedTargetChangesAgainRefusesBeforeEffects()
    {
        using WindowsDirectoryPlanningFixture fixture = OneFile();
        _ = fixture.Root.WriteFile("destination/source/file", "fresh observation");
        FileEntrySnapshot source = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.KeepBoth);
        _ = fixture.Root.WriteFile("destination/source/file", "changed after fresh choice");
        ProviderStepOutcome copied = await WindowsDirectoryCopyTests.Steps().CopyAsync(source, fixture.Target.Parent!, CancellationToken.None);
        Assert.IsNotNull(copied.Failure);
        Assert.IsEmpty(copied.Receipt.Children);
        Assert.HasCount(1, Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    private static WindowsDirectoryPlanningFixture OneFile()
    {
        return WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/file", "desired");
            _ = root.WriteFile("destination/source/file", "original");
        }, "destination/source");
    }

    private static TransferConflictDecision Decision(string answer)
    {
        return answer switch
        {
            "Overwrite" => TransferConflictDecision.OverwriteContents,
            "KeepBoth" => TransferConflictDecision.KeepBoth,
            _ => TransferConflictDecision.Skip,
        };
    }
}
