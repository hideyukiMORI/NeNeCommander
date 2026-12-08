using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves held-parent child observation validates its native boundary on both sides of the child read.</summary>
[TestClass]
public sealed class WindowsTransferChildObservationBoundaryTests
{
    /// <summary>Drive refusal precedes access to an absent child for both original and post-effect observations.</summary>
    [TestMethod]
    [DataRow("original")]
    [DataRow("current")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-024")]
    public void ObserveChildWhenDriveAdmissionLostRefusesBeforeChildOpen(string observation)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath parent = WindowsDirectoryPlanningFixture.PathOf(root.CreateDirectory("parent"));
        WindowsLocalPath child = WindowsDirectoryPlanningFixture.PathOf(root.Resolve("parent/absent"));
        DriveType type = DriveType.Fixed;
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(parent, WindowsTransferLeaseAccess.Directory, new WindowsDriveBoundary(_ => type));
        type = DriveType.Network;

        _ = Assert.ThrowsExactly<WindowsDriveBoundaryRejectedException>(() => Observe(lease, child, observation));

        Assert.IsFalse(File.Exists(child.CanonicalText));
    }

    /// <summary>Successful child observation is withheld when the final owning-parent admission fails.</summary>
    [TestMethod]
    [DataRow("original")]
    [DataRow("current")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-024")]
    public void ObserveChildWhenDriveChangesAtFinalRecheckDoesNotPublish(string observation)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath parent = WindowsDirectoryPlanningFixture.PathOf(root.CreateDirectory("parent"));
        WindowsLocalPath child = WindowsDirectoryPlanningFixture.PathOf(root.WriteFile("parent/file", "retained"));
        bool armed = false;
        int probes = 0;
        WindowsDriveBoundary drives = new(_ => armed && ++probes == 2 ? DriveType.Network : DriveType.Fixed);
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(parent, WindowsTransferLeaseAccess.Directory, drives);
        armed = true;

        _ = Assert.ThrowsExactly<WindowsDriveBoundaryRejectedException>(() => Observe(lease, child, observation));

        Assert.AreEqual(2, probes);
        Assert.AreEqual("retained", File.ReadAllText(child.CanonicalText));
    }

    /// <summary>A live file lease cannot stand in for an admitted directory parent.</summary>
    [TestMethod]
    [DataRow("original")]
    [DataRow("current")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void ObserveChildWhenParentIsFileRejectsBeforeRelativeOpen(string observation)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath file = WindowsDirectoryPlanningFixture.PathOf(root.WriteFile("file", "retained"));
        WindowsLocalPath child = Assert.IsInstanceOfType<WindowsLocalPath>(Assert.IsInstanceOfType<PathParseSuccess>(file.Child("child")).Path);
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(file, FileAccess.Read, new WindowsDriveBoundary());

        IOException failure = Assert.ThrowsExactly<IOException>(() => Observe(lease, child, observation));

        Assert.AreEqual("A transfer ancestor is not a directory.", failure.Message);
        Assert.AreEqual("retained", File.ReadAllText(file.CanonicalText));
    }

    /// <summary>An intermediate or immediate file ancestor refuses at its directory boundary and releases every opened handle.</summary>
    [TestMethod]
    [DataRow("file/child")]
    [DataRow("file/middle/child")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void OpenWhenAnAncestorIsFileRejectsAtDirectoryAdmission(string descendant)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string file = root.WriteFile("file", "retained");
        WindowsLocalPath child = WindowsDirectoryPlanningFixture.PathOf(root.Resolve(descendant));

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
        {
            using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(child, FileAccess.Read, new WindowsDriveBoundary());
        });

        Assert.AreEqual("A transfer ancestor is not a directory.", failure.Message);
        File.Move(file, root.Resolve("renamed"));
        Assert.AreEqual("retained", File.ReadAllText(root.Resolve("renamed")));
    }

    private static void Observe(WindowsTransferPathLease lease, WindowsLocalPath path, string observation)
    {
        _ = observation == "original" ? lease.ObserveChild(path) : lease.ObserveCurrentChild(path);
    }
}
