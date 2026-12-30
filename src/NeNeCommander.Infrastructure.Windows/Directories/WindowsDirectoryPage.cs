using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using NeNeCommander.Application.Directories;

namespace NeNeCommander.Infrastructure.Windows.Directories;

/// <summary>One cursor over a FILE_ID_EXTD_DIR_INFO page read from a held directory.</summary>
internal sealed class WindowsDirectoryPage
{
    internal const int Capacity = 65536;
    private readonly byte[] _buffer;
    private int _next;
    private int _offset;

    internal WindowsDirectoryPage(byte[] buffer)
    {
        _buffer = buffer;
    }

    internal bool HasMore => _next != 0;
    private ReadOnlySpan<byte> Row => _buffer.AsSpan(_offset);
    internal FileAttributes Attributes => (FileAttributes)BitConverter.ToUInt32(Row[56..]);
    private long LastWriteTime => BitConverter.ToInt64(Row[24..]);
    private long EndOfFile => BitConverter.ToInt64(Row[40..]);
    internal string Identifier => Convert.ToHexString(Row.Slice(72, 16));
    internal string Name => new(MemoryMarshal.Cast<byte, char>(Row.Slice(88, BitConverter.ToInt32(Row[60..]))));

    internal IEnumerable<WindowsDirectoryEntrySnapshot> DirectEntries(CancellationToken token)
    {
        do
        {
            token.ThrowIfCancellationRequested();
            if (!TryRead())
            {
                throw new IOException("The parent directory returned an invalid record.");
            }
            string name = Name;
            if (name is not ("." or ".."))
            {
                yield return Snapshot(name);
            }
        } while (HasMore);
    }

    private WindowsDirectoryEntrySnapshot Snapshot(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new IOException("An entry has no usable name.");
        }
        EntrySize size = (Attributes & FileAttributes.Directory) == 0 && EndOfFile >= 0
            ? EntrySize.Create(EndOfFile) : EntrySize.Unknown;
        long time = LastWriteTime;
        EntryTimestamp modified = time > 0 && time <= DateTimeOffset.MaxValue.ToFileTime()
            ? EntryTimestamp.Create(new DateTimeOffset(DateTime.FromFileTimeUtc(time))) : EntryTimestamp.Unknown;
        return new WindowsDirectoryEntrySnapshot(name, Attributes, size, modified);
    }

    // Consume at most one record. A bad offset or length invalidates the entire observation.
    internal bool TryRead()
    {
        _offset = _next;
        ReadOnlySpan<byte> row = Row;
        if (row.Length < 90)
        {
            return false;
        }

        int next = BitConverter.ToInt32(row);
        int length = BitConverter.ToInt32(row[60..]);
        if (length <= 0 || length % 2 != 0 || length > row.Length - 88)
        {
            return false;
        }

        if (next != 0 && (next < 88 + length || next >= row.Length || next % 8 != 0))
        {
            return false;
        }
        _next = next == 0 ? 0 : _offset + next;
        return true;
    }
}
