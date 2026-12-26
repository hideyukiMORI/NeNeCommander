using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves source-label callbacks cannot reopen a host after synchronous terminal reentry.</summary>
[TestClass]
public sealed class SelectionHostSourceReentryTests
{
    /// <summary>The second Open guard observes Stop initiated while the label factory runs.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task OpenWhenLabelFactoryStopsHostRejectsPreparedSourceAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        Task stopping = Task.CompletedTask;
        int factories = 0;
        int labels = 0;

        SelectionPickerOpen? opened = context.Dispatcher.Invoke(() => context.Host.Open(
            SelectionSourceKind.VisibleItems, _ =>
            {
                factories++;
                stopping = context.Stop();
                return candidate =>
                {
                    labels++;
                    return Assert.IsInstanceOfType<PaneSelectionCandidate>(candidate).Entry.Name;
                };
            }));
        await context.Dispatcher.CompleteAsync(stopping);

        Assert.IsNull(opened);
        Assert.AreEqual(1, factories);
        Assert.AreEqual(2, labels);
        Assert.AreSame(stopping, context.Stop());
        _ = Assert.IsInstanceOfType<SelectionStopped>(context.Host.State);
        Assert.IsNull(context.Host.Results);
        Assert.IsNull(context.Host.CurrentPreview);
        Assert.AreEqual(1, context.Finalizations);
        Assert.AreEqual(0, context.Publications);
        Assert.HasCount(0, context.Port.Requests);
        Assert.HasCount(0, context.Launcher.Requests);
        Assert.HasCount(0, context.Defects);
    }
}
