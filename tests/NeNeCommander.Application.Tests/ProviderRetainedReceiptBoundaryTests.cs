using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Requires a retained child to remain an explicit successful non-effect.</summary>
[TestClass]
public sealed class ProviderRetainedReceiptBoundaryTests
{
    /// <summary>A skipped child cannot acquire an effect or a failed/cancelled completion independently.</summary>
    [TestMethod]
    [DataRow("effect")]
    [DataRow("failure")]
    [DataRow("cancelled")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public void CreateWhenRetainedChildClaimsWorkRejectsTheOutcome(string defect)
    {
        DirectoryMergePlanTestContext fixture = new();
        ProviderStepCompletion completion = defect == "failure" ? ProviderStepCompletion.Failed(FileOperationFailureKind.Copy)
            : defect == "cancelled" ? ProviderStepCompletion.Cancelled : ProviderStepCompletion.Succeeded;
        ProviderStepReceipt receipt = defect == "effect"
            ? ProviderStepReceipt.Create([ProviderStepEffectKind.SourceEntryRemoved], null, []) : ProviderStepReceipt.Empty;
        ProviderStepOutcome outcome = ProviderStepOutcome.Create(completion, receipt);

        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => ProviderChildReceipt.Create(fixture.Nodes[4], outcome));
        Assert.AreEqual("outcome", rejected.ParamName);
        StringAssert.Contains(rejected.Message, "exact planned action");
        Assert.AreSame(receipt, outcome.Receipt);
    }
}
