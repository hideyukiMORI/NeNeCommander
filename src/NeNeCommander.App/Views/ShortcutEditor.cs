using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using NeNeCommander.Application.Settings;
using NeNeCommander.Infrastructure.Windows.Launching;
using NeNeCommander.Presentation.WinUI.Lifecycle;
using NeNeCommander.Presentation.WinUI.Settings;

namespace NeNeCommander.App.Views;

internal sealed class ShortcutEditor
{
    private readonly ViewTextResources _text;
    private readonly ShortcutDialog _shell;
    private readonly ShortcutCatalogView _list;
    private readonly ShortcutAppForm _app;
    private readonly ShortcutRecorder _toggle;
    private readonly StackPanel _global;
    private readonly AsyncWorkOwner _work;
    private Func<ShortcutCatalog, CancellationToken, Task<string?>> _save = null!;
    private ShortcutCatalog _current;
    private CancellationTokenSource? _pending;
    private bool _saving;
    private int _index;
    private Control? _return;
    private StackPanel? _confirm;
    private Control? _resume;

    internal ShortcutEditor(ViewTextResources text, ShortcutCatalog current, XamlRoot root, Action<Exception> defect)
    {
        _text = text;
        _work = new AsyncWorkOwner(defect);
        _current = current;
        _shell = new ShortcutDialog(this, root);
        _list = new ShortcutCatalogView(this);
        _app = new ShortcutAppForm(this, text);
        _app.Path.TextChanging += (_, _) =>
        {
            if (IsEditingApp && Message.EndsWith(Label("ShortcutReview"), StringComparison.Ordinal))
            {
                Message = string.Empty;
            }
        };
        _toggle = new ShortcutRecorder(this, "ShortcutToggle");
        _global = new StackPanel
        {
            Spacing = Gap,
            Children = { Note(Label("ShortcutGlobalHelp")), _toggle.WithClearButton() },
        };
        Navigation = new ShortcutNavigation(this, _shell, _app, _toggle);
        ListApps();
    }

    internal ShortcutNavigation Navigation { get; }

    internal WindowsShortcutSources Sources { get; private set; } = null!;

    internal ContentDialog Dialog => _shell.Dialog;

    internal bool CanClose => _shell.Page == _list.Body && !_saving;

    internal bool IsEditingApp => _shell.Page == _app.Body;

    internal string Message
    {
        get => _shell.Message;
        set => _shell.Message = value;
    }

    internal static double Gap => (double)Microsoft.UI.Xaml.Application.Current.Resources["SpacingOperationBarGap"];

    internal static string FileName(string path)
    {
        return path[(path.LastIndexOf('\\') + 1)..];
    }

    internal static Brush BrushFor(string name)
    {
        return (Brush)Microsoft.UI.Xaml.Application.Current.Resources[name];
    }

    internal string Label(string key)
    {
        return _text.GetString(key);
    }

    internal void Report(string key)
    {
        if (key is "ShortcutConflict" or "ShortcutRecorded" or "ShortcutCleared")
        {
            _shell.SetKeyConflict(key);
        }
        if (key is "ShortcutBadPath" or "ShortcutBadKey" or "ShortcutConflict" or "ShortcutDuplicate" or "ShortcutInvalid" or
            "ShortcutLimit" or "ShortcutUnavailable" or "ShortcutWriteFailed" or "ShortcutBadDrop" or "ShortcutWrongApp" or
            "ShortcutNoStore" or "ShortcutCaptureNeedsTarget")
        {
            _shell.Warn("⚠  " + Label(key));
            return;
        }
        Message = Label(key);
    }

    internal string CloseLabel(FrameworkElement page)
    {
        return page == _list.Body ? "ShortcutCancel" : page == _confirm ? string.Empty : "ShortcutBack";
    }

    private static TextBlock Note(string text)
    {
        return new() { Text = text, TextWrapping = TextWrapping.Wrap };
    }

    private void ListApps()
    {
        _list.Populate(_current, _index);
        _shell.Show("ShortcutEditor", _list.Body, string.Empty, FocusList);
    }

    private void FocusList()
    {
        if (_return is null)
        {
            _list.FocusRow();
        }
        else
        {
            _ = _return.Focus(FocusState.Keyboard);
        }
    }

