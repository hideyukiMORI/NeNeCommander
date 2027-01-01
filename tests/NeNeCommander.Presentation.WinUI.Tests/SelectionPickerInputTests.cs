using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Input;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves the picker preserves native editing and one physical submit/cancel owner.</summary>
[TestClass]
public sealed class SelectionPickerInputTests
{
    /// <summary>The new entry shares the canonical mapper without stealing existing Ctrl+F3 sort.</summary>
    [TestMethod]
    public void MapWhenF3OpensPickerRetainsModifierAndRepeatBoundaries()
    {
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        KeyboardMappingTestContext.AssertMaps(mapper, KeyboardMappingTestContext.Input(KeyboardKey.F3), UserIntent.OpenSelectionPicker);
        foreach (KeyboardContext owner in new[] { KeyboardContext.FileList, KeyboardContext.SelectionPicker, KeyboardContext.SelectionPreview })
        {
            _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(KeyboardMappingTestContext.Repeated(KeyboardKey.F3, owner)));
        }
        KeyboardMappingTestContext.AssertMaps(mapper, KeyboardMappingTestContext.Input(KeyboardKey.F3, KeyboardModifier.Control), UserIntent.SortByName);
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(KeyboardMappingTestContext.Input(KeyboardKey.F3, KeyboardContext.TextEntry)));
    }

    /// <summary>Shift+F4 toggles once and cannot repeat as plain F4 after Shift is released.</summary>
    [TestMethod]
    public void MapWhenFollowingPreviewIsToggledGuardsThePhysicalPress()
    {
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        KeyboardInput input = KeyboardMappingTestContext.Input(KeyboardKey.F4, KeyboardModifier.Shift);
        KeyboardMappingTestContext.AssertMaps(mapper, input, UserIntent.ToggleFollowingPreview);
        _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(KeyboardInput.Create(
            KeyboardKey.F4, KeyboardModifier.Shift, KeyRepeatState.Repeated, KeyboardContext.FileList)));
        _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(
            KeyboardMappingTestContext.Repeated(KeyboardKey.F4, KeyboardContext.FileList)));
        KeyboardMappingTestContext.AssertMaps(mapper, KeyboardMappingTestContext.Input(KeyboardKey.F4), UserIntent.OpenPanePreview);
    }

    /// <summary>F4 uses the shared preview entry without taking Ctrl+F4 or text-editor input.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-013")]
    public void MapWhenF4OpensPreviewRetainsModifierAndRepeatBoundaries()
    {
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        KeyboardMappingTestContext.AssertMaps(mapper, KeyboardMappingTestContext.Input(KeyboardKey.F4), UserIntent.OpenPanePreview);
        foreach (KeyboardContext owner in new[] { KeyboardContext.FileList, KeyboardContext.SelectionPicker, KeyboardContext.SelectionPreview })
        {
            _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(KeyboardMappingTestContext.Repeated(KeyboardKey.F4, owner)));
        }
        KeyboardMappingTestContext.AssertMaps(mapper, KeyboardMappingTestContext.Input(KeyboardKey.F4, KeyboardModifier.Control), UserIntent.SortByExtension);
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(KeyboardMappingTestContext.Input(KeyboardKey.F4, KeyboardContext.TextEntry)));
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(KeyboardMappingTestContext.Input(KeyboardKey.F4, KeyboardContext.NavigationSurface)));
    }

    /// <summary>Arrows and admission use canonical palette actions while native editing keeps its modifiers.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-013")]
    public void MapWhenPickerOwnsQueryUsesSelectionActionsAndNativeEditing()
    {
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        foreach ((KeyboardKey key, CommandPaletteKeyAction action) in new[]
        {
            (KeyboardKey.Up, CommandPaletteKeyAction.MovePrevious),
            (KeyboardKey.Down, CommandPaletteKeyAction.MoveNext),
            (KeyboardKey.Enter, CommandPaletteKeyAction.Execute),
            (KeyboardKey.Escape, CommandPaletteKeyAction.Cancel),
            (KeyboardKey.Tab, CommandPaletteKeyAction.MoveFocus),
        })
        {
            Assert.AreSame(action, Assert.IsInstanceOfType<MappedCommandPaletteAction>(mapper.Map(
                KeyboardMappingTestContext.Input(key, KeyboardContext.SelectionPicker))).Action);
        }
        foreach ((KeyboardKey key, KeyboardModifier modifier) in new[]
        {
            (KeyboardKey.A, KeyboardModifier.Control), (KeyboardKey.Left, KeyboardModifier.Control),
            (KeyboardKey.Up, KeyboardModifier.Shift), (KeyboardKey.Tab, KeyboardModifier.Shift),
            (KeyboardKey.J, KeyboardModifier.None), (KeyboardKey.Slash, KeyboardModifier.None),
        })
        {
            _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(
                KeyboardMappingTestContext.Input(key, modifier, KeyboardContext.SelectionPicker)));
        }
    }

    /// <summary>The preview preserves scroll/copy keys; Escape cannot leak to the restored file list.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-013")]
    public void MapWhenPreviewOwnsInputKeepsNativeKeysAndConsumesHeldEscape()
    {
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        foreach (KeyboardKey key in new[] { KeyboardKey.Up, KeyboardKey.Down, KeyboardKey.Enter, KeyboardKey.Tab, KeyboardKey.PageDown })
        {
            _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(KeyboardMappingTestContext.Input(key, KeyboardContext.SelectionPreview)));
        }
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(
            KeyboardMappingTestContext.Input(KeyboardKey.A, KeyboardModifier.Control, KeyboardContext.SelectionPreview)));
        KeyboardMappingTestContext.AssertMaps(mapper,
            KeyboardMappingTestContext.Input(KeyboardKey.Escape, KeyboardContext.SelectionPreview), UserIntent.Escape);
        _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(KeyboardMappingTestContext.Repeated(KeyboardKey.Escape, KeyboardContext.FileList)));
    }

    /// <summary>Native close/cancel activation must not repeat as file open or selection after return.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-013")]
    public void MapWhenNativePreviewActivationClosesConsumesRepeatsInPane()
    {
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        foreach (KeyboardKey key in new[] { KeyboardKey.Enter, KeyboardKey.Space })
        {
            _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(KeyboardMappingTestContext.Input(key, KeyboardContext.SelectionPreview)));
            _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(KeyboardMappingTestContext.Repeated(key, KeyboardContext.FileList)));
            _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(KeyboardMappingTestContext.Repeated(key, KeyboardContext.SelectionPreview)));
            KeyboardMappingTestContext.AssertMaps(mapper, KeyboardMappingTestContext.Input(key),
                key == KeyboardKey.Enter ? UserIntent.OpenFocused : UserIntent.ToggleSelection);
        }
    }

    /// <summary>Submit and IME-owned Enter cannot repeat into a restored pane.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-013")]
    public void MapWhenSubmitOrCompositionEndsConsumesHeldEnter()
    {
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        _ = Assert.IsInstanceOfType<MappedCommandPaletteAction>(mapper.Map(
            KeyboardMappingTestContext.Input(KeyboardKey.Enter, KeyboardContext.SelectionPicker)));
        _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(KeyboardMappingTestContext.Repeated(KeyboardKey.Enter, KeyboardContext.FileList)));
        mapper.ObserveNativeInput(KeyboardMappingTestContext.Input(KeyboardKey.Enter, KeyboardContext.SelectionPicker));
        _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(KeyboardMappingTestContext.Repeated(KeyboardKey.Enter, KeyboardContext.SelectionPicker)));
        KeyboardMappingTestContext.AssertMaps(mapper, KeyboardMappingTestContext.Input(KeyboardKey.Enter), UserIntent.OpenFocused);
    }
}
