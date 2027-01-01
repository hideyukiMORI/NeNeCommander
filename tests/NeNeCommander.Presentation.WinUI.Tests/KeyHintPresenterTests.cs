using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Panes;
using NeNeCommander.Application.Settings;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves the displayed shortcut hints are generated from the canonical key map (KBD-005).</summary>
[TestClass]
public sealed class KeyHintPresenterTests
{
    /// <summary>Proves the file-list context shows the file commands in the approved order.</summary>
    [TestMethod]
    public void PresentWhenContextIsFileListShowsTheFileCommandsInOrder()
    {
        IReadOnlyList<KeyHint> hints = KeyHintPresenter.Present(KeyboardContext.FileList, KeyHintVisibility.Shown);

        Assert.HasCount(13, hints);
        AssertHint(hints[0], "KeyLabelF2", "IntentLabelRename");
        AssertHint(hints[1], "KeyLabelF5", "IntentLabelCopy");
        AssertHint(hints[2], "KeyLabelF6", "IntentLabelMove");
        AssertHint(hints[3], "KeyLabelF7", "IntentLabelCreateDirectory");
        AssertHint(hints[4], "KeyLabelF8", "IntentLabelDelete");
        AssertHint(hints[5], "KeyLabelTab", "IntentLabelActivateOtherPane");
        AssertHint(hints[6], "KeyLabelCtrlH", "IntentLabelToggleHiddenItems");
        AssertHint(hints[7], "KeyLabelCtrlP", "IntentLabelOpenCommandPalette");
        AssertHint(hints[8], "KeyLabelCtrlB", "IntentLabelOpenBookmarks");
        AssertHint(hints[9], "KeyLabelCtrlComma", "IntentLabelOpenSettings");
        AssertHint(hints[10], "KeyLabelF1", "IntentLabelOpenHelp");
        AssertHint(hints[11], "KeyLabelCtrlE", "IntentLabelOpenCurrentLocationInOtherPane");
        AssertHint(hints[12], "KeyLabelEscape", "IntentLabelEscape");
        Assert.AreEqual("SettingsEntryHint", hints[9].AutomationId);
        Assert.AreEqual(1, hints.Count(hint => hint.AutomationId.Length > 0));
    }

    /// <summary>Proves a pending modal shows only its two declared keys.</summary>
    [TestMethod]
    public void PresentWhenContextIsModalShowsOnlyConfirmAndEscape()
    {
        IReadOnlyList<KeyHint> hints = KeyHintPresenter.Present(KeyboardContext.Modal, KeyHintVisibility.Shown);

        Assert.HasCount(2, hints);
        AssertHint(hints[0], "KeyLabelEnter", "IntentLabelConfirm");
        AssertHint(hints[1], "KeyLabelEscape", "IntentLabelEscape");
        Assert.IsTrue(hints.All(hint => hint.AutomationId == string.Empty));
    }

    /// <summary>Proves the address modal retains its declared hints even with the ordinary footer hidden.</summary>
    [TestMethod]
    public void PresentWhenContextIsAddressEntryShowsConfirmAndCancelFromItsBindings()
    {
        IReadOnlyList<KeyHint> hints = KeyHintPresenter.Present(KeyboardContext.AddressEntry, KeyHintVisibility.Hidden);

        Assert.HasCount(5, hints);
        AssertHint(hints[0], "KeyLabelUp", "AddressPrevious");
        AssertHint(hints[1], "KeyLabelDown", "AddressNext");
        AssertHint(hints[2], "KeyLabelTab", "AddressComplete");
        AssertHint(hints[3], "KeyLabelEnter", "IntentLabelConfirm");
        AssertHint(hints[4], "KeyLabelEscape", "IntentLabelEscape");
        AssertLabelsComeFromBindings(KeyboardContext.AddressEntry);
    }

    /// <summary>Proves a context with no declared projection shows nothing.</summary>
    [TestMethod]
    public void PresentWhenContextDeclaresNoProjectionShowsNoHints()
    {
        Assert.IsEmpty(KeyHintPresenter.Present(KeyboardContext.TextEntry, KeyHintVisibility.Shown));
        Assert.IsEmpty(KeyHintPresenter.Present(KeyboardContext.NavigationSurface, KeyHintVisibility.Shown));
        Assert.IsEmpty(KeyHintPresenter.Present(KeyboardContext.CommandPalette, KeyHintVisibility.Shown));
    }

    /// <summary>Proves the Locations hint set never exposes the settings entry target.</summary>
    [TestMethod]
    public void PresentWhenContextIsLocationsHasNoSettingsEntryIdentifier()
    {
        IReadOnlyList<KeyHint> hints = KeyHintPresenter.Present(KeyboardContext.Locations, KeyHintVisibility.Shown);

        Assert.HasCount(4, hints);
        Assert.IsTrue(hints.All(hint => hint.AutomationId == string.Empty));
    }

