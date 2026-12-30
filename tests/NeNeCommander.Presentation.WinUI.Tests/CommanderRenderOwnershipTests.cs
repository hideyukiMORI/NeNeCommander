using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves the joined rendering task stays inside the real UI work owner.</summary>
[TestClass]
public sealed class CommanderRenderOwnershipTests
{
    /// <summary>Proves a Stop requested from initial rendering drains real work and retains both defects.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenRenderingStopsOwnerWaitsAndReportsBothFaultsAsync()
    {
        InvalidOperationException renderFailure = new("Render failed after Stop.");
        InvalidOperationException workFailure = new("Coordinator failed after Stop.");
        TaskCompletionSource<CommanderSnapshot> work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<Exception> observed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        AsyncWorkOwner owner = new(observed.SetResult);
        Task? stopped = null;
        bool overlap = true;

        bool accepted = owner.TryStart(_ => CommanderRenderWork.AwaitAsync(work.Task, () =>
        {
            overlap = owner.TryStart(static _ => Task.CompletedTask);
            stopped = owner.StopAsync();
            throw renderFailure;
        }));
        Assert.IsNotNull(stopped);
        Assert.IsFalse(stopped.IsCompleted);
        Assert.IsTrue(owner.HasOwnedWork);
        Assert.IsFalse(observed.Task.IsCompleted);
        work.SetException(workFailure);
        await stopped;
        AggregateException actual = Assert.IsInstanceOfType<AggregateException>(await observed.Task);

        Assert.IsTrue(accepted);
        Assert.IsFalse(overlap);
        Assert.HasCount(2, actual.InnerExceptions);
        Assert.Contains(renderFailure, actual.InnerExceptions);
        Assert.Contains(workFailure, actual.InnerExceptions);
        Assert.IsFalse(owner.HasOwnedWork);
        Assert.AreSame(stopped, owner.StopAsync());
    }

    /// <summary>Proves the ordinary render task and real Escape interrupt both remain owned through Stop.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenRenderStartsEscapeStopWaitsForBothOwnedTasksAsync()
    {
        InvalidOperationException renderFailure = new("Render failed after Escape.");
        TaskCompletionSource<CommanderSnapshot> work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource escape = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<Exception> observed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        AsyncWorkOwner owner = new(observed.SetResult);
        bool interrupt = false;

        bool accepted = owner.TryStart(_ => CommanderRenderWork.AwaitAsync(work.Task, () =>
        {
            interrupt = owner.TryStartIntent(UserIntent.Escape, _ => escape.Task);
            throw renderFailure;
        }));
        Task stopped = owner.StopAsync();
        Assert.IsFalse(stopped.IsCompleted);
        work.SetResult(CommanderRenderTestContext.CreateSnapshot());
        Exception actual = await observed.Task;
        Assert.IsFalse(stopped.IsCompleted);
        escape.SetResult();
        await stopped;

        Assert.IsTrue(accepted);
        Assert.IsTrue(interrupt);
        Assert.AreSame(renderFailure, actual);
        Assert.IsFalse(owner.HasOwnedWork);
    }

    /// <summary>Proves the joined continuation stays queued on the captured UI context.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenWorkCompletesKeepsCapturedContextAsync()
    {
        CommanderSnapshot expected = CommanderRenderTestContext.CreateSnapshot();
        TaskCompletionSource<CommanderSnapshot> work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        ControlledSynchronizationContext context = new();
        SynchronizationContext? previous = SynchronizationContext.Current;
        Task<CommanderSnapshot> pending;
        try
        {
            SynchronizationContext.SetSynchronizationContext(context);
            pending = CommanderRenderWork.AwaitAsync(work.Task, static () => Task.CompletedTask);
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }

        work.SetResult(expected);
        await context.Posted.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.IsFalse(pending.IsCompleted);
        context.ExecuteOne();
        CommanderSnapshot actual = await pending;

        Assert.AreSame(expected, actual);
    }

    /// <summary>Proves a rendering defect also retains context and ownership until work finishes.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenRenderingFaultsKeepsCapturedContextUntilWorkCompletesAsync()
    {
        InvalidOperationException failure = new("Render failed on the UI context.");
        TaskCompletionSource<CommanderSnapshot> work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        ControlledSynchronizationContext context = new();
        SynchronizationContext? previous = SynchronizationContext.Current;
        Task<CommanderSnapshot> pending;
        try
        {
            SynchronizationContext.SetSynchronizationContext(context);
            pending = CommanderRenderWork.AwaitAsync(work.Task, () => throw failure);
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }

        Assert.IsFalse(pending.IsCompleted);
        work.SetResult(CommanderRenderTestContext.CreateSnapshot());
        await context.Posted.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.IsFalse(pending.IsCompleted);
        context.ExecuteOne();
        InvalidOperationException actual = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => pending);

        Assert.AreSame(failure, actual);
    }
}
