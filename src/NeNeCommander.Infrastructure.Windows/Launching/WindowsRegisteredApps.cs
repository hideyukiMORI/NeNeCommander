using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Settings;
using NeNeCommander.Application.Windowing;
using static NeNeCommander.Infrastructure.Windows.Launching.ApplicationWindows;

namespace NeNeCommander.Infrastructure.Windows.Launching;

/// <summary>Chooses a matching top-level window and never launches on uncertain discovery.</summary>
public sealed class WindowsRegisteredApps
{
    private readonly WindowsShellFileLauncher _launcher;

    /// <summary>Shares the existing launch boundary.</summary>
    public WindowsRegisteredApps(WindowsShellFileLauncher launcher)
    {
        ArgumentNullException.ThrowIfNull(launcher);
        _launcher = launcher;
    }

    /// <summary>Samples only the foreground of the requested executable, before and after measurement.</summary>
    public static AppPlacement? Capture(RegisteredApp app)
    {
        ArgumentNullException.ThrowIfNull(app);
        nint window = GetForegroundWindow();
        if (!Matches(window, app, out uint process))
        {
            return null;
        }
        AppPlacement? placement = RegisteredDisplay.Capture(window);
        return window == GetForegroundWindow() && Matches(window, app, out uint after) && process == after
            ? placement : null;
    }

    /// <summary>Describes a completed switch without retaining or moving the destination window.</summary>
    public static string ActivationNotice(RegisteredApp app, nint commander)
    {
        ArgumentNullException.ThrowIfNull(app);
        nint target = GetForegroundWindow();
        return commander != 0 && Matches(target, app, out _) && GetForegroundWindow() == target
            ? RegisteredDisplay.ActivationNotice(commander, target) : "AppActivated";
    }

    /// <summary>Activates or launches once and reports a distinct placement refusal.</summary>
    public async Task<string?> InvokeAsync(RegisteredApp app, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(app);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            string path = app.Path.CanonicalText;
            HashSet<uint> candidates = FindProcesses(path);
            return app.Options.Reuse && candidates.Count > 0
                ? await AwaitWindowAsync(app, candidates, null, cancellationToken)
                : await StartOnceAsync(app, candidates, cancellationToken);
        }
        catch (COMException)
        {
            return "AppPackageFailed";
        }
        catch (UnauthorizedAccessException)
        {
            return "AppCallFailed";
        }
        catch (Win32Exception)
        {
            return "AppCallFailed";
        }
        catch (InvalidOperationException)
        {
            return "AppCallFailed";
        }
        catch (ArgumentException)
        {
            return "AppCallFailed";
        }
    }

    private async Task<string?> StartOnceAsync(RegisteredApp app, HashSet<uint> candidates, CancellationToken cancellationToken)
    {
        using Process? started = await _launcher.StartRegisteredAsync(app, cancellationToken);
        if (started is null)
        {
            return WindowsPackageActivation.IsPackagePath(app.Path.CanonicalText) ? "AppPackageFailed" : "AppCallFailed";
        }
        uint id = (uint)started.Id;
        return candidates.Contains(id) ? "AppWindowMissing"
            : await AwaitWindowAsync(app, [id], started, cancellationToken);
    }

    private static async Task<string?> AwaitWindowAsync(RegisteredApp app, HashSet<uint> candidates,
        Process? started, CancellationToken cancellationToken)
    {
        AppPlacement? target = started is null ? app.ReusePlacement : app.LaunchPlacement;
        for (int attempt = 0; attempt < 50; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (started?.HasExited == true || candidates.Count == 0)
            {
                return "AppWindowMissing";
            }
            nint window = FindWindow(candidates);
            if (window != 0 && Matches(window, app, out uint owner) && candidates.Contains(owner))
            {
                return Activate(window, owner, app, target);
            }
            await Task.Delay(100, cancellationToken);
        }
        return "AppWindowMissing";
    }

    private static string? Activate(nint window, uint owner, RegisteredApp app, AppPlacement? target)
    {
        if (!WindowsForegroundToggle.Focus(window))
        {
            return "AppFocusDenied";
        }
        if (target is null)
        {
            return null;
        }
        WindowBounds? bounds = RegisteredDisplay.Resolve(target);
        return bounds is not null && GetForegroundWindow() == window &&
            Matches(window, app, out uint process) && process == owner &&
            SetWindowPos(window, 0, bounds.Left, bounds.Top, bounds.Width, bounds.Height, 0x0014) != 0
                ? null : "AppPlacementFailed";
    }

    private static HashSet<uint> FindProcesses(string path)
    {
        HashSet<uint> candidates = [];
        using Process self = Process.GetCurrentProcess();
        Process[] processes = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(path));
        try
        {
            foreach (Process process in processes)
            {
                if (process.SessionId == self.SessionId && IsPath(process, path))
                {
                    _ = candidates.Add((uint)process.Id);
                }
            }
            return candidates;
        }
        finally
        {
            foreach (Process process in processes)
            {
                process.Dispose();
            }
        }
    }

    private static nint FindWindow(HashSet<uint> candidates)
    {
        nint window = GetTopWindow(0);
        for (int index = 0; index < 4096 && window != 0; index++)
        {
            if (IsWindowVisible(window) != 0 && GetWindow(window, 4) == 0 &&
                GetWindowThreadProcessId(window, out uint owner) != 0 && candidates.Contains(owner))
            {
                return window;
            }
            window = GetWindow(window, 2);
        }
        return 0;
    }

    private static bool Matches(nint window, RegisteredApp app, out uint id)
    {
        try
        {
            uint thread = GetWindowThreadProcessId(window, out id);
            if (thread == 0 || id == 0 || IsWindowVisible(window) == 0)
            {
                return false;
            }
            using Process process = Process.GetProcessById((int)id);
            return IsPath(process, app.Path.CanonicalText) && !process.HasExited &&
                GetWindowThreadProcessId(window, out uint current) == thread && current == id;
        }
        catch (ArgumentException)
        {
            id = 0;
            return false;
        }
        catch (Win32Exception)
        {
            id = 0;
            return false;
        }
        catch (InvalidOperationException)
        {
            id = 0;
            return false;
        }
    }

    private static bool IsPath(Process process, string path)
    {
        return string.Equals(process.MainModule?.FileName ?? throw new InvalidOperationException("Missing executable."),
            path, StringComparison.OrdinalIgnoreCase);
    }
}
