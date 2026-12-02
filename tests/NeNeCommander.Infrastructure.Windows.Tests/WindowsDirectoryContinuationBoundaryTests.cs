using System;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves original target containers and freshly disclosed leaves remain distinct across modal continuation.</summary>
[TestClass]
public sealed class WindowsDirectoryContinuationBoundaryTests
{
    /// <summary>Approval cannot be silently refreshed when its container's own full identity changes.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CaptureWhenApprovedContainerMetadataChangesRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        fixture.Root.SetLastWriteTimeUtc("destination/source", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
        WindowsDirectoryTargetContinuation continuation = new(new WindowsDriveBoundary(), TransferResolution.None);

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            continuation.Capture(fixture.Conflict.Target.MergeEvidence!, CancellationToken.None));

        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    /// <summary>Restored container metadata cannot hide an added, renamed or changed-kind original member.</summary>
    [TestMethod]
    [DataRow("count")]
    [DataRow("name")]
    [DataRow("kind")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CaptureWhenOnlyApprovedMembershipChangesRejectsIt(string change)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.TwoOverwrites();
        DateTime modified = Directory.GetLastWriteTimeUtc(fixture.Target.CanonicalText);
        if (change == "count")
        {
            _ = fixture.Root.WriteFile("destination/source/extra", "foreign");
        }
        else
        {
            File.Move(fixture.Root.Resolve("destination/source/a"), fixture.Root.Resolve(
                change == "name" ? "destination/source/renamed" : "retained-original"));
            if (change == "kind")
            {
                _ = fixture.Root.CreateDirectory("destination/source/a");
            }
        }
        fixture.Root.SetLastWriteTimeUtc("destination/source", modified);
        WindowsDirectoryTargetContinuation continuation = new(new WindowsDriveBoundary(), TransferResolution.None);

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            continuation.Capture(fixture.Conflict.Target.MergeEvidence!, CancellationToken.None));

        Assert.AreEqual(change == "count" ? "The approved target directory membership changed." :
            "An approved target member changed its path or kind.", failure.Message);
        Assert.AreEqual("old b", File.ReadAllText(fixture.Root.Resolve("destination/source/b")));
    }

    /// <summary>Fresh disclosure is stable until publication; it is rechecked even when no copy has begun.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void RequireUnchangedWhenFreshlyObservedLeafChangesRejectsIt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.TwoOverwrites();
        WindowsDirectoryTargetContinuation continuation = new(new WindowsDriveBoundary(), TransferResolution.None);
        continuation.Capture(fixture.Conflict.Target.MergeEvidence!, CancellationToken.None);
        _ = fixture.Root.WriteFile("destination/source/a", "changed after fresh observation");

        IOException failure = Assert.ThrowsExactly<IOException>(() => continuation.RequireUnchanged(CancellationToken.None));

        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
    }

    /// <summary>Undecided file/directory collisions can disclose the current target without refreshing approved containers.</summary>
    [TestMethod]
    [DataRow("source-directory")]
    [DataRow("target-directory")]
    public void CaptureWhenUndecidedMixedKindTargetChangesAllowsFreshDisclosure(string kind)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            if (kind == "source-directory")
            {
                _ = root.CreateDirectory("source/collision");
                _ = root.WriteFile("target/collision", "original");
            }
            else
            {
                _ = root.WriteFile("source/collision", "source");
                _ = root.CreateDirectory("target/collision");
            }
        });
        fixture.Root.SetLastWriteTimeUtc("target/collision", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
        WindowsDirectoryTargetContinuation continuation = new(new WindowsDriveBoundary(), TransferResolution.None);

        continuation.Capture(fixture.Conflict.Target.MergeEvidence!, CancellationToken.None);
        continuation.RequireUnchanged(CancellationToken.None);

        Assert.IsTrue(File.Exists(fixture.Root.Resolve("target/collision")) || Directory.Exists(fixture.Root.Resolve("target/collision")));
    }
}
