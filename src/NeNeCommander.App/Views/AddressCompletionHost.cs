using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Lifecycle;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.App.Views;

/// <summary>Owns a single coalescing observation lane for the window's address editor.</summary>
internal sealed class AddressCompletionHost
{
    private readonly AsyncWorkOwner _work;
    private readonly Func<CommanderSnapshot> _snapshot;
    private readonly Func<AddressEditorState, FileSystemPath, CancellationToken, Task<DirectoryListing?>> _observe;
    private readonly Func<AddressEditorState, CancellationToken, Task<LocationsState>> _discover;
    private readonly Func<string, string> _localize;
    private bool _rootsRequested;
    private readonly DispatcherQueueTimer _timer;
    private readonly AddressResultsView _view;
    private readonly TextBox _input;
    private AddressEditorPresentation? _editor;
    private AddressSuggestions? _catalog;
    private DirectoryListing? _cached;
    private FileSystemPath? _pending;
    private bool _suspended;
    private int _selected = -1;
    private IReadOnlyList<AddressCandidate> _rows = [];
    private string _draft = string.Empty;

    internal AddressCompletionHost(Grid overlay, ViewTextResources resources, CommanderWindowDependencies dependencies)
    {
        _work = new AsyncWorkOwner(dependencies.DefectObserver);
        _snapshot = () => dependencies.Services.Session.Current;
        _observe = dependencies.Services.Session.AddressObservation;
        _discover = dependencies.Services.Session.AddressRoots;
        _localize = resources.GetString;
        _input = (TextBox)overlay.FindName("AddressEditorInput");
        Wsl = new WslStartGuard(overlay, dependencies.Services.Session, _localize, (() => Submission, ContinueAfterStart));
        _view = new AddressResultsView(overlay, resources, Accept);
        _timer = overlay.DispatcherQueue.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(110);
        _timer.Tick += Tick;
        _input.TextChanged += (_, _) => Changed();
        _input.SelectionChanged += (_, _) => SelectionChanged();
    }

    internal WslStartGuard Wsl { get; }

    internal string Submission => _selected >= 0 && CurrentDraft
        ? _rows[_selected].Path.CanonicalText : _input.Text;

    private bool CurrentDraft => !_suspended && _editor is not null && _input.Text == _draft;

    internal void Open(AddressEditorPresentation editor)
    {
        _editor = editor;
        _catalog = new AddressSuggestions(_snapshot());
        _rootsRequested = false;
        Wsl.ResetPreview();
        _suspended = false;
        Refresh();
    }

    internal void Close()
    {
        Wsl.EndEditing();
        _editor = null;
        _catalog = null;
        _cached = null;
        _draft = string.Empty;
        Suspend();
    }

    internal void Suspend()
    {
        _timer.Stop();
        _pending = null;
        _suspended = true;
        _rows = [];
        _selected = -1;
        _view.Clear();
    }

    internal void Resume()
    {
        _suspended = false;
        Refresh();
    }

    private void Changed()
    {
        if (_editor is not null && !_suspended && _draft != _input.Text)
        {
            Refresh();
        }
    }

    private void SelectionChanged()
    {
        if (CurrentDraft)
        {
            if (_selected >= 0 && (_input.SelectionLength != 0 || _input.SelectionStart != _draft.Length))
            {
                _selected = -1;
                Paint();
            }
            _view.UpdateGhost();
        }
    }

    private void Refresh()
    {
        if (_catalog is null || _suspended)
        {
            return;
        }
        _timer.Stop();
        _draft = _input.Text;
        _selected = -1;
        _pending = _catalog.Request(_draft);
        if (_pending is not null && FileSystemPathIdentityComparer.Instance.Equals(_pending, _cached?.Location))
        {
            _pending = null;
        }
        _rootsRequested |= _draft.Length == 0 || AddressSuggestions.IsDistributionQuery(_draft);
        if (_draft.Length == 0)
        {
            Wsl.ResetPreview();
        }
        _rows = _catalog.Match(_draft, _cached);
        if (_draft.Length == 0)
        {
            _selected = _catalog.Roots?.Selected ?? -1;
        }
        Paint();
        if (_pending is not null || NeedsRoots)
        {
            _timer.Start();
        }
    }

    private bool CanMatchRoots => !_draft.Contains('\\') || AddressSuggestions.IsDistributionQuery(_draft);
    private bool NeedsRoots => _rootsRequested && _catalog?.Roots is null && CanMatchRoots;

