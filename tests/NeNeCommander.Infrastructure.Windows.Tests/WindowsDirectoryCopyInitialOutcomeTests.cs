using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves the complete initial directory admission normalizes failures before any child effect.</summary>
[TestClass]
public sealed class WindowsDirectoryCopyInitialOutcomeTests
{
    /// <summary>A cancelled plan must not query a drive or start a child, even when all source facts still match.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-011")]
    public async Task CopyAsyncWhenAlreadyCancelledReturnsCancelledWithoutObservation()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        WindowsDriveBoundary drives = new(_ => throw new AssertFailedException("Cancelled admission must not query a drive."));

        ProviderStepOutcome outcome = await Copy(plan, drives).CopyAsync(cancellation.Token);

        Assert.AreEqual(ProviderStepCompletion.Cancelled, outcome.Completion);
        AssertEmpty(outcome);
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    /// <summary>A formerly local source cannot execute after its drive is mapped to a network provider.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-024")]
    public async Task CopyAsyncWhenDriveIsNoLongerLocalReturnsProviderUnavailableWithoutEffects()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        int queries = 0;
        WindowsDriveBoundary drives = new(_ =>
        {
            queries++;
            return DriveType.Network;
        });

        ProviderStepOutcome outcome = await Copy(plan, drives).CopyAsync(CancellationToken.None);

        Assert.IsGreaterThan(0, queries);
        Assert.AreEqual(FileOperationFailureKind.ProviderUnavailable, outcome.Failure);
        AssertEmpty(outcome);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }

    /// <summary>Denied complete source enumeration remains AccessDenied and cannot create a partial target.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task CopyAsyncWhenSourceListingIsDeniedReturnsAccessDeniedWithoutEffects()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlan plan = await PlanAsync(fixture);
        _ = fixture.Root.DenyDirectoryListing("source");

        ProviderStepOutcome outcome = await Copy(plan, new WindowsDriveBoundary()).CopyAsync(CancellationToken.None);

        Assert.AreEqual(FileOperationFailureKind.AccessDenied, outcome.Failure);
        AssertEmpty(outcome);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }

    /// <summary>A changed deep descendant must fail before a KeepBoth root is created, not only when traversal reaches it.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public async Task CopyAsyncWhenNestedSourceChangedRejectsBeforeCreatingAlternateRoot()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(
            root =>
            {
                _ = root.CreateDirectory("source/nested");
                _ = root.WriteFile("source/nested/file", "original");
            }, "destination/source");
        FileEntrySnapshot snapshot = await DirectorySnapshotPort.CaptureAsync(fixture,
            _ => TransferConflictDecision.Skip, TransferConflictDecision.KeepBoth);
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(snapshot.DirectoryWork).Plan;
        _ = fixture.Root.WriteFile("source/nested/file", "changed original bytes and length");
        WindowsTransferDirectoryObservation.RequireMatch(plan.Source.Root,
            WindowsTransferDirectoryObservation.Capture(fixture.Source.Path as NeNeCommander.Domain.Paths.WindowsLocalPath ??
                throw new AssertFailedException("The fixture source must be local."), new WindowsDriveBoundary(), CancellationToken.None));

        ProviderStepOutcome outcome = await Copy(plan, new WindowsDriveBoundary()).CopyAsync(CancellationToken.None);

        Assert.AreEqual(FileOperationFailureKind.Copy, outcome.Failure);
        AssertEmpty(outcome);
        Assert.IsFalse(Directory.Exists(plan.Root.Target.CanonicalText));
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
        Assert.AreEqual("changed original bytes and length", File.ReadAllText(fixture.Root.Resolve("source/nested/file")));
    }

    private static async Task<TransferDirectoryPlan> PlanAsync(WindowsDirectoryPlanningFixture fixture)
    {
        FileEntrySnapshot snapshot = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        return Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(snapshot.DirectoryWork).Plan;
    }

    private static WindowsDirectoryCopy Copy(TransferDirectoryPlan plan, WindowsDriveBoundary drives)
    {
        WindowsDirectoryCopyDependencies dependencies = new(
            WindowsOverwriteDependencies.Native(new DeterministicIdentifierSource()),
            new WindowsExclusiveFileCopy((_, _) => throw new AssertFailedException("Initial refusal must precede exclusive copying.")));
        return new WindowsDirectoryCopy(plan, drives, dependencies);
    }

    private static void AssertEmpty(ProviderStepOutcome outcome)
    {
        Assert.IsEmpty(outcome.Receipt.Children);
        Assert.IsEmpty(outcome.Receipt.Effects);
        Assert.IsEmpty(outcome.Receipt.Artifacts);
        Assert.IsNull(outcome.Receipt.Target);
    }
}
