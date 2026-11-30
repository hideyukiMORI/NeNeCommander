using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves directory-pair observations cannot turn aliases or overlapping roots into merge permission.</summary>
[TestClass]
public sealed class TransferMergeDirectoryTests
{
    /// <summary>Only distinct non-root Windows local tree pairs can describe this provider scope.</summary>
    [TestMethod]
    [DataRow(@"C:\source", @"C:\source")]
    [DataRow(@"C:\source", @"c:\SOURCE")]
    [DataRow(@"C:\source", @"C:\source\nested")]
    [DataRow(@"C:\source\nested", @"C:\source")]
    [DataRow(@"C:\", @"D:\target")]
    [DataRow(@"C:\source", @"D:\")]
    [DataRow(@"\\server\share\source", @"D:\target")]
    [DataRow(@"C:\source", @"\\server\share\target")]
    [DataRow(@"\\wsl.localhost\Ubuntu\source", @"D:\target")]
    [DataRow(@"C:\source", @"\\wsl.localhost\Ubuntu\target")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenRootsAreUnsupportedOrOverlapRejectsThePair(string source, string target)
    {
        TransferDirectorySnapshot original = DirectoryMergeTestContext.Contents(source);
        TransferDirectorySnapshot existing = DirectoryMergeTestContext.Contents(target);

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferMergeDirectory.Create(original, existing));
    }

    /// <summary>Different path text cannot hide a native directory alias.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CreateWhenTargetAliasesOriginalObjectRejectsThePair()
    {
        TransferDirectorySnapshot source = DirectoryMergeTestContext.Contents(@"C:\source");
        VerifiedEntrySnapshot target = DirectoryMergeTestContext.Entry(@"D:\target");
        TransferDirectorySnapshot alias = TransferDirectorySnapshot.Create(
            VerifiedEntrySnapshot.Create(target.Path, target.Identity, source.Entry.ObjectIdentity), []);

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferMergeDirectory.Create(source, alias));
    }

    /// <summary>Containment respects components, and ordinary mapping derives a direct child through the domain parser.</summary>
    [TestMethod]
    public void TargetOfWhenRootsHaveSimilarPrefixesRetainsTheExactDirectName()
    {
        TransferDirectorySnapshot source = DirectoryMergeTestContext.Contents(@"C:\source");
        TransferDirectorySnapshot target = DirectoryMergeTestContext.Contents(@"C:\source2");
        TransferDirectoryEntry child = DirectoryMergeTestContext.File(@"c:\SOURCE\file.name.txt");
        TransferMergeDirectory pair = TransferMergeDirectory.Create(source, target);

        PathParseSuccess result = Assert.IsInstanceOfType<PathParseSuccess>(pair.TargetOf(child));

        Assert.AreSame(source, pair.Source);
        Assert.AreSame(target, pair.Target);
        Assert.AreEqual(@"C:\source2\file.name.txt", result.Path.CanonicalText);
    }

    /// <summary>Mapping cannot derive a target from a root, foreign parent or deeper descendant.</summary>
    [TestMethod]
    [DataRow(@"C:\")]
    [DataRow(@"C:\other\file.txt")]
    [DataRow(@"C:\source\nested\file.txt")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void TargetOfWhenSourceIsNotDirectRejectsIt(string childPath)
    {
        TransferMergeDirectory pair = TransferMergeDirectory.Create(
            DirectoryMergeTestContext.Contents(@"C:\source"), DirectoryMergeTestContext.Contents(@"D:\target"));

        _ = Assert.ThrowsExactly<ArgumentException>(() => pair.TargetOf(DirectoryMergeTestContext.File(childPath)));
    }

    /// <summary>Missing pair observations are refused before a usable mapping exists.</summary>
    [TestMethod]
    public void CreateWhenPairFactsAreMissingRejectsThem()
    {
        TransferDirectorySnapshot source = DirectoryMergeTestContext.Contents(@"C:\source");
        TransferMergeDirectory pair = TransferMergeDirectory.Create(source, DirectoryMergeTestContext.Contents(@"D:\target"));

        TransferConflictTestContext.AssertNullParameter(() => TransferMergeDirectory.Create(null!, source), "source");
        TransferConflictTestContext.AssertNullParameter(() => TransferMergeDirectory.Create(source, null!), "target");
        TransferConflictTestContext.AssertNullParameter(() => pair.TargetOf(null!), "child");
    }
}
