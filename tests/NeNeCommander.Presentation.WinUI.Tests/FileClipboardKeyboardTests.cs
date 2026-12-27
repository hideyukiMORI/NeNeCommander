using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Panes;
using Windows.System;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Checks list-only clipboard admission without a system clipboard or a native key hook.</summary>
[TestClass]
[TestCategory("Adversarial")]
[TestProperty("ThreatId", "ADV-014")]
public sealed class FileClipboardKeyboardTests
{
    /// <summary>All control aliases map once and carry the exact displayed owner.</summary>
    [TestMethod]
    [DataRow("cC\u0003", VirtualKey.C)]
    [DataRow("xX\u0018", VirtualKey.X)]
    [DataRow("vV\u0016", VirtualKey.V)]
    public async Task MapWhenListOwnsControlCharacterBindsOnlyInitialPressAsync(string aliases, VirtualKey key)
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        PaneSnapshot expected = fixture.Session.Current.Panes.Left;
        PanePresentation list = PaneListingTestContext.Present(expected);
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        Assert.IsNotNull(aliases);
        FileClipboardBinding binding = key == VirtualKey.C ? FileClipboardBinding.Copy
            : key == VirtualKey.X ? FileClipboardBinding.Cut : FileClipboardBinding.Paste;
        KeyboardInput raw = KeyboardInputTranslator.TranslateKeyData((int)key, KeyRepeatState.Initial,
            KeyboardContext.FileList, KeyboardModifier.Control);
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(raw, fixture.Session, list));
        foreach (char alias in aliases)
        {
            Assert.IsTrue(KeyboardInputTranslator.RequiresCharacterShiftState(alias, KeyboardContext.FileList));
            KeyboardInput input = Character(alias, KeyboardModifier.Control);
            Assert.AreSame(binding.Key, input.Key);
            MappedFileClipboardAction mapped = Assert.IsInstanceOfType<MappedFileClipboardAction>(
                mapper.Map(input, fixture.Session, list));
            Assert.AreSame(binding, mapped.Binding);
            Assert.AreSame(expected, mapped.Expected);
            KeyboardInput repeat = KeyboardInputTranslator.TranslateCharacterData(alias, KeyRepeatState.Repeated,
                KeyboardContext.FileList, KeyboardModifier.Control);
            _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(repeat, fixture.Session, list));
        }
    }

    /// <summary>A default host, stale projection or a new input owner cannot dispatch a file action.</summary>
    [TestMethod]
    public async Task MapWhenFocusOrSessionChangesPassesThroughAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        PaneSnapshot expected = fixture.Session.Current.Panes.Left;
        PanePresentation list = PaneListingTestContext.Present(expected);
        PanePresentation passive = PaneListingPresenter.Present(expected, PaneFrame.Passive, TestMetadataFormats.Utc);
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        KeyboardInput input = Character('v', KeyboardModifier.Control);
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(input));
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(input, fixture.Session));
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(input, focusedList: list));
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(input, fixture.Session, passive));
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(input, fixture.Session, fixture.PresentRight()));
        await fixture.LoadAsync();
        Assert.AreNotSame(expected, fixture.Session.Current.Panes.Left);
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(input, fixture.Session, list));
        list = PaneListingTestContext.Present(fixture.Session.Current.Panes.Left);
        _ = await fixture.HandleAsync(UserIntent.FocusAddress);
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(input, fixture.Session, list));
    }

    /// <summary>Translation never reassigns native text, modal, menu or navigation input.</summary>
    [TestMethod]
    public void TranslateCharacterDataWhenOwnerIsNotFileListKeepsNativeInput()
    {
        foreach (object[] row in SelectionTranslationTests.Contexts())
        {
            KeyboardContext context = (KeyboardContext)row[0];
            if (context == KeyboardContext.FileList)
            {
                continue;
            }
            foreach (char alias in "cCxXvV\u0003\u0018\u0016")
            {
                Assert.IsFalse(KeyboardInputTranslator.RequiresCharacterShiftState(alias, context));
                KeyboardInput input = KeyboardInputTranslator.TranslateCharacterData(alias, KeyRepeatState.Initial,
                    context, KeyboardModifier.Control);
                Assert.AreSame(KeyboardKey.Other, input.Key);
                _ = Assert.IsInstanceOfType<KeyboardPassThrough>(KeyboardMappingTestContext.CreateMapper().Map(input));
            }
        }
    }

    /// <summary>Only unmodified Control chords are eligible and the two passive transfers are unchanged.</summary>
    [TestMethod]
    public async Task MapWhenModifiersDifferKeepsExistingBindingsAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        PanePresentation list = PaneListingTestContext.Present(fixture.Session.Current.Panes.Left);
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        foreach (KeyboardModifier modifier in new[] { KeyboardModifier.Other, KeyboardModifier.None, KeyboardModifier.Alt, KeyboardModifier.Shift })
        {
            foreach (char alias in "cCxXvV\u0003\u0018\u0016")
            {
                _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(Character(alias, modifier), fixture.Session, list));
            }
        }
        Assert.AreSame(UserIntent.Copy, Assert.IsInstanceOfType<MappedKeyboardIntent>(
            mapper.Map(KeyboardMappingTestContext.Input(KeyboardKey.F5), fixture.Session, list)).Intent);
        Assert.AreSame(UserIntent.Move, Assert.IsInstanceOfType<MappedKeyboardIntent>(
            mapper.Map(KeyboardMappingTestContext.Input(KeyboardKey.F6), fixture.Session, list)).Intent);
    }

    /// <summary>Even a recognized key cannot bypass the mapper's independent context and modifier check.</summary>
    [TestMethod]
    public async Task MapWhenRecognizedClipboardKeyHasAnotherOwnerRefusesFileActionAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        PanePresentation list = PaneListingTestContext.Present(fixture.Session.Current.Panes.Left);
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        foreach (FileClipboardBinding binding in KeyboardIntentMapper.FileClipboardBindings)
        {
            KeyboardInput native = KeyboardMappingTestContext.Input(binding.Key, KeyboardModifier.Control, KeyboardContext.TextEntry);
            KeyboardInput shifted = KeyboardMappingTestContext.Input(binding.Key, KeyboardModifier.Other);
            _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(native, fixture.Session, list));
            _ = Assert.IsInstanceOfType<KeyboardPassThrough>(mapper.Map(shifted, fixture.Session, list));
        }
    }

    /// <summary>Translating a character alone must not consume a pending gg prefix.</summary>
    [TestMethod]
    public async Task MapWhenClipboardActionHasNotStartedPreservesPendingChordAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        KeyboardInput prefix = KeyboardMappingTestContext.Input(KeyboardKey.LowerG);
        KeyboardInput copy = Character('c', KeyboardModifier.Control);
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        _ = mapper.Map(prefix);
        _ = mapper.Map(copy);
        KeyboardMappingTestContext.AssertMaps(mapper, prefix, UserIntent.FocusFirst);
        _ = mapper.Map(prefix);
        _ = Assert.IsInstanceOfType<MappedFileClipboardAction>(
            mapper.Map(copy, fixture.Session, PaneListingTestContext.Present(fixture.Session.Current.Panes.Left)));
        KeyboardMappingTestContext.AssertMaps(mapper, prefix, UserIntent.FocusFirst);
    }

    /// <summary>Every clipboard key has a unique declaration outside ordinary file-list bindings.</summary>
    [TestMethod]
    public void FileClipboardBindingsWhenComparedWithFileListAreUnique()
    {
        HashSet<KeyboardKey> keys = [.. KeyboardIntentMapper.BindingsFor(KeyboardContext.FileList)
            .Where(binding => binding.Modifier == KeyboardModifier.Control).Select(binding => binding.Key)];
        Assert.HasCount(3, KeyboardIntentMapper.FileClipboardBindings);
        foreach (FileClipboardBinding binding in KeyboardIntentMapper.FileClipboardBindings)
        {
            Assert.IsTrue(keys.Add(binding.Key));
        }
        Assert.AreEqual("KeyLabelC", FileClipboardBinding.Copy.Key.LabelResourceKey);
        Assert.AreEqual("KeyLabelX", FileClipboardBinding.Cut.Key.LabelResourceKey);
        Assert.AreEqual("KeyLabelV", FileClipboardBinding.Paste.Key.LabelResourceKey);
    }

    private static KeyboardInput Character(char value, KeyboardModifier modifier)
    {
        return KeyboardInputTranslator.TranslateCharacterData(value, KeyRepeatState.Initial, KeyboardContext.FileList, modifier);
    }
}
