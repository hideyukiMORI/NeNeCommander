using System;
using System.Runtime.InteropServices;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Transfers a bounded HGLOBAL on its owning STA. Each successful GetData transfers one release obligation.</summary>
internal sealed partial class WindowsFileDropMedium
{
    internal const ushort FileList = 15;
    private const int GlobalMemory = 1;
    private const int Content = 1;
    private const int MaximumPreferenceAllocation = 64;

    private readonly Func<IntPtr, IntPtr> _lockMemory;
    private readonly Func<uint, nuint, IntPtr> _allocate;

    internal WindowsFileDropMedium()
        : this(GlobalLock)
    {
    }

    // A failed lock must refuse a valid-sized allocation without dereferencing it.
    internal WindowsFileDropMedium(Func<IntPtr, IntPtr> lockMemory)
        : this(lockMemory, GlobalAlloc)
    {
    }

    internal WindowsFileDropMedium(Func<IntPtr, IntPtr> lockMemory, Func<uint, nuint, IntPtr> allocate)
    {
        ArgumentNullException.ThrowIfNull(lockMemory);
        ArgumentNullException.ThrowIfNull(allocate);
        _lockMemory = lockMemory;
        _allocate = allocate;
    }

    // FORMATETC has a pointer-aligned target device followed by three 32-bit fields.
    internal static int FormatSize => IntPtr.Size == 8 ? 32 : 20;

    internal static IntPtr AllocateFormat(ushort format)
    {
        IntPtr descriptor = Marshal.AllocHGlobal(FormatSize);
        WriteFormat(descriptor, format);
        return descriptor;
    }

    internal static void WriteFormat(IntPtr descriptor, ushort format)
    {
        Marshal.WriteIntPtr(descriptor, IntPtr.Zero);
        Marshal.WriteInt16(descriptor, unchecked((short)format));
        Marshal.WriteIntPtr(descriptor, IntPtr.Size, IntPtr.Zero);
        Marshal.WriteInt32(descriptor, 2 * IntPtr.Size, Content);
        Marshal.WriteInt32(descriptor, (2 * IntPtr.Size) + 4, -1);
        Marshal.WriteInt32(descriptor, (2 * IntPtr.Size) + 8, GlobalMemory);
        if (IntPtr.Size == 8)
        {
            Marshal.WriteInt32(descriptor, 28, 0);
        }
    }

    // CLIPBRD_E_CANT_OPEN describes access, not the format, the owner or the lifetime of the failure.
    internal static FileOperationRequestRejected RejectRead(int status)
    {
        return status == unchecked((int)0x800401D0) ? FilePasteRequest.ClipboardOpenFailed : FilePasteRequest.InvalidOffer;
    }

    internal FileOperationRequestRejected? Read(INativeWindowsFileOffer source, ushort format, out ReadOnlyMemory<byte> bytes)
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

    private FileOperationRequestRejected? ReadMedium(
        INativeWindowsFileOffer source, IntPtr descriptor, ushort format, out ReadOnlyMemory<byte> bytes)
    {
        bytes = ReadOnlyMemory<byte>.Empty;
        IntPtr medium = Marshal.AllocHGlobal(3 * IntPtr.Size);
        try
        {
            Clear(medium);
            int status = source.GetData(descriptor, medium);
            if (status < 0)
            {
                return RejectRead(status);
            }
            try
            {
                // A successful call can return a release obligation even when its status cannot authorize a read.
                return status == 0 && CopyBytes(medium, format, out bytes) is null ? null : FilePasteRequest.InvalidOffer;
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

    // Borrow a live medium. The caller retains the release obligation.
    internal FileOperationRequestFailureKind? CopyBytes(IntPtr medium, ushort format, out ReadOnlyMemory<byte> bytes)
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

    internal static void Clear(IntPtr medium)
    {
        Marshal.WriteIntPtr(medium, IntPtr.Zero);
        Marshal.WriteIntPtr(medium, IntPtr.Size, IntPtr.Zero);
        Marshal.WriteIntPtr(medium, 2 * IntPtr.Size, IntPtr.Zero);
    }

    // Each caller receives a separate, movable allocation. Never lend out the captured bytes.
    internal int Write(IntPtr medium, byte[] bytes)
    {
        const uint movableZeroed = 0x0042;
        const int outOfMemory = unchecked((int)0x8007000E);
        IntPtr handle = _allocate(movableZeroed, (nuint)bytes.Length);
        if (handle == IntPtr.Zero)
        {
            return outOfMemory;
        }
        try
        {
            IntPtr address = _lockMemory(handle);
            if (address == IntPtr.Zero)
            {
                return outOfMemory;
            }
            try
            {
                Marshal.Copy(bytes, 0, address, bytes.Length);
            }
            finally
            {
                _ = GlobalUnlock(handle);
            }
            Marshal.WriteInt32(medium, GlobalMemory);
            Marshal.WriteIntPtr(medium, IntPtr.Size, handle);
            handle = IntPtr.Zero;
            return 0;
        }
        finally
        {
            if (handle != IntPtr.Zero)
            {
                _ = GlobalFree(handle);
            }
        }
    }

    [LibraryImport("kernel32.dll")]
    private static partial IntPtr GlobalAlloc(uint flags, nuint size);

    [LibraryImport("kernel32.dll")]
    private static partial IntPtr GlobalFree(IntPtr handle);

    [LibraryImport("kernel32.dll")]
    private static partial nuint GlobalSize(IntPtr handle);

    [LibraryImport("kernel32.dll")]
    private static partial IntPtr GlobalLock(IntPtr handle);

    [LibraryImport("kernel32.dll")]
    private static partial int GlobalUnlock(IntPtr handle);

    [LibraryImport("ole32.dll")]
    internal static partial void ReleaseStgMedium(IntPtr medium);
}