    /// <summary>Proves the presenter rejects an absent context.</summary>
    [TestMethod]
    public void PresentWhenContextIsNullThrowsArgumentNullException()
    {
        MethodInfo method = typeof(KeyHintPresenter).GetMethod(
            nameof(KeyHintPresenter.Present),
            BindingFlags.Public | BindingFlags.Static) ??
            throw new AssertFailedException("The present method was not found.");

        TargetInvocationException failure = Assert.ThrowsExactly<TargetInvocationException>(
            () => method.Invoke(null, [null, KeyHintVisibility.Shown]));

        _ = Assert.IsInstanceOfType<ArgumentNullException>(failure.InnerException);
    }

    /// <summary>Proves every hint names a keystroke the canonical map really performs.</summary>
    [TestMethod]
    public void PresentWhenHintsAreShownEveryKeyLabelComesFromADeclaredBinding()
    {
        AssertLabelsComeFromBindings(KeyboardContext.FileList);
        AssertLabelsComeFromBindings(KeyboardContext.Modal);
    }

    /// <summary>Proves the binding-derived label projection preserves every declared modifier chord.</summary>
    [TestMethod]
    public void KeyLabelResourceKeyWhenBindingUsesModifierReturnsExactChordLabel()
    {
        AssertBindingLabel(KeyboardModifier.None, KeyboardKey.F5, "KeyLabelF5");
        AssertBindingLabel(KeyboardModifier.Control, KeyboardKey.D, "KeyLabelCtrlD");
        AssertBindingLabel(KeyboardModifier.Control, KeyboardKey.B, "KeyLabelCtrlB");
        AssertBindingLabel(KeyboardModifier.Control, KeyboardKey.H, "KeyLabelCtrlH");
        AssertBindingLabel(KeyboardModifier.Control, KeyboardKey.Comma, "KeyLabelCtrlComma");
        AssertBindingLabel(KeyboardModifier.Control, KeyboardKey.L, "KeyLabelCtrlL");
        AssertBindingLabel(KeyboardModifier.Control, KeyboardKey.P, "KeyLabelCtrlP");
        AssertBindingLabel(KeyboardModifier.Control, KeyboardKey.R, "KeyLabelCtrlR");
        AssertBindingLabel(KeyboardModifier.Control, KeyboardKey.U, "KeyLabelCtrlU");
        AssertBindingLabel(KeyboardModifier.Control, KeyboardKey.One, "KeyLabelCtrl1");
        AssertBindingLabel(KeyboardModifier.Control, KeyboardKey.Nine, "KeyLabelCtrl9");
        AssertBindingLabel(KeyboardModifier.Alt, KeyboardKey.Up, "KeyLabelAltUp");
        AssertBindingLabel(KeyboardModifier.Alt, KeyboardKey.Left, "KeyLabelAltLeft");
        AssertBindingLabel(KeyboardModifier.Alt, KeyboardKey.Right, "KeyLabelAltRight");
        AssertBindingLabel(KeyboardModifier.Control, KeyboardKey.Up, "KeyLabelUnmapped");
        AssertBindingLabel(KeyboardModifier.Alt, KeyboardKey.D, "KeyLabelUnmapped");
    }

    private static void AssertLabelsComeFromBindings(KeyboardContext context)
    {
        HashSet<string> declaredLabels = [];
        if (context == KeyboardContext.AddressEntry)
        {
            declaredLabels.UnionWith(MappedAddressAction.Hints.Select(hint => hint.KeyLabelResourceKey));
        }
        foreach (KeyBinding binding in KeyboardIntentMapper.BindingsFor(context))
        {
            _ = declaredLabels.Add(binding.KeyLabelResourceKey);
        }
        foreach (KeyHint hint in KeyHintPresenter.Present(context, KeyHintVisibility.Shown))
        {
            Assert.Contains(hint.KeyLabelResourceKey, declaredLabels);
        }
    }

    private static void AssertHint(KeyHint hint, string keyLabelResourceKey, string intentLabelResourceKey)
    {
        Assert.AreEqual(keyLabelResourceKey, hint.KeyLabelResourceKey);
        Assert.AreEqual(intentLabelResourceKey, hint.IntentLabelResourceKey);
    }

    private static void AssertBindingLabel(
        KeyboardModifier modifier,
        KeyboardKey key,
        string expectedResourceKey)
    {
        KeyBinding binding = new(KeyboardContext.FileList, key, modifier, UserIntent.Refresh);

        Assert.AreEqual(expectedResourceKey, binding.KeyLabelResourceKey);
    }
}
