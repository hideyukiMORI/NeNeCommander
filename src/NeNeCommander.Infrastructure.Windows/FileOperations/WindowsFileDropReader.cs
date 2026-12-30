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
        if (preferenceFormat < 0xC000)
        {
            return FilePasteRequest.InvalidOffer;
        }
        if (_medium.Read(source, WindowsFileDropMedium.FileList, out ReadOnlyMemory<byte> files) is { } fileFailure)
        {
            return fileFailure;
        }

        cancellationToken.ThrowIfCancellationRequested();
        int status = QueryPreference(source, preferenceFormat);
        cancellationToken.ThrowIfCancellationRequested();
        if (status == FormatUnavailable)
        {
            if (CheckAbsence(source, preferenceFormat, cancellationToken) is { } refusal)
            {
                return refusal;
            }
            cancellationToken.ThrowIfCancellationRequested();
            return WindowsFileDrop.Decode(files.Span, null, destination);
        }

        if (status != 0)
        {
            return WindowsFileDropMedium.RejectRead(status);
        }
        if (_medium.Read(source, preferenceFormat, out ReadOnlyMemory<byte> preference) is { } preferenceFailure)
        {
            return preferenceFailure;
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
    private static FileOperationRequestRejected? CheckAbsence(INativeWindowsFileOffer source, ushort preferenceFormat, CancellationToken cancellationToken)
    {
        int status = source.EnumFormatEtc(1, out IntPtr pointer);
        if (status < 0 || pointer == IntPtr.Zero)
        {
            return WindowsFileDropMedium.RejectRead(status);
        }
        try
        {
            // A returned interface still needs Release when the status cannot establish absence.
            return status == 0 ? InspectFormats(pointer, preferenceFormat, cancellationToken) : FilePasteRequest.InvalidOffer;
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }

    private static FileOperationRequestRejected? InspectFormats(IntPtr pointer, ushort preferenceFormat, CancellationToken cancellationToken)
    {
        StrategyBasedComWrappers wrappers = new();
        object native = wrappers.GetOrCreateObjectForComInstance(pointer, CreateObjectFlags.UniqueInstance);
        try
        {
            return native is INativeWindowsOfferFormats formats
                ? CheckFormats(formats, preferenceFormat, cancellationToken)
                : FilePasteRequest.InvalidOffer;
        }
        finally
        {
            ((ComObject)native).FinalRelease();
        }
    }

    private static FileOperationRequestRejected? CheckFormats(INativeWindowsOfferFormats formats, ushort preferenceFormat, CancellationToken cancellationToken)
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
                    return fetched == 0 && sawFiles ? null : FilePasteRequest.InvalidOffer;
                }
                ushort id = unchecked((ushort)Marshal.ReadInt16(descriptor));
                if (status != 0 || fetched != 1 || id == 0 || id == preferenceFormat)
                {
                    return WindowsFileDropMedium.RejectRead(status);
                }
                sawFiles |= id == WindowsFileDropMedium.FileList;
            }
            return FilePasteRequest.InvalidOffer;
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
