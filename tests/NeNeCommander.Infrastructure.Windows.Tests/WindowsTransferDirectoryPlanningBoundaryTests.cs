using System;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves the directory planner owns the exact required input and original merge binding for one attempt.</summary>
[TestClass]
public sealed class WindowsTransferDirectoryPlanningBoundaryTests
{
    /// <summary>Every composed observation owner is required before the planner can retain it.</summary>
    [TestMethod]
    [DataRow("source")]
    [DataRow("resolution")]
    [DataRow("driveBoundary")]
    public void ConstructWhenRequiredOwnerAbsentRejectsIt(string parameter)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        WindowsDriveBoundary drives = new(_ => throw new AssertFailedException("Construction entered native observation."));

        ArgumentNullException failure = Assert.ThrowsExactly<ArgumentNullException>(() => _ = new WindowsTransferDirectoryPlanning(
            parameter == "source" ? null! : fixture.Tree, parameter == "resolution" ? null! : TransferResolution.None,
            parameter == "driveBoundary" ? null! : drives));

        Assert.AreEqual(parameter, failure.ParamName);
    }

    /// <summary>Missing source or target cannot consume the plan or trigger native observation.</summary>
    [TestMethod]
    [DataRow("source")]
    [DataRow("target")]
    public void PlanWhenRequiredArgumentAbsentRejectsBeforeObservation(string parameter)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        WindowsTransferDirectoryPlanning planner = new(fixture.Tree, TransferResolution.None,
            new WindowsDriveBoundary(_ => throw new AssertFailedException("Absent input reached native observation.")));

        ArgumentNullException failure = Assert.ThrowsExactly<ArgumentNullException>(() => planner.Plan(
            parameter == "source" ? null! : fixture.Source, parameter == "target" ? null! : fixture.Target, CancellationToken.None));

        Assert.AreEqual(parameter, failure.ParamName);
    }

    /// <summary>Both the original tree instance and exact target path belong to the disclosed root choice.</summary>
    [TestMethod]
    [DataRow("source-tree")]
    [DataRow("target-path")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void PlanWhenMergeBindingSubstitutedRejectsAtRootAdmission(string changed)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        TransferSourceTree source = changed == "source-tree"
            ? new WindowsTransferTreeObservation(new WindowsDriveBoundary()).CaptureSource(fixture.Source, CancellationToken.None) : fixture.Tree;
        WindowsLocalPath target = changed == "target-path" ? WindowsDirectoryPlanningFixture.PathOf(fixture.Root.CreateDirectory("other")) : fixture.Target;
        WindowsTransferDirectoryPlanning planner = new(source, fixture.DecideRoot(TransferConflictDecision.MergeContents), new WindowsDriveBoundary());

        IOException failure = Assert.ThrowsExactly<IOException>(() => planner.Plan(fixture.Source, target, CancellationToken.None));

        Assert.AreEqual("The merge root or original tree was substituted.", failure.Message);
        Assert.IsEmpty(Directory.GetFileSystemEntries(fixture.Target.CanonicalText));
    }
}
