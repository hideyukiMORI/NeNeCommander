using System;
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

/// <summary>Qualifies a descendant after the containing pane read and before any navigation commit.</summary>
[TestClass]
public sealed class PaneDescendantRevealTests
{
    private const string Parent = @"C:\root\sub";

    /// <summary>Only the verified entry may acquire focus and append to the original history.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task NavigateFocusingAsyncWhenIdentityMatchesCommitsFocusAndHistory()
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        reads.Enqueue(Success(@"C:\root"));
        reads.Enqueue(Success(Parent));
        Verification verification = new();
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        PaneSnapshot before = await pane.NavigateAsync(PathOf(@"C:\root"), CancellationToken.None);
        before = pane.ApplyNameFilter(before, PaneNameFilterQuery.Parse("other"));

        Task<PaneSnapshot> pending = RevealAsync(pane, verification, CancellationToken.None);
        Assert.AreSame(before.Content, pane.Current.Content);
        _ = Assert.IsInstanceOfType<PaneLoading>(pane.Current.Activity);
        Assert.AreSame(verification.Entry, verification.Checked);
        Assert.IsNotInstanceOfType<DescendantParentReadRequest>(reads.Requests[0]);
        Assert.AreSame(verification.Entry, Assert.IsInstanceOfType<DescendantParentReadRequest>(reads.Requests[1]).Entry);
        Assert.AreEqual(reads.Tokens[1], verification.Token);
        verification.Completion.SetResult(true);
        PaneSnapshot after = await pending;

