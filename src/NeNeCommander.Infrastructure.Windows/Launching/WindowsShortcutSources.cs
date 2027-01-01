using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Execution;

namespace NeNeCommander.Infrastructure.Windows.Launching;

/// <summary>Returns reviewable paths only. Neither a drop nor selecting a package launches or saves anything.</summary>
public sealed class WindowsShortcutSources
{
    private readonly WindowsLocalIoExecutionBoundary _execution;

    internal WindowsShortcutSources(WindowsLocalIoExecutionBoundary execution)
    {
        _execution = execution;
    }

    /// <summary>Lists packaged desktop executables on explicit request.</summary>
    public Task<IReadOnlyList<InstalledDesktopApp>> InstalledAsync(CancellationToken token)
    {
        return _execution.ExecuteAsync(() => InstalledDesktopApp.Find(token));
    }

    /// <summary>Admits exactly one item. No text, URI or command-line fallback.</summary>
    public async Task<string?> DropAsync(DataPackageView package, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(package);
        try
        {
            IReadOnlyList<IStorageItem> items = await package.GetStorageItemsAsync().AsTask(token);
            return items.Count == 1 ? await ResolveAsync(items[0].Path, token) : null;
        }
        catch (COMException)
        {
            return null;
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
        catch (InvalidOperationException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }
        catch (NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>Converts an executable, a plain link or an unambiguous installation folder to a local path.</summary>
    public async Task<string?> ResolveAsync(string input, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(input);
        token.ThrowIfCancellationRequested();
        string path = input.Trim().Trim('"').TrimEnd('\\');
        if (!IsLocal(path))
        {
            return null;
        }
        if (path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
        {
            string? target = await _execution.ExecuteShellAsync(() => WindowsShortcutLink.Read(path));
            return target is not null && IsLocal(target) && IsExecutable(target) ? target : null;
        }
        if (IsExecutable(path))
        {
            return path;
        }
        IReadOnlyList<InstalledDesktopApp> installed = await InstalledAsync(token);
        InstalledDesktopApp[] matches = [.. installed.Where(item =>
            string.Equals(item.Folder, path, StringComparison.OrdinalIgnoreCase)).Take(2)];
        return matches.Length == 1 ? matches[0].Executable : null;
    }

    private static bool IsExecutable(string path)
    {
        return path.Length is > 4 and < 260 && path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsLocal(string path)
    {
        return path.Length is > 0 and < 260 &&
            FileSystemPath.Parse(path) is PathParseSuccess { Path: WindowsLocalPath { Parent: not null } local } &&
            string.Equals(local.CanonicalText, path, StringComparison.OrdinalIgnoreCase);
    }
}
