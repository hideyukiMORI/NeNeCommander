using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves the final source-removal adapter remains nonrecursive and observes current provider admission.</summary>
[TestClass]
public sealed class VerifiedTreeDeletionAccessTests
{
    /// <summary>A last-moment unrecorded child is retained even when deletion reaches the native owner directly.</summary>
    [TestMethod]
    [DataRow("source/child")]
    [DataRow("source/nested/child")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public void DeleteWhenDirectoryIsNotEmptyRefusesWithoutSweepingChildren(string child)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source/nested");
        _ = root.WriteFile(child, "unrecorded");
        VerifiedTreeAccess access = new(new ScriptedWslFileSystem());

        _ = Assert.ThrowsExactly<IOException>(() => access.Delete(WindowsTransferRecoveryTestFixture.Path(root.Resolve("source"))));

        Assert.AreEqual("unrecorded", File.ReadAllText(root.Resolve(child)));
        Assert.IsTrue(Directory.Exists(root.Resolve("source/nested")));
    }

    /// <summary>A drive remap after the entry read is refused before the file deletion call.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-024")]
    public void DeleteWhenDriveChangesAfterEntryReadRetainsSource()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string source = root.WriteFile("source", "original");
        int queries = 0;
        WindowsDriveBoundary drives = new(_ => ++queries == 1 ? DriveType.Fixed : DriveType.Network);
        VerifiedTreeAccess access = new(new ScriptedWslFileSystem(), drives);

        _ = Assert.ThrowsExactly<WindowsDriveBoundaryRejectedException>(() => access.Delete(WindowsTransferRecoveryTestFixture.Path(source)));

        Assert.AreEqual(2, queries);
        Assert.AreEqual("original", File.ReadAllText(source));
    }
}
