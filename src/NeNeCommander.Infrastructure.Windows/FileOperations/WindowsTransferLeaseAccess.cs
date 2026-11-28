using System.IO;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Closes the native terminal access and observation contract while sharing one ancestry traversal.</summary>
internal abstract record WindowsTransferLeaseAccess
{
    private WindowsTransferLeaseAccess() { }

    internal static WindowsTransferLeaseAccess ReadFile { get; } = new FileEntry(FileAccess.Read);
    internal static WindowsTransferLeaseAccess WriteFile { get; } = new FileEntry(FileAccess.ReadWrite);
    internal static WindowsTransferLeaseAccess Directory { get; } = new DirectoryEntry();

    internal abstract SafeFileHandle Open(WindowsTransferHeldEntry parent, WindowsLocalPath path);
    internal abstract void RequireOriginal(WindowsTransferHeldEntry entry);
    internal abstract void RequireObject(WindowsTransferHeldEntry entry);

    private sealed record FileEntry : WindowsTransferLeaseAccess
    {
        private readonly FileAccess _access;

        internal FileEntry(FileAccess access)
        {
            _access = access;
        }

        internal override SafeFileHandle Open(WindowsTransferHeldEntry parent, WindowsLocalPath path)
        {
            return WindowsTransferEntryOpen.OpenFile(parent.Handle, parent.Path, path, _access);
        }

        internal override void RequireOriginal(WindowsTransferHeldEntry entry)
        {
            entry.RequireOriginalFile();
        }

        internal override void RequireObject(WindowsTransferHeldEntry entry)
        {
            entry.RequireFileObject();
        }
    }

    private sealed record DirectoryEntry : WindowsTransferLeaseAccess
    {
        internal override SafeFileHandle Open(WindowsTransferHeldEntry parent, WindowsLocalPath path)
        {
            return WindowsTransferEntryOpen.OpenEntryAttributes(parent.Handle, parent.Path, path);
        }

        internal override void RequireOriginal(WindowsTransferHeldEntry entry)
        {
            entry.RequireOriginalDirectory();
        }

        internal override void RequireObject(WindowsTransferHeldEntry entry)
        {
            entry.RequireMergeDirectory();
        }
    }
}
