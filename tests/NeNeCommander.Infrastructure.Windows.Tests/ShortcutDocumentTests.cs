using System;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Settings;
using NeNeCommander.Application.Windowing;
using NeNeCommander.Infrastructure.Windows.Launching;
using NeNeCommander.Infrastructure.Windows.Settings;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves all launch choices round-trip under the single settings codec.</summary>
[TestClass]
public sealed class ShortcutDocumentTests
{
    /// <summary>Windows messages must match the persisted modifiers and virtual key exactly.</summary>
    [TestMethod]
    [DataRow("Ctrl+Alt+C", 3, 67)]
    [DataRow("Ctrl+Shift+F9", 6, 120)]
    [DataRow("Ctrl+Alt+Shift+F11", 7, 122)]
    public void ValidateWhenHotkeyChangesPreservesNativeIdentity(string text, int flags, int key)
    {
        RegisteredApp? app = RegisteredApp.Create(@"C:\Example.exe", "Ctrl+Shift+1", new LaunchOptions(), null);
        Assert.IsNotNull(app);
        ShortcutCatalog? catalog = ShortcutCatalog.Create(text, [app]);
        Assert.IsNotNull(catalog);
        string document = Encoding.UTF8.GetString(SettingsDocumentSerializer.Serialize(UserSettings.Default.WithShortcuts(catalog)));
        SettingsRead read = Assert.IsInstanceOfType<SettingsRead>(SettingsDocumentValidator.Validate(document));
        AppShortcut? chord = read.Settings.Shortcuts.Toggle;
        Assert.IsNotNull(chord);
        Assert.AreEqual(text, chord.Label);
        Assert.AreEqual(app, read.Settings.Shortcuts.Apps[0]);
        Assert.AreEqual((uint)flags, WindowsForegroundToggle.ModifierFlags(chord));
        Assert.IsTrue(WindowsForegroundToggle.Matches(chord, (key << 16) | flags));
        Assert.IsFalse(WindowsForegroundToggle.Matches(chord, (key << 16) | (flags ^ 1)));
        Assert.IsFalse(WindowsForegroundToggle.Matches(chord, ((key + 1) << 16) | flags));
        Assert.IsFalse(WindowsForegroundToggle.Matches(null, (key << 16) | flags));
    }

    /// <summary>All eight flag combinations are independent.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    [DataRow(6)]
    [DataRow(7)]
    public void ValidateWhenSwitchesVaryPreservesChoices(int mask)
    {
        LaunchOptions options = new() { Reuse = (mask & 1) != 0, PlaceNew = (mask & 2) != 0, PlaceExisting = (mask & 4) != 0 };
        AppPlacement? placement = AppPlacement.Create(@"\\.\DISPLAY2", WindowBounds.Create(10, 20, 500, 640));
        RegisteredApp? app = RegisteredApp.Create(@"C:\Program Files\Sample.exe", "ctrl+alt+A", options, placement);
        Assert.IsNotNull(app);
        ShortcutCatalog? catalog = ShortcutCatalog.Create("Ctrl+Alt+C", [app]);
        Assert.IsNotNull(catalog);
        string document = Encoding.UTF8.GetString(SettingsDocumentSerializer.Serialize(UserSettings.Default.WithShortcuts(catalog)));
        SettingsRead read = Assert.IsInstanceOfType<SettingsRead>(SettingsDocumentValidator.Validate(document));
        Assert.AreEqual("Ctrl+Alt+C", read.Settings.Shortcuts.Toggle?.Label);
        Assert.HasCount(1, read.Settings.Shortcuts.Apps);
        Assert.AreEqual(app, read.Settings.Shortcuts.Apps[0]);
        Assert.AreEqual(options.PlaceNew ? placement : null, app.LaunchPlacement);
        Assert.AreEqual(options.PlaceExisting ? placement : null, app.ReusePlacement);
        Assert.AreEqual(document, Encoding.UTF8.GetString(SettingsDocumentSerializer.Serialize(read.Settings)));
    }

    /// <summary>Malformed hotkeys and placement cannot create partial settings.</summary>
    [TestMethod]
    [DataRow("Ctrl+Alt+A", "Ctrl+Alt+C")]
    [DataRow("Ctrl+Alt+A", "Ctrl+C")]
    [DataRow("Ctrl+Alt+A", "Ctrl+Alt+AA")]
    [DataRow("Sample.exe", "Sample.cmd")]
    [DataRow("Sample.exe", "Sample.exe /switch")]
    [DataRow("\"placeNew\":false", "\"placeNew\":true")]
    [DataRow("\"reuse\":true", "\"reuse\":true,\"reuse\":false")]
    [DataRow("\"placement\":null", "\"placement\":{}")]
    [DataRow("\"placement\":null", "\"placement\":1")]
    [DataRow("\"placement\":null", "\"unknown\":null")]
    public void ValidateWhenRegistrationIsMalformedRejectsWholeDocument(string from, string to)
    {
        RegisteredApp? app = RegisteredApp.Create(@"C:\Sample.exe", "Ctrl+Alt+A", new LaunchOptions(), null);
        Assert.IsNotNull(app);
        ShortcutCatalog? catalog = ShortcutCatalog.Create("Ctrl+Alt+C", [app]);
        Assert.IsNotNull(catalog);
        string document = Encoding.UTF8.GetString(SettingsDocumentSerializer.Serialize(UserSettings.Default.WithShortcuts(catalog)));
        ArgumentNullException.ThrowIfNull(from);
        string altered = document.Replace(from.Replace("+", "\\u002B", StringComparison.Ordinal), to, StringComparison.Ordinal);
        Assert.AreNotEqual(document, altered);
        _ = Assert.IsInstanceOfType<SettingsRejected>(SettingsDocumentValidator.Validate(altered));
    }

    /// <summary>Installing the upgrade never claims a key without a registration.</summary>
    [TestMethod]
    public void ValidateWhenLegacyHasNoBindingsPreservesVersionSixAndDisabledDefaults()
    {
        string document = Encoding.UTF8.GetString(SettingsDocumentSerializer.Serialize(UserSettings.Default));
        StringAssert.Contains(document, "\"schemaVersion\":6");
        SettingsRead read = Assert.IsInstanceOfType<SettingsRead>(SettingsDocumentValidator.Validate(document));
        Assert.IsNull(read.Settings.Shortcuts.Toggle);
        Assert.IsEmpty(read.Settings.Shortcuts.Apps);
    }
}
