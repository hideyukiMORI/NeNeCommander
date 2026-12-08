using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Settings;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Checks exact merge scope and retained-item wording in all three shipped catalogs.</summary>
[TestClass]
public sealed class ShippedMergeTextTests
{
    /// <summary>Translated scope counts folder pairs and identifies destination-only entries by their complete paths.</summary>
    [TestMethod]
    [DataRow("en-US", "Also merge the 1 other eligible folder pairs listed below", "Keep destination-only entry: D:\\right\\a-root\\extra-folder")]
    [DataRow("ja-JP", "下に表示した他の対象フォルダー 1 組もマージする", "保存先だけにある項目を残す: D:\\right\\a-root\\extra-folder")]
    [DataRow("zh-Hans", "同时合并下方列出的其他 1 对符合条件的文件夹", "保留仅存在于目标位置的项目：D:\\right\\a-root\\extra-folder")]
    public async Task CreateAsyncWhenLocaleChangesPreservesExactDirectoryScope(string locale, string scope, string retained)
    {
        DualPaneSnapshot snapshot = await ConflictModalFixture.AwaitAsync([
            ConflictMergeFixture.Conflict("a-root"), ConflictMergeFixture.Conflict("z-root")]);
        ActiveConflictModal active = Assert.IsInstanceOfType<ActiveConflictModal>(DualPanePresenter.Present(snapshot,
            TestMetadataFormats.Utc, KeyHintVisibility.Shown).ConflictModal);
        PresentationResourceCatalog catalog = new(locale);

        ConflictMergeText text = ConflictMergeText.Create(active, catalog.Get);

        Assert.AreEqual(scope, text.ScopeText);
        Assert.AreEqual(retained, text.CurrentRows[0].RetainedTargets[0]);
        Assert.Contains("D:\\right\\a-root", text.ActionName);
        Assert.IsFalse(string.IsNullOrWhiteSpace(catalog.Get("ConflictMergeFileNotice")));
        Assert.IsFalse(string.IsNullOrWhiteSpace(catalog.Get("ConflictMergeMoveNotice")));
        Assert.IsFalse(string.IsNullOrWhiteSpace(catalog.Get("ConflictMergeLaterNotice")));
    }
}
