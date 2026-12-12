using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

// Pure CF_HDROP decoding. The transport must enforce the allocation cap before copying.
internal static class WindowsFileDrop
{
    internal const int MaximumBytes = 1048576;
    private const int HeaderLength = 20;
    private const int MaximumPathUnits = 32767;

    internal static FileOperationRequestCreation Decode(ReadOnlySpan<byte> allocation, uint? preferredEffect, FileSystemPath destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        if (allocation.Length is < HeaderLength + 4 or > MaximumBytes ||
            preferredEffect is not (null or 1 or 2) || BinaryPrimitives.ReadUInt32LittleEndian(allocation[16..]) == 0)
        {
            return FilePasteRequest.InvalidOffer;
        }
        uint offset = BinaryPrimitives.ReadUInt32LittleEndian(allocation);
        if (offset < HeaderLength || offset > allocation.Length - 4 || offset % 2 != 0)
        {
            return FilePasteRequest.InvalidOffer;
        }
        // Windows is little endian. Preserve individual code units, including unpaired surrogates.
        ReadOnlySpan<char> remaining = MemoryMarshal.Cast<byte, char>(allocation[(int)offset..]);
        return ReadNames(remaining, preferredEffect == 2 ? OperationKind.Move : OperationKind.Copy, destination);
    }

    private static FileOperationRequestCreation ReadNames(ReadOnlySpan<char> remaining, OperationKind preference, FileSystemPath destination)
    {
        List<string> names = [];
        while (!remaining.IsEmpty)
        {
            int length = remaining.IndexOf('\0');
            if (length == 0)
            {
                return FilePasteRequest.Create(names, preference, destination);
            }
            if (length is < 0 or > MaximumPathUnits || names.Count == FilePasteRequest.MaximumItems)
            {
                return FilePasteRequest.InvalidOffer;
            }
            names.Add(new string(remaining[..length]));
            remaining = remaining[(length + 1)..];
        }
        return FilePasteRequest.InvalidOffer;
    }
}