    private void Tick(DispatcherQueueTimer sender, object args)
    {
        if (_editor is not null && NeedsRoots)
        {
            AddressEditorPresentation current = _editor;
            if (!_work.TryStart(token => DiscoverAsync(current, token)) && _work.Fault is null)
            {
                return;
            }
        }
        else if (_editor is not null && _pending is FileSystemPath parent)
        {
            AddressEditorPresentation editor = _editor;
            if (!_work.TryStart(token => ObserveAsync(editor, parent, token)) && _work.Fault is null)
            {
                return;
            }
        }
        sender.Stop();
    }

    private async Task DiscoverAsync(AddressEditorPresentation editor, CancellationToken token)
    {
        LocationsState result = await _discover(editor.SourceState, token);
        if (result is not LocationsOpen open || _catalog is null || !ReferenceEquals(_editor, editor) || token.IsCancellationRequested)
        {
            return;
        }
        AddressRoots roots = new(open, _localize);
        _catalog.Roots = roots;
        if (!CurrentDraft || !CanMatchRoots)
        {
            return;
        }
        AddressCandidate? chosen = _selected < 0 ? null : _rows[_selected];
        _rows = _catalog.Match(_draft, _cached);
        _selected = _draft.Length == 0 ? roots.Selected : Find(chosen);
        Paint();
    }

    private async Task ObserveAsync(AddressEditorPresentation editor, FileSystemPath parent, CancellationToken token)
    {
        bool Active()
        {
            return ReferenceEquals(_editor, editor) && CurrentDraft && _pending == parent;
        }
        if (parent is WslPath path && !await Wsl.PreviewAsync(path, Active, token))
        {
            if (Active())
            {
                _pending = null;
                _timer.Stop();
                Paint("WslStartDeferred");
            }
            return;
        }
        DirectoryListing? result = await _observe(editor.SourceState, parent, token);
        if (_catalog is null || !Active() || token.IsCancellationRequested)
        {
            return;
        }
        _pending = null;
        _timer.Stop();
        if (result is null)
        {
            Paint("AddressUnavailable");
            return;
        }
        _cached = result;
        AddressCandidate? chosen = _selected < 0 ? null : _rows[_selected];
        _rows = _catalog.Match(_draft, _cached);
        _selected = Find(chosen);
        Paint();
    }

    private int Find(AddressCandidate? chosen)
    {
        for (int index = 0; index < _rows.Count; index++)
        {
            if (FileSystemPathIdentityComparer.Instance.Equals(_rows[index].Path, chosen?.Path))
            {
                return index;
            }
        }
        return -1;
    }

    private void Paint(string? message = null)
    {
        if (_draft.Length == 0)
        {
            _view.ShowRoots(_catalog?.Roots, _selected);
            return;
        }
        bool invalid = _editor?.SourceState is AddressInputRejected rejected && rejected.RawText == _draft;
        _view.Show(_rows, _selected, invalid ? Visibility.Visible : Visibility.Collapsed, message ?? (_pending is null ? null : "AddressLoading"));
    }

    internal bool Forward(MappedAddressAction action)
    {
        Changed();
        if (!CurrentDraft || _rows.Count == 0)
        {
            return true;
        }
        if (action == MappedAddressAction.Complete)
        {
            Accept(_rows[Math.Max(0, _selected)]);
            return true;
        }
        int step = action == MappedAddressAction.Next ? 1 : -1;
        _selected = _draft.Length == 0 ? Math.Clamp(_selected + step, 0, _rows.Count - 1) : NextIndex(step);
        Paint();
        return true;
    }

    private int NextIndex(int step)
    {
        return _selected < 0 ? (step > 0 ? 0 : _rows.Count - 1) : (_selected + step + _rows.Count) % _rows.Count;
    }

    internal bool ConsumeConfirmation()
    {
        Changed();
        if (CurrentDraft && _selected >= 0 && _rows[_selected].IsDistributionRoot)
        {
            Accept(_rows[_selected]);
            return true;
        }
        return Submission.Length == 0;
    }

    private void ContinueAfterStart(WslPath target)
    {
        string text = _selected >= 0 || target.LinuxPath.Length == 1
            ? new AddressCandidate(target, target.DistributionName).Completion : _input.Text;
        Fill(text);
    }

    private void Accept(AddressCandidate candidate)
    {
        if (!CurrentDraft || Find(candidate) < 0)
        {
            return;
        }
        Fill(candidate.Completion);
    }

    private void Fill(string text)
    {
        Wsl.ResetPreview();
        _input.Text = text;
        _ = _input.Focus(FocusState.Programmatic);
        _input.Select(_input.Text.Length, 0);
        Refresh();
    }

    internal async Task<WorkDrainState> StopAsync(Func<Task<WorkDrainState>> drain)
    {
        Close();
        Wsl.Stop();
        _timer.Tick -= Tick;
        Task<WorkDrainState> observations = _work.StopAsync();
        WorkDrainState rest = await drain();
        return WorkDrainState.Combine(await observations, rest);
    }
}
