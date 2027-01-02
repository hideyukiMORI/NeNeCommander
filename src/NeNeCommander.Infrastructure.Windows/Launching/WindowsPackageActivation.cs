using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;

namespace NeNeCommander.Infrastructure.Windows.Launching;

/// <summary>Requests exactly one packaged app activation for a verified desktop executable.</summary>
internal static partial class WindowsPackageActivation
{
    internal static bool IsPackagePath(string path)
    {
        return path.Contains(@"\WindowsApps\", StringComparison.OrdinalIgnoreCase);
    }

    internal static string? Resolve(string path, IReadOnlyList<InstalledDesktopApp> installed)
    {
        InstalledDesktopApp[] matches = [.. installed.Where(app =>
            string.Equals(app.Executable, path, StringComparison.OrdinalIgnoreCase)).Take(2)];
        return matches.Length == 1 ? matches[0].ApplicationId : null;
    }

    internal static Process? Start(string path, CancellationToken token)
    {
        string? id = Resolve(path, InstalledDesktopApp.Find(token));
        token.ThrowIfCancellationRequested();
        if (id is null)
        {
            return null;
        }
        Guid clsid = new("45BA127D-10A8-46EA-8AB7-56EA9078943C");
        Guid iid = typeof(INativeAppActivation).GUID;
        if (CoCreateInstance(in clsid, 0, 4, in iid, out INativeAppActivation? activation) < 0 || activation is null)
        {
            return null;
        }
        try
        {
            token.ThrowIfCancellationRequested();
            return activation.ActivateApplication(id, 0, 0, out uint process) >= 0 && process is > 0 and <= int.MaxValue
                ? Process.GetProcessById((int)process) : null;
        }
        finally
        {
            ((ComObject)(object)activation).FinalRelease();
        }
    }

    [LibraryImport("ole32.dll")]
    private static partial int CoCreateInstance(in Guid clsid, nint outer, uint context, in Guid iid,
        [MarshalUsing(typeof(UniqueComInterfaceMarshaller<INativeAppActivation>))] out INativeAppActivation? activation);
}
