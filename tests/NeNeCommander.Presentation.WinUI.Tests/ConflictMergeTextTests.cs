using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Settings;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves merge scope contains only the disclosed directory pairs and never implies file overwrite.</summary>
[TestClass]
public sealed class ConflictMergeTextTests
{
    /// <summary>Current and other folder scopes show every bound directory and only destination-only direct entries.</summary>
    [TestMethod]
    public async Task CreateAsyncWhenMixedConflictsDiscloseExactRecursiveMergeScope()
    {
        TransferConflict current = ConflictMergeFixture.Conflict("a-root");
        TransferConflict other = ConflictMergeFixture.Conflict("z-root");
        DualPaneSnapshot snapshot = await ConflictModalFixture.AwaitAsync([current,
            ConflictModalFixture.Conflict("b-file", null), ConflictModalFixture.Conflict("c-denied", TransferOverwriteUnavailableReason.Folder), other]);
        ActiveConflictModal active = Present(snapshot);

        ConflictMergeText text = ConflictModalText.Create(active, ConflictModalFixture.Localize).Merge;

        Assert.AreSame(current.Target.MergeEvidence, active.Merge);
        Assert.IsTrue(active.CanMerge);
        Assert.IsTrue(active.CanMergeAll);
        Assert.IsFalse(active.CanOverwrite);
        Assert.IsFalse(active.CanOverwriteAll);
        Assert.AreSame(TransferConflictDecision.Cancel, active.InitialFocus);
        Assert.HasCount(1, active.OtherMergeConflicts);
        Assert.AreSame(other, active.OtherMergeConflicts[0]);
        Assert.AreEqual("Merge contents into D:\\right\\a-root", text.ActionName);
        Assert.AreEqual("Also merge the 1 other eligible folder pairs listed below", text.ScopeText);
        Assert.HasCount(2, text.CurrentRows);
        Assert.AreEqual("Source folder: C:\\left\\a-root", text.CurrentRows[0].SourceText);
        Assert.AreEqual("Existing destination folder: D:\\right\\a-root\\nested", text.CurrentRows[1].TargetText);
        Assert.HasCount(1, text.CurrentRows[0].RetainedTargets);
        Assert.AreEqual("Keep destination-only entry: D:\\right\\a-root\\extra-folder", text.CurrentRows[0].RetainedTargets[0]);
        Assert.AreEqual("Keep destination-only entry: D:\\right\\a-root\\nested\\retained.txt", text.CurrentRows[1].RetainedTargets[0]);
        Assert.HasCount(2, text.OtherRows);
        Assert.AreEqual("Source folder: C:\\left\\z-root", text.OtherRows[0].SourceText);
        _ = Assert.ThrowsExactly<NotSupportedException>(() => ((IList<ConflictMergeRow>)text.CurrentRows).Clear());
        _ = Assert.ThrowsExactly<NotSupportedException>(() => ((IList<string>)text.CurrentRows[0].RetainedTargets).Clear());
    }

    /// <summary>A later eligible folder never exposes merge actions for an unsupported current conflict.</summary>
    [TestMethod]
    [DataRow("file")]
    [DataRow("folder")]
    public async Task CreateAsyncWhenCurrentConflictCannotMergeHasNoDirectoryScope(string current)
    {
        DualPaneSnapshot snapshot = await ConflictModalFixture.AwaitAsync([
            ConflictModalFixture.Conflict("a-first", current == "file" ? null : TransferOverwriteUnavailableReason.Folder),
            ConflictMergeFixture.Conflict("z-root")]);
        ActiveConflictModal active = Present(snapshot);
        ConflictMergeText text = ConflictMergeText.Create(active, ConflictModalFixture.Localize);

        Assert.IsFalse(active.CanMerge);
        Assert.IsFalse(active.CanMergeAll);
        Assert.IsNull(active.Merge);
        Assert.IsEmpty(active.OtherMergeConflicts);
        Assert.IsEmpty(text.CurrentRows);
        Assert.IsEmpty(text.OtherRows);
    }

    /// <summary>Reformatting keeps the exact issued owner and original merge evidence.</summary>
    [TestMethod]
    public async Task PresentAsyncWhenFormatChangesKeepsOriginalMergeOwner()
    {
        DualPaneSnapshot snapshot = await ConflictModalFixture.AwaitAsync([ConflictMergeFixture.Conflict("a-root")]);
        DualPanePresentation previous = DualPanePresenter.Present(snapshot, TestMetadataFormats.Utc, KeyHintVisibility.Shown);
        ActiveConflictModal original = Assert.IsInstanceOfType<ActiveConflictModal>(previous.ConflictModal);
        ActiveConflictModal changed = Assert.IsInstanceOfType<ActiveConflictModal>(DualPanePresenter.Present(snapshot,
            TestMetadataFormats.Create(TestMetadataFormats.PlusNine), previous, KeyHintVisibility.Shown).ConflictModal);

        Assert.AreSame(original.SourceState, changed.SourceState);
        Assert.AreSame(original.Merge, changed.Merge);
        Assert.IsFalse(changed.CanMergeAll);
        Assert.HasCount(2, ConflictMergeText.Create(changed, ConflictModalFixture.Localize).CurrentRows);
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => ConflictMergeText.Create(null!, ConflictModalFixture.Localize));
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => ConflictMergeText.Create(changed, null!));
    }

    private static ActiveConflictModal Present(DualPaneSnapshot snapshot)
    {
        return Assert.IsInstanceOfType<ActiveConflictModal>(DualPanePresenter.Present(snapshot,
            TestMetadataFormats.Utc, KeyHintVisibility.Shown).ConflictModal);
    }
}
