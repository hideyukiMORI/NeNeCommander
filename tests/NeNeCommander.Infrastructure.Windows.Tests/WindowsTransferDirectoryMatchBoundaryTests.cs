using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves membership comparisons reject the intended difference rather than an unrelated earlier failure.</summary>
[TestClass]
public sealed class WindowsTransferDirectoryMatchBoundaryTests
{
    /// <summary>Path, full identity and stable object are independent parts of an original entry.</summary>
    [TestMethod]
    [DataRow("path")]
    [DataRow("identity")]
    [DataRow("object")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void RequireEntryWhenOneOriginalFactChangesRejectsIt(string fact)
    {
        VerifiedEntrySnapshot original = Entry(@"D:\proof\source", "original");
        VerifiedEntrySnapshot other = Entry(@"D:\proof\other", "changed");
        VerifiedEntrySnapshot current = VerifiedEntrySnapshot.Create(fact == "path" ? other.Path : original.Path,
            fact == "identity" ? other.Identity : original.Identity, fact == "object" ? other.ObjectIdentity : original.ObjectIdentity);

        IOException failure = Assert.ThrowsExactly<IOException>(() => WindowsTransferDirectoryObservation.RequireEntry(original, current));

        Assert.AreEqual("An original transfer entry changed.", failure.Message);
    }

    /// <summary>Empty membership cannot hide a changed root's original full observation.</summary>
    [TestMethod]
    public void RequireMatchWhenRootChangesWithEmptyMembershipRejectsIt()
    {
        VerifiedEntrySnapshot original = Entry(@"D:\proof\source", "original");
        TransferDirectorySnapshot before = TransferDirectorySnapshot.Create(original, []);
        TransferDirectorySnapshot after = TransferDirectorySnapshot.Create(Entry(original.Path.CanonicalText, "changed"), []);

        IOException failure = Assert.ThrowsExactly<IOException>(() => WindowsTransferDirectoryObservation.RequireMatch(before, after));

        Assert.AreEqual("An original transfer entry changed.", failure.Message);
    }

    /// <summary>Same-sized membership still requires each original child name and kind.</summary>
    [TestMethod]
    [DataRow("name")]
    [DataRow("kind")]
    [DataRow("count")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void RequireMatchWhenOnlyMembershipChangesRejectsIntendedBoundary(string difference)
    {
        VerifiedEntrySnapshot root = Entry(@"D:\proof\source", "root");
        TransferDirectoryEntry child = TransferDirectoryEntry.Create(Entry(@"D:\proof\source\file", "child"), DirectoryEntryKind.File);
        TransferDirectoryEntry changed = TransferDirectoryEntry.Create(difference == "name" ? Entry(@"D:\proof\source\other", "child") : child.Entry,
            difference == "kind" ? DirectoryEntryKind.Directory : DirectoryEntryKind.File);
        TransferDirectorySnapshot before = TransferDirectorySnapshot.Create(root, [child]);
        TransferDirectorySnapshot after = TransferDirectorySnapshot.Create(root, difference == "count" ? [] : [changed]);

        IOException failure = Assert.ThrowsExactly<IOException>(() => WindowsTransferDirectoryObservation.RequireMatch(before, after));

        Assert.AreEqual(difference == "count" ? "The original transfer directory membership changed." :
            "An original transfer child changed its name or kind.", failure.Message);
    }

    private static VerifiedEntrySnapshot Entry(string path, string identity)
    {
        return WindowsTransferRecoveryTestFixture.Entry(WindowsTransferRecoveryTestFixture.Path(path), identity);
    }
}
