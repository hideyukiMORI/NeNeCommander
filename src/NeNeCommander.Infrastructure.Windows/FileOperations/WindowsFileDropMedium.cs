using System;
using System.Runtime.InteropServices;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Copies a bounded HGLOBAL on its owning STA. A successful GetData transfers one release obligation.</summary>
internal sealed partial class WindowsFileDropMedium
{
    internal const ushort FileList = 15;
    private const int GlobalMemory = 1;
    private const int Content = 1;
    private const int MaximumPreferenceAllocation = 64;

    private readonly Func<IntPtr, IntPtr> _lockMemory;

    internal WindowsFileDropMedium()
        : this(GlobalLock)
    {
    }

    // A failed lock must refuse a valid-sized allocation without dereferencing it.
    internal WindowsFileDropMedium(Func<IntPtr, IntPtr> lockMemory)
    {
        ArgumentNullException.ThrowIfNull(lockMemory);
        _lockMemory = lockMemory;
    }

    // FORMATETC has a pointer-aligned target device followed by three 32-bit fields.
    // Reserve the larger 64-bit layout also on 32-bit Windows.
    internal static IntPtr AllocateFormat(ushort format)
    {
        IntPtr descriptor = Marshal.AllocHGlobal(32);
        Marshal.WriteIntPtr(descriptor, IntPtr.Zero);
        Marshal.WriteInt16(descriptor, unchecked((short)format));
        Marshal.WriteIntPtr(descriptor, IntPtr.Size, IntPtr.Zero);
        Marshal.WriteInt32(descriptor, 2 * IntPtr.Size, Content);
        Marshal.WriteInt32(descriptor, (2 * IntPtr.Size) + 4, -1);
        Marshal.WriteInt32(descriptor, (2 * IntPtr.Size) + 8, GlobalMemory);
        return descriptor;
    }

    internal FileOperationRequestFailureKind? Read(INativeWindowsFileOffer source, ushort format, out ReadOnlyMemory<byte> bytes)
    {
        IntPtr descriptor = AllocateFormat(format);
        try
        {
            return ReadMedium(source, descriptor, format, out bytes);
        }
        finally
        {
            Marshal.FreeHGlobal(descriptor);
        }
    }

    private FileOperationRequestFailureKind? ReadMedium(
        INativeWindowsFileOffer source, IntPtr descriptor, ushort format, out ReadOnlyMemory<byte> bytes)
    {
        bytes = ReadOnlyMemory<byte>.Empty;
        IntPtr medium = Marshal.AllocHGlobal(3 * IntPtr.Size);
        try
        {
            Marshal.WriteIntPtr(medium, IntPtr.Zero);
            Marshal.WriteIntPtr(medium, IntPtr.Size, IntPtr.Zero);
            Marshal.WriteIntPtr(medium, 2 * IntPtr.Size, IntPtr.Zero);
            if (source.GetData(descriptor, medium) != 0)
            {
                return FileOperationRequestFailureKind.InvalidOffer;
            }
            try
            {
                return CopyBytes(medium, format, out bytes);
            }
            finally
            {
                ReleaseStgMedium(medium);
            }
        }
        finally
        {
            Marshal.FreeHGlobal(medium);
        }
    }

    private FileOperationRequestFailureKind? CopyBytes(IntPtr medium, ushort format, out ReadOnlyMemory<byte> bytes)
    {
        bytes = ReadOnlyMemory<byte>.Empty;
        IntPtr handle = Marshal.ReadIntPtr(medium, IntPtr.Size);
        if (Marshal.ReadInt32(medium) != GlobalMemory || handle == IntPtr.Zero)
        {
            return FileOperationRequestFailureKind.InvalidOffer;
        }

        nuint size = GlobalSize(handle);
        if (size is < sizeof(uint) or > WindowsFileDrop.MaximumBytes ||
            (format != FileList && size > MaximumPreferenceAllocation))
        {
            return FileOperationRequestFailureKind.InvalidOffer;
        }

        IntPtr address = _lockMemory(handle);
        if (address == IntPtr.Zero)
        {
            return FileOperationRequestFailureKind.InvalidOffer;
        }
        try
        {
            // The preference is one logical DWORD. Do not interpret allocator padding as flags.
            int length = format == FileList ? (int)size : sizeof(uint);
            byte[] snapshot = new byte[length];
            Marshal.Copy(address, snapshot, 0, length);
            bytes = snapshot;
            return null;
        }
        finally
        {
            _ = GlobalUnlock(handle);
        }
    }

    [LibraryImport("kernel32.dll")]
    private static partial nuint GlobalSize(IntPtr handle);

    [LibraryImport("kernel32.dll")]
    private static partial IntPtr GlobalLock(IntPtr handle);

    [LibraryImport("kernel32.dll")]
    private static partial int GlobalUnlock(IntPtr handle);

    [LibraryImport("ole32.dll")]
    private static partial void ReleaseStgMedium(IntPtr medium);
}
