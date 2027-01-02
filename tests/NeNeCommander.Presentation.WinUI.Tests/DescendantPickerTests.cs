using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Exercises the shared picker, ranking lane and reveal with controlled provider completion.</summary>
[TestClass]
public sealed class DescendantPickerTests
{
    /// <summary>Only the latest query ranks the single capture, then Enter reveals without launching.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow("last")]
    [DataRow("replacement")]
    public async Task SubmitWhenQueryChangesDuringCaptureValidatesAndRevealsOnlyCurrentTargetAsync(string observedIdentity)
    {
        bool current = observedIdentity == "last";
        ControlledPort port = new() { ObservedIdentity = FileObjectIdentity.Create(observedIdentity) };
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen initial = Open(context);
        await context.Dispatcher.UntilAsync(() => port.Count == 1);
        SelectionPickerOpen changed = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Query(initial, "absent")));
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Query(changed, "same")));
        Assert.IsFalse(port.Token.IsCancellationRequested);
        port.Complete();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.AreSame(open.Query, results.Query);
        Assert.HasCount(2, results.Candidates);
        DescendantSelectionCandidate selected = Assert.IsInstanceOfType<DescendantSelectionCandidate>(results.Candidates[1]);
        PresentationResourceCatalog resources = new("ja-JP");
        SelectionPickerProjection projection = new(open.Source, resources.Get);
        Assert.AreEqual(@"two\same.txt", projection.Detail(selected));
        Assert.IsFalse(context.Commander.Selection.CanPreviewSelection(open, results, selected));
        context.EnqueueReveal(@"C:\selection-left\two", ["aaa.txt", "same.txt"]);

        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, selected, context)));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        PaneState state = Assert.IsInstanceOfType<PaneContentListed>(context.Commander.Current.Panes.Left.Content).State;
        Assert.AreEqual(current ? @"C:\selection-left\two" : @"C:\selection-left", state.Location.CanonicalText);
        Assert.AreEqual(current ? selected.Entry.Path.CanonicalText : @"C:\selection-left\alpha.txt", state.FocusItem?.CanonicalText);
        Assert.AreSame(selected.Entry, port.Checked);
        Assert.AreEqual(1, port.Count);
        Assert.HasCount(0, context.Launcher.Requests);
        Assert.HasCount(0, context.Port.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>A disappearing result cannot silently focus an unrelated sibling after a successful identity check.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task SubmitWhenTargetDisappearsDuringParentReadRetainsOriginalPaneAsync()
    {
        ControlledPort port = new() { ObservedIdentity = FileObjectIdentity.Create("last") };
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        PaneContent before = context.Commander.Current.Panes.Left.Content;
        SelectionPickerOpen open = Open(context);
        await context.Dispatcher.UntilAsync(() => port.Count == 1);
        port.Complete();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        DescendantSelectionCandidate selected = Assert.IsInstanceOfType<DescendantSelectionCandidate>(results.Candidates[1]);
        context.EnqueueReveal(@"C:\selection-left\two", ["unrelated.txt"]);

        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, selected, context)));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        PaneSnapshot after = context.Commander.Current.Panes.Left;
        Assert.AreSame(selected.Entry, port.Checked);
        Assert.AreSame(before, after.Content);
        PaneReadFailed failed = Assert.IsInstanceOfType<PaneReadFailed>(after.Activity);
        Assert.AreSame(selected.Entry.Path, failed.Target);
        Assert.AreSame(FileOperationFailureKind.ProviderUnavailable, failed.Failure);
        Assert.IsEmpty(context.Launcher.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>A same-name replacement during the parent read must not inherit the selected identity.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task SubmitWhenTargetReplacedDuringParentReadRetainsOriginalPaneAsync()
    {
        ControlledPort port = new() { ObservedIdentity = FileObjectIdentity.Create("last") };
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        PaneContent before = context.Commander.Current.Panes.Left.Content;
        SelectionPickerOpen open = Open(context);
        await context.Dispatcher.UntilAsync(() => port.Count == 1);
        port.Complete();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        DescendantSelectionCandidate selected = Assert.IsInstanceOfType<DescendantSelectionCandidate>(results.Candidates[1]);
        TaskCompletionSource<DirectoryReadOutcome> read = context.LeftReads.EnqueuePending();

        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, selected, context)));
        await context.Dispatcher.UntilAsync(() => context.LeftReads.Tokens.Count == 2);
        Assert.AreSame(selected.Entry, port.Checked);
        Assert.AreEqual(1, port.Checks);
        port.ObservedIdentity = FileObjectIdentity.Create("replacement");
        read.SetResult(DirectoryReadOutcome.Succeeded(SelectionHostTestContext.Listing(@"C:\selection-left\two", ["same.txt"]), null));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        PaneSnapshot after = context.Commander.Current.Panes.Left;
        Assert.AreSame(before, after.Content);
        Assert.AreSame(FileOperationFailureKind.ProviderUnavailable, Assert.IsInstanceOfType<PaneReadFailed>(after.Activity).Failure);
        Assert.AreEqual(2, port.Checks);
        Assert.AreSame(selected.Entry, port.Checked);
        Assert.IsEmpty(context.Launcher.Requests);
        Assert.IsEmpty(context.Port.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>Query edits and Escape cannot discard a second provider fault behind the first completion.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow("edited")]
    [DataRow("escape")]
    public async Task QueryWhenCaptureHasIndependentFaultsReportsEachOnceAsync(string timing)
    {
        ControlledPort port = new();
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen open = Open(context);
        await context.Dispatcher.UntilAsync(() => port.Count == 1);
        SelectionPickerOpen latest = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Query(open, "edited")));
        if (timing == "escape")
        {
            Assert.IsTrue(context.Dispatcher.Invoke(context.Escape));
            await context.Dispatcher.UntilAsync(() => port.Token.IsCancellationRequested);
        }
        Exception first = timing == "escape" ? new OperationCanceledException(port.Token) : new InvalidOperationException("Read failed");
        InvalidOperationException second = new("Release failed");
        port.Fail(first, second);
        if (timing == "edited")
        {
            await context.Dispatcher.UntilAsync(() => context.Defects.Count > 0);
            Assert.AreSame(latest, context.Host.State);
            _ = Assert.IsInstanceOfType<SelectionQueryWorkerFailed>(context.Dispatcher.Invoke(context.Host.Observe).Query);
        }

        AggregateException actual = await SelectionDrainAssertions.ObserveHostAsync(context);
        CollectionAssert.AreEqual(new[] { first, second }, actual.Flatten().InnerExceptions);
        Assert.HasCount(1, context.Defects);
        Assert.AreEqual(1, context.Finalizations);
        Assert.AreEqual(1, port.Count);
        Assert.IsNull(context.Host.Results);
        Assert.IsEmpty(open.Source.Candidates);
        Assert.IsEmpty(context.Launcher.Requests);
    }

    /// <summary>Late completion cannot publish or revive the cancelled source.</summary>
    [TestMethod]
    public async Task EscapeWhenCaptureIsPendingRevokesLateListingAsync()
    {
        ControlledPort port = new();
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen open = Open(context);
        await context.Dispatcher.UntilAsync(() => port.Count == 1);

        Assert.IsTrue(context.Dispatcher.Invoke(context.Escape));
        await context.Dispatcher.UntilAsync(() => port.Token.IsCancellationRequested);
        port.Complete();
        await context.Dispatcher.UntilAsync(() => context.Host.State is SelectionClosed);

        Assert.HasCount(0, open.Source.Candidates);
        Assert.IsNull(context.Host.Results);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>The pending reveal never claims a preview. Escape still wins over a late positive check.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task SubmitWhenValidationIsHeldShowsRevealUntilCancelledAsync()
    {
        TaskCompletionSource<bool> check = new(TaskCreationOptions.RunContinuationsAsynchronously);
        ControlledPort port = new() { Validation = check.Task };
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        PaneContent original = context.Commander.Current.Panes.Left.Content;
        SelectionPickerOpen open = Open(context);
        await context.Dispatcher.UntilAsync(() => port.Count == 1);
        port.Complete();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, results.Candidates[0], context)));
        await context.Dispatcher.UntilAsync(() => port.Checks == 1);
        Assert.IsNull(SelectionSourceSwitchTests.Change(context, open, SelectionSourceKind.Bookmarks));
        SelectionObservation pending = context.Dispatcher.Invoke(context.Host.Observe);
        SelectionState? rendered = null;
        context.Publish = () =>
        {
            rendered = context.Host.State;
            return Task.CompletedTask;
        };
        Assert.IsTrue(context.Dispatcher.Invoke(context.Escape));
        SelectionObservation cancelled = context.Dispatcher.Invoke(context.Host.Observe);
        SelectionState? beforeRelease = rendered;
        check.SetResult(true);
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        Assert.AreSame(cancelled.Scope, beforeRelease);
        AssertActionMessages(pending, cancelled);
        Assert.AreSame(original, context.Commander.Current.Panes.Left.Content);
        Assert.HasCount(0, context.Launcher.Requests);
        Assert.HasCount(0, context.Port.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    private static void AssertActionMessages(SelectionObservation pending, SelectionObservation cancelled)
    {
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => SelectionQueryPresenter.Status(null!, PresentationResourceCatalog.English.Get));
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => SelectionQueryPresenter.Status(pending, null!));
        foreach (string locale in new[] { "ja-JP", "en-US", "zh-Hans" })
        {
            PresentationResourceCatalog catalog = new(locale);
            string notice = SelectionQueryPresenter.Status(pending, catalog.Get);
            Assert.AreEqual(catalog.Get("SelectionActionPreparingReveal"), notice);
            Assert.AreNotEqual(catalog.Get("SelectionActionWaiting"), notice);
            Assert.AreEqual(catalog.Get("SelectionActionCancelling"), SelectionQueryPresenter.Status(cancelled, catalog.Get));
        }
    }

    /// <summary>An unavailable provider reports refusal instead of zero matches in each locale.</summary>
    [TestMethod]
    public async Task OpenWhenProviderUnavailablePublishesLocalizedRefusalAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        _ = Open(context);
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.AreEqual(SelectionResultStatus.TraversalUnsupported, results.Status);
        foreach (string locale in new[] { "ja-JP", "en-US", "zh-Hans" })
        {
            PresentationResourceCatalog catalog = new(locale);
            string notice = SelectionQueryPresenter.Status(context.Dispatcher.Invoke(context.Host.Observe), catalog.Get);
            Assert.AreEqual(catalog.Get("SelectionTraversalUnsupported"), notice);
            Assert.AreNotEqual(catalog.Get("SelectionQueryEmpty"), notice);
        }
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>Keep the provider reason through query edits and distinguish incomplete capture from zero matches.</summary>
    [TestMethod]
    [DataRow("limit", "SelectionTraversalLimit")]
    [DataRow("denied", "SelectionTraversalDenied")]
    [DataRow("failed", "SelectionTraversalFailed")]
    public async Task OpenWhenCaptureRefusesDistinguishesLimitFromReadErrorsAsync(string scenario, string key)
    {
        ControlledPort port = new();
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen initial = Open(context);
        await context.Dispatcher.UntilAsync(() => port.Count == 1);
        SelectionPickerOpen changed = Assert.IsInstanceOfType<SelectionPickerOpen>(
            context.Dispatcher.Invoke(() => context.Host.Query(initial, "edited")));
        SelectionResultStatus reason = scenario switch
        {
            "limit" => SelectionResultStatus.TraversalLimit,
            "denied" => SelectionResultStatus.TraversalDenied,
            _ => SelectionResultStatus.TraversalFailed
        };
        port.Refuse(reason);
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);

        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.AreSame(changed.Query, results.Query);
        Assert.AreSame(reason, results.Status);
        Assert.HasCount(0, results.Candidates);
        foreach (string locale in new[] { "ja-JP", "en-US", "zh-Hans" })
        {
            PresentationResourceCatalog catalog = new(locale);
            string notice = SelectionQueryPresenter.Status(context.Dispatcher.Invoke(context.Host.Observe), catalog.Get);
            Assert.AreEqual(catalog.Get(key), notice);
            Assert.AreNotEqual(catalog.Get("SelectionQueryEmpty"), notice);
            Assert.AreNotEqual(catalog.Get("SelectionQueryWorkerFailed"), notice);
        }
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.AreEqual(1, port.Count);
        Assert.AreEqual(0, port.Checks);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>A pre-reveal validation failure must retain both faults without starting the parent read.</summary>
    [TestMethod]
    public async Task SubmitWhenValidationFaultsPreservesBothCausesAsync()
    {
        TaskCompletionSource<bool> check = new(TaskCreationOptions.RunContinuationsAsynchronously);
        ControlledPort port = new() { Validation = check.Task };
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        PaneContent original = context.Commander.Current.Panes.Left.Content;
        SelectionPickerOpen open = Open(context);
        await context.Dispatcher.UntilAsync(() => port.Count == 1);
        port.Complete();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, results.Candidates[0], context)));
        await context.Dispatcher.UntilAsync(() => port.Checks == 1);

        InvalidOperationException first = new("Validation failed");
        InvalidOperationException second = new("Release failed");
        check.SetException([first, second]);
        await context.Dispatcher.UntilAsync(() => context.Defects.Count > 0);
        AggregateException reported = await SelectionDrainAssertions.ObserveHostAsync(context);

        CollectionAssert.AreEqual(new[] { first, second }, reported.Flatten().InnerExceptions);
        Assert.HasCount(1, context.Defects);
        Assert.HasCount(1, context.LeftReads.Tokens);
        Assert.AreSame(original, context.Commander.Current.Panes.Left.Content);
        Assert.IsEmpty(context.Launcher.Requests);
    }

    private static SelectionPickerOpen Open(SelectionHostTestContext context)
    {
        return Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Open(
            SelectionSourceKind.Descendants, static _ => static row => ((DescendantSelectionCandidate)row).Entry.Name)));
    }

    internal sealed class ControlledPort : IDescendantSearchPort
    {
        private readonly TaskCompletionSource<DescendantListing> _pending = new();
        private FileSystemPath? _root;
        internal int Count { get; private set; }
        internal CancellationToken Token { get; private set; }
        internal FileObjectIdentity? ObservedIdentity { get; set; }
        internal Task<bool>? Validation { get; init; }
        internal int Checks { get; private set; }
        internal DescendantEntry? Checked { get; private set; }

        public Task<DescendantListing> CaptureAsync(FileSystemPath root, HiddenItemVisibility visibility, Action<DescendantListing> publish, CancellationToken cancellationToken)
        {
            Count++;
            Token = cancellationToken;
            _root = root;
            _publish = publish;
            if (Count > 1)
            {
                OnReplay?.Invoke();
            }
            return _pending.Task;
        }

        internal Action? OnReplay { get; set; }
        private Action<DescendantListing>? _publish;

        internal void Report(string[] names)
        {
            WindowsLocalPath root = Assert.IsInstanceOfType<WindowsLocalPath>(_root);
            FileObjectIdentity origin = FileObjectIdentity.Create("root");
            DescendantEntry[] entries = Array.ConvertAll(names, name =>
            {
                WindowsLocalPath path = (WindowsLocalPath)DualPaneTestContext.ParsePath(@"C:\selection-left\one\" + name);
                return name == "folder" ? DescendantEntry.Create(root, path, origin, FileObjectIdentity.Create(name))
                    : DescendantEntry.CreateFile(root, path, origin, FileObjectIdentity.Create(name));
            });
            Assert.IsNotNull(_publish);
            _publish(DescendantListing.Capture(root, entries));
        }

        internal DescendantEntry PublishNested()
        {
            FileSystemPath root = Assert.IsInstanceOfType<FileSystemPath>(_root);
            FileSystemPath child = DualPaneTestContext.ParsePath(root.CanonicalText + @"home\item.txt");
            DescendantEntry row = DescendantEntry.CreateFile(root, child, FileObjectIdentity.Create("root"), FileObjectIdentity.Create("item"));
            Assert.IsInstanceOfType<Action<DescendantListing>>(_publish)(DescendantListing.Capture(root, [row]));
            return row;
        }

        internal void Fail(Exception first, Exception second)
        {
            _pending.SetException([first, second, first]);
        }

        internal void Refuse(SelectionResultStatus reason)
        {
            _pending.SetResult(DescendantListing.Refused(reason));
        }

        internal void Complete()
        {
            WindowsLocalPath root = Assert.IsInstanceOfType<WindowsLocalPath>(_root);
            FileObjectIdentity origin = FileObjectIdentity.Create("root");
            DescendantEntry first = DescendantEntry.Create(root, (WindowsLocalPath)DualPaneTestContext.ParsePath(@"C:\selection-left\one\same.txt"), origin, FileObjectIdentity.Create("first"));
            DescendantEntry last = DescendantEntry.Create(root, (WindowsLocalPath)DualPaneTestContext.ParsePath(@"C:\selection-left\two\same.txt"), origin, FileObjectIdentity.Create("last"));
            _pending.SetResult(DescendantListing.Capture(root, [last, first]));
        }

        public Task<bool> IsCurrentAsync(DescendantEntry entry, CancellationToken cancellationToken)
        {
            Checks++;
            Checked = entry;
            return Validation ?? Task.FromResult(entry.Identity == ObservedIdentity);
        }
    }
}
