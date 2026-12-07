using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves combined terminal states control the sole close consumer, including copied record values.</summary>
[TestClass]
public sealed class WorkDrainCombinationTests
{
    /// <summary>Provides every pair of valid copied terminal values and its required close outcome.</summary>
    public static IEnumerable<object[]> CompletedDrains()
    {
        return [
            [WorkDrainState.NoObservedTaskDefect with { }, WorkDrainState.NoObservedTaskDefect with { }, WorkDrainState.NoObservedTaskDefect, 1],
            [WorkDrainState.NoObservedTaskDefect with { }, WorkDrainState.TaskDefectObserved with { }, WorkDrainState.TaskDefectObserved, 0],
            [WorkDrainState.TaskDefectObserved with { }, WorkDrainState.NoObservedTaskDefect with { }, WorkDrainState.TaskDefectObserved, 0],
            [WorkDrainState.TaskDefectObserved with { }, WorkDrainState.TaskDefectObserved with { }, WorkDrainState.TaskDefectObserved, 0],
        ];
    }

    /// <summary>Proves either observed defect prevents close without a new defect publication.</summary>
    [TestMethod]
    [DynamicData(nameof(CompletedDrains))]
    public void RequestCloseWhenTerminalStatesAreCombinedHonorsBothCompletedDrains(
        WorkDrainState first,
        WorkDrainState second,
        WorkDrainState expected,
        int expectedCloses)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(expected);
        List<Exception> observed = [];
        int closes = 0;
        WorkDrainState combined = WorkDrainState.Combine(first, second);
        WindowShutdownOwner shutdown = new(() => Task.FromResult(combined), () => closes++, observed.Add);

        bool accepted = shutdown.RequestClose();
        bool repeated = shutdown.RequestClose();

        Assert.IsTrue(accepted);
        Assert.IsFalse(repeated);
        Assert.AreSame(expected, combined);
        Assert.AreEqual(expectedCloses, closes);
        Assert.IsEmpty(observed);
    }

    /// <summary>Proves an absent input is a boundary defect, never a successful or refused close result.</summary>
    [TestMethod]
    public void CombineWhenEitherTerminalStateIsMissingRejectsThatArgument()
    {
        MethodInfo combine = typeof(WorkDrainState).GetMethod(nameof(WorkDrainState.Combine)) ??
            throw new AssertFailedException("The public terminal combination method was not found.");
        object?[] valid = [WorkDrainState.NoObservedTaskDefect, WorkDrainState.NoObservedTaskDefect];

        for (int index = 0; index < valid.Length; index++)
        {
            object?[] supplied = (object?[])valid.Clone();
            supplied[index] = null;
            TargetInvocationException failure = Assert.ThrowsExactly<TargetInvocationException>(
                () => combine.Invoke(null, supplied));
            ArgumentNullException actual = Assert.IsInstanceOfType<ArgumentNullException>(failure.InnerException);
            Assert.AreEqual(combine.GetParameters()[index].Name, actual.ParamName);
        }
    }
}
