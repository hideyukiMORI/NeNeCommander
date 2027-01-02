using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Panes;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves source captions retain exact visible, partial and previous-listing scope.</summary>
[TestClass]
public sealed class SelectionSourcePresenterTests
{
    /// <summary>Hidden and name-filtered entries stay outside the source while query edits keep its scope.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public async Task PresentWhenNamesAreExcludedRetainsCanonicalCountBasisAsync(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        using PanePointerTestContext fixture = new();
        await LoadAsync(fixture, PaneListingTestContext.CreateMixedListing(@"C:\source"));
        SelectionPickerOpen open = Open(fixture, SelectionSourceKind.VisibleItems);
        PanePresentation pane = PaneListingTestContext.Present(open.Source.Left);
        string caption = SelectionSourcePresenter.Present(open.Source, pane, catalog.Get);
        Assert.HasCount(1, open.Source.Candidates);
        Assert.Contains(@"C:\source", caption);
        string counts = PaneCountsLine.Compose(pane, catalog.Get);
        Assert.Contains(counts, caption);
        Assert.IsTrue(caption.IndexOf(counts, StringComparison.Ordinal) <
            caption.IndexOf(pane.AddressText, StringComparison.Ordinal),
            "Source qualifiers must precede a path that can be ellipsized.");
        SelectionPickerOpen changed = Assert.IsInstanceOfType<SelectionPickerOpen>(
            fixture.Session.Selection.ChangeSelectionQuery(open, "missing"));
        Assert.AreSame(open.Source, changed.Source);
        Assert.AreEqual(caption, SelectionSourcePresenter.Present(changed.Source, pane, catalog.Get));
        Close(fixture, changed);
        _ = await fixture.HandleAsync(UserIntent.OpenPaneFilter);
        PaneFilterEditing editor = Assert.IsInstanceOfType<PaneFilterEditing>(fixture.Session.Current.Scopes.NameFilter);
        _ = await fixture.HandleAsync(UserIntent.FinishPaneFilter(editor, PaneFilterEditAction.Commit, "missing"));
        SelectionPickerOpen filtered = Open(fixture, SelectionSourceKind.VisibleItems);
        PanePresentation filteredPane = PaneListingTestContext.Present(filtered.Source.Left);
        Assert.HasCount(0, filtered.Source.Candidates);
        string filteredCaption = SelectionSourcePresenter.Present(filtered.Source, filteredPane, catalog.Get);
        Assert.Contains(PaneCountsLine.Compose(filteredPane, catalog.Get), filteredCaption);
        Assert.AreNotEqual(caption, filteredCaption);
        Assert.DoesNotContain(catalog.Get("SelectionQueryEmpty"), filteredCaption);
        Assert.HasCount(1, fixture.Left.Tokens);
        Assert.HasCount(0, fixture.Right.Tokens);
    }

    /// <summary>Bounded and omitted listings keep the existing loaded-only qualifier.</summary>
    [TestMethod]
    [DataRow("bounded", 0)]
    [DataRow("complete", 2)]
    [DataRow("bounded", 2)]
    public async Task PresentWhenListingIsPartialNeverClaimsWholeDirectoryCountsAsync(string completeness, int omitted)
    {
        using PanePointerTestContext fixture = new();
        DirectoryListing listing = PaneListingTestContext.CreateListing(@"C:\partial", ["one"],
            completeness == "bounded" ? DirectoryListingCompleteness.Bounded : DirectoryListingCompleteness.Complete, omitted);
        await LoadAsync(fixture, listing);
        SelectionPickerOpen open = Open(fixture, SelectionSourceKind.VisibleItems);
        PanePresentation pane = PaneListingTestContext.Present(open.Source.Left);
        string caption = SelectionSourcePresenter.Present(open.Source, pane, PresentationResourceCatalog.English.Get);
        Assert.Contains("Loaded entries only", caption);
        Assert.Contains("Current visible items.", caption);
        Assert.Contains(@"C:\partial", caption);
        Assert.Contains("Names only; no recursive or file-content search",
            PresentationResourceCatalog.English.Get("SelectionPickerScope"));
        Assert.HasCount(1, open.Source.Candidates);
        Assert.HasCount(1, fixture.Left.Tokens);
    }

    /// <summary>Enter reveals a descendant without opening it. The scope stays independent of a long folder caption.</summary>
    [TestMethod]
    [DataRow("en-US", "parent folder", "Preview the selected", "pane filter")]
    [DataRow("ja-JP", "親フォルダー", "プレビューします", "一覧フィルター")]
    [DataRow("zh-Hans", "父文件夹", "预览选中的", "面板筛选")]
    public async Task ScopeWhenSearchingDescendantsDescribesPreviewAndRevealAsync(string locale, string parent, string preview, string filter)
    {
        PresentationResourceCatalog catalog = new(locale);
        using PanePointerTestContext fixture = new();
        string path = @"C:\" + new string('a', 180);
        await LoadAsync(fixture, PaneListingTestContext.CreateListing(path, ["sample"], DirectoryListingCompleteness.Complete, 0));
        SelectionPickerOpen open = Open(fixture, SelectionSourceKind.Descendants);
        SelectionPickerProjection projection = new(open.Source, catalog.Get);
        string scope = projection.Scope;
        Assert.Contains("Enter", scope);
        Assert.Contains(parent, scope);
        Assert.Contains(preview, scope);
        Assert.Contains("PNG", scope);
        Assert.Contains(filter, scope);
        Assert.DoesNotContain(path, scope);
        PanePresentation pane = PaneListingTestContext.Present(open.Source.Left);
        string caption = SelectionSourcePresenter.Present(open.Source, pane, catalog.Get);
        Assert.Contains(path, caption);
        Assert.Contains("NTFS", caption);
        Assert.DoesNotContain("Enter", caption);
        Close(fixture, open);

        SelectionPickerOpen visible = Open(fixture, SelectionSourceKind.VisibleItems);
        Assert.AreEqual(catalog.Get("SelectionPickerScope"), new SelectionPickerProjection(visible.Source, catalog.Get).Scope);
        Assert.HasCount(1, fixture.Left.Tokens);
    }

    /// <summary>Failed, cancelled and abandoned refreshes continue to name the retained listing.</summary>
    [TestMethod]
    [DataRow("failed")]
    [DataRow("cancelled")]
    [DataRow("abandoned")]
    public async Task PresentWhenRefreshDoesNotReplaceListingKeepsPreviousQualifierAsync(string outcome)
    {
        using PanePointerTestContext fixture = new();
        await LoadAsync(fixture, PaneListingTestContext.CreateMeasuredListing(@"C:\retained"));
        await RetainAsync(fixture, outcome);
        SelectionPickerOpen open = Open(fixture, SelectionSourceKind.VisibleItems);
        PanePresentation pane = PaneListingTestContext.Present(open.Source.Left);
        foreach (string locale in new[] { "en-US", "ja-JP", "zh-Hans" })
        {
            PresentationResourceCatalog catalog = new(locale);
            string caption = SelectionSourcePresenter.Present(open.Source, pane, catalog.Get);
            string counts = string.Format(CultureInfo.InvariantCulture, catalog.Get("PaneCountsFormat"), 2, 1, 0);
            string retained = string.Format(CultureInfo.InvariantCulture, catalog.Get("PaneCountsPreviousFormat"), counts);
            Assert.Contains(retained, caption);
            Assert.Contains(@"C:\retained", caption);
        }
        Assert.HasCount(3, open.Source.Candidates);
        Assert.HasCount(2, fixture.Left.Tokens);
    }

    /// <summary>Opposite and replacement snapshots with equal paths cannot supply source captions.</summary>
    [TestMethod]
    public async Task PresentWhenPaneIdentityDiffersRejectsBeforeResourceResolutionAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        PanePresentation before = PaneListingTestContext.Present(fixture.Session.Current.Panes.Right);
        fixture.Right.Enqueue(DirectoryReadOutcome.Succeeded(DualPaneTestContext.CreateListing(@"C:\pointer", ["a", "b"]), null));
        _ = await fixture.Session.NavigateAsync(PaneSide.Right, DualPaneTestContext.ParsePath(@"C:\pointer"), CancellationToken.None);
        _ = await fixture.HandleAsync(UserIntent.ActivateOtherPane);
        SelectionPickerOpen open = Open(fixture, SelectionSourceKind.VisibleItems);
        Assert.AreSame(PaneSide.Right, open.Source.Side);
        PanePresentation opposite = PaneListingTestContext.Present(open.Source.Left);
        PanePresentation current = PaneListingTestContext.Present(open.Source.Right);
        Assert.AreEqual(before.AddressText, current.AddressText);
        Assert.AreEqual(opposite.AddressText, current.AddressText);
        foreach (PanePresentation invalid in new[] { before, opposite })
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => SelectionSourcePresenter.Present(open.Source, invalid,
                _ => throw new AssertFailedException("A mismatched pane must not resolve a caption.")));
        }
        Assert.Contains(PaneCountsLine.Compose(current, PresentationResourceCatalog.English.Get),
            SelectionSourcePresenter.Present(open.Source, current, PresentationResourceCatalog.English.Get));
    }

    /// <summary>Catalog, bookmark and history totals describe captured sources, including repeated visits.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public async Task PresentWhenSourceKindChangesKeepsEachCapturedCountAsync(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        using PanePointerTestContext fixture = new();
        await LoadAsync(fixture, PaneListingTestContext.CreateListing(@"C:\first", [], DirectoryListingCompleteness.Complete, 0));
        await LoadAsync(fixture, PaneListingTestContext.CreateListing(@"C:\second", [], DirectoryListingCompleteness.Complete, 0));
        await LoadAsync(fixture, PaneListingTestContext.CreateListing(@"C:\first", [], DirectoryListingCompleteness.Complete, 0));
        SelectionSourceKind[] kinds = [SelectionSourceKind.Commands, SelectionSourceKind.Bookmarks, SelectionSourceKind.RecentLocations];
        string[] keys = ["SelectionSourceCommandsFormat", "SelectionSourceBookmarksFormat", "SelectionSourceRecentFormat"];
        for (int index = 0; index < kinds.Length; index++)
        {
            SelectionPickerOpen open = Open(fixture, kinds[index]);
            PanePresentation pane = PaneListingTestContext.Present(open.Source.Left);
            string caption = SelectionSourcePresenter.Present(open.Source, pane, catalog.Get);
            Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, catalog.Get(keys[index]), open.Source.Candidates.Count), caption);
            Assert.IsGreaterThan(0, caption.Length);
            Assert.DoesNotContain(catalog.Get("SelectionQueryEmpty"), caption);
            Close(fixture, open);
        }
        SelectionPickerOpen history = Open(fixture, SelectionSourceKind.RecentLocations);
        Assert.HasCount(3, history.Source.Candidates);
        Assert.HasCount(3, fixture.Left.Tokens);
        Assert.HasCount(0, fixture.Right.Tokens);
    }

    private static SelectionPickerOpen Open(PanePointerTestContext fixture, SelectionSourceKind kind)
    {
        return Assert.IsInstanceOfType<SelectionPickerOpen>(fixture.Session.Selection.OpenSelection(kind));
    }

    private static void Close(PanePointerTestContext fixture, SelectionPickerOpen open)
    {
        fixture.Session.Selection.CancelSelection(open);
        SelectionCancelling cancelling = Assert.IsInstanceOfType<SelectionCancelling>(fixture.Session.Current.Scopes.Selection);
        fixture.Session.Selection.CompleteSelectionCancellation(cancelling);
    }

    private static async Task LoadAsync(PanePointerTestContext fixture, DirectoryListing listing)
    {
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(listing, null));
        _ = await fixture.Session.NavigateAsync(PaneSide.Left, listing.Location, CancellationToken.None);
    }

    private static async Task RetainAsync(PanePointerTestContext fixture, string outcome)
    {
        if (outcome == "abandoned")
        {
            TaskCompletionSource<DirectoryReadOutcome> pending = fixture.Left.EnqueuePending();
            Task<CommanderSnapshot> refreshing = fixture.HandleAsync(UserIntent.Refresh);
            _ = await fixture.HandleAsync(UserIntent.Escape);
            _ = await refreshing;
            pending.SetResult(DirectoryReadOutcome.Cancelled());
            return;
        }
        fixture.Left.Enqueue(outcome == "failed"
            ? DirectoryReadOutcome.Failed(FileOperationFailureKind.AccessDenied) : DirectoryReadOutcome.Cancelled());
        _ = await fixture.HandleAsync(UserIntent.Refresh);
    }
}
