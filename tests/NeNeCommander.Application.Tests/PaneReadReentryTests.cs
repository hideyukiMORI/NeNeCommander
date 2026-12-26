using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Verifies synchronous provider faults on either side of a reentrant navigation.</summary>
[TestClass]
public sealed class PaneReadReentryTests
{
    /// <summary>Restore the earlier pending read including the ability to abandon exactly that read.</summary>
    [TestMethod]
    public async Task NavigateAsyncWhenSecondProviderThrowsRestoresPriorLoadingRead()
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        TaskCompletionSource<DirectoryReadOutcome> first = reads.EnqueuePending();
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        FileSystemPath original = PaneSessionTestContext.ParsePath(@"C:\first");
        Task<PaneSnapshot> pending = pane.NavigateAsync(original, CancellationToken.None);
        PaneSnapshot before = pane.Current;

        _ = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            pane.NavigateAsync(PaneSessionTestContext.ParsePath(@"C:\second"), CancellationToken.None));
        Assert.AreSame(before, pane.Current);
        PaneSnapshot abandoned = await pane.HandleAsync(UserIntent.Escape, CancellationToken.None);
        first.SetResult(DirectoryReadOutcome.Cancelled());

        Assert.IsTrue(reads.Tokens[0].IsCancellationRequested);
        Assert.AreSame(abandoned, await pending);
        Assert.AreSame(original, Assert.IsInstanceOfType<PaneReadAbandoned>(abandoned.Activity).Target);
    }

    /// <summary>A synchronous exception from an older provider cannot undo a completed nested navigation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public async Task NavigateAsyncWhenSupersededProviderThrowsPreservesNewerPane()
    {
        ReentrantReader reads = new();
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        Task<PaneSnapshot>? nested = null;
        reads.OnFirst = () => nested = pane.NavigateAsync(reads.Next.Location, CancellationToken.None);

        InvalidOperationException fault = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            pane.NavigateAsync(PaneSessionTestContext.ParsePath(@"C:\first"), CancellationToken.None));

        Assert.AreSame(reads.Defect, fault);
        Assert.IsNotNull(nested);
        Assert.AreSame(await nested, pane.Current);
        Assert.AreSame(reads.Next, Assert.IsInstanceOfType<PaneContentListed>(pane.Current.Content).Listing);
    }

    /// <summary>When the caller saw a fault before release, later Escape cannot deliver the same fault again.</summary>
    [TestMethod]
    public async Task HandleAsyncWhenFaultReachedCallerBeforeReleaseDoesNotReportItTwice()
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        InvalidOperationException defect = new("Reported to the caller.");
        reads.EnqueuePendingInline().SetException(defect);
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        CapabilityOwnerContext owner = new();
        Task<PaneSnapshot> navigation = owner.StartAsync(() =>
            pane.NavigateAsync(PaneSessionTestContext.ParsePath(@"C:\first"), CancellationToken.None));
        Assert.AreSame(defect, await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => navigation));

        PaneSnapshot abandoned = await pane.HandleAsync(UserIntent.Escape, CancellationToken.None);
        owner.Advance();

        Assert.AreSame(abandoned, await pane.HandleAsync(UserIntent.MoveNext, CancellationToken.None));
    }

    /// <summary>Escape can arrive after the release callback but before the pending caller resumes.</summary>
    [TestMethod]
    [DataRow("release-first")]
    [DataRow("escape-first")]
    public async Task AbandonWhenFaultIsUnclaimedReportsItOnce(string order)
    {
        CapabilityOwnerContext owner = new();
        TaskCompletionSource<DirectoryReadOutcome> pending = new();
        InvalidOperationException defect = new("Still unclaimed.");
        List<Exception> seen = [];
        PaneRead read = new(error => seen.Add(error.SourceException), CancellationToken.None);
        Task<DirectoryReadOutcome> provider = owner.StartAsync(() => read.StartAsync(_ => pending.Task));
        pending.SetException(defect);
        if (order == "release-first")
        {
            owner.Advance();
        }
        Assert.IsEmpty(seen);

        read.Abandon(PaneSnapshot.Initial);
        Assert.HasCount(1, seen);
        if (order == "escape-first")
        {
            owner.Advance();
        }

        Assert.HasCount(1, seen);
        Assert.AreSame(defect, seen[0]);
        Assert.AreSame(defect, await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => provider));
    }

    /// <summary>Several abandoned providers can complete before the next pane entry. That entry owns every failure.</summary>
    [TestMethod]
    [DataRow("single-task")]
    [DataRow("in-order")]
    [DataRow("reversed")]
    public async Task HandleAsyncWhenAbandonedReadsFaultBeforeNextEntryPreservesEveryCauseAsync(string order)
    {
        ScriptedDirectoryReadPort reads = ScriptedDirectoryReadPort.Create();
        PaneSession pane = PaneSessionTestContext.CreateSession(reads);
        TaskCompletionSource<DirectoryReadOutcome> first = await AbandonAsync(reads, pane);
        InvalidOperationException earlier = new("Earlier failure");
        InvalidOperationException later = new("Later failure");
        if (order == "single-task")
        {
            first.SetException([earlier, later]);
        }
        else
        {
            TaskCompletionSource<DirectoryReadOutcome> second = await AbandonAsync(reads, pane);
            TaskCompletionSource<DirectoryReadOutcome> initial = order == "in-order" ? first : second;
            TaskCompletionSource<DirectoryReadOutcome> final = order == "in-order" ? second : first;
            initial.SetException(earlier);
            final.SetException(later);
        }

        PaneSnapshot abandoned = pane.Current;
        AggregateException observed = Assert.ThrowsExactly<AggregateException>(
            () => _ = pane.HandleAsync(UserIntent.MoveNext, CancellationToken.None));

        CollectionAssert.AreEqual(new[] { earlier, later }, observed.Flatten().InnerExceptions);
        Assert.AreSame(abandoned, await pane.HandleAsync(UserIntent.MoveNext, CancellationToken.None));
        _ = Assert.IsInstanceOfType<PaneReadAbandoned>(pane.Current.Activity);
    }

    private static async Task<TaskCompletionSource<DirectoryReadOutcome>> AbandonAsync(ScriptedDirectoryReadPort reads, PaneSession pane)
    {
        TaskCompletionSource<DirectoryReadOutcome> provider = reads.EnqueuePendingInline();
        Task<PaneSnapshot> waiting = pane.NavigateAsync(PaneSessionTestContext.ParsePath(@"C:\root"), CancellationToken.None);
        PaneSnapshot abandoned = await pane.HandleAsync(UserIntent.Escape, CancellationToken.None);
        Assert.AreSame(abandoned, await waiting);
        return provider;
    }

    /// <summary>Escape publishes the exact snapshot before cancellation can run any provider callback.</summary>
    [TestMethod]
    public async Task AbandonWhenProviderIsPendingReleasesCallerBeforeCancellation()
    {
        PaneRead read = new(error => error.Throw(), CancellationToken.None);
        TaskCompletionSource<DirectoryReadOutcome> pending = new();
        CancellationToken token = default;
        Task<DirectoryReadOutcome> provider = read.StartAsync(current =>
        {
            token = current;
            return pending.Task;
        });
        bool published = false;
        using CancellationTokenRegistration registration = token.Register(() =>
            published = read.Abandonment.IsCompletedSuccessfully);

        read.Abandon(PaneSnapshot.Initial);

        Assert.IsTrue(published);
        Assert.IsFalse(read.TryClaimOutcome());
        Assert.AreSame(PaneSnapshot.Initial, await read.Abandonment);
        Assert.IsFalse(provider.IsCompleted);
        pending.SetResult(DirectoryReadOutcome.Cancelled());
        _ = await provider;
    }

    /// <summary>A completed provider belongs to the waiting caller without requiring Escape.</summary>
    [TestMethod]
    public async Task TryClaimOutcomeWhenReadCompletedGivesTaskToCaller()
    {
        PaneRead read = new(error => error.Throw(), CancellationToken.None);
        DirectoryReadOutcome outcome = DirectoryReadOutcome.Cancelled();
        Task<DirectoryReadOutcome> provider = read.StartAsync(_ => Task.FromResult(outcome));

        Assert.IsTrue(read.TryClaimOutcome());
        Assert.IsFalse(read.Abandonment.IsCompleted);
        Assert.AreSame(outcome, await provider);
    }

    private sealed class ReentrantReader : IDirectoryReadPort
    {
        internal Action? OnFirst { get; set; }
        internal DirectoryListing Next { get; } = PaneSessionTestContext.Listing(@"C:\next", ("found", DirectoryEntryKind.File));
        internal InvalidOperationException Defect { get; } = new("Failure after reentry.");

        public Task<DirectoryReadOutcome> ReadAsync(DirectoryReadRequest request, CancellationToken cancellationToken)
        {
            if (request.Location == Next.Location)
            {
                return Task.FromResult(DirectoryReadOutcome.Succeeded(Next, null));
            }
            OnFirst?.Invoke();
            throw Defect;
        }
    }
}
