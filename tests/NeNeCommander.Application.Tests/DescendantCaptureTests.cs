using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Search;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>One provider invocation owns the current source across edits, reentry and late completion.</summary>
[TestClass]
public sealed class DescendantCaptureTests
{
    /// <summary>A second caller must not replace a pending walk with its earlier response.</summary>
    [TestMethod]
    [DataRow("reentrant")]
    [DataRow("edited")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task CaptureDescendantsAsyncWhenAlreadyPendingRejectsSecondStartAsync(string timing)
    {
        PendingPort port = new();
        using CommanderContextTestContext fixture = CommanderContextTestContext.Create(port);
        await fixture.ListBothAsync();
        CommanderSelectionCommands commands = fixture.Session.Selection;
        SelectionPickerOpen open = Open(commands);
        Task<SelectionRankingSource?>? duplicate = null;
        if (timing == "reentrant")
        {
            port.Starting = () => duplicate = commands.CaptureDescendantsAsync(open.Source, CancellationToken.None);
        }

        Task<SelectionRankingSource?> first = commands.CaptureDescendantsAsync(open.Source, CancellationToken.None);
        SelectionPickerOpen changed = Assert.IsInstanceOfType<SelectionPickerOpen>(commands.ChangeSelectionQuery(open, "edited"));
        duplicate ??= commands.CaptureDescendantsAsync(changed.Source, CancellationToken.None);
        bool immediate = duplicate.IsCompletedSuccessfully;
        port.Complete();

        SelectionRankingSource? accepted = await first;
        SelectionRankingSource? other = await duplicate;
        Assert.AreEqual(1, port.Count);
        Assert.IsTrue(immediate);
        Assert.IsNull(other);
        Assert.IsNotNull(accepted);
        Assert.AreSame(open.Source, accepted.Source);
        Assert.AreSame(changed, commands.ReconcileSelection());
        Assert.HasCount(1, changed.Source.Candidates);
        Assert.IsNull(await commands.CaptureDescendantsAsync(changed.Source, CancellationToken.None));
        Assert.AreEqual(1, port.Count);
    }

    /// <summary>Cancellation before admission cannot start a provider or consume the one available walk.</summary>
    [TestMethod]
    public async Task CaptureDescendantsAsyncWhenPreCancelledLeavesSourceAvailableAsync()
    {
        PendingPort port = new();
        using CommanderContextTestContext fixture = CommanderContextTestContext.Create(port);
        await fixture.ListBothAsync();
        CommanderSelectionCommands commands = fixture.Session.Selection;
        SelectionPickerOpen open = Open(commands);

        Task<SelectionRankingSource?> cancelled = commands.CaptureDescendantsAsync(open.Source, new CancellationToken(true));
        int starts = port.Count;
        Task<SelectionRankingSource?> current = commands.CaptureDescendantsAsync(open.Source, CancellationToken.None);
        port.Complete();

        Assert.IsNull(await cancelled);
        Assert.IsNotNull(await current);
        Assert.AreEqual(0, starts);
        Assert.AreEqual(1, port.Count);
        Assert.HasCount(1, open.Source.Candidates);
    }

    /// <summary>Close and reopen at the same folder. Only the new source may accept a result.</summary>
    [TestMethod]
    public async Task CaptureDescendantsAsyncWhenReopenedRetiresOriginalSourceAsync()
    {
        PendingPort port = new();
        using CommanderContextTestContext fixture = CommanderContextTestContext.Create(port);
        await fixture.ListBothAsync();
        CommanderSelectionCommands commands = fixture.Session.Selection;
        SelectionPickerOpen original = Open(commands);
        Task<SelectionRankingSource?> old = commands.CaptureDescendantsAsync(original.Source, CancellationToken.None);
        commands.CancelSelection(original);
        port.Complete();
        Assert.IsNull(await old);
        commands.CompleteSelectionCancellation(Assert.IsInstanceOfType<SelectionCancelling>(commands.ReconcileSelection()));
        SelectionPickerOpen current = Open(commands);

        Assert.IsNull(await commands.CaptureDescendantsAsync(original.Source, CancellationToken.None));
        SelectionRankingSource? next = await commands.CaptureDescendantsAsync(current.Source, CancellationToken.None);

        Assert.IsNotNull(next);
        Assert.AreSame(current.Source, next.Source);
        Assert.AreNotSame(original.Source, current.Source);
        Assert.HasCount(0, original.Source.Candidates);
        Assert.AreSame(SelectionResultStatus.TraversalLimit, current.Source.TraversalStatus);
        Assert.AreEqual(2, port.Count);
    }

    /// <summary>Capturing requires the right source type, scope and original active pane.</summary>
    [TestMethod]
    [DataRow("visible")]
    [DataRow("pane")]
    [DataRow("closed")]
    public async Task CaptureDescendantsAsyncWhenUnownedSkipsProviderAsync(string scenario)
    {
        PendingPort port = new();
        using CommanderContextTestContext fixture = CommanderContextTestContext.Create(port);
        await fixture.ListBothAsync();
        CommanderSelectionCommands commands = fixture.Session.Selection;
        SelectionPickerOpen open = scenario == "visible"
            ? Assert.IsInstanceOfType<SelectionPickerOpen>(commands.OpenSelection(SelectionSourceKind.VisibleItems)) : Open(commands);
        if (scenario == "pane")
        {
            _ = await fixture.Panes.Panes.HandleAsync(UserIntent.ActivateOtherPane, RecordingDualPaneObserver.Create(), CancellationToken.None);
        }
        if (scenario == "closed")
        {
            commands.StopSelection();
        }

        Task<SelectionRankingSource?> refused = commands.CaptureDescendantsAsync(open.Source, CancellationToken.None);
        if (port.Count != 0)
        {
            port.Complete();
        }

        Assert.IsNull(await refused);
        Assert.AreEqual(0, port.Count);
        Assert.HasCount(0, fixture.Panes.Port.Calls);
    }

    /// <summary>Neither an unsolicited listing nor a second completion may replace this source.</summary>
    [TestMethod]
    public async Task AcceptListingWhenOutsideClaimRefusesUnsolicitedCompletionAsync()
    {
        PendingPort port = new();
        using CommanderContextTestContext fixture = CommanderContextTestContext.Create(port);
        await fixture.ListBothAsync();
        CommanderSelectionCommands commands = fixture.Session.Selection;
        SelectionPickerOpen open = Open(commands);
        SelectionContext context = commands.CaptureContext(fixture.Panes.Panes.Current);
        DescendantListing foreign = DescendantListing.Refused(SelectionResultStatus.TraversalLimit);

        Assert.IsFalse(fixture.Palette.AcceptListing(open.Source, foreign, context));
        Task<SelectionRankingSource?> first = commands.CaptureDescendantsAsync(open.Source, CancellationToken.None);
        port.Complete();
        Assert.IsNotNull(await first);
        Assert.IsFalse(fixture.Palette.AcceptListing(open.Source, foreign, context));

        Assert.AreSame(SelectionResultStatus.Complete, open.Source.TraversalStatus);
        Assert.HasCount(1, open.Source.Candidates);
        Assert.AreEqual(1, port.Count);
    }

    /// <summary>The provider cannot publish from a different folder or after cancellation.</summary>
    [TestMethod]
    [DataRow("wrong-root")]
    [DataRow("cancelled")]
    [DataRow("late")]
    [DataRow("unexpected")]
    public async Task CaptureDescendantsAsyncWhenCompletionIsInvalidCannotRetryInPlaceAsync(string scenario)
    {
        using CancellationTokenSource stop = new();
        PendingPort port = new();
        using CommanderContextTestContext fixture = CommanderContextTestContext.Create(port);
        await fixture.ListBothAsync();
        CommanderSelectionCommands commands = fixture.Session.Selection;
        SelectionPickerOpen open = Open(commands);
        Task<SelectionRankingSource?> first = commands.CaptureDescendantsAsync(open.Source, stop.Token);
        if (scenario is "cancelled" or "late")
        {
            stop.Cancel();
        }
        if (scenario is "cancelled" or "unexpected")
        {
            port.Cancel();
        }
        else
        {
            port.Complete(scenario == "wrong-root" ? Assert.IsInstanceOfType<WindowsLocalPath>(
                CommanderContextTestContext.Listing(@"C:\elsewhere").Location) : null);
        }

        await AssertCompletionAsync(first, open.Source, scenario);
        Assert.IsNull(await commands.CaptureDescendantsAsync(open.Source, CancellationToken.None));
        Assert.AreEqual(1, port.Count);
        Assert.HasCount(0, open.Source.Candidates);
    }

    /// <summary>The provider owns individual faults. A separate release failure must reach the ranking lane even after Escape.</summary>
    [TestMethod]
    [DataRow("one")]
    [DataRow("two")]
    [DataRow("escape")]
    public async Task CaptureDescendantsAsyncWhenProviderFaultsPreservesEachCauseAsync(string scenario)
    {
        using CancellationTokenSource stop = new();
        PendingPort port = new();
        using CommanderContextTestContext fixture = CommanderContextTestContext.Create(port);
        await fixture.ListBothAsync();
        CommanderSelectionCommands commands = fixture.Session.Selection;
        SelectionPickerOpen open = Open(commands);
        Task<SelectionRankingSource?> pending = commands.CaptureDescendantsAsync(open.Source, stop.Token);
        InvalidOperationException read = new("Provider read");
        if (scenario == "one")
        {
            port.Fail([read]);
            Assert.AreSame(read, await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => pending));
        }
        else
        {
            if (scenario == "escape")
            {
                stop.Cancel();
            }
            Exception first = stop.IsCancellationRequested ? new OperationCanceledException(stop.Token) : read;
            InvalidOperationException release = new("Provider release");
            port.Fail([first, release]);
            AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(() => pending);
            CollectionAssert.AreEqual(new[] { first, release }, actual.InnerExceptions);
        }
        Assert.IsNull(open.Source.TraversalStatus);
        Assert.IsEmpty(open.Source.Candidates);
        Assert.IsNull(await commands.CaptureDescendantsAsync(open.Source, CancellationToken.None));
        Assert.AreEqual(1, port.Count);
    }

