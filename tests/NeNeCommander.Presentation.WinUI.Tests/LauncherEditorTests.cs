using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Settings;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Settings;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves launcher input ownership and isolated catalog edits.</summary>
[TestClass]
public sealed class LauncherEditorTests
{
    /// <summary>All declared navigation aliases agree and only Tab cycles at either edge.</summary>
    [TestMethod]
    public void LauncherMovesLikeSettingsAndKeepsItsOwnFocus()
    {
        KeyboardIntentMapper mapper = new(AdjustableClock.Create());
        foreach (KeyBinding binding in KeyboardIntentMapper.LauncherBindings)
        {
            KeyboardInput input = KeyboardInput.Create(binding.Key, binding.Modifier, KeyRepeatState.Initial, KeyboardContext.Settings);
            Assert.AreSame(binding.Intent, Assert.IsInstanceOfType<MappedKeyboardIntent>(mapper.MapLauncher(input)).Intent);
        }
        Assert.AreEqual(0, LauncherKeyboard.Destination(2, 3, KeyboardKey.Tab, UserIntent.MoveNext));
        Assert.AreEqual(2, LauncherKeyboard.Destination(0, 3, KeyboardKey.Tab, UserIntent.MovePrevious));
        Assert.AreEqual(2, LauncherKeyboard.Destination(2, 3, KeyboardKey.J, UserIntent.MoveNext));
        Assert.AreEqual(0, LauncherKeyboard.Destination(0, 3, KeyboardKey.Up, UserIntent.MovePrevious));
        Assert.AreEqual(-1, LauncherKeyboard.Destination(-1, 0, KeyboardKey.Tab, UserIntent.MoveNext));
        Assert.IsTrue(LauncherKeyboard.MovesRow(KeyboardKey.K));
        Assert.IsFalse(LauncherKeyboard.MovesRow(KeyboardKey.H));
        Assert.IsFalse(LauncherKeyboard.MovesRow(KeyboardKey.Tab));
    }

