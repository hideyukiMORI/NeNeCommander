using System;
using Microsoft.UI.Xaml.Input;
using NeNeCommander.App.Input;
using NeNeCommander.Presentation.WinUI.Input;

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

    internal void KeyDown(KeyRoutedEventArgs args)
    {
        if (_callbacks.Stopped())
        {
            args.Handled = true;
            return;
        }
        KeyboardInput input = WinUiKeyboardInputTranslator.TranslateKey(args, _callbacks.Context());
        bool consumesFocus = _bookmarks.ObserveInput(input);
        if (_callbacks.Composing() || _bookmarks.HasOpenSelector)
        {
            _mapper.ObserveNativeInput(input);
            _bookmarks.ObserveNativeInput(input);
            return;
        }
        KeyboardMappingOutcome outcome = _mapper.Map(input);
        if (_deferModalConfirm())
        {
            outcome = KeyboardIntentMapper.DeferModalConfirmToNativeControl(outcome);
        }
        args.Handled = consumesFocus || _callbacks.Forward(outcome);
        if (!args.Handled && (input.RepeatState == KeyRepeatState.Initial || input.Key != KeyboardKey.Other))
        {
            _bookmarks.ObserveNativeInput(input);
        }
    }

    internal void CharacterReceived(CharacterReceivedRoutedEventArgs args)
    {
        if (_callbacks.Stopped())
        {
            args.Handled = true;
            return;
        }
        KeyboardInput input = WinUiKeyboardInputTranslator.TranslateCharacter(args, _callbacks.Context());
        args.Handled = !_callbacks.Composing() && _callbacks.Forward(_mapper.Map(input));
        if (!args.Handled)
        {
            _bookmarks.ObserveNativeInput(input);
        }
    }
}
