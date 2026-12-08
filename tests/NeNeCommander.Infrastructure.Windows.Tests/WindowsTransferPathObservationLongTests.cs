using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves the real native observer and held chain retain long and mismatched paths.</summary>
[TestClass]
public sealed class WindowsTransferPathObservationLongTests
{
    /// <summary>The same current native path qualifies before and after a complete chain revalidation.</summary>
    [TestMethod]
    [DataRow(256)]
    [DataRow(469)]
    [DataRow(1996)]
    public void RequireWhenPathIsLongRetainsExactObservationAndLease(int canonicalLength)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath path = CreatePath(root, canonicalLength);
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(path, FileAccess.Read, new WindowsDriveBoundary());

        WindowsTransferPathObservation.Require(lease.Handle, path);
        lease.Revalidate();

        Assert.AreEqual(path, lease.Path);
        Assert.AreEqual(8L, WindowsFileIdentifier.ReadLocalFacts(lease.Handle).Standard.EndOfFile);
        Assert.IsFalse(lease.Handle.IsClosed);
    }

    /// <summary>Expected text cannot truncate a longer foreign observation into success or a different error.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void RequireWhenExpectedPathIsMuchShorterRefusesExactMismatch()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath actual = CreatePath(root, 1996);
        WindowsLocalPath wrong = TransferPathReadProbe.Parse(root.WriteFile("short.txt", "other"));
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(actual, FileAccess.Read, new WindowsDriveBoundary());

        IOException error = Assert.Throws<IOException>(() => WindowsTransferPathObservation.Require(lease.Handle, wrong));

        Assert.AreEqual("The transfer entry path or local volume is ambiguous.", error.Message);
        Assert.IsNull(error.InnerException);
        WindowsTransferPathObservation.Require(lease.Handle, actual);
    }

    /// <summary>The native volume root itself retains the exact separator and valid local-volume identity.</summary>
    [TestMethod]
    public void RequireWhenPathIsVolumeRootAcceptsItsExactNativeObservation()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath path = TransferPathReadProbe.Parse(root.Path.Drive + "\\");
        using SafeFileHandle handle = WindowsTransferEntryOpen.OpenRoot(path);

        WindowsTransferPathObservation.Require(handle, path);

        Assert.IsFalse(handle.IsInvalid);
        Assert.IsFalse(handle.IsClosed);
    }

    private static WindowsLocalPath CreatePath(TestOwnedTemporaryRoot root, int canonicalLength)
    {
        string relative = "d";
        while (canonicalLength - root.Resolve(relative).Length - 1 > 200)
        {
            relative += "/" + new string('d', 150);
        }
        _ = root.CreateDirectory(relative);
        int nameLength = canonicalLength - root.Resolve(relative).Length - 1;
        Assert.IsGreaterThanOrEqualTo(1, nameLength);
        Assert.IsLessThanOrEqualTo(200, nameLength);
        WindowsLocalPath path = TransferPathReadProbe.Parse(root.WriteFile(relative + "/" + new string('f', nameLength), "original"));
        Assert.AreEqual(canonicalLength, path.CanonicalText.Length);
        return path;
    }
}