    /// <summary>Editing, key recording, and held commands never move or dismiss a parent layer.</summary>
    [TestMethod]
    public void LauncherKeepsNativeTextAndConsumesRepeatedActivation()
    {
        KeyboardIntentMapper mapper = new(AdjustableClock.Create());
        KeyboardKey[] native = [KeyboardKey.H, KeyboardKey.J, KeyboardKey.K, KeyboardKey.L, KeyboardKey.Up, KeyboardKey.Down, KeyboardKey.Space];
        foreach (KeyboardKey key in native)
        {
            _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.MapLauncher(
                KeyboardInput.Create(key, KeyboardModifier.None, KeyRepeatState.Initial, KeyboardContext.TextEntry)));
            _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.MapLauncher(
                KeyboardInput.Create(key, KeyboardModifier.Control, KeyRepeatState.Initial, KeyboardContext.Settings)));
        }
        KeyboardKey[] activation = [KeyboardKey.Enter, KeyboardKey.Space, KeyboardKey.Escape];
        foreach (KeyboardKey key in activation)
        {
            _ = mapper.MapLauncher(Input(key, KeyRepeatState.Initial));
            _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.MapLauncher(Input(key, KeyRepeatState.Repeated)));
        }
        _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(Input(KeyboardKey.Escape, KeyRepeatState.Repeated)));
        _ = Assert.IsInstanceOfType<MappedKeyboardIntent>(mapper.Map(Input(KeyboardKey.Escape, KeyRepeatState.Initial)));
    }

    /// <summary>Produced letters navigate, while modified chords remain recordable.</summary>
    [TestMethod]
    public void LauncherTranslatesCharactersAndReverseTab()
    {
        KeyboardIntentMapper mapper = new(AdjustableClock.Create());
        foreach (char letter in "hjkl")
        {
            KeyboardInput input = KeyboardInputTranslator.TranslateCharacterData(
                letter, KeyRepeatState.Initial, KeyboardContext.Settings, KeyboardModifier.None);
            UserIntent intent = letter is 'h' or 'k' ? UserIntent.MovePrevious : UserIntent.MoveNext;
            Assert.AreSame(intent, Assert.IsInstanceOfType<MappedKeyboardIntent>(mapper.MapLauncher(input)).Intent);
        }
        int tab = (int)Windows.System.VirtualKey.Tab;
        Assert.IsTrue(KeyboardInputTranslator.RequiresShiftState(tab, KeyboardContext.Settings));
        KeyboardInput reverse = KeyboardInputTranslator.TranslateKeyData(
            tab, KeyRepeatState.Initial, KeyboardContext.Settings, KeyboardModifier.Shift);
        Assert.AreSame(UserIntent.MovePrevious, Assert.IsInstanceOfType<MappedKeyboardIntent>(mapper.MapLauncher(reverse)).Intent);
        Assert.AreEqual("Ctrl+Shift+J", KeyboardInputTranslator.TranslateShortcut(
            Windows.System.VirtualKey.J, Windows.System.VirtualKeyModifiers.Control | Windows.System.VirtualKeyModifiers.Shift)?.Label);
    }

    /// <summary>Saving or clearing the global toggle never applies the selected app draft.</summary>
    [TestMethod]
    public void ToggleWhenOneAppIsRegisteredPreservesItAndRejectsItsKey()
    {
        RegisteredApp app = App(@"C:\Studio\Editor.exe", "Ctrl+Shift+8");
        ShortcutChanges changes = new(ShortcutCatalog.Create("Ctrl+Shift+9", [app])!);
        Assert.IsTrue(changes.Conflicts(app.Shortcut, null));
        Assert.IsNull(changes.Toggle(app.Shortcut.Label));
        Assert.AreSame(app, changes.Toggle("Ctrl+Shift+7")!.Apps[0]);
        ShortcutCatalog cleared = changes.Toggle(string.Empty)!;
        Assert.IsNull(cleared.Toggle);
        Assert.AreSame(app, cleared.Apps[0]);
    }

    /// <summary>Identical filenames are independent targets and removal only affects the chosen row.</summary>
    [TestMethod]
    public void ApplyWhenTwoPathsShareANamePreservesTheOtherRegistrationAndGlobalKey()
    {
        RegisteredApp first = App(@"C:\Studio\Editor.exe", "Ctrl+Alt+E");
        RegisteredApp second = App(@"D:\Other\Editor.exe", "Ctrl+Alt+D");
        ShortcutCatalog original = ShortcutCatalog.Create("Ctrl+Alt+I", [first])!;
        ShortcutChanges changes = new(original);
        Assert.AreEqual(0, changes.Find(@"C:\STUDIO\editor.exe"));
        Assert.AreEqual(-1, changes.Find(second.Path.CanonicalText));
        Assert.IsFalse(changes.Conflicts(first.Shortcut, 0));
        Assert.IsTrue(changes.Conflicts(first.Shortcut, -1));
        Assert.IsTrue(changes.Conflicts(original.Toggle!, 0));
        Assert.AreEqual("Ctrl+Alt+D", changes.Suggest("Editor.exe"));
        Assert.IsNull(changes.Apply(-1, first));
        ShortcutCatalog both = changes.Apply(-1, second)!;
        ShortcutChanges edit = new(both);
        Assert.IsNull(edit.Apply(1, first));
        Assert.AreSame(second, edit.Remove(0)!.Apps[0]);
        RegisteredApp updated = App(second.Path.CanonicalText, "Ctrl+Shift+7");
        ShortcutCatalog saved = edit.Apply(1, updated)!;
        Assert.AreSame(first, saved.Apps[0]);
        Assert.AreSame(updated, saved.Apps[1]);
        Assert.AreEqual(original.Toggle, saved.Toggle);
        Assert.AreSame(second, both.Apps[1]);
    }

    private static RegisteredApp App(string path, string key)
    {
        return RegisteredApp.Create(path, key, new LaunchOptions(), null)!;
    }

    private static KeyboardInput Input(KeyboardKey key, KeyRepeatState state)
    {
        return KeyboardInput.Create(key, KeyboardModifier.None, state, KeyboardContext.Settings);
    }
}
