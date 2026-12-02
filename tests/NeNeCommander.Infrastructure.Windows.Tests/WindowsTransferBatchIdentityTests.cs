using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves complete batches reject source overlaps and aliases at the identity owner before effect planning.</summary>
[TestClass]
public sealed class WindowsTransferBatchIdentityTests
{
    /// <summary>Each selected root is disjoint from the destination and every earlier selected root.</summary>
    [TestMethod]
    [DataRow(@"D:\proof\source", @"D:\proof\source\child", @"D:\other")]
    [DataRow(@"D:\proof\source\child", @"D:\proof\source", @"D:\other")]
    [DataRow(@"D:\proof\source", @"D:\other", @"D:\proof\source\target")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void RequireSeparateRootsWhenRegionsOverlapRejects(string first, string second, string destination)
    {
        FileEntrySnapshot[] sources = [Source(first), Source(second)];

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            WindowsTransferBatchIdentity.RequireSeparateRoots(sources, WindowsDirectoryPlanningFixture.PathOf(destination)));

        Assert.AreEqual("Qualified directory batches require disjoint source roots and destination region.", failure.Message);
    }

    /// <summary>Re-observation of one source path must preserve its original full identity.</summary>
    [TestMethod]
    public void AddSourceWhenSamePathChangesFullIdentityRejects()
    {
        WindowsTransferBatchIdentity batch = new();
        VerifiedEntrySnapshot original = Entry(@"D:\proof\source", "original", "object");
        batch.AddSource(original);
        batch.AddSource(original);

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            batch.AddSource(Entry(@"D:\proof\source", "changed", "object")));

        Assert.AreEqual("An original transfer entry changed.", failure.Message);
    }

    /// <summary>Distinct source paths cannot represent one shared object.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void AddSourceWhenDifferentPathAliasesObjectRejects()
    {
        WindowsTransferBatchIdentity batch = new();
        batch.AddSource(Entry(@"D:\proof\first", "first", "object"));

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            batch.AddSource(Entry(@"D:\proof\second", "second", "object")));

        Assert.AreEqual("A selected batch repeats one source object at different paths.", failure.Message);
    }

    /// <summary>Registering a tree protects its root and every original child against target aliasing.</summary>
    [TestMethod]
    [DataRow("root")]
    [DataRow("child")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void AddSourceWhenTreeIsRegisteredProtectsEveryEntry(string position)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        WindowsTransferBatchIdentity batch = new();
        batch.AddSource(fixture.Tree);
        VerifiedEntrySnapshot original = position == "root" ? fixture.Tree.Root.Entry : fixture.Tree.Root.Children[0].Entry;

        IOException failure = Assert.ThrowsExactly<IOException>(() => batch.RequireTarget(original));

        Assert.AreEqual("A batch target aliases an original source or another target path.", failure.Message);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    /// <summary>Target directory snapshots register their container as well as every child.</summary>
    [TestMethod]
    [DataRow("root")]
    [DataRow("child")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void RequireTargetWhenSnapshotIsRegisteredRejectsLaterObjectAlias(string position)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.TwoOverwrites();
        TransferDirectorySnapshot target = WindowsTransferDirectoryObservation.Capture(fixture.Target,
            new WindowsDriveBoundary(), CancellationToken.None);
        VerifiedEntrySnapshot original = position == "root" ? target.Entry : target.Children[0].Entry;
        WindowsTransferBatchIdentity batch = new();
        batch.RequireTarget(target);
        batch.RequireTarget(target);

        IOException failure = Assert.ThrowsExactly<IOException>(() => batch.RequireTarget(
            VerifiedEntrySnapshot.Create(WindowsDirectoryPlanningFixture.PathOf(fixture.Root.Resolve("alias")), original.Identity, original.ObjectIdentity)));

        Assert.AreEqual("A batch target aliases an original source or another target path.", failure.Message);
        Assert.AreEqual("old a", File.ReadAllText(fixture.Root.Resolve("destination/source/a")));
    }

    private static VerifiedEntrySnapshot Entry(string path, string identity, string objectIdentity)
    {
        return VerifiedEntrySnapshot.Create(WindowsDirectoryPlanningFixture.PathOf(path),
            Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse(identity)).Identity, FileObjectIdentity.Create(objectIdentity));
    }

    private static FileEntrySnapshot Source(string path)
    {
        return FileEntrySnapshot.Create(WindowsDirectoryPlanningFixture.PathOf(path),
            Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse(path)).Identity, DeletionCapability.NotRequested);
    }
}
