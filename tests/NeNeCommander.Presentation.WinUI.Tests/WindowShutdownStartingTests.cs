using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves normal close observes the actual pane owner's starting-work barrier.</summary>
[TestClass]
public sealed class WindowShutdownStartingTests
{
    /// <summary>Proves close reentered during pane start waits for cleanup on the original UI context.</summary>
    [TestMethod]
    public async Task RequestCloseDuringPaneFactoryWaitsForPaneCleanupOnOriginalContext()
    {
        AsyncWorkOwnerStartingTestContext pane = new();
        TaskCompletionSource work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        SynchronizationContext? closeContext = null;
        bool paneOwnedAtClose = true;
        int disposalCountAtClose = 0;
        WindowShutdownOwner shutdown = new(
            pane.Owner.StopAsync,
            () =>
            {
                closeContext = SynchronizationContext.Current;
                paneOwnedAtClose = pane.Owner.HasOwnedWork;
                disposalCountAtClose = pane.Disposals;
                closed.SetResult();
            },
            _ => Assert.Fail("No close defect expected."));
        bool closeAccepted = false;
        bool pendingInside = false;
        Assert.IsTrue(pane.Start(_ =>
        {
            closeAccepted = shutdown.RequestClose();
            pendingInside = !closed.Task.IsCompleted;
            return work.Task;
        }));
        bool pendingAfterFactory = !closed.Task.IsCompleted;
        work.SetResult();
        await pane.CompleteAsync(closed.Task);

        Assert.IsTrue(closeAccepted);
        Assert.IsTrue(pendingInside);
        Assert.IsTrue(pendingAfterFactory);
        Assert.IsFalse(paneOwnedAtClose);
        Assert.AreEqual(1, disposalCountAtClose);
        Assert.AreSame(pane.Context, closeContext);
        Assert.IsFalse(shutdown.RequestClose());
    }
}
