using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves direct directory lease and copy composition admit their required inputs before native work.</summary>
[TestClass]
public sealed class WindowsTransferDirectoryArgumentTests
{
    /// <summary>The typed directory overload has its own required-input boundary.</summary>
    [TestMethod]
    [DataRow("path")]
    [DataRow("access")]
    [DataRow("driveBoundary")]
    public void OpenWhenDirectoryArgumentAbsentRejectsBeforeDriveProbe(string parameter)
    {
        WindowsLocalPath path = WindowsTransferRecoveryTestFixture.Path(@"D:\proof\directory");
        int calls = 0;
        WindowsDriveBoundary boundary = new(_ =>
        {
            calls++;
            throw new AssertFailedException("Absent input reached the native drive boundary.");
        });

        ArgumentNullException failure = Assert.ThrowsExactly<ArgumentNullException>(() =>
        {
            using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(parameter == "path" ? null! : path,
                parameter == "access" ? null! : WindowsTransferLeaseAccess.Directory, parameter == "driveBoundary" ? null! : boundary);
        });

        Assert.AreEqual(parameter, failure.ParamName);
        Assert.AreEqual(0, calls);
    }

    /// <summary>A typed file lease still rejects the drive root before opening native entries.</summary>
    [TestMethod]
    public void OpenWhenTypedFileAccessNamesDriveRootRejectsIt()
    {
        WindowsLocalPath root = WindowsTransferRecoveryTestFixture.Path(@"D:\");
        ArgumentException failure = Assert.ThrowsExactly<ArgumentException>(() =>
        {
            using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(root, WindowsTransferLeaseAccess.ReadFile,
                new WindowsDriveBoundary(_ => throw new AssertFailedException("Invalid root reached drive probing.")));
        });

        Assert.AreEqual("path", failure.ParamName);
        Assert.Contains("A file transfer lease requires a non-root entry.", failure.Message);
    }

    /// <summary>Neither copy mechanism can be silently omitted from a planned directory traversal.</summary>
    [TestMethod]
    [DataRow("overwrite")]
    [DataRow("exclusive")]
    public void ConstructWhenDirectoryCopyDependencyAbsentRejectsIt(string parameter)
    {
        WindowsOverwriteDependencies overwrite = WindowsOverwriteDependencies.Native(new DeterministicIdentifierSource());
        WindowsExclusiveFileCopy exclusive = new((_, _) => throw new AssertFailedException("Construction performed a file copy."));

        ArgumentNullException failure = Assert.ThrowsExactly<ArgumentNullException>(() => _ = new WindowsDirectoryCopyDependencies(
            parameter == "overwrite" ? null! : overwrite, parameter == "exclusive" ? null! : exclusive));

        Assert.AreEqual(parameter, failure.ParamName);
    }
}
