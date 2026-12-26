using System;
using System.Buffers;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Immutable IDataObject. Reads only captured bytes and accepts no writes or advisory connections.</summary>
[GeneratedComClass]
internal sealed partial class WindowsClipboardData : INativeWindowsFileOffer
{
    private const int PointerError = unchecked((int)0x80004003);
    private const int NotImplemented = unchecked((int)0x80004001);
    private const int NoAdvisories = unchecked((int)0x80040003);
    private const int InvalidFormat = unchecked((int)0x80040064);
    private const int InvalidTarget = unchecked((int)0x80040065);
    private const int InvalidIndex = unchecked((int)0x80040068);
    private const int InvalidMedium = unchecked((int)0x80040069);
    private const int InvalidAspect = unchecked((int)0x8004006B);
    private const int SameFormat = 0x00040130;
    private readonly WindowsFileDropMedium _medium = new();
    private readonly ushort _format;
    private readonly byte[]? _files;
    private readonly byte[] _payload;

    private WindowsClipboardData(ushort format, byte[]? files, byte[] payload)
    {
        _format = format;
        _files = files;
        _payload = payload;
    }

    // Never retain paths, identity or a transfer effect in the externally callable marker.
    internal static WindowsClipboardData? LocalMarker(uint marker, uint preference)
    {
        return marker is >= 0xC000 and <= ushort.MaxValue && marker != preference
            ? new WindowsClipboardData((ushort)marker, null, [0, 0, 0, 0])
            : null;
    }

    internal static FileOperationRequestFailureKind? Create(ReadOnlySpan<FileSystemPath> sources,
        OperationKind preference, uint preferenceFormat, out WindowsClipboardData? data)
    {
        data = null;
        if (preferenceFormat is < 0xC000 or > ushort.MaxValue)
        {
            return FileOperationRequestFailureKind.InvalidOffer;
        }

        ArrayBufferWriter<byte> effect = new();
        ArrayBufferWriter<byte> files = new();
        FileOperationRequestFailureKind? failure = WindowsFileDrop.EncodePreference(preference, effect)
            ?? WindowsFileDrop.Encode(sources, files);
        if (failure is null)
        {
            data = new WindowsClipboardData((ushort)preferenceFormat, files.WrittenSpan.ToArray(), effect.WrittenSpan.ToArray());
        }
        return failure;
    }

    public int GetData(IntPtr format, IntPtr medium)
    {
        if (medium == IntPtr.Zero)
        {
            return PointerError;
        }
        WindowsFileDropMedium.Clear(medium);
        int status = CheckFormat(format, out ushort id);
        return status == 0
            ? _medium.Write(medium, id == _format || _files is null ? _payload : _files)
            : status;
    }

    public int GetDataHere(IntPtr format, IntPtr medium)
    {
        return NotImplemented;
    }

    public int QueryGetData(IntPtr format)
    {
        return CheckFormat(format, out _);
    }

    private int CheckFormat(IntPtr format, out ushort id)
    {
        id = 0;
        if (format == IntPtr.Zero)
        {
            return PointerError;
        }
        id = unchecked((ushort)Marshal.ReadInt16(format));
        if (id != _format && (_files is null || id != WindowsFileDropMedium.FileList))
        {
            return InvalidFormat;
        }
        if (Marshal.ReadIntPtr(format, IntPtr.Size) != IntPtr.Zero)
        {
            return InvalidTarget;
        }
        if (Marshal.ReadInt32(format, 2 * IntPtr.Size) != 1)
        {
            return InvalidAspect;
        }
        if (Marshal.ReadInt32(format, (2 * IntPtr.Size) + 4) != -1)
        {
            return InvalidIndex;
        }
        int requestedMedia = Marshal.ReadInt32(format, (2 * IntPtr.Size) + 8);
        return (requestedMedia & 1) != 0 ? 0 : InvalidMedium;
    }

    public int GetCanonicalFormatEtc(IntPtr format, IntPtr canonical)
    {
        if (canonical == IntPtr.Zero)
        {
            return PointerError;
        }
        int status = CheckFormat(format, out ushort id);
        if (status != 0)
        {
            Marshal.WriteIntPtr(canonical, IntPtr.Size, IntPtr.Zero);
            return status;
        }
        int requestedMedia = Marshal.ReadInt32(format, (2 * IntPtr.Size) + 8);
        WindowsFileDropMedium.WriteFormat(canonical, id);
        Marshal.WriteInt32(canonical, (2 * IntPtr.Size) + 8, requestedMedia);
        return SameFormat;
    }

    public int SetData(IntPtr format, IntPtr medium, int release)
    {
        // Refusal leaves both borrowed and offered-for-transfer media with their caller.
        return NotImplemented;
    }

    public int EnumFormatEtc(uint direction, out IntPtr formats)
    {
        formats = IntPtr.Zero;
        if (direction != 1)
        {
            return NotImplemented;
        }
        int stride = WindowsFileDropMedium.FormatSize;
        IntPtr descriptors = Marshal.AllocHGlobal(2 * stride);
        try
        {
            if (_files is null)
            {
                WindowsFileDropMedium.WriteFormat(descriptors, _format);
                return SHCreateStdEnumFmtEtc(1, descriptors, out formats);
            }
            WindowsFileDropMedium.WriteFormat(descriptors, WindowsFileDropMedium.FileList);
            WindowsFileDropMedium.WriteFormat(descriptors + stride, _format);
            return SHCreateStdEnumFmtEtc(2, descriptors, out formats);
        }
        finally
        {
            Marshal.FreeHGlobal(descriptors);
        }
    }

    public int DAdvise(IntPtr format, uint flags, IntPtr sink, out uint connection)
    {
        connection = 0;
        return NoAdvisories;
    }

    public int DUnadvise(uint connection)
    {
        return NoAdvisories;
    }

    public int EnumDAdvise(out IntPtr connections)
    {
        connections = IntPtr.Zero;
        return NoAdvisories;
    }

    [LibraryImport("shell32.dll")]
    private static partial int SHCreateStdEnumFmtEtc(uint count, IntPtr descriptors, out IntPtr formats);
}
