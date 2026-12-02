using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves independent source and target binding before qualified directory evidence is issued.</summary>
[TestClass]
public sealed class VerifiedDirectoryRootAdmissionTests
{
    /// <summary>Each missing root fact names its own boundary argument before any receipt can be constructed.</summary>
    [TestMethod]
    [DataRow("source")]
    [DataRow("target")]
    public void DirectoryWhenRequiredRootIsAbsentRejectsIt(string absent)
    {
        VerifiedDirectoryTestContext fixture = new();
        TransferConflictTestContext.AssertNullParameter(() => VerifiedCopyEntry.Directory(
            absent == "source" ? null! : fixture.Root.Source,
            absent == "target" ? null! : fixture.Root.Target, [],
            fixture.Coverage(0)), absent);
    }

    /// <summary>A changed source identity or target path is rejected even when every other root fact remains original.</summary>
    [TestMethod]
    [DataRow("source")]
    [DataRow("target-path")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void DirectoryWhenOneRootFactIsSubstitutedRejectsItsBinding(string defect)
    {
        VerifiedDirectoryTestContext fixture = new();
        VerifiedEntrySnapshot source = defect == "source"
            ? VerifiedEntrySnapshot.Create(fixture.Root.Source.Path, DirectoryMergeTestContext.Entry("C:/other").Identity, fixture.Root.Source.ObjectIdentity)
            : fixture.Root.Source;
        VerifiedEntrySnapshot target = defect == "target-path"
            ? VerifiedEntrySnapshot.Create(GatewayTestContext.ParsePath("D:/other"), fixture.Root.Target.Identity, fixture.Root.Target.ObjectIdentity)
            : fixture.Root.Target;

        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => VerifiedCopyEntry.Directory(source, target,
            [fixture.Nested, fixture.Renamed, fixture.Copied], fixture.Coverage(0)));
        Assert.AreEqual("coverage", rejected.ParamName);
        StringAssert.Contains(rejected.Message, "exact original plan binding");
    }
}
