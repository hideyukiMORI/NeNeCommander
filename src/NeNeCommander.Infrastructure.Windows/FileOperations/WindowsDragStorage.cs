using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Translates between native storage items and bounded local Copy offers.</summary>
public static class WindowsDragStorage
{
    /// <summary>Compares every local drag source with the target. Null means no reliable observation.</summary>
    public static Task<bool?> SharesVolumeAsync(PaneDrag drag, PaneDropTarget target, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(drag);
        ArgumentNullException.ThrowIfNull(target);
        return ObserveAsync(drag.Sources, target.Directory, cancellationToken);
    }

    internal static Task<bool?> ObserveAsync(IReadOnlyList<FileSystemPath> sources,
        WindowsLocalPath destination, CancellationToken cancellationToken)
    {
        WindowsLocalIoExecutionBoundary boundary = new();
        return GuardAsync(() => boundary.ExecuteAsync(() => Compare(sources, destination, cancellationToken)), null);
    }

    private static bool? Compare(IReadOnlyList<FileSystemPath> sources,
        WindowsLocalPath destination, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        WindowsDriveBoundary drives = new();
        if (sources.Count == 0 || !drives.AdmitsLocal(destination) || !Directory.Exists(destination.CanonicalText) ||
            (File.GetAttributes(destination.CanonicalText) & System.IO.FileAttributes.ReparsePoint) != 0)
        {
            return null;
        }
        bool same = true;
        foreach (FileSystemPath source in sources)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (source is not WindowsLocalPath path || !drives.AdmitsLocal(path) ||
                (File.GetAttributes(path.CanonicalText) & System.IO.FileAttributes.ReparsePoint) != 0)
            {
                return null;
            }
            same &= WindowsLocalVolumeIdentity.SharesVolume(path.CanonicalText, destination.CanonicalText);
        }
        return same;
    }

    /// <summary>Publishes only complete batches. No native result can delete a source.</summary>
    public static Task<bool> PublishAsync(PaneDrag drag, DataPackage package, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(drag);
        ArgumentNullException.ThrowIfNull(package);
        return WindowsFileDrop.CanPublishLocally(drag.Sources.ToArray())
            ? GuardAsync(() => PublishItemsAsync(drag, package, cancellationToken), false)
            : Task.FromResult(false);
    }

    private static async Task<bool> PublishItemsAsync(PaneDrag drag, DataPackage package, CancellationToken cancellationToken)
    {
        List<IStorageItem> items = new(drag.Sources.Count);
        foreach (FileSystemPath path in drag.Sources)
        {
            if (path is not WindowsLocalPath { Parent: FileSystemPath parent })
            {
                return false;
            }
            StorageFolder folder = await StorageFolder.GetFolderFromPathAsync(parent.CanonicalText).AsTask(cancellationToken);
            IStorageItem item = await folder.GetItemAsync(Path.GetFileName(path.CanonicalText)).AsTask(cancellationToken);
            if (!string.Equals(item.Path, path.CanonicalText, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            items.Add(item);
        }
        package.RequestedOperation = DataPackageOperation.Copy;
        package.SetStorageItems(items, true);
        return true;
    }

    /// <summary>Imports a complete, measured list. An unsupported item invalidates the entire drop.</summary>
    public static Task<PaneDrop?> ReadAsync(DataPackageView package, PaneDropTarget target, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(package);
        return GuardAsync(() => ReadItemsAsync(package, target, cancellationToken), null);
    }

    private static async Task<PaneDrop?> ReadItemsAsync(DataPackageView package, PaneDropTarget target, CancellationToken cancellationToken)
    {
        IReadOnlyList<IStorageItem> items = await package.GetStorageItemsAsync().AsTask(cancellationToken);
        int count = items.Count;
        if (count is < 1 or > FilePasteRequest.MaximumItems)
        {
            return null;
        }
        string[] names = new string[count];
        FileSystemPath[] paths = new FileSystemPath[count];
        int remaining = WindowsFileDrop.MaximumBytes / sizeof(char);
        for (int index = 0; index < count; index++)
        {
            string name = items[index].Path;
            if (string.IsNullOrEmpty(name) || name.Length > remaining ||
                FileSystemPath.Parse(name) is not PathParseSuccess { Path: WindowsLocalPath path } ||
                !string.Equals(name, path.CanonicalText, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            remaining -= name.Length;
            names[index] = name;
            paths[index] = path;
        }
        return WindowsFileDrop.CanPublishLocally(paths) ? PaneDrop.External(names, target) : null;
    }

    private static async Task<T> GuardAsync<T>(Func<Task<T>> action, T refused)
    {
        try
        {
            return await action();
        }
        catch (COMException)
        {
            return refused;
        }
        catch (IOException)
        {
            return refused;
        }
        catch (UnauthorizedAccessException)
        {
            return refused;
        }
        catch (ArgumentException)
        {
            return refused;
        }
        catch (InvalidOperationException)
        {
            return refused;
        }
        catch (NotSupportedException)
        {
            return refused;
        }
        catch (OperationCanceledException)
        {
            return refused;
        }
        catch (IndexOutOfRangeException)
        {
            return refused;
        }
    }
}
