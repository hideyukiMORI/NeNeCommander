using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Bookmarks;
using NeNeCommander.Application.Commands;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Commands;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves the connected source menu and row projection preserve the existing source and action authority.</summary>
[TestClass]
public sealed class SelectionSourceConnectionTests
{
    /// <summary>The localized menu exposes five typed choices while F3 retains its visible-item request.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public void EntriesWhenSourceIsChosenPreservesClosedChoiceAndLocalizedLabels(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        CollectionAssert.AreEqual(new[] { SelectionSourceKind.VisibleItems, SelectionSourceKind.Bookmarks,
            SelectionSourceKind.RecentLocations, SelectionSourceKind.Commands, SelectionSourceKind.Descendants },
            SelectionPickerSourceMenu.Entries.Select(entry => entry.Source).ToArray());
        Assert.AreEqual(UserIntent.OpenSelectionPicker, SelectionPickerSourceMenu.Entries[0]);
        foreach (SelectionPickerOpening entry in SelectionPickerSourceMenu.Entries)
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(catalog.Get(SelectionPickerSourceMenu.LabelFor(entry.Source))));
            Assert.AreEqual(entry, UserIntent.OpenSelectionSource(entry.Source));
        }
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => UserIntent.OpenSelectionSource(null!));
    }

    /// <summary>Same-name bookmarks keep visible categories and exact paths without reading or navigating.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public async Task ObserveWhenBookmarksShareNameDistinguishesCategoryAndPreservesExactEntryAsync(string locale)
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        await AddBookmarksAsync(fixture);
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(fixture.Session.Selection.OpenSelection(SelectionSourceKind.Bookmarks));
        SelectionPickerViewState state = Observe(fixture, open, new PresentationResourceCatalog(locale));

        Assert.HasCount(2, state.Rows);
        Assert.AreNotEqual(state.Rows[0].Name, state.Rows[1].Name);
        Assert.Contains("Work", state.Rows[1].Name);
        Assert.Contains(new PresentationResourceCatalog(locale).Get("BookmarkUncategorized"), state.Rows[0].Name);
        Assert.AreEqual(@"C:\personal", state.Rows[0].Path);
        Assert.AreEqual(@"C:\work", state.Rows[1].Path);
        Assert.AreSame(open.Source.Candidates[1], state.Rows[1].Candidate);
        Assert.IsTrue(state.Select(state.Rows[1]));
        Assert.IsFalse(fixture.Session.Selection.CanPreviewSelection(open, state.Results!, state.Rows[1].Candidate));
        Assert.HasCount(1, fixture.Left.Tokens);
        Assert.HasCount(1, fixture.Right.Tokens);
    }

    /// <summary>Repeated visits remain separate rows even when their displayed paths compare equal.</summary>
    [TestMethod]
    public async Task ObserveWhenHistoryRepeatsLocationRetainsVisitIdentityAndOrderAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        foreach (string location in new[] { @"C:\next", @"C:\pointer" })
        {
            DirectoryListing listing = DualPaneTestContext.CreateListing(location, ["a"]);
            fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(listing, null));
            _ = await fixture.Session.NavigateAsync(PaneSide.Left, listing.Location, CancellationToken.None);
        }
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(fixture.Session.Selection.OpenSelection(SelectionSourceKind.RecentLocations));
        SelectionPickerViewState state = Observe(fixture, open, PresentationResourceCatalog.English);

        Assert.HasCount(3, state.Rows);
        Assert.AreEqual(@"C:\pointer", state.Rows[0].Name);
        Assert.AreEqual(@"C:\next", state.Rows[1].Name);
        Assert.AreEqual(state.Rows[0].Name, state.Rows[2].Name);
        Assert.AreNotSame(state.Rows[0].Candidate, state.Rows[2].Candidate);
        Assert.AreEqual(0, Assert.IsInstanceOfType<HistorySelectionCandidate>(state.Rows[2].Candidate).VisitIndex);
        Assert.IsTrue(state.Select(state.Rows[2]));
        Assert.IsFalse(fixture.Session.Selection.CanPreviewSelection(open, state.Results!, state.Rows[2].Candidate));
        Assert.HasCount(3, fixture.Left.Tokens);
    }

    /// <summary>Displayed command rows keep refusal details and use the existing qualified dispatch exactly once.</summary>
    [TestMethod]
    public async Task SubmitWhenCommandRowsAreDisplayedRejectsUnavailableAndDispatchesAvailableAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() =>
            context.Host.Open(SelectionSourceKind.Commands, source => new SelectionPickerProjection(source, PresentationResourceCatalog.English.Get).SearchText)));
        SelectionPickerViewState state = new(new SelectionPickerProjection(open.Source, PresentationResourceCatalog.English.Get));
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        state.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        Assert.AreEqual(open.Source.Candidates.Count, state.Rows.Count);
        SelectionPickerRow unavailable = state.Rows.First(row => row.Candidate is CommandSelectionCandidate command && command.Command.Availability != CommandAvailability.Available);
        Assert.IsFalse(string.IsNullOrWhiteSpace(unavailable.Path));
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.Submit(unavailable.Open, unavailable.Results, unavailable.Candidate, context)));
        SelectionPickerRow chosen = state.Rows.Single(row => row.Candidate is CommandSelectionCandidate command && command.Command.Intent == UserIntent.SelectAll);
        Assert.Contains(PresentationResourceCatalog.English.Get(CommandLabelCatalog.LabelFor(UserIntent.SelectAll).ResourceKey), chosen.Name);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(chosen.Open, chosen.Results, chosen.Candidate, context)));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        Assert.HasCount(2, Assert.IsInstanceOfType<PaneContentListed>(context.Commander.Current.Panes.Left.Content).State.Selection);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.Submit(chosen.Open, chosen.Results, chosen.Candidate, context)));
        Assert.HasCount(0, context.Port.Requests);
        Assert.HasCount(0, context.Launcher.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    private static SelectionPickerViewState Observe(PanePointerTestContext fixture, SelectionPickerOpen open, PresentationResourceCatalog catalog)
    {
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(fixture.Session.Selection.PublishSelection(
            open, open.Query, open.Source.Candidates, SelectionResultStatus.Complete));
        SelectionPickerViewState state = new(new SelectionPickerProjection(open.Source, catalog.Get));
        state.Observe(new SelectionObservation(open, new SelectionQueryReady(results), new SelectionPreviewAbsent()));
        return state;
    }

    private static async Task AddBookmarksAsync(PanePointerTestContext fixture)
    {
        _ = await fixture.HandleAsync(UserIntent.OpenBookmarks);
        _ = await fixture.HandleAsync(UserIntent.ManageBookmarks(BookmarkEditorAction.BeginAddCategory));
        _ = await fixture.HandleAsync(UserIntent.ManageBookmarks(BookmarkEditorAction.UpdateCategory("Work")));
        _ = await fixture.HandleAsync(UserIntent.ManageBookmarks(BookmarkEditorAction.Save));
        BookmarkCategoryName category = Assert.IsInstanceOfType<BookmarkCategoryNameAccepted>(BookmarkCategoryName.Parse("Work")).Name;
        await AddBookmarkAsync(fixture, @"C:\personal", BookmarkCategoryFilter.Uncategorized);
        await AddBookmarkAsync(fixture, @"C:\work", BookmarkCategoryFilter.For(category));
        _ = await fixture.HandleAsync(UserIntent.Escape);
    }

    private static async Task AddBookmarkAsync(PanePointerTestContext fixture, string path, BookmarkCategoryFilter category)
    {
        _ = await fixture.HandleAsync(UserIntent.ManageBookmarks(BookmarkEditorAction.BeginAddBookmark));
        _ = await fixture.HandleAsync(UserIntent.ManageBookmarks(BookmarkEditorAction.UpdateBookmark(new BookmarkDraft("Shared name", path, category, null))));
        _ = await fixture.HandleAsync(UserIntent.ManageBookmarks(BookmarkEditorAction.Save));
    }
}
