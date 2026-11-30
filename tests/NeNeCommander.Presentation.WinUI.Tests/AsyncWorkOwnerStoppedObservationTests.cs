using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves rejected work cannot steal completion observation from its admitted context.</summary>
[TestClass]
public sealed class AsyncWorkOwnerStoppedObservationTests
{
    /// <summary>Proves terminal Stop rejects new work without running a queued completed run's cleanup.</summary>
    [TestMethod]
    public async Task TryStartWhenStoppedPreservesQueuedObservationAndItsContext()
    {
        SynchronizationContext? disposalContext = null;
        AsyncWorkOwnerStartingTestContext context = new(
            cancellationDisposed: () => disposalContext = SynchronizationContext.Current);
        Assert.IsTrue(context.Start(_ => Task.CompletedTask));
        await context.Context.NextPosted;
        Task stopping = context.Owner.StopAsync();
        int starts = 0;
        Task Work(CancellationToken _)
        {
            starts++;
            return Task.CompletedTask;
        }

        bool ordinary = context.Owner.TryStart(Work);
        bool interrupt = context.Interrupt(Work);
        int disposalsBeforeObservation = context.Disposals;
        bool stopPendingBeforeObservation = !stopping.IsCompleted;
        bool ownedBeforeObservation = context.Owner.HasOwnedWork;
        context.ExecuteOne();
        await stopping;

        Assert.IsFalse(ordinary);
        Assert.IsFalse(interrupt);
        Assert.AreEqual(0, starts);
        Assert.AreEqual(0, disposalsBeforeObservation);
        Assert.IsTrue(stopPendingBeforeObservation);
        Assert.IsTrue(ownedBeforeObservation);
        Assert.AreEqual(1, context.Disposals);
        Assert.AreSame(context.Context, disposalContext);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }
}
