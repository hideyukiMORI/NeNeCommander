using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace NeNeCommander.App.Views;

/// <summary>Keeps Vim movement outside explicit native text editing.</summary>
internal sealed class ShortcutTextEntry
{
    private TextBox? _active;
    private TextBox? _composing;

    internal bool IsEditing => _active is not null;

    internal bool Composing => _composing is not null;

    internal event System.Action? ModeChanged;

    internal Border Attach(TextBox field)
    {
        Border frame = new()
        {
            Child = field,
            BorderThickness = (Thickness)Microsoft.UI.Xaml.Application.Current.Resources["BorderNameEntryThickness"],
            CornerRadius = (CornerRadius)Microsoft.UI.Xaml.Application.Current.Resources["RadiusNameEntry"],
        };
        field.IsReadOnly = true;
        field.GotFocus += (_, _) =>
        {
            if (field.FocusState == FocusState.Pointer)
            {
                Start(field);
            }
        };
        field.AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler((_, _) => Start(field)), true);
        field.LostFocus += (_, _) => Leave(field);
        field.Unloaded += (_, _) => Leave(field);
        field.TextCompositionStarted += (_, _) => _composing = field;
        field.TextCompositionEnded += (_, _) => _composing = null;
        return frame;
    }

    internal void Start(TextBox field)
    {
        _active = field;
        field.IsReadOnly = false;
        ModeChanged?.Invoke();
    }

    internal void Finish()
    {
        if (_active is TextBox field)
        {
            Leave(field);
        }
    }

    private void Leave(TextBox field)
    {
        if (_active == field)
        {
            _active = null;
            _composing = null;
        }
        field.IsReadOnly = true;
    }
}
