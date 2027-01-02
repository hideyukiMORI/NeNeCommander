using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Directories;
using NeNeCommander.Infrastructure.Windows.Drives;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Speculative address reads must fail closed before any network or link traversal.</summary>
[TestClass]
public sealed class WindowsAddressListingTests
{
    /// <summary>Never reads a mapped drive or an unverified drive.</summary>
    [TestMethod]
    [DataRow(DriveType.Network)]
    [DataRow(DriveType.Unknown)]
    [DataRow(DriveType.Removable)]
    public void ReadWhenDriveIsNotFixedSkipsEnumeration(DriveType type)
    {
        _ = Assert.IsInstanceOfType<DirectoryReadFailed>(WindowsAddressListing.Read(Request(@"Q:\Studio"),
            new WindowsDriveBoundary(_ => type), new ForbiddenEnumerator(), CancellationToken.None));
    }

    /// <summary>UNC and WSL bypass even the drive classifier.</summary>
    [TestMethod]
    [DataRow(@"\\server\share\docs")]
    [DataRow(@"\\wsl.localhost\Ubuntu\home")]
    public void ReadWhenParentIsRemoteNeverTouchesProvider(string path)
    {
        _ = Assert.IsInstanceOfType<DirectoryReadFailed>(WindowsAddressListing.Read(Request(path),
            new WindowsDriveBoundary(_ => throw new AssertFailedException()), new ForbiddenEnumerator(), CancellationToken.None));
    }

    /// <summary>Verifies actual direct enumeration and refusal across a junction.</summary>
    [TestMethod]
    public void ReadWhenParentIsAJunctionRefusesBeforeEnumeration()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string target = root.CreateDirectory("target");
        string link = root.CreateJunction("link", "target");
        _ = Assert.IsInstanceOfType<DirectoryReadSucceeded>(WindowsAddressListing.Read(Request(target),
            new WindowsDriveBoundary(), new WindowsDirectoryEnumerator(), CancellationToken.None));
        _ = Assert.IsInstanceOfType<DirectoryReadFailed>(WindowsAddressListing.Read(Request(link),
            new WindowsDriveBoundary(), new ForbiddenEnumerator(), CancellationToken.None));
    }

    private static DirectoryReadRequest Request(string path)
    {
        FileSystemPath parent = Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path;
        return Assert.IsInstanceOfType<DirectoryReadRequestAccepted>(DirectoryReadRequest.Create(parent, 20)).Request;
    }

    private sealed class ForbiddenEnumerator : IWindowsDirectoryEnumerator
    {
        IEnumerable<WindowsDirectoryEntrySnapshot> IWindowsDirectoryEnumerator.Enumerate(string locationText)
        {
            throw new AssertFailedException(locationText);
        }
    }
}
