using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves a provider cannot replace the gateway-owned tree or any accepted descendant decision.</summary>
[TestClass]
public sealed class TransferDirectoryPlanOwnershipTests
{
    /// <summary>The exact complete plan retains both source and all selected decision owners.</summary>
    [TestMethod]
    public void IsValidPlanWhenDirectoryPlanKeepsEveryOriginalOwnerAcceptsIt()
    {
        DirectoryMergePlanTestContext fixture = new();
        FileEntrySnapshot source = Source(fixture, fixture.Resolution);
        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(fixture.Evidence.Source, fixture.Resolution, fixture.Nodes);
        TransferPlanEntry entry = TransferPlanEntry.Transfer(source, fixture.RootConflict.ExistingTarget, plan);

        bool valid = TransferPreflightValidation.IsValidPlan([entry], [source], GatewayTestContext.ParsePath(@"D:\destination"));

        Assert.IsTrue(valid);
        Assert.AreSame(plan, entry.DirectoryPlan);
        Assert.AreSame(source, entry.Source);
    }

    /// <summary>Missing work, a foreign source tree and already-resolved annotations cannot bypass preflight ownership.</summary>
    [TestMethod]
    [DataRow("missing-plan")]
    [DataRow("unobserved-source")]
    [DataRow("foreign-tree")]
    [DataRow("already-resolved")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void IsValidPlanWhenDirectoryWorkDoesNotMatchRefusesIt(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        DirectoryMergePlanTestContext owner = defect == "foreign-tree" ? new DirectoryMergePlanTestContext() : fixture;
        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(owner.Evidence.Source, owner.Resolution, owner.Nodes);
        FileEntrySnapshot source = defect == "unobserved-source"
            ? fixture.RootConflict.Source.WithConflictChoice(fixture.Resolution.Find(fixture.RootConflict.Source.Path)) : Source(fixture, fixture.Resolution);
        source = defect == "already-resolved" ? source.WithDirectoryWork(TransferDirectoryWork.Resolve(plan)) : source;
        TransferPlanEntry entry = TransferPlanEntry.Transfer(source, fixture.RootConflict.ExistingTarget, defect == "missing-plan" ? null : plan);

        bool valid = TransferPreflightValidation.IsValidPlan([entry], [source], GatewayTestContext.ParsePath(@"D:\destination"));

        Assert.IsFalse(valid);
    }

    /// <summary>Equal decisions created later are not the exact root/child consent selected by the continuation.</summary>
    [TestMethod]
    [DataRow("root")]
    [DataRow("child")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void IsValidPlanWhenDecisionOwnerWasSubstitutedRefusesIt(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        FileEntrySnapshot source = Source(fixture, fixture.Resolution);
        TransferResolution substituted = defect == "root"
            ? DirectoryMergePlanTestContext.Add(fixture.Resolution, fixture.RootConflict, TransferConflictDecision.MergeContents)
            : DirectoryMergePlanTestContext.Add(fixture.Resolution, fixture.NewConflict, TransferConflictDecision.KeepBoth);
        TransferDirectoryPlanEntry[] nodes = [.. fixture.Nodes];
        if (defect == "child")
        {
            TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(substituted.Find(fixture.NewConflict.Source.Path));
            nodes[2] = TransferDirectoryPlanEntry.Copy(nodes[2].Source, choice.KeepBothCandidate, choice);
        }
        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(fixture.Evidence.Source, substituted, nodes);
        TransferPlanEntry entry = TransferPlanEntry.Transfer(source, fixture.RootConflict.ExistingTarget, plan);

        bool valid = TransferPreflightValidation.IsValidPlan([entry], [source], GatewayTestContext.ParsePath(@"D:\destination"));

        Assert.IsFalse(valid);
    }

    /// <summary>Skipping the entire frozen root carries no child execution plan.</summary>
    [TestMethod]
    public void IsValidPlanWhenOriginalRootIsSkippedAcceptsTheExplicitNonEffect()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(fixture.Resolution, fixture.RootConflict, TransferConflictDecision.Skip);
        FileEntrySnapshot source = Source(fixture, resolution);
        TransferPlanEntry entry = TransferPlanEntry.Skip(source, fixture.RootConflict.ExistingTarget);

        bool valid = TransferPreflightValidation.IsValidPlan([entry], [source], GatewayTestContext.ParsePath(@"D:\destination"));

        Assert.IsTrue(valid);
        Assert.IsNull(entry.DirectoryPlan);
    }

    /// <summary>The outer transfer binding cannot substitute the source root or exact target of a directory plan.</summary>
    [TestMethod]
    [DataRow("identity")]
    [DataRow("path")]
    [DataRow("target")]
    public void TransferWhenDirectoryRootBindingChangesRejectsConstruction(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(fixture.Evidence.Source, fixture.Resolution, fixture.Nodes);
        FileSystemPath path = defect == "path" ? GatewayTestContext.ParsePath(@"C:\other") : fixture.RootConflict.Source.Path;
        FileIdentity identity = defect == "identity"
            ? Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("changed")).Identity : fixture.RootConflict.Source.Identity;
        FileEntrySnapshot source = FileEntrySnapshot.Create(path, identity, DeletionCapability.NotRequested);
        FileSystemPath target = defect == "target" ? GatewayTestContext.ParsePath(@"D:\destination\other") : fixture.RootConflict.ExistingTarget;

        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferPlanEntry.Transfer(source, target, plan));
        StringAssert.Contains(rejected.Message, "original directory source and exact planned target");
    }

    private static FileEntrySnapshot Source(DirectoryMergePlanTestContext fixture, TransferResolution resolution)
    {
        return fixture.RootConflict.Source.WithConflictChoice(resolution.Find(fixture.RootConflict.Source.Path))
            .WithDirectoryWork(TransferDirectoryWork.Observe(fixture.Evidence.Source, resolution));
    }
}