    internal void Edit(int index)
    {
        _index = index;
        _return = index < 0 ? _list.Add : null;
        _app.Load(index < 0 ? null : _current.Apps[index]);
        ShowApp(_app.Path);
    }

    private void ShowApp(Control focus)
    {
        _shell.Show(_index < 0 ? "ShortcutNewApp" : "ShortcutEditApp", _app.Body,
            _index < 0 ? "ShortcutRegister" : "ShortcutSave", () =>
            {
                if (!focus.Focus(FocusState.Keyboard))
                {
                    _ = _app.Path.Focus(FocusState.Keyboard);
                }
            });
        if (_index >= 0)
        {
            TextBlock title = new() { Text = DraftTitle(), TextTrimming = TextTrimming.CharacterEllipsis };
            ToolTipService.SetToolTip(title, _current.Apps[_index].Path.CanonicalText);
            Dialog.Title = title;
        }
    }

    internal void EditToggle()
    {
        _return = _list.Toggle;
        _toggle.Text = _current.Toggle?.Label ?? string.Empty;
        ShowToggle();
    }

    private void ShowToggle()
    {
        _shell.Show("ShortcutGlobal", _global, "ShortcutSaveKey", () => _toggle.Field.Focus(FocusState.Keyboard));
    }

    internal void AskRemove()
    {
        RegisteredApp entry = _current.Apps[_index];
        string path = entry.Path.CanonicalText;
        Confirm("ShortcutRemove", FileName(path) + "    " + entry.Shortcut.Label + "\n" + path +
            "\n\n" + Label("ShortcutRemoveHelp"), "ShortcutConfirm", Remove);
        _resume = _app.Remove;
    }

    private void Confirm(string title, string message, string label, Action action)
    {
        _resume = Microsoft.UI.Xaml.Input.FocusManager.GetFocusedElement(Dialog.XamlRoot) as Control;
        Button accept = new() { Content = Label(label), Tag = label == "ShortcutConfirm" ? "LauncherDeleteFocus" : "LauncherDiscardFocus" };
        accept.Click += (_, _) => action();
        Button cancel = new() { Content = Label("ShortcutKeep") };
        cancel.Click += (_, _) => Back();
        StackPanel actions = new() { Orientation = Orientation.Horizontal, Spacing = Gap, Children = { cancel, accept } };
        _confirm = new StackPanel { Spacing = Gap, Children = { Note(message), actions } };
        _shell.Show(title, _confirm, string.Empty, () => cancel.Focus(FocusState.Keyboard));
    }

    internal void Back()
    {
        if (_saving || (IsEditingApp && _app.DismissPicker()))
        {
            return;
        }
        _pending?.Cancel();
        if (CanClose)
        {
            Close();
        }
        else if (_shell.Page == _confirm)
        {
            ResumeDraft();
        }
        else if (IsEditingApp ? _app.Dirty : _toggle.Text != (_current.Toggle?.Label ?? string.Empty))
        {
            Confirm("ShortcutDiscardTitle", DraftTitle() + "\n\n" + Label("ShortcutDiscardHelp"), "ShortcutDiscard", ListApps);
        }
        else
        {
            ListApps();
        }
    }

    private string DraftTitle()
    {
        if (!IsEditingApp)
        {
            return Label("ShortcutGlobal");
        }
        if (_index < 0)
        {
            return Label("ShortcutNewApp");
        }
        RegisteredApp entry = _current.Apps[_index];
        return Label("ShortcutEditApp") + "    " + entry.Shortcut.Label + "    " + FileName(entry.Path.CanonicalText);
    }

    private void ResumeDraft()
    {
        if (_return == _list.Toggle)
        {
            ShowToggle();
        }
        else
        {
            ShowApp(_resume ?? _app.Path);
        }
        RestoreConflict();
    }

    private void RestoreConflict()
    {
        string text = IsEditingApp ? _app.Key.Text : _toggle.Text;
        if (AppShortcut.Parse(text) is AppShortcut chord && Changes.Conflicts(chord, IsEditingApp ? _index : null))
        {
            Report("ShortcutConflict");
        }
    }

