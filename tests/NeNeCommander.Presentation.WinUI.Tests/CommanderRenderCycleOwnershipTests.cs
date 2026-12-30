using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves actual ordinary ownership keeps nested rendering joined through terminal drain.</summary>
[TestClass]
public sealed class CommanderRenderCycleOwnershipTests
{
    /// <summary>Provides completed work, delayed success and delayed failure without Boolean test modes.</summary>
    public static IEnumerable<object[]> WorkCompletions()
    {
        CommanderSnapshot snapshot = CommanderRenderTestContext.CreateSnapshot();
        yield return [Task.FromResult(snapshot), new Action(static () => { }), Array.Empty<Exception>()];
        TaskCompletionSource<CommanderSnapshot> success = new(TaskCreationOptions.RunContinuationsAsynchronously);
        yield return [success.Task, new Action(() => success.SetResult(snapshot)), Array.Empty<Exception>()];
        TaskCompletionSource<CommanderSnapshot> failed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        InvalidOperationException workFailure = new("Nested coordinator failed.");
        yield return [failed.Task, new Action(() => failed.SetException(workFailure)), new Exception[] { workFailure }];
    }

    /// <summary>Immediate or held nested work retains the exact render failure and every independent work failure.</summary>
    [TestMethod]
    [DynamicData(nameof(WorkCompletions))]
    public async Task RenderWhenNestedWorkStopsOwnerKeepsAllOriginalFailuresAsync(
        Task<CommanderSnapshot> work, Action finish, Exception[] workFailures)
    {
        ArgumentNullException.ThrowIfNull(work);
        ArgumentNullException.ThrowIfNull(finish);
        ArgumentNullException.ThrowIfNull(workFailures);
        CommanderRenderCycleTestContext context = new();
        InvalidOperationException renderFailure = new("Outer frame failed.");
        TaskCompletionSource<Exception> observed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        AsyncWorkOwner owner = new(observed.SetResult);
        Task? stopping = null;
        context.Paint = _ =>
        {
            Assert.IsTrue(owner.TryStart(_ => CommanderRenderWork.AwaitAsync(work, context.Cycle.RenderAsync)));
            stopping = owner.StopAsync();
            context.Stopped = true;
            Assert.IsTrue(owner.HasOwnedWork);
            Assert.IsFalse(stopping.IsCompleted);
            Assert.IsFalse(observed.Task.IsCompleted);
            throw renderFailure;
        };
        Assert.AreSame(renderFailure, Assert.ThrowsExactly<InvalidOperationException>(context.Cycle.Render));
        Assert.IsNotNull(stopping);
        if (!work.IsCompleted)
        {
            Assert.IsFalse(stopping.IsCompleted);
            Assert.IsFalse(observed.Task.IsCompleted);
        }
        finish();
        await stopping;
        Exception actual = await observed.Task;
        Exception[] all = [renderFailure, .. workFailures];
        CollectionAssert.AreEquivalent(all, actual is AggregateException aggregate ? aggregate.Flatten().InnerExceptions : new[] { actual });
        Assert.AreSame(owner.Fault, actual);
        Assert.AreSame(stopping, owner.StopAsync());
        Assert.IsFalse(owner.HasOwnedWork);
        Assert.HasCount(1, context.Painted);
    }
}
