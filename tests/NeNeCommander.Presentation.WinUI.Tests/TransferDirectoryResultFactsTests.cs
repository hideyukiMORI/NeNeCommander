using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves selective Move reports confirmed child effects and retained entries without a fabricated whole-root success.</summary>
[TestClass]
public sealed class TransferDirectoryResultFactsTests
{
    /// <summary>Success, failure and cancellation preserve the same confirmed removal exactly once, with the skipped source retained.</summary>
    [TestMethod]
    [DataRow("success", "OperationStatusMoveWithSkips")]
    [DataRow("delete-failure", "OperationStatusMovePartiallyCompleted")]
    [DataRow("delete-cancelled", "OperationStatusMoveCancelled")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task ComposeAsyncWhenSelectiveRemovalCompletesPreservesExactChildAndSkipFacts(string completion, string expectedStatus)
    {
        TransferResultDetail detail = await TransferDirectoryResultFixture.RunAsync(completion);

        IReadOnlyList<string> rows = TransferResultFacts.Compose(detail, TransferResultFixture.Localize);

        Assert.AreSame(completion == "success" ? FileOperationCompletionKind.Succeeded : completion == "delete-cancelled" ? FileOperationCompletionKind.Cancelled : FileOperationCompletionKind.PartiallyCompleted, detail.Outcome.Completion);
        Assert.AreSame(completion == "delete-failure" ? FileOperationFailureKind.Delete : null, detail.Outcome.Failure);
        Assert.AreEqual(1, detail.Copied);
        Assert.AreEqual(1, detail.Verified);
        Assert.AreEqual(1, detail.NotTransferred);
        Assert.AreEqual(expectedStatus, DualPanePresenter.TranslateCompletion(detail.Kind, detail.Outcome).ResourceKey);
        Assert.AreEqual(0, detail.SourceDeleted);
        Assert.AreEqual(1, detail.SourcePartiallyDeleted);
        Assert.AreEqual(1, rows.Count(row => row == "The copied entry was verified. Recorded destination path: D:\\right\\source\\copied"));
        Assert.AreEqual(1, rows.Count(row => row == "Source removal completed. Original path: C:\\left\\source\\copied"));
        Assert.AreEqual(1, rows.Count(row => row == "Skipped; this operation did not remove the source entry or its required source folders. Original path: C:\\left\\source\\skipped"));
        Assert.IsFalse(rows.Any(row => row.Contains("unconfirmed", StringComparison.Ordinal)));
    }

    /// <summary>A native copy uncertainty is visible even with no overwrite target and grants no copy, verification or deletion count.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task ComposeAsyncWhenChildCreationIsUncertainShowsPlannedPathWithoutClaimingCreation()
    {
        TransferResultDetail detail = await TransferDirectoryResultFixture.RunAsync("uncertain-copy");

        IReadOnlyList<string> rows = TransferResultFacts.Compose(detail, TransferResultFixture.Localize);

        Assert.AreSame(FileOperationFailureKind.Copy, detail.Outcome.Failure);
        Assert.AreSame(FileOperationCompletionKind.PartiallyCompleted, detail.Outcome.Completion);
        Assert.AreEqual(0, detail.Copied);
        Assert.AreEqual(0, detail.Verified);
        Assert.AreEqual(0, detail.SourceDeleted);
        Assert.AreEqual(0, detail.SourcePartiallyDeleted);
        Assert.AreEqual(1, rows.Count(row => row == "A copy was attempted; creation of a destination entry was not confirmed. Planned path: D:\\right\\source\\copied"));
        Assert.AreEqual(1, rows.Count(row => row == "Source not removed by this operation. Original path: C:\\left\\source\\copied"));
        Assert.IsFalse(rows.Any(row => row.Contains("was created", StringComparison.Ordinal) || row.Contains("was verified", StringComparison.Ordinal)));
        Assert.AreEqual("The copy stage did not complete.", rows[0]);
    }

    /// <summary>Creation uncertainty and non-removal retain their meaning across the shipped catalogs.</summary>
    [TestMethod]
    [DataRow("en-US", "A copy was attempted; creation of a destination entry was not confirmed. Planned path: D:\\right\\source\\copied")]
    [DataRow("ja-JP", "コピーを試みましたが、保存先の項目を作成できたかは未確認です。予定したパス: D:\\right\\source\\copied")]
    [DataRow("zh-Hans", "已尝试复制，但无法确认是否创建了目标项目。计划路径：D:\\right\\source\\copied")]
    public async Task ComposeAsyncWhenLocaleChangesPreservesUncertainCreation(string locale, string expected)
    {
        TransferResultDetail detail = await TransferDirectoryResultFixture.RunAsync("uncertain-copy");
        PresentationResourceCatalog catalog = new(locale);

        IReadOnlyList<string> rows = TransferResultFacts.Compose(detail, catalog.Get);

        Assert.AreEqual(1, rows.Count(row => row == expected));
    }
}
