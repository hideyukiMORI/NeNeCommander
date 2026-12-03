using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves the changed asynchronous render join without repeating unrelated owner behavior.</summary>
[TestClass]
public sealed class CommanderRenderAsyncTests
{
    /// <summary>Proves completed coordinator work cannot release a held renderer.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenRendererHeldOwnsItUntilCompletionAsync()
    {
        TaskCompletionSource rendering = new();
        CommanderSnapshot expected = CommanderRenderTestContext.CreateSnapshot();
        Task<CommanderSnapshot> result = CommanderRenderWork.AwaitAsync(Task.FromResult(expected), () => rendering.Task);
        Assert.IsFalse(result.IsCompleted);
        rendering.SetResult();
        Assert.AreSame(expected, await result);
    }

    /// <summary>Proves delayed rendering and coordinator failures both survive the join.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenBothFailAfterStartingPreservesBothAsync()
    {
        TaskCompletionSource rendering = new();
        TaskCompletionSource<CommanderSnapshot> work = new();
        InvalidOperationException renderFault = new("Deferred render fault.");
        InvalidOperationException workFault = new("Deferred work fault.");
        InvalidOperationException secondRenderFault = new("Second deferred render fault.");
        Task<CommanderSnapshot> result = CommanderRenderWork.AwaitAsync(work.Task, () => rendering.Task);
        work.SetException(workFault);
        Assert.IsFalse(result.IsCompleted);
        rendering.SetException([renderFault, secondRenderFault]);
        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(() => result);
        CollectionAssert.AreEquivalent(new[] { renderFault, secondRenderFault, workFault }, actual.Flatten().InnerExceptions);
    }

    /// <summary>Proves reentrant Stop owns both pending renderer and coordinator tasks.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenRendererStopsOwnerRetainsBothPendingTasksAsync()
    {
        TaskCompletionSource rendering = new();
        TaskCompletionSource<CommanderSnapshot> work = new();
        AsyncWorkOwner owner = new(static _ => Assert.Fail("No defect expected."));
        Task? stopping = null;
        Assert.IsTrue(owner.TryStart(_ => CommanderRenderWork.AwaitAsync(work.Task, () =>
        {
            stopping = owner.StopAsync();
            return rendering.Task;
        })));
        Assert.IsNotNull(stopping);
        work.SetResult(CommanderRenderTestContext.CreateSnapshot());
        Assert.IsFalse(stopping.IsCompleted);
        rendering.SetResult();
        await stopping;
        Assert.IsFalse(owner.HasOwnedWork);
    }
}
