using System;
using System.ComponentModel;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves native artifact admission retains original anchor facts and exact parent-relative failure reasons.</summary>
[TestClass]
public sealed class WindowsTransferNativeCreationBoundaryTests
{
    /// <summary>A metadata change on the held anchor stops artifact creation before native effects.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CreateArtifactWhenAnchorMetadataChangedRefusesBeforeCreation()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath anchor = WindowsTransferRecoveryTestFixture.Path(root.WriteFile("anchor", "original"));
        WindowsLocalPath candidate = WindowsTransferRecoveryTestFixture.Path(root.Resolve("artifact"));
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(anchor, FileAccess.Read, new WindowsDriveBoundary());
        using WindowsTransferSecurityDescriptor security = WindowsTransferSecurityDescriptor.CaptureCurrent();
        root.SetLastWriteTimeUtc("anchor", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
        {
            using SafeFileHandle artifact = WindowsTransferEntryOpen.CreateArtifact(lease, candidate, security);
        });

        Assert.AreEqual("The original transfer file changed.", failure.Message);
        Assert.IsFalse(File.Exists(candidate.CanonicalText));
        Assert.AreEqual("original", File.ReadAllText(anchor.CanonicalText));
    }

    /// <summary>A missing direct child preserves the native failure as its cause and leaves the parent usable.</summary>
    [TestMethod]
    public void OpenEntryAttributesWhenChildMissingRetainsNativeCause()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath anchor = WindowsTransferRecoveryTestFixture.Path(root.WriteFile("anchor", "original"));
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(anchor, FileAccess.Read, new WindowsDriveBoundary());
        WindowsLocalPath missing = WindowsTransferRecoveryTestFixture.Path(root.Resolve("missing"));

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
        {
            using SafeFileHandle child = WindowsTransferEntryOpen.OpenEntryAttributes(lease.ParentHandle, lease.ParentPath, missing);
        });

        Assert.AreEqual("The transfer entry could not be opened.", failure.Message);
        Win32Exception cause = Assert.IsInstanceOfType<Win32Exception>(failure.InnerException);
        Assert.AreEqual(2, cause.NativeErrorCode);
        lease.Revalidate();
        Assert.AreEqual("original", File.ReadAllText(anchor.CanonicalText));
    }

    /// <summary>A non-root argument is rejected as such before the native root-open mechanism is reached.</summary>
    [TestMethod]
    public void OpenRootWhenPathIsNotDriveRootReportsExactArgumentBoundary()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();

        ArgumentException failure = Assert.ThrowsExactly<ArgumentException>(() =>
        {
            using SafeFileHandle handle = WindowsTransferEntryOpen.OpenRoot(root.Path);
        });

        Assert.AreEqual("path", failure.ParamName);
        StringAssert.StartsWith(failure.Message, "A transfer root must be a drive root.");
        Assert.IsTrue(Directory.Exists(root.Path.CanonicalText));
    }
}
