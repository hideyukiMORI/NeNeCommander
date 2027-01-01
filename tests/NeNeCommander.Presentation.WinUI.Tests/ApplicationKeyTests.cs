using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Settings;
using NeNeCommander.Presentation.WinUI.Input;
using Windows.System;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Application chords belong exclusively to the file list.</summary>
[TestClass]
public sealed class ApplicationKeyTests
{
    /// <summary>A shifted number in a pane resolves to the app while text and modal surfaces retain ownership.</summary>
    [TestMethod]
    public void MapApplicationWhenShiftedNumberMatchesAppUsesTheFullChord()
    {
        RegisteredApp? app = RegisteredApp.Create(@"C:\Sample.exe", "Ctrl+Shift+8", new LaunchOptions(), null);
        Assert.IsNotNull(app);
        ShortcutCatalog? catalog = ShortcutCatalog.Create("Ctrl+Shift+9", [app]);
        Assert.IsNotNull(catalog);
        AppShortcut? chord = KeyboardInputTranslator.TranslateShortcut(VirtualKey.Number8,
            VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift);
        KeyboardInput list = KeyboardInputTranslator.TranslateKeyData((int)VirtualKey.Number8,
            KeyRepeatState.Initial, KeyboardContext.FileList, KeyboardModifier.Control);
        Assert.AreSame(app, KeyboardIntentMapper.MapApplication(list, chord, catalog));
        Assert.IsNull(KeyboardIntentMapper.MapApplication(list, catalog.Toggle, catalog));
        KeyboardInput modal = KeyboardInputTranslator.TranslateKeyData((int)VirtualKey.Number8,
            KeyRepeatState.Initial, KeyboardContext.Settings, KeyboardModifier.Control);
        Assert.IsNull(KeyboardIntentMapper.MapApplication(modal, chord, catalog));
    }

    /// <summary>Capture and invocation use the same exact modifiers even with the same base key.</summary>
    [TestMethod]
    public void MapApplicationWhenModifiersChangeUsesOnlyTheMatchingChord()
    {
        RegisteredApp? first = RegisteredApp.Create(@"C:\First.exe", "Ctrl+Alt+F9", new LaunchOptions(), null);
        RegisteredApp? second = RegisteredApp.Create(@"C:\Second.exe", "Ctrl+Shift+F9", new LaunchOptions(), null);
        Assert.IsNotNull(first);
        Assert.IsNotNull(second);
        ShortcutCatalog? catalog = ShortcutCatalog.Create("Ctrl+Alt+Shift+F9", [first, second]);
        Assert.IsNotNull(catalog);
        VirtualKeyModifiers pair = VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift;
        AppShortcut? a = KeyboardInputTranslator.TranslateShortcut(VirtualKey.F9, VirtualKeyModifiers.Control | VirtualKeyModifiers.Menu);
        AppShortcut? b = KeyboardInputTranslator.TranslateShortcut(VirtualKey.F9, pair);
        AppShortcut? c = KeyboardInputTranslator.TranslateShortcut(VirtualKey.F9, pair | VirtualKeyModifiers.Menu);
        Assert.AreEqual(catalog.Toggle, c);
        KeyboardInput list = KeyboardInput.Create(KeyboardKey.Other, KeyboardModifier.Other, KeyRepeatState.Initial, KeyboardContext.FileList);
        KeyboardInput shift = KeyboardInput.Create(KeyboardKey.Other, KeyboardModifier.Control, KeyRepeatState.Initial, KeyboardContext.FileList);
        Assert.AreSame(first, KeyboardIntentMapper.MapApplication(list, a, catalog));
        Assert.AreSame(second, KeyboardIntentMapper.MapApplication(shift, b, catalog));
        Assert.IsNull(KeyboardIntentMapper.MapApplication(list, c, catalog));
        Assert.IsNull(KeyboardIntentMapper.MapApplication(list, null, catalog));
        Assert.IsNull(KeyboardInputTranslator.TranslateShortcut(VirtualKey.F12, pair));
        Assert.IsNull(KeyboardInputTranslator.TranslateShortcut(VirtualKey.C, VirtualKeyModifiers.Control));
        Assert.IsNull(KeyboardInputTranslator.TranslateShortcut(VirtualKey.C, pair | VirtualKeyModifiers.Windows));
        Assert.IsNull(KeyboardInputTranslator.TranslateShortcut(VirtualKey.Shift, pair));
        Assert.AreEqual("Ctrl+Shift+0", KeyboardInputTranslator.TranslateShortcut(VirtualKey.Number0, pair)?.Label);
    }

    /// <summary>The same key in an editor or modal surface cannot launch anything.</summary>
    [TestMethod]
    public void MapApplicationWhenFocusChangesPreservesNativeEditing()
    {
        RegisteredApp? app = RegisteredApp.Create(@"C:\Example.exe", "Ctrl+Alt+E", new LaunchOptions(), null);
        Assert.IsNotNull(app);
        ShortcutCatalog? catalog = ShortcutCatalog.Create("Ctrl+Alt+N", [app]);
        Assert.IsNotNull(catalog);
        KeyboardInput list = KeyboardInput.Create(KeyboardKey.Other, KeyboardModifier.Other, KeyRepeatState.Initial, KeyboardContext.FileList);
        Assert.AreSame(app, KeyboardIntentMapper.MapApplication(list, app.Shortcut, catalog));
        Assert.IsNull(KeyboardIntentMapper.MapApplication(list, catalog.Toggle, catalog));
        foreach (KeyboardContext context in new[] { KeyboardContext.TextEntry, KeyboardContext.AddressEntry,
            KeyboardContext.Modal, KeyboardContext.CommandPalette, KeyboardContext.Settings })
        {
            KeyboardInput input = KeyboardInput.Create(KeyboardKey.Other, KeyboardModifier.Other, KeyRepeatState.Initial, context);
            Assert.IsNull(KeyboardIntentMapper.MapApplication(input, app.Shortcut, catalog));
        }
    }
}
