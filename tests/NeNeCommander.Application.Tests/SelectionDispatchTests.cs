using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Exercises picker completion through the owning session and its normal pane and command routes.</summary>
[TestClass]
public sealed class SelectionDispatchTests
{
    /// <summary>One command switches sides once even when its completed action is presented again.</summary>
    [TestMethod]
    public async Task CompleteSelectionWhenCommandSwitchesPaneDispatchesOnceAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        CommanderSession session = context.Session;
        Assert.AreSame(PaneSide.Left, session.Current.Panes.ActiveSide);
        SelectionPickerOpen open = Open(session, SelectionSourceKind.Commands);
        CommandSelectionCandidate item = open.Source.Candidates.OfType<CommandSelectionCandidate>()
            .Single(row => row.Command.Intent == UserIntent.ActivateOtherPane);

        await CompleteTwiceAsync(session, open, item);

        Assert.AreSame(PaneSide.Right, session.Current.Panes.ActiveSide);
        Assert.HasCount(1, context.Panes.Left.Requests);
        Assert.HasCount(1, context.Panes.Right.Requests);
    }

    /// <summary>A visible folder opens through the active pane without a second navigation or passive read.</summary>
    [TestMethod]
    public async Task CompleteSelectionWhenVisibleFolderChosenOpensExactFolderOnceAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.Panes.ListBothAsync(DualPaneSessionTestContext.Listing(@"C:\left",
            ("sub", DirectoryEntryKind.Directory)), CommanderContextTestContext.Listing(@"C:\right"));
        CommanderSession session = context.Session;
        PaneSnapshot passive = session.Current.Panes.Right;
        SelectionPickerOpen open = Open(session, SelectionSourceKind.VisibleItems);
        PaneSelectionCandidate item = Assert.IsInstanceOfType<PaneSelectionCandidate>(open.Source.Candidates.Single());
        DirectoryListing listing = CommanderContextTestContext.Listing(@"C:\left\sub");
        context.Panes.Left.Enqueue(DirectoryReadOutcome.Succeeded(listing, null));

        await CompleteTwiceAsync(session, open, item);

        Assert.HasCount(2, context.Panes.Left.Requests);
        Assert.AreEqual(item.Entry.Path, context.Panes.Left.Requests[1].Location);
        Assert.AreSame(listing, Assert.IsInstanceOfType<PaneContentListed>(session.Current.Panes.Left.Content).Listing);
        Assert.AreSame(passive, session.Current.Panes.Right);
    }

    /// <summary>Reading a current result's parent brackets the read with two checks of the captured file.</summary>
    [TestMethod]
    public async Task CompleteSelectionWhenDescendantIsCurrentFocusesVerifiedChildAsync()
    {
        Descendants port = new();
        using CommanderContextTestContext context = CommanderContextTestContext.Create(port);
        await context.ListBothAsync();
        CommanderSession session = context.Session;
        PaneSnapshot passive = session.Current.Panes.Right;
        SelectionPickerOpen open = await CaptureAsync(session);
        DescendantSelectionCandidate item = Assert.IsInstanceOfType<DescendantSelectionCandidate>(open.Source.Candidates.Single());
        context.Panes.Left.Enqueue(DirectoryReadOutcome.Succeeded(CommanderContextTestContext.Listing(@"C:\left\sub"), null));

        await CompleteTwiceAsync(session, open, item);

        Assert.AreSame(passive, session.Current.Panes.Right);
        Assert.AreEqual(2, port.Checks);
        Assert.HasCount(2, context.Panes.Left.Requests);
        Assert.AreSame(item.Entry, Assert.IsInstanceOfType<DescendantParentReadRequest>(context.Panes.Left.Requests[1]).Entry);
        PaneState state = CommanderContextTestContext.StateOf(session.Current.Panes.Left);
        Assert.AreEqual(item.Entry.Path.Parent, state.Location);
        Assert.AreEqual(item.Entry.Path, state.FocusItem);
    }

    /// <summary>Replacing the captured child prevents any parent read and keeps both original panes.</summary>
    [TestMethod]
    public async Task CompleteSelectionWhenDescendantWasReplacedDoesNotReadParentAsync()
    {
        Descendants port = new();
        using CommanderContextTestContext context = CommanderContextTestContext.Create(port);
        await context.ListBothAsync();
        CommanderSession session = context.Session;
        PaneSnapshot before = session.Current.Panes.Left;
        PaneSnapshot passive = session.Current.Panes.Right;
        SelectionPickerOpen open = await CaptureAsync(session);
        port.ReplaceTarget();

        await CompleteTwiceAsync(session, open, open.Source.Candidates.Single());

        Assert.AreEqual(1, port.Checks);
        Assert.HasCount(1, context.Panes.Left.Requests);
        Assert.AreSame(before, session.Current.Panes.Left);
        Assert.AreSame(passive, session.Current.Panes.Right);
    }

    private static async Task<SelectionPickerOpen> CaptureAsync(CommanderSession session)
    {
        SelectionPickerOpen open = Open(session, SelectionSourceKind.Descendants);
        Assert.IsNotNull(await session.Selection.CaptureDescendantsAsync(open.Source, CancellationToken.None));
        return open;
    }

    private static SelectionPickerOpen Open(CommanderSession session, SelectionSourceKind kind)
    {
        return Assert.IsInstanceOfType<SelectionPickerOpen>(session.Selection.OpenSelection(kind));
    }

    private static SelectionResults Publish(CommanderSession session, SelectionPickerOpen open, SelectionCandidate item)
    {
        return Assert.IsInstanceOfType<SelectionResults>(session.Selection.PublishSelection(open, open.Query,
            [item], SelectionResultStatus.Complete));
    }

    private static async Task CompleteTwiceAsync(CommanderSession session, SelectionPickerOpen open, SelectionCandidate item)
    {
        SelectionResults results = Publish(session, open, item);
        if (item is DescendantSelectionCandidate)
        {
            Assert.IsFalse(session.Selection.CanPreviewSelection(open, results, item));
        }
        PendingSelectionAction pending = Assert.IsInstanceOfType<PendingSelectionAction>(session.Selection.BeginSelection(open, results, item));
        CommanderSnapshot first = await session.CompleteSelectionAsync(pending, new RecordingCommanderObserver(), CancellationToken.None);
        _ = Assert.IsInstanceOfType<SelectionClosed>(first.Scopes.Selection);
        CommanderSnapshot again = await session.CompleteSelectionAsync(pending, new RecordingCommanderObserver(), CancellationToken.None);
        Assert.AreSame(first.Panes.ActiveSide, again.Panes.ActiveSide);
        Assert.AreSame(first.Panes.Left, again.Panes.Left);
        Assert.AreSame(first.Panes.Right, again.Panes.Right);
    }

    private sealed class Descendants : IDescendantSearchPort
    {
        private FileObjectIdentity _identity = FileObjectIdentity.Create("file");
        private DescendantEntry? _entry;

        internal void ReplaceTarget()
        {
            _identity = FileObjectIdentity.Create("replacement");
        }

        internal int Checks { get; private set; }

        public Task<DescendantListing> CaptureAsync(WindowsLocalPath root, HiddenItemVisibility visibility, Action<DescendantListing> publish, CancellationToken cancellationToken)
        {
            WindowsLocalPath path = Assert.IsInstanceOfType<WindowsLocalPath>(PaneSessionTestContext.ParsePath(@"C:\left\sub\b.txt"));
            _entry = DescendantEntry.Create(root, path, FileObjectIdentity.Create("root"), _identity);
            return Task.FromResult(DescendantListing.Capture(root, [_entry]));
        }

        public Task<bool> IsCurrentAsync(DescendantEntry entry, CancellationToken cancellationToken)
        {
            Assert.AreSame(_entry, entry);
            Checks++;
            return Task.FromResult(entry.Identity == _identity);
        }
    }
}
