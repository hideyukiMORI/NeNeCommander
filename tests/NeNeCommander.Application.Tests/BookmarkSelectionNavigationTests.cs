using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Bookmarks;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves configured bookmark candidates retain exact entry authority through canonical navigation.</summary>
[TestClass]
public sealed class BookmarkSelectionNavigationTests
{
    /// <summary>The selected captured entry navigates only its active pane, once, without preview or settings writes.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    [DataRow("left")]
    [DataRow("right")]
    public async Task CompleteSelectionWhenBookmarkIsCurrentNavigatesCapturedPaneOnceAsync(string sideName)
    {
        bool rightSide = sideName == "right";
        ScriptedDirectoryReadPort left = ScriptedDirectoryReadPort.Create();
        ScriptedDirectoryReadPort right = ScriptedDirectoryReadPort.Create();
        using FileOperationGateway gateway = CommanderSessionTestValues.CreateGateway();
        BookmarkEntry entry = CommanderSessionTestValues.Entry("Destination", @"C:\target", null);
        UserSettings settings = UserSettings.Create(DisplayPreferences.Default, CommanderSessionTestValues.Catalog(entry), PaneSortPreferences.Default, null);
        ScriptedSettingsStore store = new(SettingsReadOutcome.Read(settings));
        CommanderSession session = new CommanderSessionTestComposition(left, right, gateway, store).CreateSession(SettingsReadOutcome.Read(settings));
        await ListBothAsync(session, left, right);
        if (rightSide)
        {
            _ = await session.HandleAsync(UserIntent.ActivateOtherPane, new RecordingCommanderObserver(), CancellationToken.None);
        }
        PaneSide active = rightSide ? PaneSide.Right : PaneSide.Left;
        PaneSide passive = rightSide ? PaneSide.Left : PaneSide.Right;
        PaneSnapshot retained = session.Current.Panes.Of(passive);
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(session.Selection.OpenSelection(SelectionSourceKind.Bookmarks));
        BookmarkSelectionCandidate candidate = Assert.IsInstanceOfType<BookmarkSelectionCandidate>(open.Source.Candidates[0]);
        Assert.AreSame(entry, candidate.Entry);
        Assert.AreEqual(new BookmarkKey(entry.Category, entry.Name), candidate.Key);
        Assert.IsNull(session.Selection.PublishSelection(open, open.Query, [candidate with { }], SelectionResultStatus.Complete));
        SelectionResults result = Assert.IsInstanceOfType<SelectionResults>(session.Selection.PublishSelection(open, open.Query, [candidate], SelectionResultStatus.Complete));
        Assert.IsFalse(session.Selection.CanPreviewSelection(open, result, candidate));
        PendingSelectionAction pending = Assert.IsInstanceOfType<PendingSelectionAction>(session.Selection.BeginSelection(open, result, candidate));
        ScriptedDirectoryReadPort selected = rightSide ? right : left;
        DirectoryListing target = CommanderSessionTestValues.EmptyListing(entry.Path.Value.CanonicalText);
        selected.Enqueue(DirectoryReadOutcome.Succeeded(target, null));

        CommanderSnapshot after = await session.CompleteSelectionAsync(pending, new RecordingCommanderObserver(), CancellationToken.None);
        _ = await session.CompleteSelectionAsync(pending, new RecordingCommanderObserver(), CancellationToken.None);

        Assert.AreSame(entry.Path.Value, selected.Requests[^1].Location);
        Assert.AreSame(target, Assert.IsInstanceOfType<PaneContentListed>(after.Panes.Of(active).Content).Listing);
        Assert.AreSame(retained, after.Panes.Of(passive));
        Assert.HasCount(2, selected.Requests);
        Assert.HasCount(1, (rightSide ? left : right).Requests);
        Assert.IsEmpty(store.Writes);
        _ = Assert.IsInstanceOfType<SelectionClosed>(after.Scopes.Selection);
    }

    private static async Task ListBothAsync(CommanderSession session, ScriptedDirectoryReadPort left, ScriptedDirectoryReadPort right)
    {
        DirectoryListing initial = CommanderSessionTestValues.EmptyListing(@"C:\start");
        left.Enqueue(DirectoryReadOutcome.Succeeded(initial, null));
        right.Enqueue(DirectoryReadOutcome.Succeeded(initial, null));
        _ = await session.NavigateAsync(PaneSide.Left, initial.Location, CancellationToken.None);
        _ = await session.NavigateAsync(PaneSide.Right, initial.Location, CancellationToken.None);
    }

    /// <summary>An equal replacement settings snapshot revokes a pending bookmark while leaving panes unchanged.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task ConsumeWhenSettingsIdentityChangesRefusesPendingBookmarkAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        BookmarkEntry entry = CommanderSessionTestValues.Entry("Destination", @"C:\target", null);
        UserSettings settings = UserSettings.Create(DisplayPreferences.Default, CommanderSessionTestValues.Catalog(entry), PaneSortPreferences.Default, null);
        SelectionContext original = SelectionContext.Create(context.Session.Current.Panes, settings, InteractionOwnership.ScopeOwnsInput);
        SelectionSession selection = new();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(selection.OpenPicker(SelectionSourceKind.Bookmarks, original));
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(selection.Publish(open, SelectionResults.Create(open.Query, open.Source.Candidates, SelectionResultStatus.Complete), original));
        PendingSelectionAction pending = Assert.IsInstanceOfType<PendingSelectionAction>(selection.Begin(open, results, open.Source.Candidates[0], original));
        UserSettings replacement = settings with { };
        SelectionContext current = SelectionContext.Create(original.Panes, replacement, InteractionOwnership.ScopeOwnsInput);
        Assert.AreEqual(settings, replacement);
        Assert.AreNotSame(settings, replacement);

        Assert.IsNull(selection.Consume(pending, current));

        _ = Assert.IsInstanceOfType<SelectionClosed>(selection.Current);
        Assert.IsNull(selection.CurrentResults);
        SelectionPickerOpen fresh = Assert.IsInstanceOfType<SelectionPickerOpen>(selection.OpenPicker(SelectionSourceKind.Bookmarks, current));
        Assert.AreNotSame(open.Source, fresh.Source);
        Assert.AreSame(entry, Assert.IsInstanceOfType<BookmarkSelectionCandidate>(fresh.Source.Candidates[0]).Entry);
        Assert.HasCount(1, context.Panes.Left.Requests);
        Assert.HasCount(1, context.Panes.Right.Requests);
    }
}
