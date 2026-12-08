using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves alternate allocation respects original reservations, cancellation and exact filename limits.</summary>
[TestClass]
public sealed class WindowsDirectoryReservationBoundaryTests
{
    /// <summary>An originally observed target name stays reserved even if its file disappears after observation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task AllocateWhenOriginalExtraWasRemovedStillAvoidsReservedName()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.WriteFile("source/a", "source");
            _ = root.WriteFile("destination/source/a (2)", "original extra");
        }, "destination/source");
        FileEntrySnapshot snapshot = await DirectorySnapshotPort.CaptureAsync(fixture, _ => TransferConflictDecision.Skip);
        TransferDirectoryPlan plan = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(snapshot.DirectoryWork).Plan;
        WindowsTransferDirectoryReservations reservations = new();
        reservations.ReserveChildren(plan.Source.Root, plan.Root);
        File.Move(fixture.Root.Resolve("destination/source/a (2)"), fixture.Root.Resolve("retained-extra"));

        FileSystemPath candidate = reservations.Allocate(plan.Source.Root.Children[0], plan.Entries[1].Target, CancellationToken.None);

        Assert.AreEqual(fixture.Root.Resolve("destination/source/a (3)"), candidate.CanonicalText);
        Assert.AreEqual("original extra", File.ReadAllText(fixture.Root.Resolve("retained-extra")));
        Assert.IsFalse(File.Exists(candidate.CanonicalText));
    }

    /// <summary>The longest representable alternate is admitted exactly at the native component limit.</summary>
    [TestMethod]
    public void AllocateWhenAlternateHasExactly255CharactersAcceptsIt()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileSystemPath target = WindowsDirectoryPlanningFixture.PathOf(root.Resolve(new string('x', 251)));
        WindowsTransferDirectoryReservations reservations = new();

        FileSystemPath candidate = reservations.Allocate(Source(root), target, CancellationToken.None);

        Assert.AreEqual(new string('x', 251) + " (2)", System.IO.Path.GetFileName(candidate.CanonicalText));
        Assert.IsFalse(File.Exists(candidate.CanonicalText));
    }

    /// <summary>Oversized alternates fail before returning a truncated or differently scoped target.</summary>
    [TestMethod]
    public void AllocateWhenAlternateExceeds255CharactersRejectsIt()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileSystemPath target = WindowsDirectoryPlanningFixture.PathOf(root.Resolve(new string('x', 252)));
        WindowsTransferDirectoryReservations reservations = new();

        IOException failure = Assert.ThrowsExactly<IOException>(() => reservations.Allocate(Source(root), target, CancellationToken.None));

        Assert.AreEqual("The conflict candidate cannot be represented.", failure.Message);
    }

    /// <summary>Already cancelled allocation cannot reserve or publish even its first available alternate.</summary>
    [TestMethod]
    public void AllocateWhenAlreadyCancelledStopsBeforeCandidate()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileSystemPath target = WindowsDirectoryPlanningFixture.PathOf(root.Resolve("target"));
        WindowsTransferDirectoryReservations reservations = new();
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();

        OperationCanceledException failure = Assert.ThrowsExactly<OperationCanceledException>(() =>
            reservations.Allocate(Source(root), target, cancellation.Token));

        Assert.AreEqual(cancellation.Token, failure.CancellationToken);
        Assert.AreEqual(root.Resolve("target (2)"), reservations.Allocate(Source(root), target, CancellationToken.None).CanonicalText);
    }

    /// <summary>A drive root cannot be used as a conflict leaf without an exact parent.</summary>
    [TestMethod]
    public void AllocateWhenConflictTargetHasNoParentRejectsIt()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsTransferDirectoryReservations reservations = new();

        IOException failure = Assert.ThrowsExactly<IOException>(() => reservations.Allocate(Source(root),
            WindowsDirectoryPlanningFixture.PathOf(@"D:\"), CancellationToken.None));

        Assert.AreEqual("A conflict candidate requires its exact parent.", failure.Message);
    }

    private static TransferDirectoryEntry Source(TestOwnedTemporaryRoot root)
    {
        return TransferDirectoryEntry.Create(WindowsTransferRecoveryTestFixture.Entry(
            WindowsDirectoryPlanningFixture.PathOf(root.Resolve("source")), "source"), DirectoryEntryKind.File);
    }
}