    private static async Task AssertCompletionAsync(Task<SelectionRankingSource?> first, SelectionSource source, string scenario)
    {
        if (scenario == "wrong-root")
        {
            Assert.IsNotNull(await first);
            Assert.AreSame(SelectionResultStatus.TraversalFailed, source.TraversalStatus);
            return;
        }
        if (scenario == "unexpected")
        {
            _ = await Assert.ThrowsExactlyAsync<TaskCanceledException>(() => first);
        }
        else
        {
            Assert.IsNull(await first);
        }
        Assert.IsNull(source.TraversalStatus);
    }

    private static SelectionPickerOpen Open(CommanderSelectionCommands commands)
    {
        return Assert.IsInstanceOfType<SelectionPickerOpen>(commands.OpenSelection(SelectionSourceKind.Descendants));
    }

    private sealed class PendingPort : IDescendantSearchPort
    {
        private readonly TaskCompletionSource<DescendantListing> _first = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private WindowsLocalPath? _root;
        internal int Count { get; private set; }
        internal Action? Starting { get; set; }

        public Task<DescendantListing> CaptureAsync(WindowsLocalPath root, HiddenItemVisibility visibility, Action<DescendantListing> publish, CancellationToken cancellationToken)
        {
            if (++Count != 1)
            {
                return Task.FromResult(DescendantListing.Refused(SelectionResultStatus.TraversalLimit));
            }
            _root = root;
            Starting?.Invoke();
            return _first.Task;
        }

        internal void Fail(Exception[] failures)
        {
            _first.SetException(failures);
        }

        internal void Cancel()
        {
            _first.SetCanceled();
        }

        internal void Complete(WindowsLocalPath? other = null)
        {
            WindowsLocalPath root = other ?? Assert.IsInstanceOfType<WindowsLocalPath>(_root);
            WindowsLocalPath child = Assert.IsInstanceOfType<WindowsLocalPath>(Assert.IsInstanceOfType<PathParseSuccess>(root.Child("one")).Path);
            DescendantEntry row = DescendantEntry.Create(root, child, FileObjectIdentity.Create("root"), FileObjectIdentity.Create("one"));
            _first.SetResult(DescendantListing.Capture(root, [row]));
        }

        public Task<bool> IsCurrentAsync(DescendantEntry entry, CancellationToken cancellationToken)
        {
            throw new InvalidOperationException("Capture cannot reveal an entry.");
        }
    }
}
