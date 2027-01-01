using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Settings;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves explicit, ordered application registration in the settings editor.</summary>
[TestClass]
public sealed class ShortcutSettingsTests
{
    /// <summary>Only complete supported chords have a stable, conflict-checked identity.</summary>
    [TestMethod]
    public void ParseWhenChordIsIncompleteReservedOrAmbiguousRefuses()
    {
        foreach (string invalid in new[] { "F9", "Ctrl+X", "Ctrl+Shift+", "Alt+F4", "Ctrl+Shift+F12", "Ctrl+Shift+F0",
            "Ctrl+Shift+F01", "Ctrl+Shift+F1 ", "Ctrl+Shift+ß", "Ctrl+Alt+Delete", "Ctrl+Alt+Alt+F9", "Win+Shift+S" })
        {
            Assert.IsNull(AppShortcut.Parse(invalid), invalid);
        }
        Assert.AreEqual("Ctrl+Alt+Shift+F10", AppShortcut.Parse("ctrl+alt+shift+f10")?.Label);
        Assert.AreEqual("Ctrl+Alt+N", AppShortcut.Parse("ctrl+alt+n")?.Label);
        Assert.AreEqual("Ctrl+Shift+F1", AppShortcut.Parse("CTRL+SHIFT+f1")?.Label);
        RegisteredApp? app = RegisteredApp.Create(@"C:\Example.exe", "Ctrl+Shift+F9", new LaunchOptions(), null);
        Assert.IsNotNull(app);
        Assert.IsNull(ShortcutCatalog.Create("ctrl+shift+f9", [app]));
        Assert.IsNotNull(ShortcutCatalog.Create("Ctrl+Alt+F9", [app]));
    }

    /// <summary>A failed replacement keeps the prior working chord.</summary>
    [TestMethod]
    public async Task SubmitEditorAsyncWhenReplacementFailsRestoresLastSavedCatalogAsync()
    {
        ScriptedSettingsStore store = new(SettingsReadOutcome.Absent());
        TaskCompletionSource<SettingsWriteOutcome> saved = store.PlanWrite();
        TaskCompletionSource<SettingsWriteOutcome> failed = store.PlanWrite();
        SettingsSession session = new(store, SettingsReadOutcome.Absent(), static _ => { });
        RecordingCommanderObserver observer = new();
        ShortcutCatalog? catalog = ShortcutCatalog.Create("Ctrl+Alt+C", []);
        Assert.IsNotNull(catalog);
        _ = session.Open();
        Task first = session.SubmitEditorAsync(new ShortcutSelection(catalog), observer);
        Assert.IsFalse(first.IsCompleted);
        saved.SetResult(SettingsWriteOutcome.Succeeded());
        await first;
        Task second = session.SubmitEditorAsync(new ShortcutSelection(ShortcutCatalog.Empty), observer);
        failed.SetResult(SettingsWriteOutcome.Rejected(SettingsWriteFailureKind.IoFailure,
            SettingsDirectoryEffect.NotAttempted, SettingsWriteEffect.None));
        await second;
        Assert.AreSame(catalog, session.Current.Settings.Shortcuts);
        _ = Assert.IsInstanceOfType<SettingsPersistenceFailed>(session.Current.Persistence);
        await session.StopAsync();
    }

    /// <summary>Text commands, network paths and duplicate registrations cannot become applications.</summary>
    [TestMethod]
    public void CreateWhenTargetOrKeyIsAmbiguousRefuses()
    {
        LaunchOptions options = new();
        Assert.IsNull(RegisteredApp.Create(@"\\host\share\test.exe", "Ctrl+Alt+Q", options, null));
        Assert.IsNull(RegisteredApp.Create(@"test.exe", "Ctrl+Alt+Q", options, null));
        Assert.IsNull(RegisteredApp.Create(@"C:\test.exe /run", "Ctrl+Alt+Q", options, null));
        Assert.IsNull(RegisteredApp.Create(@"C:\test.exe", "Ctrl+Q", options, null));
        RegisteredApp? valid = RegisteredApp.Create(@"C:\test.exe", "Ctrl+Alt+Q", options, null);
        Assert.IsNotNull(valid);
        Assert.IsNull(ShortcutCatalog.Create("Ctrl+Alt+q", [valid]));
        Assert.IsNull(ShortcutCatalog.Create(null, [valid, valid]));
        Assert.IsNull(ShortcutCatalog.Create("Ctrl+Alt+Delete", []));
    }
}