        PaneState state = Assert.IsInstanceOfType<PaneContentListed>(after.Content).State;
        Assert.AreSame(PaneActivity.Idle, after.Activity);
        Assert.AreEqual(PathOf(Parent), state.Location);
        Assert.AreEqual(verification.Entry.Path, state.FocusItem);
        Assert.IsTrue(state.NameFilter.IsEmpty);
        Assert.AreEqual(PathOf(@"C:\root"), state.NavigationHistory.BackTarget);
    }

    /// <summary>Rejection preserves the exact content, including its filter and history.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task NavigateFocusingAsyncWhenIdentityChangesPreservesFilteredPane()
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        reads.Enqueue(Success(@"C:\root"));
        reads.Enqueue(Success(Parent));
        Verification verification = new();
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        PaneSnapshot before = await pane.NavigateAsync(PathOf(@"C:\root"), CancellationToken.None);
        before = pane.ApplyNameFilter(before, PaneNameFilterQuery.Parse("other"));

        Task<PaneSnapshot> pending = RevealAsync(pane, verification, CancellationToken.None);
        verification.Completion.SetResult(false);
        PaneSnapshot after = await pending;

        Assert.AreSame(before.Content, after.Content);
        Assert.AreSame(FileOperationFailureKind.ProviderUnavailable, Assert.IsInstanceOfType<PaneReadFailed>(after.Activity).Failure);
    }

    /// <summary>A failed or foreign listing never grants an identity check or a pane commit.</summary>
    [TestMethod]
    [DataRow("failed")]
    [DataRow("foreign")]
    [DataRow("cancelled")]
    public async Task NavigateFocusingAsyncWhenReadIsUnusableSkipsVerification(string reason)
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        reads.Enqueue(reason switch
        {
            "foreign" => Success(@"C:\other"),
            "failed" => DirectoryReadOutcome.Failed(FileOperationFailureKind.AccessDenied),
            _ => DirectoryReadOutcome.Cancelled(),
        });
        Verification verification = new();
        verification.Completion.SetResult(true);
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);

        PaneSnapshot after = await RevealAsync(pane, verification, CancellationToken.None);

        Assert.AreSame(PaneContent.Absent, after.Content);
        Assert.IsNull(verification.Checked);
        if (reason == "cancelled")
        {
            _ = Assert.IsInstanceOfType<PaneReadCancelled>(after.Activity);
            return;
        }
        PaneReadFailed failed = Assert.IsInstanceOfType<PaneReadFailed>(after.Activity);
        Assert.AreSame(reason == "failed" ? FileOperationFailureKind.AccessDenied : FileOperationFailureKind.ProviderUnavailable, failed.Failure);
    }

    /// <summary>Cancellation during the parent read prevents a second provider call.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task NavigateFocusingAsyncWhenCallerCancelsDuringReadSkipsVerification()
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        TaskCompletionSource<DirectoryReadOutcome> parent = reads.EnqueuePending();
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        Verification verification = new();
        verification.Completion.SetResult(true);
        using CancellationTokenSource caller = new();
        Task<PaneSnapshot> pending = RevealAsync(pane, verification, caller.Token);

        await caller.CancelAsync();
        parent.SetResult(Success(Parent));
        PaneSnapshot after = await pending;

        Assert.IsNull(verification.Checked);
        Assert.AreSame(PaneContent.Absent, after.Content);
        _ = Assert.IsInstanceOfType<PaneReadCancelled>(after.Activity);
    }

    /// <summary>A late verification cannot override caller cancellation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task NavigateFocusingAsyncWhenCallerCancelsDuringVerificationDiscardsLateSuccess()
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        reads.Enqueue(Success(Parent));
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        Verification verification = new();
        using CancellationTokenSource caller = new();
        Task<PaneSnapshot> pending = RevealAsync(pane, verification, caller.Token);
        Assert.AreSame(verification.Entry, verification.Checked);

        await caller.CancelAsync();
        verification.Completion.SetResult(true);
        PaneSnapshot after = await pending;

        Assert.IsTrue(verification.Token.IsCancellationRequested);
        Assert.AreSame(PaneContent.Absent, after.Content);
        _ = Assert.IsInstanceOfType<PaneReadCancelled>(after.Activity);
    }

    /// <summary>Escape abandons a pending recheck and cancels the exact owned read token.</summary>
    [TestMethod]
    public async Task HandleAsyncWhenEscapeDuringVerificationAbandonsWithoutWaiting()
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        reads.Enqueue(Success(Parent));
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        Verification verification = new();
        Task<PaneSnapshot> pending = RevealAsync(pane, verification, CancellationToken.None);
        Assert.AreSame(verification.Entry, verification.Checked);

        PaneSnapshot abandoned = await pane.HandleAsync(UserIntent.Escape, CancellationToken.None);

        Assert.IsTrue(verification.Token.IsCancellationRequested);
        Assert.AreSame(abandoned, await pending);
        _ = Assert.IsInstanceOfType<PaneReadAbandoned>(abandoned.Activity);
        verification.Completion.SetResult(true);
        Assert.AreSame(abandoned, pane.Current);
    }

    /// <summary>A more recent navigation wins even if the old identity is still current.</summary>
    [TestMethod]
    public async Task NavigateAsyncWhenVerificationIsSupersededDiscardsEarlierRead()
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        reads.Enqueue(Success(Parent));
        reads.Enqueue(Success(@"C:\next"));
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        Verification verification = new();
        Task<PaneSnapshot> pending = RevealAsync(pane, verification, CancellationToken.None);

        PaneSnapshot newer = await pane.NavigateAsync(PathOf(@"C:\next"), CancellationToken.None);
        verification.Completion.SetResult(true);

        Assert.AreSame(newer, await pending);
        Assert.AreSame(newer, pane.Current);
        Assert.AreEqual(PathOf(@"C:\next"), Assert.IsInstanceOfType<PaneContentListed>(newer.Content).State.Location);
    }

    /// <summary>A provider can complete a newer navigation before returning its verification task.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task NavigateAsyncWhenVerificationReentersPreservesNewerNavigation()
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        reads.Enqueue(Success(Parent));
        reads.Enqueue(Success(@"C:\newer"));
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        Task<PaneSnapshot>? newer = null;
        Verification verification = new() { DuringCheck = () => newer = pane.NavigateAsync(PathOf(@"C:\newer"), CancellationToken.None) };
        verification.Completion.SetResult(true);

        PaneSnapshot completed = await RevealAsync(pane, verification, CancellationToken.None);

        Assert.IsNotNull(newer);
        PaneSnapshot nested = await newer;
        Assert.AreEqual(PathOf(@"C:\newer"), Assert.IsInstanceOfType<PaneContentListed>(nested.Content).State.Location);
        Assert.AreSame(nested, completed);
        Assert.AreSame(nested, pane.Current);
    }

    /// <summary>Escape delivered inside verification must reach the linked read before the provider returns.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task HandleAsyncWhenVerificationReentersEscapeAbandonsExactRead()
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        reads.Enqueue(Success(Parent));
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        Task<PaneSnapshot>? escape = null;
        Verification verification = new() { DuringCheck = () => escape = pane.HandleAsync(UserIntent.Escape, CancellationToken.None) };
        verification.Completion.SetResult(true);

        PaneSnapshot completed = await RevealAsync(pane, verification, CancellationToken.None);

        Assert.IsNotNull(escape);
        Assert.IsTrue(verification.Token.IsCancellationRequested);
        Assert.AreSame(await escape, completed);
        Assert.AreSame(PaneContent.Absent, completed.Content);
        _ = Assert.IsInstanceOfType<PaneReadAbandoned>(completed.Activity);
    }

    /// <summary>Only the actual parent may receive the selected identity and initiate a provider read.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task NavigateFocusingAsyncWhenLocationIsForeignRejectsBeforeReading()
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        Verification verification = new();
        PaneNavigationAction.Reveal action = new(verification.Entry, verification);

        PaneSnapshot after = await pane.NavigateFocusingAsync(PathOf(@"C:\foreign"), action, CancellationToken.None);

        _ = Assert.IsInstanceOfType<PaneReadFailed>(after.Activity);
        Assert.IsEmpty(reads.Requests);
        Assert.IsNull(verification.Checked);
        _ = Assert.IsInstanceOfType<DirectoryReadRequestRejected>(DirectoryReadRequest.Create(verification.Entry, 0));
        _ = Assert.IsInstanceOfType<DirectoryReadRequestRejected>(
            DirectoryReadRequest.Create(verification.Entry, DirectoryListing.EntryBoundaryLimit + 1));
    }

    /// <summary>Neither a failed parent listing nor a failed final identity check may lose an independent fault.</summary>
    [TestMethod]
    [DataRow("listing")]
    [DataRow("verification")]
    public async Task NavigateFocusingAsyncWhenRevealProviderFaultsRetainsBothCausesAsync(string stage)
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        TaskCompletionSource<DirectoryReadOutcome> listing = reads.EnqueuePending();
        Verification verification = new();
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        InvalidOperationException first = new("Read failed");
        InvalidOperationException second = new("Cleanup failed");
        Task<PaneSnapshot> pending = RevealAsync(pane, verification, CancellationToken.None);
        if (stage == "listing")
        {
            listing.SetException([first, second]);
        }
        else
        {
            listing.SetResult(Success(Parent));
            verification.Completion.SetException([first, second]);
        }

        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(() => pending);

        CollectionAssert.AreEqual(new[] { first, second }, actual.InnerExceptions);
        Assert.AreSame(PaneContent.Absent, pane.Current.Content);
        Assert.AreEqual(stage == "verification", verification.Checked is not null);
        Assert.HasCount(1, reads.Requests);
    }

    private static Task<PaneSnapshot> RevealAsync(PaneSession pane, Verification verification, CancellationToken token)
    {
        return pane.NavigateFocusingAsync(PathOf(Parent), new PaneNavigationAction.Reveal(verification.Entry, verification), token);
    }

    private static WindowsLocalPath PathOf(string text)
    {
        return Assert.IsInstanceOfType<WindowsLocalPath>(PaneSessionTestContext.ParsePath(text));
    }

    private static DirectoryReadOutcome Success(string parent)
    {
        return DirectoryReadOutcome.Succeeded(PaneSessionTestContext.Listing(parent,
            ("other", DirectoryEntryKind.File), ("target", DirectoryEntryKind.File)), null);
    }

    private sealed class Verification : IDescendantSearchPort
    {
        internal Action? DuringCheck { get; init; }
        internal DescendantEntry Entry { get; } = DescendantEntry.Create(PathOf(@"C:\root"), PathOf(Parent + @"\target"),
            FileObjectIdentity.Create("root"), FileObjectIdentity.Create("target"));
        internal TaskCompletionSource<bool> Completion { get; } = new();
        internal DescendantEntry? Checked { get; private set; }
        internal CancellationToken Token { get; private set; }

        public Task<bool> IsCurrentAsync(DescendantEntry entry, CancellationToken cancellationToken)
        {
            Checked = entry;
            Token = cancellationToken;
            DuringCheck?.Invoke();
            return Completion.Task;
        }

        public Task<DescendantListing> CaptureAsync(WindowsLocalPath root, HiddenItemVisibility visibility, Action<DescendantListing> publish, CancellationToken cancellationToken)
        {
            throw new InvalidOperationException("Navigation must not recapture the source.");
        }
    }
}
