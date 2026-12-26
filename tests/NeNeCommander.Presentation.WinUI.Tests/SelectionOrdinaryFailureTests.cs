using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves independent ordinary and interrupt failures remain available after the shared drain.</summary>
[TestClass]
public sealed class SelectionOrdinaryFailureTests
{
    /// <summary>Both callbacks may fail independently before Stop completes its final observation.</summary>
    [TestMethod]
    public async Task StopAsyncWhenOrdinaryAndInterruptFaultRetainsBothOriginalsAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource ordinary = new();
        TaskCompletionSource interrupt = new();
        InvalidOperationException first = new("Ordinary callback failed.");
        InvalidOperationException second = new("Escape callback failed.");
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, _ => ordinary.Task)));
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Escape(_ => interrupt.Task)));
        Task stopping = context.Stop();
        ordinary.SetException(first);
        await context.Dispatcher.UntilAsync(() => context.Defects.Count == 1);
        interrupt.SetException(second);
        Assert.AreSame(stopping, context.Stop());
        AggregateException actual = await SelectionDrainAssertions.ObserveHostAsync(context);

        Assert.HasCount(2, context.Defects);
        CollectionAssert.AreEquivalent(new Exception[] { first, second }, actual.Flatten().InnerExceptions);
        Assert.AreEqual(1, context.Finalizations);
    }
}
