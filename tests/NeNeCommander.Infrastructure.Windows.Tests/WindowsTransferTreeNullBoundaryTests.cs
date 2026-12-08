using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves absent tree-boundary inputs fail before native observation or enumeration.</summary>
[TestClass]
public sealed class WindowsTransferTreeNullBoundaryTests
{
    /// <summary>Each required tree observer argument is admitted before its use.</summary>
    [TestMethod]
    [DataRow("constructor", "driveBoundary")]
    [DataRow("capture", "source")]
    [DataRow("revalidate", "source")]
    [DataRow("merge-source", "source")]
    [DataRow("merge-target", "target")]
    [DataRow("targets", "evidence")]
    public void InvokeWhenRequiredArgumentAbsentRejectsItFirst(string operation, string parameter)
    {
        using WindowsDirectoryPlanningFixture fixture = WindowsDirectoryCopyTests.NewFiles();
        WindowsTransferTreeObservation observer = new(new WindowsDriveBoundary());
        Action invoke = operation switch
        {
            "constructor" => () => _ = new WindowsTransferTreeObservation(null!),
            "capture" => () => observer.CaptureSource(null!, CancellationToken.None),
            "revalidate" => () => observer.RevalidateSource(null!, CancellationToken.None),
            "merge-source" => () => observer.CaptureMerge(null!, fixture.Target, CancellationToken.None),
            "merge-target" => () => observer.CaptureMerge(fixture.Tree, null!, CancellationToken.None),
            "targets" => () => observer.RevalidateTargets(null!, CancellationToken.None),
            _ => throw new AssertFailedException("Unknown tree boundary."),
        };

        ArgumentNullException failure = Assert.ThrowsExactly<ArgumentNullException>(invoke);

        Assert.AreEqual(parameter, failure.ParamName);
    }
}
