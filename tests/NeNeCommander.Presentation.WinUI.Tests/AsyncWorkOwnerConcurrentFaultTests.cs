using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves independent ordinary and interrupt failures survive both completion orders.</summary>
[TestClass]
public sealed class AsyncWorkOwnerConcurrentFaultTests
{
    /// <summary>Supplies real admission intents and one or several independent exceptions per run.</summary>
    public static IEnumerable<object[]> FaultCases()
    {
        Exception[] first = [new InvalidOperationException("First.")];
        Exception[] second = [new NotSupportedException("Second.")];
        Exception[] firstPair = [new InvalidOperationException("First A."), new NotSupportedException("First B.")];
        Exception[] secondPair = [new InvalidOperationException("Second A."), new NotSupportedException("Second B.")];
        return [[UserIntent.MoveNext, first, second], [UserIntent.Escape, first, second],
            [UserIntent.MoveNext, firstPair, secondPair], [UserIntent.Escape, firstPair, secondPair]];
    }

    /// <summary>Supplies each first-failing intent and the sibling's actual completion action.</summary>
    public static IEnumerable<object[]> SiblingCases()
    {
        Action<TaskCompletionSource> succeed = static source => source.SetResult();
        Action<TaskCompletionSource> cancel = static source => source.SetCanceled();
        return [[UserIntent.MoveNext, succeed], [UserIntent.Escape, succeed],
            [UserIntent.MoveNext, cancel], [UserIntent.Escape, cancel]];
    }

    /// <summary>Proves every task failure survives, while each observer retains its original run defect.</summary>
    [TestMethod]
    [DynamicData(nameof(FaultCases))]
    public async Task StopAsyncWhenBothRunsFaultRetainsEachOriginalFailure(
        UserIntent firstIntent, Exception[] firstFailures, Exception[] secondFailures)
    {
        ArgumentNullException.ThrowIfNull(firstFailures);
        ArgumentNullException.ThrowIfNull(secondFailures);
        bool interruptFirst = firstIntent == UserIntent.Escape;
        List<Exception> observed = [];
        AsyncWorkOwnerStartingTestContext context = new(defectObserver: observed.Add);
        TaskCompletionSource first = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource second = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(context.Start(_ => interruptFirst ? second.Task : first.Task));
        Assert.IsTrue(context.Interrupt(_ => interruptFirst ? first.Task : second.Task));

        first.SetException(firstFailures);
        await context.CompleteAsync(context.FirstDisposal);
        Exception? firstFault = context.Owner.Fault;
        bool rejectedStart = !context.Start(_ => Task.CompletedTask);
        bool rejectedInterrupt = !context.Interrupt(_ => Task.CompletedTask);
        Task stopping = context.Owner.StopAsync();
        bool waitsForSecond = !stopping.IsCompleted;
        second.SetException(secondFailures);
        await context.CompleteAsync(stopping);

        Assert.HasCount(2, observed);
        Assert.AreSame(firstFault, observed[0]);
        Assert.IsTrue(rejectedStart && rejectedInterrupt && waitsForSecond);
        AggregateException retained = Assert.IsInstanceOfType<AggregateException>(context.Owner.Fault);
        CollectionAssert.AreEqual(new Exception[] { observed[0], observed[1] }, retained.InnerExceptions);
        CollectionAssert.AreEquivalent(firstFailures,
            firstFailures.Length > 1 ? Assert.IsInstanceOfType<AggregateException>(observed[0]).InnerExceptions : [observed[0]]);
        CollectionAssert.AreEquivalent(secondFailures,
            secondFailures.Length > 1 ? Assert.IsInstanceOfType<AggregateException>(observed[1]).InnerExceptions : [observed[1]]);
        Assert.AreEqual(2, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
        Assert.AreSame(stopping, context.Owner.StopAsync());
    }

    /// <summary>Proves successful and cancelled siblings do not wrap, replace or notify a single failure.</summary>
    [TestMethod]
    [DynamicData(nameof(SiblingCases))]
    public async Task StopAsyncWhenSiblingDoesNotFaultPreservesOriginalFailure(
        UserIntent firstIntent, Action<TaskCompletionSource> completeSibling)
    {
        ArgumentNullException.ThrowIfNull(completeSibling);
        bool interruptFirst = firstIntent == UserIntent.Escape;
        InvalidOperationException failure = new("Only failed run.");
        List<Exception> observed = [];
        AsyncWorkOwnerStartingTestContext context = new(defectObserver: observed.Add);
        TaskCompletionSource first = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource second = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(context.Start(_ => interruptFirst ? second.Task : first.Task));
        Assert.IsTrue(context.Interrupt(_ => interruptFirst ? first.Task : second.Task));

        first.SetException(failure);
        await context.CompleteAsync(context.FirstDisposal);
        Task stopping = context.Owner.StopAsync();
        completeSibling(second);
        await context.CompleteAsync(stopping);

        Assert.HasCount(1, observed);
        Assert.AreSame(failure, observed[0]);
        Assert.AreSame(failure, context.Owner.Fault);
        Assert.AreEqual(2, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }
}
