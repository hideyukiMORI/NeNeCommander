using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves merge-all covers only already disclosed directory capabilities.</summary>
[TestClass]
public sealed class TransferMergeScopeTests
{
    /// <summary>Neither a file overwrite nor an undisclosed later folder inherits merge permission.</summary>
    [TestMethod]
    [DataRow("all", 2)]
    [DataRow("current", 1)]
    public void AddWhenMergeScopeIsExplicitSelectsOnlyDisclosedEligibleDirectories(string scope, int count)
    {
        TransferConflict first = DirectoryMergeConflictTestContext.Conflict("first");
        TransferConflict last = DirectoryMergeConflictTestContext.Conflict("last");
        TransferConflict later = DirectoryMergeConflictTestContext.Conflict("later");
        TransferOverwriteGatewayFixture file = new();
        TransferConflict unsupported = TransferConflictTestContext.Conflict(GatewayTestContext.ParsePath(@"C:\source\unsupported"),
            GatewayTestContext.ParsePath(@"D:\destination"), "unsupported (2)");
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([first, file.Conflict, unsupported, last]));

        TransferResolution result = TransferResolution.None.Add(conflicts, TransferConflictDecision.MergeContents,
            scope == "all" ? TransferConflictScope.All : TransferConflictScope.Current);

        Assert.HasCount(count, result.Choices);
        Assert.AreSame(first.Target, result.Choices[0].Target);
        Assert.AreSame(TransferConflictDecision.MergeContents, result.Choices[0].Decision);
        Assert.IsNull(result.Find(file.Conflict.Source.Path));
        Assert.IsNull(result.Find(unsupported.Source.Path));
        Assert.IsNull(result.Find(later.Source.Path));
        Assert.AreSame(scope == "all" ? last.Target : null, result.Find(last.Source.Path)?.Target);
    }

    /// <summary>Overwrite-all cannot convert a disclosed directory permission into file consent.</summary>
    [TestMethod]
    public void AddWhenOverwriteAllIncludesMergeLeavesDirectoryUnresolved()
    {
        TransferOverwriteGatewayFixture file = new();
        TransferConflict merge = DirectoryMergeConflictTestContext.Conflict("folder");
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([file.Conflict, merge]));

        TransferResolution result = TransferResolution.None.Add(conflicts, TransferConflictDecision.OverwriteContents, TransferConflictScope.All);

        Assert.HasCount(1, result.Choices);
        Assert.AreSame(file.Conflict.Target, result.Choices[0].Target);
        Assert.IsNull(result.Find(merge.Source.Path));
    }

    /// <summary>The current unsupported conflict must reject rather than silently select later folders.</summary>
    [TestMethod]
    public void AddWhenCurrentConflictDoesNotAllowMergeRejectsTheDecision()
    {
        TransferOverwriteGatewayFixture file = new();
        TransferConflict merge = DirectoryMergeConflictTestContext.Conflict("folder");
        ConflictSet conflicts = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([file.Conflict, merge]));

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferResolution.None.Add(conflicts,
            TransferConflictDecision.MergeContents, TransferConflictScope.Current));
    }
}
