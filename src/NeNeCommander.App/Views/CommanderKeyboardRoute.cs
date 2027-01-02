using System;
using Microsoft.UI.Xaml.Input;
using NeNeCommander.App.Input;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.App.Views;

// Owns native translation/forwarding through the existing mapper and repeat guard.
internal sealed class CommanderKeyboardRoute
{
    private readonly KeyboardIntentMapper _mapper;
    private readonly BookmarkManagerView _bookmarks;
    private readonly CommanderKeyboardCallbacks _callbacks;
    private readonly Func<bool> _deferModalConfirm;

    internal CommanderKeyboardRoute(KeyboardIntentMapper mapper, BookmarkManagerView bookmarks,
        CommanderKeyboardCallbacks callbacks, Func<bool> deferModalConfirm)
    {
        _mapper = mapper;
        _bookmarks = bookmarks;
        _callbacks = callbacks;
        _deferModalConfirm = deferModalConfirm;
    }

    internal WslStartGuard? Wsl { get; init; }

    internal ApplicationShortcutHost? Applications { get; set; }

    internal void LauncherKey(object _, KeyRoutedEventArgs args)
    {
        KeyboardInput input = WinUiKeyboardInputTranslator.TranslateKey(args, KeyboardContext.Settings);
        args.Handled = RouteLauncher(input);
    }

    internal void LauncherCharacter(Microsoft.UI.Xaml.UIElement _, CharacterReceivedRoutedEventArgs args)
    {
        KeyboardInput input = WinUiKeyboardInputTranslator.TranslateCharacter(args, KeyboardContext.Settings);
        args.Handled = RouteLauncher(input);
    }

    internal bool RouteLauncher(KeyboardInput input)
    {
        return Applications?.Editor is ShortcutEditor editor && editor.Navigation.Route(_mapper, input);
    }

    internal void KeyDown(KeyRoutedEventArgs args, FileClipboardInput clipboard, PanePresentation? focused)
    {
        if (Wsl is { IsOpen: true })
        {
            return;
        }
        if (_callbacks.Stopped())
        {
            args.Handled = true;
            return;
        }
        if (Applications?.Editor is not null)
        {
            clipboard.Reset();
            LauncherKey(this, args);
            return;
        }
        RouteKey(args, clipboard, focused);
    }

    private void RouteKey(KeyRoutedEventArgs args, FileClipboardInput clipboard, PanePresentation? focused)
    {
        KeyboardInput input = WinUiKeyboardInputTranslator.TranslateKey(args, _callbacks.Context());
        bool consumesFocus = _bookmarks.ObserveInput(input);
        if (_callbacks.Composing() || _bookmarks.HasOpenSelector)
        {
            clipboard.Reset();
            _mapper.ObserveNativeInput(input);
            _bookmarks.ObserveNativeInput(input);
            return;
        }
        // Clipboard operations need a specific realized row. The launcher needs only file-list input ownership.
        if (!consumesFocus &&
            Applications?.TryInvoke(input, WinUiKeyboardInputTranslator.ApplicationKey(args)) == true)
        {
            clipboard.Reset();
            _mapper.ObserveNativeInput(input);
            args.Handled = true;
            return;
        }
        clipboard.ObservePreview(input, focused);
        KeyboardMappingOutcome outcome = MapForControl(input);
        args.Handled = consumesFocus || _callbacks.Forward(outcome);
        if (!args.Handled && (input.RepeatState == KeyRepeatState.Initial || input.Key != KeyboardKey.Other))
        {
            _bookmarks.ObserveNativeInput(input);
        }
    }

    private KeyboardMappingOutcome MapForControl(KeyboardInput input)
    {
        KeyboardMappingOutcome outcome = _mapper.Map(input);
        return _deferModalConfirm() ? KeyboardIntentMapper.DeferModalConfirmToNativeControl(outcome) : outcome;
    }

    internal void CharacterReceived(CharacterReceivedRoutedEventArgs args, FileClipboardInput clipboard, PanePresentation? focused)
    {
        if (Wsl is { IsOpen: true })
        {
            return;
        }
        if (_callbacks.Stopped())
        {
            args.Handled = true;
            return;
        }
        if (Applications?.Editor is not null)
        {
            clipboard.Reset();
            args.Handled = RouteLauncher(WinUiKeyboardInputTranslator.TranslateCharacter(args, KeyboardContext.Settings));
            return;
        }
        KeyboardInput input = WinUiKeyboardInputTranslator.TranslateCharacter(args, _callbacks.Context());
        if (_callbacks.Composing())
        {
            clipboard.Reset();
            args.Handled = false;
        }
        else
        {
            args.Handled = _callbacks.Forward(clipboard.MapCharacter(_mapper, input, _bookmarks.HasOpenSelector ? null : focused));
        }
        if (!args.Handled)
        {
            _bookmarks.ObserveNativeInput(input);
        }
    }
}