    internal bool RecordCurrent(AppShortcut chord)
    {
        return !_saving && (IsEditingApp ? _app.RecordCurrent(chord) : _shell.Page == _global && _toggle.RecordCurrent(chord));
    }

    internal void Recorded(ShortcutRecorder source, AppShortcut chord)
    {
        bool taken = Changes.Conflicts(chord, source == _toggle ? null : _index);
        Report(taken ? "ShortcutConflict" : "ShortcutRecorded");
    }

    private ShortcutChanges Changes => new(_current);

    internal void Import(string? path)
    {
        if (path is null)
        {
            Report("ShortcutBadDrop");
            return;
        }
        int index = Changes.Find(path);
        if (CanClose)
        {
            Edit(index);
            if (index >= 0)
            {
                Report("ShortcutExists");
                return;
            }
        }
        if (index >= 0 && index != _index)
        {
            Invalid("ShortcutDuplicate", _app.Path);
            return;
        }
        _app.Path.Text = path;
        if (_app.Key.Text.Length == 0)
        {
            _app.Key.Text = Changes.Suggest(FileName(path));
        }
        ShowApp(_app.Key);
        _app.Path.Select(path.Length, 0);
        Message = FileName(path) + "   " + Label("ShortcutReview");
        RestoreConflict();
    }

    internal void Invalid(string key, Control field)
    {
        _ = Dialog.DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
        {
            if (field.IsLoaded)
            {
                _ = field.Focus(FocusState.Keyboard);
                Report(key);
            }
        });
    }

    internal bool Begin(Func<CancellationToken, Task> action)
    {
        return _work.TryStart(async token =>
        {
            using CancellationTokenSource pending = CancellationTokenSource.CreateLinkedTokenSource(token);
            _pending = pending;
            _shell.Busy();
            try
            {
                await action(pending.Token);
            }
            finally
            {
                _pending = null;
                _shell.Ready();
            }
        });
    }

    private void Remove()
    {
        _ = Begin(async token =>
        {
            _saving = true;
            try
            {
                await PersistAsync(Changes.Remove(_index), "ShortcutRemoved", token);
            }
            finally
            {
                _saving = false;
            }
        });
    }

    internal void Save()
    {
        _ = Begin(SaveAsync);
    }

    private async Task SaveAsync(CancellationToken token)
    {
        _saving = true;
        try
        {
            if (_shell.Page == _global)
            {
                await PersistAsync(Changes.Toggle(_toggle.Text), "ShortcutToggleSaved", token);
            }
            else if (IsEditingApp && await _app.ReadAsync(token) is RegisteredApp entry)
            {
                await SaveAppAsync(entry, token);
            }
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task SaveAppAsync(RegisteredApp entry, CancellationToken token)
    {
        int existing = Changes.Find(entry.Path.CanonicalText);
        if (existing >= 0 && existing != _index)
        {
            Invalid("ShortcutDuplicate", _app.Path);
        }
        else if (Changes.Conflicts(entry.Shortcut, _index))
        {
            Invalid("ShortcutConflict", _app.Key);
        }
        else
        {
            await PersistAsync(Changes.Apply(_index, entry), "ShortcutSaved", token);
        }
    }

    private async Task PersistAsync(ShortcutCatalog? next, string success, CancellationToken token)
    {
        if (next is null)
        {
            if (_shell.Page == _global)
            {
                Invalid("ShortcutConflict", _toggle.Field);
            }
            else
            {
                Report("ShortcutLimit");
            }
            return;
        }
        if (await _save(next, token) is string error)
        {
            Report(error);
            return;
        }
        if (IsEditingApp)
        {
            _index = _index < 0 ? next.Apps.Count - 1 : _index;
            _return = null;
        }
        _current = next;
        ListApps();
        Report(success);
    }

    internal async Task ShowAsync(WindowsShortcutSources sources, Func<ShortcutCatalog, CancellationToken, Task<string?>> save)
    {
        Sources = sources;
        _save = save;
        _ = await Dialog.ShowAsync();
        _ = await _work.StopAsync();
    }

    internal void Close()
    {
        _shell.Close();
    }
}
