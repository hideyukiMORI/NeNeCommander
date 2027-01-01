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
    /// <summary>Only a fresh Escape dismisses one level, even across the return to Settings.</summary>
    [TestMethod]
    public void RouteWhenSettingsAreBehindLauncherLeavesNavigationNativeAndOwnsOneEscape()
    {
        KeyboardIntentMapper mapper = new(AdjustableClock.Create());
        int backs = 0;
        KeyboardKey[] native = [KeyboardKey.Tab, KeyboardKey.Space, KeyboardKey.Enter, KeyboardKey.Down, KeyboardKey.Up, KeyboardKey.J];
        foreach (KeyboardKey key in native)
        {
            Assert.IsFalse(LauncherKeyboard.Route(mapper, Input(key, KeyRepeatState.Initial), () => backs++));
        }
        Assert.IsTrue(LauncherKeyboard.Route(mapper, Input(KeyboardKey.Enter, KeyRepeatState.Repeated), () => backs++));
        KeyboardInput escape = Input(KeyboardKey.Escape, KeyRepeatState.Initial);
        KeyboardInput held = Input(KeyboardKey.Escape, KeyRepeatState.Repeated);
        Assert.IsTrue(LauncherKeyboard.Route(mapper, escape, () => backs++));
        Assert.IsTrue(LauncherKeyboard.Route(mapper, held, () => backs++));
        Assert.AreEqual(1, backs);
        _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(held));
        Assert.AreSame(UserIntent.Escape, Assert.IsInstanceOfType<MappedKeyboardIntent>(mapper.Map(escape)).Intent);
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
