using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves the Task exception boundary keeps an original aggregate container as well as its leaves.</summary>
[TestClass]
public sealed class CommanderRenderCycleAggregateTests
{
    /// <summary>Both synchronous and deferred callers observe the original aggregate, without flattening or dropping a leaf.</summary>
    [TestMethod]
    public async Task RenderWhenPaintingThrowsAggregatePreservesOriginalContainerAsync()
    {
        CommanderRenderCycleTestContext context = new();
        InvalidOperationException first = new("First frame defect.");
        InvalidOperationException second = new("Second frame defect.");
        AggregateException original = new(first, second);
        Task? deferred = null;
        context.Paint = _ =>
        {
            deferred = context.Cycle.RenderAsync();
            throw original;
        };
        Assert.AreSame(original, Assert.ThrowsExactly<AggregateException>(context.Cycle.Render));
        Assert.IsNotNull(deferred);
        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(() => deferred);
        Assert.AreSame(original, actual);
        CollectionAssert.AreEquivalent(new[] { first, second }, actual.InnerExceptions);
        Assert.IsTrue(deferred.IsFaulted);
        Assert.HasCount(1, context.Painted);
    }
}
