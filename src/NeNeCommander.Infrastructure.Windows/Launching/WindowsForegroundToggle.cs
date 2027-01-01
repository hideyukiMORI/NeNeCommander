using System;
using System.Runtime.InteropServices;
using NeNeCommander.Application.Settings;
using static NeNeCommander.Infrastructure.Windows.Launching.ApplicationWindows;

namespace NeNeCommander.Infrastructure.Windows.Launching;

/// <summary>One UI-thread hotkey registration with a revocable, one-press return target.</summary>
public sealed class WindowsForegroundToggle
{
    private const uint HotKey = 0x0312;
    private const nuint WindowDestroyed = 2;
    private const uint NoRepeat = 0x4000;
    private readonly Func<AppShortcut, bool> _record;
    private readonly nint _owner;
    private readonly Subclass _route;
    private readonly uint _shellMessage;
    private readonly nint _receiver;
    private readonly Action<string> _refused;
    private readonly nint _callback;
    private int _next = 0x3200;
    private int _current;
    private int _pending;
    private AppShortcut? _key;
    private bool _watching;
    private nint _previous;
    private uint _previousThread;
    private uint _previousProcess;
    private bool _disposed;

    private delegate nint Subclass(nint window, uint message, nuint word, nint data);

    /// <summary>Subscribes to the owner window without observing other keyboard input.</summary>
    public WindowsForegroundToggle(nint owner, Action<string> refused, Func<AppShortcut, bool> record)
    {
        ArgumentNullException.ThrowIfNull(refused);
        ArgumentNullException.ThrowIfNull(record);
        _record = record;
        _owner = owner;
        _refused = refused;
        _route = Route;
        _shellMessage = RegisterWindowMessage("SHELLHOOK");
        _receiver = CreateWindowEx(0, "STATIC", string.Empty, 0, 0, 0, 0, 0, -3, 0, 0, 0);
        _callback = _receiver == 0 ? 0 : SetWindowLongPtr(_receiver, -4, Marshal.GetFunctionPointerForDelegate(_route));
    }

    /// <summary>Reserves a new chord without releasing the old one.</summary>
    public bool Reserve(AppShortcut? chord)
    {
        if (_disposed || _pending != 0)
        {
            return false;
        }
        if (chord is null || _key == chord)
        {
            return true;
        }
        if (_callback == 0 || _next >= 0xbfff || RegisterHotKey(_receiver, ++_next, NoRepeat | ModifierFlags(chord), (uint)chord.Key) == 0)
        {
            return false;
        }
        _pending = _next;
        return true;
    }

    /// <summary>Activates a reserved chord only after configuration succeeds.</summary>
    public void Commit(AppShortcut? chord)
    {
        if (_disposed || chord == _key)
        {
            return;
        }
        ClearReturn();
        Release(_current);
        _current = _pending;
        _pending = 0;
        _key = chord;
    }

    /// <summary>Releases the provisional registration on save failure.</summary>
    public void Rollback()
    {
        Release(_pending);
        _pending = 0;
    }

    private void Release(int id)
    {
        if (id != 0 && UnregisterHotKey(_receiver, id) == 0)
        {
            _refused("AppFocusDenied");
        }
    }

    internal static uint ModifierFlags(AppShortcut chord)
    {
        return chord.Modifiers switch
        {
            "Ctrl+Alt" => 3,
            "Ctrl+Shift" => 6,
            "Ctrl+Alt+Shift" => 7,
            _ => throw new InvalidOperationException("Unknown application shortcut."),
        };
    }

    internal static bool Matches(AppShortcut? chord, nint data)
    {
        return chord is not null && (data & 0xffff) == ModifierFlags(chord) && ((data >> 16) & 0xffff) == chord.Key;
    }

    private nint Route(nint window, uint message, nuint word, nint data)
    {
        if (_watching && message == _shellMessage && word == WindowDestroyed && data == _previous)
        {
            _previous = 0;
            return 0;
        }
        if (!_disposed && message == HotKey && _current != 0 && word == (nuint)_current &&
            _key is AppShortcut key && Matches(key, data))
        {
            if (GetForegroundWindow() != _owner || !_record(key))
            {
                Toggle();
            }
            return 0;
        }
        return CallWindowProc(_callback, window, message, word, data);
    }

    private void Toggle()
    {
        nint active = GetForegroundWindow();
        if (active == _owner)
        {
            nint target = _previous;
            bool valid = target != 0 && _watching &&
                GetWindowThreadProcessId(target, out uint process) == _previousThread && process == _previousProcess;
            ClearReturn();
            if (!valid)
            {
                _refused("AppReturnMissing");
            }
            else if (!Focus(target))
            {
                _refused("AppFocusDenied");
            }
            return;
        }
        ClearReturn();
        Remember(active);
        if (!Focus(_owner))
        {
            ClearReturn();
            _refused("AppFocusDenied");
        }
    }

    private void Remember(nint active)
    {
        if (active != 0 && IsWindowVisible(active) != 0)
        {
            _previousThread = GetWindowThreadProcessId(active, out _previousProcess);
            if (_previousThread != 0 && _previousProcess != 0)
            {
                _watching = _shellMessage != 0 && RegisterShellHookWindow(_receiver) != 0;
                _previous = _watching ? active : 0;
            }
        }
    }

    internal static bool Focus(nint window)
    {
        if (window == 0 || IsWindowVisible(window) == 0)
        {
            return false;
        }
        if (IsIconic(window) != 0)
        {
            _ = ShowWindowAsync(window, 9);
        }
        return SetForegroundWindow(window) != 0 && GetForegroundWindow() == window;
    }

    /// <summary>Retires a return target when Commander loses activation manually.</summary>
    public void ClearReturn()
    {
        _previous = 0;
        if (_watching)
        {
            _ = DeregisterShellHookWindow(_receiver);
            _watching = false;
        }
    }

    /// <summary>Releases registrations and the private native message receiver on its owning thread.</summary>
    public void Stop()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;
        Rollback();
        Release(_current);
        ClearReturn();
        if (_receiver != 0)
        {
            if (_callback != 0)
            {
                _ = SetWindowLongPtr(_receiver, -4, _callback);
            }
            _ = DestroyWindow(_receiver);
        }
        GC.KeepAlive(_route);
    }
}
