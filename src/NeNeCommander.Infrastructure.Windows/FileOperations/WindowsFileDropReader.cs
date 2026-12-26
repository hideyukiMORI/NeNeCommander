using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Reads one borrowed offer on its owning STA without reacquiring the clipboard or retrying a failed call.</summary>
internal sealed class WindowsFileDropReader
{
    private const int FormatUnavailable = unchecked((int)0x80040064);
    private const int MaximumFormats = 256;

    private readonly WindowsFileDropMedium _medium;

    internal WindowsFileDropReader(WindowsFileDropMedium medium)
    {
        ArgumentNullException.ThrowIfNull(medium);
        _medium = medium;
    }

    internal FileOperationRequestCreation Read(
        INativeWindowsFileOffer source, ushort preferenceFormat, FileSystemPath destination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        cancellationToken.ThrowIfCancellationRequested();
        if (preferenceFormat < 0xC000 ||
            _medium.Read(source, WindowsFileDropMedium.FileList, out ReadOnlyMemory<byte> files) is not null)
        {
            return FilePasteRequest.InvalidOffer;
        }

        cancellationToken.ThrowIfCancellationRequested();
        int status = QueryPreference(source, preferenceFormat);
        cancellationToken.ThrowIfCancellationRequested();
        if (status == FormatUnavailable && ConfirmsAbsence(source, preferenceFormat, cancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();
            return WindowsFileDrop.Decode(files.Span, null, destination);
        }

        // In particular, CLIPBRD_E_CANT_OPEN between the two GetData calls must never become Copy.
        if (status != 0 || _medium.Read(source, preferenceFormat, out ReadOnlyMemory<byte> preference) is not null)
        {
            return FilePasteRequest.InvalidOffer;
        }
        cancellationToken.ThrowIfCancellationRequested();
        return WindowsFileDrop.Decode(files.Span, preference, destination);
    }

    private static int QueryPreference(INativeWindowsFileOffer source, ushort preferenceFormat)
    {
        IntPtr descriptor = WindowsFileDropMedium.AllocateFormat(preferenceFormat);
        try
        {
            return source.QueryGetData(descriptor);
        }
        finally
        {
            Marshal.FreeHGlobal(descriptor);
        }
    }

    // A rejected FORMATETC can also mean an incompatible representation. Require a complete,
    // consistent DATADIR_GET enumeration before applying the absent-format default.
    private static bool ConfirmsAbsence(INativeWindowsFileOffer source, ushort preferenceFormat, CancellationToken cancellationToken)
    {
        int status = source.EnumFormatEtc(1, out IntPtr pointer);
        if (status < 0 || pointer == IntPtr.Zero)
        {
            return false;
        }
        try
        {
            // A returned interface still needs Release when the status cannot establish absence.
            return status == 0 && InspectFormats(pointer, preferenceFormat, cancellationToken);
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }

    private static bool InspectFormats(IntPtr pointer, ushort preferenceFormat, CancellationToken cancellationToken)
    {
        StrategyBasedComWrappers wrappers = new();
        object native = wrappers.GetOrCreateObjectForComInstance(pointer, CreateObjectFlags.UniqueInstance);
        try
        {
            return native is INativeWindowsOfferFormats formats && ListsOnlyOtherFormats(formats, preferenceFormat, cancellationToken);
        }
        finally
        {
            ((ComObject)native).FinalRelease();
        }
    }

    private static bool ListsOnlyOtherFormats(INativeWindowsOfferFormats formats, ushort preferenceFormat, CancellationToken cancellationToken)
    {
        IntPtr descriptor = WindowsFileDropMedium.AllocateFormat(0);
        try
        {
            bool sawFiles = false;
            for (int index = 0; index <= MaximumFormats; index++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                int status = NextFormat(formats, descriptor, out uint fetched);
                if (status == 1)
                {
                    return fetched == 0 && sawFiles;
                }
                ushort id = unchecked((ushort)Marshal.ReadInt16(descriptor));
                if (status != 0 || fetched != 1 || id == 0 || id == preferenceFormat)
                {
                    return false;
                }
                sawFiles |= id == WindowsFileDropMedium.FileList;
            }
            return false;
        }
        finally
        {
            Marshal.FreeHGlobal(descriptor);
        }
    }

    private static int NextFormat(INativeWindowsOfferFormats formats, IntPtr descriptor, out uint fetched)
    {
        Marshal.WriteInt16(descriptor, 0);
        Marshal.WriteIntPtr(descriptor, IntPtr.Size, IntPtr.Zero);
        int status = formats.Next(1, descriptor, out fetched);
        if (status >= 0)
        {
            Marshal.FreeCoTaskMem(Marshal.ReadIntPtr(descriptor, IntPtr.Size));
        }
        return status;
    }
}
