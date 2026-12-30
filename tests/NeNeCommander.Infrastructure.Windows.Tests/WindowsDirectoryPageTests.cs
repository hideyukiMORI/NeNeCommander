using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Infrastructure.Windows.Directories;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Checks direct listing records before any metadata is retained by the pane.</summary>
[TestClass]
public sealed class WindowsDirectoryPageTests
{
    /// <summary>Exact record length, non-negative size and supported UTC time limits are inclusive.</summary>
    [TestMethod]
    [DataRow(0L, 1L)]
    [DataRow(3L, 0L)]
    [DataRow(-1L, -1L)]
    [DataRow(long.MaxValue, long.MaxValue)]
    public void DirectEntriesWhenMetadataIsAtBoundaryKeepsKnownFacts(long size, long modified)
    {
        WindowsDirectoryPage page = new(Row(size, modified));

        WindowsDirectoryEntrySnapshot snapshot = page.DirectEntries(CancellationToken.None).Single();

        Assert.AreEqual("a", snapshot.Name);
        Assert.AreEqual(size < 0 ? EntrySize.Unknown : EntrySize.Create(size), snapshot.Size);
        Assert.AreEqual(modified == 1 ? EntryTimestamp.Create(new DateTimeOffset(DateTime.FromFileTimeUtc(1))) : EntryTimestamp.Unknown,
            snapshot.Modified);
    }

    /// <summary>The final representable FILETIME is valid, and directory length has no meaning.</summary>
    [TestMethod]
    public void DirectEntriesWhenDirectoryHasMaximumTimestampPreservesIt()
    {
        byte[] row = Row(17, DateTimeOffset.MaxValue.ToFileTime());
        BinaryPrimitives.WriteInt32LittleEndian(row.AsSpan(56), (int)FileAttributes.Directory);
        WindowsDirectoryPage page = new(row);

        WindowsDirectoryEntrySnapshot snapshot = page.DirectEntries(CancellationToken.None).Single();

        Assert.AreSame(EntrySize.Unknown, snapshot.Size);
        Assert.AreEqual(EntryTimestamp.Create(DateTimeOffset.MaxValue), snapshot.Modified);
    }

    /// <summary>Malformed records fail closed unless cancellation already retired the request.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow("truncated")]
    [DataRow("offset")]
    [DataRow("blank")]
    [DataRow("unaligned")]
    public void DirectEntriesWhenPageIsInvalidRefusesMalformedRows(string defect)
    {
        byte[] row = Row(0, 0);
        switch (defect)
        {
            case "truncated":
                row = row[..89];
                break;
            case "offset":
                BinaryPrimitives.WriteInt32LittleEndian(row, int.MaxValue);
                break;
            case "blank":
                row[88] = (byte)' ';
                break;
            default:
                row[60] = 1;
                break;
        }
        WindowsDirectoryPage page = new(row);

        _ = Assert.ThrowsExactly<OperationCanceledException>(() => page.DirectEntries(new CancellationToken(true)).Single());
        _ = Assert.ThrowsExactly<IOException>(() => page.DirectEntries(CancellationToken.None).Single());
    }

    /// <summary>A record cannot point one byte past the page, even if its own name fits.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void TryReadWhenNextRecordStartsAtEndOfPageRejectsFirstRecord()
    {
        byte[] row = new byte[96];
        Row(0, 0).CopyTo(row, 0);
        BinaryPrimitives.WriteInt32LittleEndian(row, row.Length);
        WindowsDirectoryPage page = new(row);

        Assert.IsFalse(page.TryRead());
    }

    private static byte[] Row(long length, long modified)
    {
        byte[] row = new byte[90];
        BinaryPrimitives.WriteInt64LittleEndian(row.AsSpan(24), modified);
        BinaryPrimitives.WriteInt64LittleEndian(row.AsSpan(40), length);
        BinaryPrimitives.WriteInt32LittleEndian(row.AsSpan(60), 2);
        row[88] = (byte)'a';
        return row;
    }
}
