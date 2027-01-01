using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Settings;
using NeNeCommander.Presentation.WinUI.Input;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Application chords belong exclusively to the file list.</summary>
[TestClass]
public sealed class ApplicationKeyTests
{
    /// <summary>The same key in an editor or modal surface cannot launch anything.</summary>
    [TestMethod]
    public void MapApplicationWhenFocusChangesPreservesNativeEditing()
    {
        RegisteredApp? app = RegisteredApp.Create(@"C:\Example.exe", "Ctrl+Alt+E", new LaunchOptions(), null);
        Assert.IsNotNull(app);
        ShortcutCatalog? catalog = ShortcutCatalog.Create("Ctrl+Alt+N", [app]);
        Assert.IsNotNull(catalog);
        KeyboardInput list = KeyboardInput.Create(KeyboardKey.Other, KeyboardModifier.Other, KeyRepeatState.Initial, KeyboardContext.FileList);
        Assert.AreSame(app, KeyboardIntentMapper.MapApplication(list, 'E', catalog));
        Assert.IsNull(KeyboardIntentMapper.MapApplication(list, 'N', catalog));
        foreach (KeyboardContext context in new[] { KeyboardContext.TextEntry, KeyboardContext.AddressEntry,
            KeyboardContext.Modal, KeyboardContext.CommandPalette, KeyboardContext.Settings })
        {
            KeyboardInput input = KeyboardInput.Create(KeyboardKey.Other, KeyboardModifier.Other, KeyRepeatState.Initial, context);
            Assert.IsNull(KeyboardIntentMapper.MapApplication(input, 'E', catalog));
        }
    }
}
