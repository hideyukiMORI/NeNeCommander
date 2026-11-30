using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves exclusive native creation preserves uncertainty and refuses unsupported boundary inputs.</summary>
[TestClass]
public sealed class WindowsPlannedEntryCopyBoundaryTests
{
    /// <summary>Native occupied-name errors retain the foreign occupant and never claim its creation.</summary>
    [TestMethod]
    [DataRow("file-exists")]
    [DataRow("already-exists")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task CopyAsyncWhenNativeNameIsOccupiedReportsConflictWithoutOwnership(string error)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlanEntry.NewEntry entry = Entry(fixture);
        int hresult = error == "file-exists" ? unchecked((int)0x80070050) : unchecked((int)0x800700B7);
        WindowsExclusiveFileCopy native = new((_, target) =>
        {
            File.WriteAllText(target.CanonicalText, "foreign occupant");
            throw new IOException("Injected occupied-name result.", hresult);
        });
        ProviderStepOutcome outcome = await new WindowsPlannedEntryCopy(new WindowsDriveBoundary(), native).CopyAsync(entry, CancellationToken.None);
        Assert.AreEqual(FileOperationFailureKind.Conflict, outcome.Failure);
        Assert.IsEmpty(outcome.Receipt.Effects);
        Assert.AreEqual("foreign occupant", File.ReadAllText(entry.Target.CanonicalText));
        Assert.AreEqual("new a", File.ReadAllText(entry.Source.Entry.Path.CanonicalText));
    }

    /// <summary>Once the native call starts, access denial, failure or cancellation retains unresolved creation.</summary>
    [TestMethod]
    [DataRow("access-denied")]
    [DataRow("io")]
    [DataRow("cancel")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task CopyAsyncWhenNativeCallDoesNotConfirmCreationPreservesUncertainty(string error)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlanEntry.NewEntry entry = Entry(fixture);
        WindowsExclusiveFileCopy native = new((_, target) =>
        {
            File.WriteAllText(target.CanonicalText, "partial");
            throw error switch
            {
                "access-denied" => new UnauthorizedAccessException("Injected access denial."),
                "cancel" => new OperationCanceledException(),
                _ => new IOException("Injected native failure."),
            };
        });
        ProviderStepOutcome outcome = await new WindowsPlannedEntryCopy(new WindowsDriveBoundary(), native).CopyAsync(entry, CancellationToken.None);
        ProviderStepCompletion expected = error == "cancel" ? ProviderStepCompletion.Cancelled :
            ProviderStepCompletion.Failed(error == "access-denied" ? FileOperationFailureKind.AccessDenied : FileOperationFailureKind.Copy);
        Assert.AreEqual(expected, outcome.Completion);
        CollectionAssert.AreEqual(new[] { ProviderStepEffectKind.CopyTargetCreationUncertain }, outcome.Receipt.Effects.ToArray());
        Assert.AreEqual("partial", File.ReadAllText(entry.Target.CanonicalText));
        Assert.AreEqual("new a", File.ReadAllText(entry.Source.Entry.Path.CanonicalText));
    }

    /// <summary>A target that is observed as a directory after native success stops without hiding the confirmed creation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task CopyAsyncWhenCreatedTargetHasWrongKindRetainsItsCreationAndFails()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlanEntry.NewEntry entry = Entry(fixture);
        WindowsExclusiveFileCopy native = new((_, target) => Directory.CreateDirectory(target.CanonicalText));
        ProviderStepOutcome outcome = await new WindowsPlannedEntryCopy(new WindowsDriveBoundary(), native).CopyAsync(entry, CancellationToken.None);
        Assert.IsNotNull(outcome.Failure);
        CollectionAssert.AreEqual(new[] { ProviderStepEffectKind.CopyTargetCreated }, outcome.Receipt.Effects.ToArray());
        Assert.IsTrue(Directory.Exists(entry.Target.CanonicalText));
        Assert.AreEqual("new a", File.ReadAllText(entry.Source.Entry.Path.CanonicalText));
    }

    /// <summary>Invalid source/target providers, a target root, cancelled work and a remapped drive never invoke native creation.</summary>
    [TestMethod]
    [DataRow("target-provider")]
    [DataRow("target-root")]
    [DataRow("source-provider")]
    [DataRow("cancelled")]
    [DataRow("network")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-024")]
    public async Task CopyAsyncWhenBoundaryIsNotAdmittedRefusesBeforeNativeCall(string defect)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferDirectoryPlanEntry.NewEntry original = Entry(fixture);
        FileSystemPath target = defect == "target-provider" ? WindowsLocalOperationTestContext.ParsePath(@"\\server\share\file")
            : defect == "target-root" ? WindowsLocalOperationTestContext.ParsePath("D:/") : original.Target;
        TransferDirectoryEntry source = defect == "source-provider" ? TransferDirectoryEntry.Create(
            VerifiedEntrySnapshot.Create(WindowsLocalOperationTestContext.ParsePath(@"\\server\share\source"),
                original.Source.Entry.Identity, original.Source.Entry.ObjectIdentity), original.Source.Kind) : original.Source;
        TransferDirectoryPlanEntry.NewEntry entry = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.NewEntry>(TransferDirectoryPlanEntry.Copy(source, target, null));
        int calls = 0;
        WindowsExclusiveFileCopy native = new((_, _) => calls++);
        WindowsDriveBoundary drives = defect == "network" ? new WindowsDriveBoundary(_ => DriveType.Network) : new WindowsDriveBoundary();
        CancellationToken token = defect == "cancelled" ? new CancellationToken(canceled: true) : CancellationToken.None;
        ProviderStepOutcome outcome = await new WindowsPlannedEntryCopy(drives, native).CopyAsync(entry, token);
        Assert.AreNotEqual(ProviderStepCompletion.Succeeded, outcome.Completion);
        Assert.AreEqual(0, calls);
        Assert.IsEmpty(outcome.Receipt.Effects);
        Assert.IsFalse(File.Exists(original.Target.CanonicalText));
        Assert.AreEqual("new a", File.ReadAllText(original.Source.Entry.Path.CanonicalText));
    }

    private static TransferDirectoryPlanEntry.NewEntry Entry(WindowsDirectoryPlanningFixture fixture)
    {
        TransferDirectoryEntry source = fixture.Tree.Find(WindowsDirectoryPlanningFixture.PathOf(fixture.Root.Resolve("source/a")))!;
        FileSystemPath target = WindowsDirectoryPlanningFixture.PathOf(fixture.Root.Resolve("destination/source/a"));
        return Assert.IsInstanceOfType<TransferDirectoryPlanEntry.NewEntry>(TransferDirectoryPlanEntry.Copy(source, target, null));
    }
}
