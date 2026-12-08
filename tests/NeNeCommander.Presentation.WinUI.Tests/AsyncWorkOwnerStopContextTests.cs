using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves terminal Stop works across controlled caller and work-observation contexts.</summary>
[TestClass]
public sealed class AsyncWorkOwnerStopContextTests
{
    /// <summary>Proves an idle owner completes its shared Stop when the calling context advances.</summary>
    [TestMethod]
    public async Task StopAsyncWhenIdleOnControlledContextCompletesItsSharedTask()
    {
        AsyncWorkOwnerStartingTestContext context = new();
        Task first = Task.CompletedTask;
        Task second = Task.CompletedTask;
        Assert.IsTrue(context.Invoke(() =>
        {
            first = context.Owner.StopAsync();
            second = context.Owner.StopAsync();
            return true;
        }));
        await context.CompleteAsync(first);

        Assert.AreSame(first, second);
        Assert.AreSame(first, context.Owner.StopAsync());
        Assert.IsFalse(context.Start(_ => Task.CompletedTask));
        Assert.IsFalse(context.Owner.HasOwnedWork);
        Assert.AreEqual(0, context.Disposals);
    }

    /// <summary>Proves calling Stop elsewhere does not move disposal or defect observation from their owner context.</summary>
    [TestMethod]
    public async Task StopAsyncWhenCallerContextDiffersKeepsOriginalObservationContext()
    {
        InvalidOperationException defect = new("Observed work defect.");
        SynchronizationContext? disposalContext = null;
        SynchronizationContext? observationContext = null;
        Exception? observed = null;
        AsyncWorkOwnerStartingTestContext owner = new(
            cancellationDisposed: () => disposalContext = SynchronizationContext.Current,
            defectObserver: error =>
            {
                observed = error;
                observationContext = SynchronizationContext.Current;
            });
        ControlledSynchronizationContext caller = new();
        TaskCompletionSource work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(owner.Start(_ => work.Task));
        SynchronizationContext? previous = SynchronizationContext.Current;
        Task stopping;
        try
        {
            SynchronizationContext.SetSynchronizationContext(caller);
            stopping = owner.Owner.StopAsync();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
        work.SetException(defect);
        await CompleteBothContextsAsync(stopping, owner, caller);

        Assert.AreSame(owner.Context, disposalContext);
        Assert.AreSame(owner.Context, observationContext);
        Assert.AreSame(defect, observed);
        Assert.AreSame(defect, owner.Owner.Fault);
        Assert.AreEqual(1, owner.Disposals);
        Assert.IsFalse(owner.Owner.HasOwnedWork);
    }

    private static async Task CompleteBothContextsAsync(
        Task stopping,
        AsyncWorkOwnerStartingTestContext owner,
        ControlledSynchronizationContext caller)
    {
        while (!stopping.IsCompleted)
        {
            Task ownerPosted = owner.Context.NextPosted;
            Task callerPosted = caller.NextPosted;
            Task ready = await Task.WhenAny(stopping, ownerPosted, callerPosted);
            if (ReferenceEquals(ready, ownerPosted))
            {
                owner.ExecuteOne();
            }
            else if (ReferenceEquals(ready, callerPosted))
            {
                ExecuteCaller(caller);
            }
        }
        await stopping;
    }

    private static void ExecuteCaller(ControlledSynchronizationContext caller)
    {
        SynchronizationContext? previous = SynchronizationContext.Current;
        try
        {
            SynchronizationContext.SetSynchronizationContext(caller);
            caller.ExecuteOne();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
    }
}
