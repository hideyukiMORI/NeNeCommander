using System;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves native child scans cannot publish tree evidence after an already observed ancestor or child changes.</summary>
[TestClass]
public sealed class WindowsTransferTreeRaceBoundaryTests
{
    /// <summary>A nested observation checks its parent-recorded entry and rechecks previously completed ancestors.</summary>
    [TestMethod]
    [DataRow("source")]
    [DataRow("source/nested")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CaptureSourceWhenOriginalEntryChangesDuringNestedScanRejectsIt(string changed)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source/nested");
        FileEntrySnapshot source = WindowsLocalOperationTestContext.LocalSnapshot(root.Resolve("source"));
        bool armed = true;
        WindowsDriveBoundary drives = new(path =>
        {
            if (armed && path.CanonicalText == root.Resolve("source/nested"))
            {
                armed = false;
                root.SetLastWriteTimeUtc(changed, new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
            }
            return DriveType.Fixed;
        });

        IOException failure = Assert.ThrowsExactly<IOException>(() => new WindowsTransferTreeObservation(drives).CaptureSource(source, CancellationToken.None));

        Assert.IsFalse(armed);
        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.IsTrue(Directory.Exists(root.Resolve("source/nested")));
    }

    /// <summary>Invalid original source evidence stops before the first target probe, not merely before eventual publication.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CaptureMergeWhenSourceAlreadyChangedRefusesBeforeTargetObservation()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        fixture.Root.SetLastWriteTimeUtc("source", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
        WindowsDriveBoundary drives = new(path => path == fixture.Target
            ? throw new AssertFailedException("Invalid original source reached target observation.") : DriveType.Fixed);

        IOException failure = Assert.ThrowsExactly<IOException>(() => new WindowsTransferTreeObservation(drives).CaptureMerge(fixture.Tree, fixture.Target, CancellationToken.None));

        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    /// <summary>The complete merge observation brackets all source and target facts, including previously visited containers.</summary>
    [TestMethod]
    [DataRow("source")]
    [DataRow("target")]
    [DataRow("target/nested")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CaptureMergeWhenOriginalEntryChangesDuringNestedTargetScanRejectsIt(string changed)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryPlanningFixture.Create(root =>
        {
            _ = root.CreateDirectory("source/nested");
            _ = root.CreateDirectory("target/nested");
        });
        bool armed = true;
        WindowsDriveBoundary drives = new(path =>
        {
            if (armed && path.CanonicalText == fixture.Root.Resolve("target/nested"))
            {
                armed = false;
                fixture.Root.SetLastWriteTimeUtc(changed, new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
            }
            return DriveType.Fixed;
        });

        IOException failure = Assert.ThrowsExactly<IOException>(() => new WindowsTransferTreeObservation(drives).CaptureMerge(fixture.Tree, fixture.Target, CancellationToken.None));

        Assert.IsFalse(armed);
        Assert.AreEqual("An original transfer entry changed.", failure.Message);
        Assert.IsTrue(Directory.Exists(fixture.Root.Resolve("source/nested")));
    }
}
