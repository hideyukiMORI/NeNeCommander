using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

// Pure CF_HDROP codec. The transport must enforce the allocation cap before copying.
internal static class WindowsFileDrop
{
    internal const int MaximumBytes = 1048576;
    private const int HeaderLength = 20;
    private const int MaximumPathUnits = 32767;

    // No bytes are committed until the complete source list has passed validation.
    internal static FileOperationRequestFailureKind? Encode(ReadOnlySpan<FileSystemPath> sources, IBufferWriter<byte> output)
    {
        ArgumentNullException.ThrowIfNull(output);
        List<string> names = new(Math.Min(sources.Length, FilePasteRequest.MaximumItems));
        FileOperationRequestFailureKind? failure = Measure(sources, names, out int size);
        if (failure is null)
        {
            WriteNames(names, output.GetSpan(size)[..size]);
            output.Advance(size);
        }
        return failure;
    }

    // A session-only Cut checks the same path and size bounds without serializing a file list.
    internal static bool CanPublishLocally(ReadOnlySpan<FileSystemPath> sources)
    {
        return Measure(sources, null, out _) is null;
    }

    private static FileOperationRequestFailureKind? Measure(ReadOnlySpan<FileSystemPath> sources, List<string>? names, out int size)
    {
        size = HeaderLength + sizeof(char);
        if (sources.IsEmpty)
        {
            return FileOperationRequestFailureKind.EmptySources;
        }
        if (sources.Length > FilePasteRequest.MaximumItems)
        {
            return FileOperationRequestFailureKind.TooManySources;
        }

        HashSet<FileSystemPath> identities = new(FileSystemPathIdentityComparer.Instance);
        foreach (FileSystemPath source in sources)
        {
            FileOperationRequestFailureKind? failure = ValidateSource(source, identities);
            if (failure is not null)
            {
                return failure;
            }
            size += (source.CanonicalText.Length + 1) * sizeof(char);
            if (size > MaximumBytes)
            {
                return FileOperationRequestFailureKind.InvalidOffer;
            }
            names?.Add(source.CanonicalText);
        }
        return null;
    }

    private static FileOperationRequestFailureKind? ValidateSource(FileSystemPath source, HashSet<FileSystemPath> identities)
    {
        return source switch
        {
            null => FileOperationRequestFailureKind.NullSource,
            { Parent: null } => FileOperationRequestFailureKind.SourceIsRoot,
            _ when !identities.Add(source) => FileOperationRequestFailureKind.DuplicateSource,
            _ => null,
        };
    }

    private static void WriteNames(List<string> names, Span<byte> payload)
    {
        payload.Clear();
        BinaryPrimitives.WriteUInt32LittleEndian(payload, HeaderLength);
        BinaryPrimitives.WriteUInt32LittleEndian(payload[16..], 1);
        Span<char> remaining = MemoryMarshal.Cast<byte, char>(payload[HeaderLength..]);
        foreach (string name in names)
        {
            name.AsSpan().CopyTo(remaining);
            remaining = remaining[(name.Length + 1)..];
        }
    }

    internal static FileOperationRequestFailureKind? EncodePreference(OperationKind preference, IBufferWriter<byte> output)
    {
        ArgumentNullException.ThrowIfNull(preference);
        ArgumentNullException.ThrowIfNull(output);
        if (preference != OperationKind.Copy && preference != OperationKind.Move)
        {
            return FileOperationRequestFailureKind.InvalidOffer;
        }
        BinaryPrimitives.WriteUInt32LittleEndian(output.GetSpan(sizeof(uint)), preference == OperationKind.Move ? 2U : 1U);
        output.Advance(sizeof(uint));
        return null;
    }

    // Only an absent format defaults to Copy. The transport supplies the logical DWORD without allocator padding.
    internal static FileOperationRequestCreation Decode(ReadOnlySpan<byte> allocation, ReadOnlyMemory<byte>? preferenceBytes, FileSystemPath destination)
    {
        ArgumentNullException.ThrowIfNull(destination);
        if (preferenceBytes is { Length: not sizeof(uint) })
        {
            return FilePasteRequest.InvalidOffer;
        }
        uint preferredEffect = preferenceBytes is { } bytes ? BinaryPrimitives.ReadUInt32LittleEndian(bytes.Span) : 1U;
        if (allocation.Length is < HeaderLength + 4 or > MaximumBytes ||
            preferredEffect is not (1 or 2 or 5) || BinaryPrimitives.ReadUInt32LittleEndian(allocation[16..]) == 0)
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
        // Explorer offers Copy plus Link (5) for Ctrl+C. Only an exact Move (2) can request removal.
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
