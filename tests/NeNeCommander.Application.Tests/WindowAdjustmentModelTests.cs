using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Windowing;

namespace NeNeCommander.Application.Tests;

/// <summary>
/// Proves the window-adjustment outcome, refusal, action, plan, decision, and state models are
/// contain exactly their declared cases and distinct published values. The external concrete-case
/// compiler proof is owned by eng/verify-record-closure.ps1 (ADR-0073).
/// </summary>
[TestClass]
public sealed class WindowAdjustmentModelTests
{
    /// <summary>Proves the refusal model holds exactly the declared reasons, each one distinct closed value.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    public void RefusalWhenEnumeratedIsExactlyTheDeclaredReasons()
    {
        WindowAdjustmentRefusal[] reasons =
        [
            WindowAdjustmentRefusal.CaptionWouldLeaveDesktop,
            WindowAdjustmentRefusal.AtMaximumSize,
            WindowAdjustmentRefusal.AtMinimumSize,
            WindowAdjustmentRefusal.WindowIsMaximized,
            WindowAdjustmentRefusal.WindowIsMinimized,
            WindowAdjustmentRefusal.WindowIsRestored,
            WindowAdjustmentRefusal.PresenterIsNotOverlapped,
            WindowAdjustmentRefusal.PlacementUnavailable,
            WindowAdjustmentRefusal.NoOtherDisplay,
            WindowAdjustmentRefusal.DisplayInformationUnavailable,
            WindowAdjustmentRefusal.WindowIsHidden,
            WindowAdjustmentRefusal.TargetCannotFit,
            WindowAdjustmentRefusal.CenterDoesNotFit,
        ];

        AssertClosedValueSet(typeof(WindowAdjustmentRefusal), reasons);
    }

    /// <summary>Proves the action and presenter-state models hold exactly their declared values.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    public void ActionAndPresenterStateWhenEnumeratedAreExactlyTheDeclaredValues()
    {
        AssertClosedValueSet(typeof(WindowAdjustmentAction), WindowAdjustmentPlannerTests.AllActions(),
            WindowAdjustmentAction.Place(WindowLayoutZone.Layouts[0][0]).GetType());
        AssertClosedValueSet(
            typeof(WindowPresenterState),
            [
                WindowPresenterState.Restored,
                WindowPresenterState.Maximized,
                WindowPresenterState.Minimized,
                WindowPresenterState.NotOverlapped,
                WindowPresenterState.Unavailable,
            ]);
    }

    /// <summary>
    /// Proves the outcome model is exactly none, planned, or refused, and that the plan, decision,
    /// and state models have exactly their declared cases, so a consumer's switch is exhaustive.
    /// </summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    public void OutcomePlanDecisionAndStateWhenEnumeratedHaveOnlyTheirDeclaredCases()
    {
        AssertCases(
            typeof(WindowAdjustmentOutcome),
            [WindowAdjustmentOutcome.None.GetType(), typeof(WindowActionPlanned), typeof(WindowActionRefused), typeof(WindowTransferReported)]);
        AssertCases(
            typeof(WindowAdjustmentPlan),
            [
                WindowAdjustmentPlan.Maximize.GetType(),
                WindowAdjustmentPlan.Restore.GetType(),
                typeof(WindowMovePlan),
                typeof(WindowResizePlan),
                typeof(WindowRefusedPlan),
                typeof(WindowTransferPlan),
            ]);
        AssertCases(
            typeof(WindowAdjustmentDecision),
            [WindowAdjustmentDecision.NothingToApply.GetType(), typeof(WindowAdjustmentPlanned)]);
        AssertCases(
            typeof(WindowAdjustmentState),
            [typeof(WindowAdjustmentClosed), typeof(WindowAdjustmentOpen)]);
        AssertCases(typeof(WindowTransferInput),
            [WindowTransferInput.NotRequested.GetType(), WindowTransferInput.Unavailable.GetType(), WindowTransferInput.Hidden.GetType(), typeof(WindowTransferAvailable)]);
        AssertClosedValueSet(typeof(WindowTransferEffect),
            new[] { WindowTransferEffect.NotApplied, WindowTransferEffect.Unconfirmed, WindowTransferEffect.Observed });
        Assert.AreNotSame(WindowAdjustmentPlan.Maximize, WindowAdjustmentPlan.Restore);
        Assert.AreNotEqual(WindowAdjustmentPlan.Maximize, WindowAdjustmentPlan.Restore);
    }

    private static void AssertClosedValueSet<T>(Type root, IReadOnlyList<T> values, params Type[] parameterized)
        where T : class
    {
        Type[] cases = [.. values.Select(value => value.GetType()), .. parameterized];
        AssertCases(root, cases);
        Assert.HasCount(values.Count, values.Distinct());
        PropertyInfo[] published = root.GetProperties(BindingFlags.Public | BindingFlags.Static);
        Assert.HasCount(values.Count, published);
        foreach (PropertyInfo property in published)
        {
            Assert.Contains((T)property.GetValue(null)!, values);
        }
    }

    private static void AssertCases(Type root, Type[] expected)
    {
        Assert.IsTrue(root.IsAbstract);
        foreach (ConstructorInfo constructor in root.GetConstructors(
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Where(
                constructor => !IsRecordCopyConstructor(root, constructor)))
        {
            Assert.IsFalse(constructor.IsPublic || constructor.IsFamily || constructor.IsFamilyOrAssembly);
        }
        Type[] derived =
        [
            .. root.Assembly.GetTypes().Where(type => type != root && root.IsAssignableFrom(type)),
        ];
        Assert.HasCount(expected.Length, derived);
        Assert.HasCount(expected.Length, expected.Distinct());
        foreach (Type type in derived)
        {
            Assert.IsTrue(type.IsSealed, type.Name + " must be sealed.");
            Assert.Contains(type, expected);
        }
    }

    /// <summary>
    /// The protected record copy constructor is inspected separately by the external compiler proof.
    /// This local test checks the ordinary constructor policy and the in-assembly known cases only.
    /// </summary>
    private static bool IsRecordCopyConstructor(Type root, ConstructorInfo constructor)
    {
        ParameterInfo[] parameters = constructor.GetParameters();
        return parameters.Length == 1 && parameters[0].ParameterType == root;
    }
}
