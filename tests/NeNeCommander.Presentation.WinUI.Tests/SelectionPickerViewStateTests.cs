using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves view rows preserve query identity without acquiring admission authority.</summary>
[TestClass]
public sealed class SelectionPickerViewStateTests
{
    /// <summary>Current pane focus initializes once and native/view moves stay within current rows.</summary>
    [TestMethod]
    public async Task ObserveWhenResultsAreCurrentPreservesSelectionAndBoundsAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        _ = context.Dispatcher.Invoke(() => context.Forward(UserIntent.MoveNext));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        SelectionPickerOpen open = context.Open();
        SelectionPickerViewState state = new(new SelectionPickerProjection(open.Source, PresentationResourceCatalog.English.Get));
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        state.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        Assert.HasCount(2, state.Rows);
        Assert.AreEqual("beta.txt", state.Selected?.Name);
        state.MoveNext();
        Assert.AreSame(state.Rows[1], state.Selected);
        state.MovePrevious();
        state.MovePrevious();
        Assert.AreSame(state.Rows[0], state.Selected);
        state.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        Assert.AreSame(state.Rows[0], state.Selected);
        Assert.IsTrue(state.Select(state.Rows[1]));
        Assert.AreEqual(@"C:\selection-left\beta.txt", state.Selected?.Path);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>A new query clears old rows immediately and never upgrades a stale native callback.</summary>
    [TestMethod]
    public async Task ObserveWhenQueryChangesRejectsOldRowsAndShowsOnlyCurrentResultsAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen open = context.Open();
        SelectionPickerViewState state = new(new SelectionPickerProjection(open.Source, PresentationResourceCatalog.English.Get));
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        state.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        SelectionPickerRow old = state.Rows[0];
        SelectionPickerOpen changed = Assert.IsInstanceOfType<SelectionPickerOpen>(
            context.Dispatcher.Invoke(() => context.Host.Query(open, "beta")));
        state.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        Assert.HasCount(0, state.Rows);
        Assert.IsNull(state.Selected);
        Assert.IsFalse(state.Select(old));
        await context.Dispatcher.UntilAsync(() => ReferenceEquals(context.Host.Results?.Query, changed.Query));
        state.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        Assert.HasCount(1, state.Rows);
        Assert.AreEqual("beta.txt", state.Selected?.Name);
        Assert.IsFalse(state.Select(old));
        Assert.IsFalse(state.Select(new SelectionPickerRow(changed, state.Results!, state.Rows[0].Candidate, new SelectionPickerProjection(changed.Source, PresentationResourceCatalog.English.Get))));
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>Pending admission and cancellation retain source identity but revoke selectable rows.</summary>
    [TestMethod]
    public async Task ObserveWhenActionDrainsRetainsOnlyOriginalSurfaceOwnershipAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> read = new();
        context.Port.Read = (_, _) => read.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        SelectionPickerOpen open = context.Open();
        SelectionPickerViewState state = new(new SelectionPickerProjection(open.Source, PresentationResourceCatalog.English.Get));
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        state.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        SelectionPickerRow row = state.Rows[0];
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(row.Open, row.Results, row.Candidate, context)));
        PendingSelectionAction pending = Assert.IsInstanceOfType<PendingSelectionAction>(context.Host.State);
        Assert.AreSame(open.Source, pending.Source);
        PresentationResourceCatalog catalog = PresentationResourceCatalog.English;
        Assert.AreEqual(catalog.Get("SelectionActionWaiting"),
            SelectionQueryPresenter.Status(context.Dispatcher.Invoke(context.Host.Observe), catalog.Get));
        state.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        Assert.IsTrue(state.Owns(pending));
        Assert.HasCount(0, state.Rows);
        Assert.IsFalse(state.Select(row));
        Assert.IsTrue(context.Dispatcher.Invoke(context.Escape));
        SelectionCancelling cancelling = Assert.IsInstanceOfType<SelectionCancelling>(context.Host.State);
        Assert.AreSame(open.Source, cancelling.Source);
        Assert.IsTrue(state.Owns(cancelling));
        read.SetResult(ContentPreviewReadOutcome.Cancelled());
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        Assert.IsFalse(state.Owns(context.Host.State));
        Assert.HasCount(0, context.Launcher.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>A later picker cannot become the owner of an old view, even with the same pane/query.</summary>
    [TestMethod]
    public async Task ObserveWhenPickerReopensRejectsPreviousSourceAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen open = context.Open();
        SelectionPickerViewState state = new(new SelectionPickerProjection(open.Source, PresentationResourceCatalog.English.Get));
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        state.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        SelectionPickerRow old = state.Rows[0];
        Assert.IsTrue(context.Dispatcher.Invoke(context.Escape));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        SelectionPickerOpen reopened = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        state.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        Assert.AreNotSame(open.Source, reopened.Source);
        Assert.IsFalse(state.Owns(reopened));
        Assert.IsNull(state.Open);
        Assert.HasCount(0, state.Rows);
        Assert.IsFalse(state.Select(old));
        await context.Dispatcher.CompleteAsync(context.Stop());
    }
}
