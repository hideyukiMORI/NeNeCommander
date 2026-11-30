using System;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves a planner has one attempt and an exclusive root never inherits an occupied destination.</summary>
[TestClass]
public sealed class WindowsTransferDirectoryAttemptBoundaryTests
{
    /// <summary>A successful plan cannot be reused to accumulate a second execution or reservation set.</summary>
    [TestMethod]
    public void PlanWhenAttemptAlreadyCompletedRefusesBeforeReobservation()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        bool completed = false;
        WindowsDriveBoundary drives = new(_ => completed
            ? throw new AssertFailedException("Completed planner attempted another observation.") : DriveType.Fixed);
        WindowsTransferDirectoryPlanning planner = new(fixture.Tree, fixture.DecideRoot(TransferConflictDecision.MergeContents), drives);
        TransferPreflightSucceeded first = Assert.IsInstanceOfType<TransferPreflightSucceeded>(planner.Plan(fixture.Source, fixture.Target, CancellationToken.None));
        completed = true;

        ArgumentException failure = Assert.ThrowsExactly<ArgumentException>(() => planner.Plan(fixture.Source, fixture.Target, CancellationToken.None));

        Assert.AreEqual("source", failure.ParamName);
        StringAssert.StartsWith(failure.Message, "Directory planning requires one attempt over its original source.");
        Assert.HasCount(1, first.Plan);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }

    /// <summary>A target appearing after exclusive root selection is refused without silently becoming a merge.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void PlanWhenExclusiveRootBecameOccupiedRefusesOriginalAttempt()
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        WindowsLocalPath target = WindowsDirectoryPlanningFixture.PathOf(fixture.Root.Resolve("exclusive"));
        WindowsTransferDirectoryPlanning planner = new(fixture.Tree, TransferResolution.None, new WindowsDriveBoundary());
        _ = fixture.Root.CreateDirectory("exclusive");
        _ = fixture.Root.WriteFile("exclusive/foreign", "untouched");

        IOException failure = Assert.ThrowsExactly<IOException>(() => planner.Plan(fixture.Source, target, CancellationToken.None));

        Assert.AreEqual("An exclusive directory target is no longer absent.", failure.Message);
        Assert.AreEqual("untouched", File.ReadAllText(fixture.Root.Resolve("exclusive/foreign")));
        Assert.AreEqual("new a", File.ReadAllText(fixture.Root.Resolve("source/a")));
        Assert.IsFalse(File.Exists(fixture.Root.Resolve("exclusive/a")));
    }
}
