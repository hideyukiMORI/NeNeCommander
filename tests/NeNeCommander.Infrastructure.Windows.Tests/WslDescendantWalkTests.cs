using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Directories;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Fake directory and identity observations cannot access the host distribution.</summary>
[TestClass]
public sealed class WslDescendantWalkTests
{
    private static WslPath Root => (WslPath)((PathParseSuccess)FileSystemPath.Parse(@"\\wsl.localhost\Sample\")).Path;

    /// <summary>Nested case-sensitive names survive links, hidden files, virtual paths and denied siblings.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenSubtreeIsDeniedRetainsOtherNames()
    {
        List<DescendantEntry> entries = [];
        WslDescendantWalk walk = new(Root, HiddenItemVisibility.Hidden,
            batch => entries.AddRange(batch.Candidates.Cast<DescendantSelectionCandidate>().Select(row => row.Entry)),
            CancellationToken.None)
        {
            DirectoryIdentity = static (path, _) => Id(path),
            Observe = static path => (Id(path), path.LinuxPath is "/home" or "/closed" ? FileAttributes.Directory : FileAttributes.Normal),
            List = static path => path.LinuxPath switch
            {
                "/" => [Row("closed"), Row("link", FileAttributes.ReparsePoint), Row(".hidden"), Row("proc"), Row("home")],
                "/closed" => throw new UnauthorizedAccessException(),
                "/home" => [Row("A"), Row("a")],
                _ => throw new InvalidOperationException()
            }
        };
        DescendantListing tail = walk.Capture();

        Assert.AreEqual(SelectionResultStatus.TraversalSkipped, tail.Status);
        string[] expected = ["closed", "home", @"home\A", @"home\a"];
        CollectionAssert.AreEquivalent(expected,
            entries.Select(row => row.RelativePath).ToArray());
        DescendantEntry file = entries.Single(row => row.Name == "a");
        Assert.IsTrue(file.IsFile);
        Assert.IsFalse(file.SupportsPreview);
        DirectoryReadRequestAccepted accepted = Assert.IsInstanceOfType<DirectoryReadRequestAccepted>(DirectoryReadRequest.Create(file, 100));
        Assert.AreSame(file, Assert.IsInstanceOfType<DescendantParentReadRequest>(accepted.Request).Entry);
    }

    /// <summary>Cancel while the first batch is published. No tail or later enumeration may escape.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public void CaptureWhenCancelledDuringBatchStopsAndReleasesEnumerator()
    {
        using CancellationTokenSource stop = new();
        int count = 0;
        bool released = false;
        IEnumerable<WindowsDirectoryEntrySnapshot> Read()
        {
            try
            {
                for (int i = 0; i < 16; i++)
                {
                    yield return Row(FormattableString.Invariant($"file{i}"));
                }
                throw new InvalidOperationException();
            }
            finally
            {
                released = true;
            }
        }

        WslDescendantWalk walk = new(Root, HiddenItemVisibility.Hidden, batch =>
        {
            count += batch.Candidates.Count;
            stop.Cancel();
        }, stop.Token)
        {
            DirectoryIdentity = static (path, _) => Id(path),
            Observe = static path => (Id(path), FileAttributes.Normal),
            List = _ => Read()
        };
        _ = Assert.ThrowsExactly<OperationCanceledException>(walk.Capture);
        Assert.AreEqual(16, count);
        Assert.IsTrue(released);
    }

    /// <summary>The original root must still exist before any batch is released.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenDistributionChangesRefusesNames()
    {
        int calls = 0;
        WslDescendantWalk walk = new(Root, HiddenItemVisibility.Hidden, _ => Assert.Fail(), CancellationToken.None)
        {
            DirectoryIdentity = (path, _) => ++calls == 1 ? Id(path) : FileObjectIdentity.Create("other"),
            Observe = static path => (Id(path), FileAttributes.Normal),
            List = static _ => [Row("a")]
        };
        Assert.AreEqual(SelectionResultStatus.TraversalFailed, walk.Capture().Status);
    }

    private static FileObjectIdentity Id(WslPath path)
    {
        return FileObjectIdentity.Create(path.LinuxPath);
    }

    private static WindowsDirectoryEntrySnapshot Row(string name, FileAttributes attributes = FileAttributes.Normal)
    {
        return new WindowsDirectoryEntrySnapshot(name, attributes, EntrySize.Unknown, EntryTimestamp.Unknown);
    }
}
