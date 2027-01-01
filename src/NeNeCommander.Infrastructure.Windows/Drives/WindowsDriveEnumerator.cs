using System;
using System.Collections.Generic;
using System.IO;

namespace NeNeCommander.Infrastructure.Windows.Drives;

/// <summary>
/// Translates <see cref="DriveInfo"/> into frozen volume facts. It decides nothing: classification,
/// readiness policy, root validation, and failure normalization belong to the catalog.
/// </summary>
internal sealed class WindowsDriveEnumerator : IWindowsDriveEnumerator
{
    private readonly Func<DriveType, bool> _probe;

    internal WindowsDriveEnumerator()
        : this(static _ => true)
    {
    }

    internal WindowsDriveEnumerator(Func<DriveType, bool> probe)
    {
        _probe = probe;
    }

    IReadOnlyList<WindowsDriveSnapshot> IWindowsDriveEnumerator.Enumerate()
    {
        List<WindowsDriveSnapshot> drives = [];
        foreach (DriveInfo drive in DriveInfo.GetDrives())
        {
            DriveType type = drive.DriveType;
            WindowsDriveReadiness readiness = !_probe(type) ? WindowsDriveReadiness.Unprobed
                : drive.IsReady ? WindowsDriveReadiness.Ready : WindowsDriveReadiness.NotReady;
            drives.Add(new WindowsDriveSnapshot(drive.Name, type, readiness));
        }
        return drives.AsReadOnly();
    }

    string IWindowsDriveEnumerator.ReadVolumeLabel(string rootName)
    {
        return new DriveInfo(rootName).VolumeLabel;
    }
}
