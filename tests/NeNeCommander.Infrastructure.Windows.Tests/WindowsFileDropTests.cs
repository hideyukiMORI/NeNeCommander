using System;
using System.Buffers;
using System.Buffers.Binary;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Exercises file-drop bytes in owned memory only, without a shared clipboard.</summary>
[TestClass]
public sealed class WindowsFileDropTests
{
    /// <summary>The default is Copy. Move requires an unambiguous preference.</summary>
    [TestMethod]
    [DataRow(null)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(5)]
    public void DecodeWhenOfferIsValidCreatesFrozenOrderedTransfer(int? effect)
    {
        FileSystemPath destination = Destination();
        byte[] payload = Payload("C:\\資料\\日本語😀.txt\0D:\\b.txt\0\0C:\\padding\0\0");
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            WindowsFileDrop.Decode(payload, effect.HasValue ? Effect((uint)effect.Value) : (ReadOnlyMemory<byte>?)null, destination));

        Array.Clear(payload);
        Assert.HasCount(2, accepted.Request.Sources);
        Assert.AreEqual(@"C:\資料\日本語😀.txt", accepted.Request.Sources[0].CanonicalText);
        Assert.AreEqual(@"D:\b.txt", accepted.Request.Sources[1].CanonicalText);
        if (effect == 2)
        {
            Assert.AreSame(destination, Assert.IsInstanceOfType<MoveRequest>(accepted.Request).Destination);
        }
        else
        {
            Assert.AreSame(destination, Assert.IsInstanceOfType<CopyRequest>(accepted.Request).Destination);
        }
    }

    /// <summary>A malformed tail, duplicate identity or provider root invalidates every preceding path.</summary>
    [TestMethod]
    [DataRow("C:\\a\0")]
    [DataRow("C:\\a\0bad\0\0")]
    [DataRow("C:\\a\0c:\\A\0\0")]
    [DataRow("C:\\a\0D:\\\0\0")]
    [DataRow("C:\\a\0D:\\target\0\0")]
    [DataRow("\0\0")]
    public void DecodeWhenAnyEntryFailsRejectsEntireOffer(string names)
    {
        ArgumentNullException.ThrowIfNull(names);
        _ = Assert.IsInstanceOfType<FileOperationRequestRejected>(WindowsFileDrop.Decode(Payload(names), Effect(2), Destination()));
    }

    /// <summary>Invalid flags, header sizes, item alignment and incomplete lists cannot become a Move.</summary>
    [TestMethod]
    public void DecodeWhenWireDataIsMalformedRefusesBeforeTransfer()
    {
        byte[] bytes = Payload("C:\\item\0\0");
        FileSystemPath destination = Destination();
        foreach (uint effect in new uint[] { 0, 3, 4, 6, 7, 9, 0x80000005, uint.MaxValue })
        {
            Assert.AreSame(FilePasteRequest.InvalidOffer, WindowsFileDrop.Decode(bytes, Effect(effect), destination));
        }
        for (int end = 0; end < bytes.Length; end++)
        {
            Assert.AreSame(FilePasteRequest.InvalidOffer, WindowsFileDrop.Decode(bytes.AsSpan(0, end), Effect(2), destination));
        }
        foreach (uint offset in new uint[] { 0, 19, 21, uint.MaxValue })
        {
            BinaryPrimitives.WriteUInt32LittleEndian(bytes, offset);
            Assert.AreSame(FilePasteRequest.InvalidOffer, WindowsFileDrop.Decode(bytes, Effect(2), destination));
        }
        BinaryPrimitives.WriteUInt32LittleEndian(bytes, 20);
        bytes[16] = 0;
        Assert.AreSame(FilePasteRequest.InvalidOffer, WindowsFileDrop.Decode(bytes, Effect(2), destination));
    }

    /// <summary>Exact allocation and count limits are inclusive. Neither overrun yields a prefix.</summary>
    [TestMethod]
    public void DecodeWhenBoundsAreExceededRejectsWholeList()
    {
        string names = string.Concat(Enumerable.Range(0, 4096).Select(index => "C:\\" + index.ToString(CultureInfo.InvariantCulture) + "\0"));
        byte[] exact = Payload(names + "\0");
        Array.Resize(ref exact, 1048576);
        FileSystemPath destination = Destination();
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(WindowsFileDrop.Decode(exact, null, destination));
        Assert.HasCount(4096, accepted.Request.Sources);
        Array.Resize(ref exact, 1048577);
        Assert.AreSame(FilePasteRequest.InvalidOffer, WindowsFileDrop.Decode(exact, Effect(1), destination));
        Assert.AreSame(FilePasteRequest.InvalidOffer, WindowsFileDrop.Decode(Payload(names + "C:\\extra\0\0"), Effect(1), destination));
    }

    /// <summary>WSL path casing remains significant even though the distribution identity ignores case.</summary>
    [TestMethod]
    public void DecodeWhenWslPathsDifferOnlyByLeafCaseRetainsBoth()
    {
        byte[] payload = Payload("\\\\wsl.localhost\\Ubuntu\\home\\a\0\\\\wsl.localhost\\ubuntu\\home\\A\0\0");
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(WindowsFileDrop.Decode(payload, Effect(1), Destination()));
        Assert.HasCount(2, accepted.Request.Sources);
    }

    /// <summary>Alignment and Unicode flags are validated independently from the canonical exporter layout.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void DecodeWhenOffsetAndPaddingArePresentPreservesExactUtf16()
    {
        string path = "C:\\a\uD800b.txt";
        byte[] original = Payload(path + "\0\0");
        byte[] aligned = new byte[original.Length + 5];
        BinaryPrimitives.WriteUInt32LittleEndian(aligned, 24);
        BinaryPrimitives.WriteUInt32LittleEndian(aligned.AsSpan(16), uint.MaxValue);
        original.AsSpan(20).CopyTo(aligned.AsSpan(24));
        aligned[^1] = 255;

        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            WindowsFileDrop.Decode(aligned, null, Destination()));

        Assert.AreEqual(path, accepted.Request.Sources[0].CanonicalText);
        _ = Assert.IsInstanceOfType<CopyRequest>(accepted.Request);
    }

    /// <summary>The path-unit limit includes the drive prefix but excludes the list terminator.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void DecodeWhenNameCrossesLimitRefusesWithoutTruncation()
    {
        string exact = @"C:\" + new string('a', 32764);
        FileSystemPath destination = Destination();
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            WindowsFileDrop.Decode(Payload(exact + "\0\0"), null, destination));

        Assert.AreEqual(exact, accepted.Request.Sources[0].CanonicalText);
        Assert.AreSame(FilePasteRequest.InvalidOffer, WindowsFileDrop.Decode(Payload(exact + "b\0\0"), Effect(2), destination));
    }

    /// <summary>Input validation preserves the existing typed rejection reasons for duplicate and root.</summary>
    [TestMethod]
    public void DecodeWhenTransferIsIneligibleKeepsCanonicalReason()
    {
        FileSystemPath destination = Destination();
        FileOperationRequestRejected duplicate = Assert.IsInstanceOfType<FileOperationRequestRejected>(
            WindowsFileDrop.Decode(Payload("C:\\a\0c:\\A\0\0"), Effect(2), destination));
        FileOperationRequestRejected root = Assert.IsInstanceOfType<FileOperationRequestRejected>(
            WindowsFileDrop.Decode(Payload("C:\\\0\0"), Effect(2), destination));
        FileOperationRequestRejected same = Assert.IsInstanceOfType<FileOperationRequestRejected>(
            WindowsFileDrop.Decode(Payload("d:\\TARGET\0\0"), Effect(2), destination));

        Assert.AreEqual(FileOperationRequestFailureKind.DuplicateSource, duplicate.Kind);
        Assert.AreEqual(FileOperationRequestFailureKind.SourceIsRoot, root.Kind);
        Assert.AreEqual(FileOperationRequestFailureKind.DestinationIsSource, same.Kind);
    }


    /// <summary>Only the exact header and ordered Unicode list are written into reused storage.</summary>
    [TestMethod]
    public void EncodeWhenNamesAreValidRoundTripsExactCodeUnits()
    {
        FileSystemPath first = Parse(@"C:\資料\😀");
        FileSystemPath second = Parse("D:\\x\uD800");
        ArrayBufferWriter<byte> output = new(512);
        output.GetSpan().Fill(255);
        Assert.IsNull(WindowsFileDrop.Encode([first, second], output));
        byte[] expected = Payload(first.CanonicalText + "\0" + second.CanonicalText + "\0\0");
        Assert.IsTrue(output.WrittenSpan.SequenceEqual(expected));
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            WindowsFileDrop.Decode(output.WrittenSpan, Effect(2), Destination()));
        _ = Assert.IsInstanceOfType<MoveRequest>(accepted.Request);
        CollectionAssert.AreEqual(new[] { first, second }, accepted.Request.Sources.ToArray());
    }

    /// <summary>Invalid batches leave the output untouched, even after a valid prefix.</summary>
    [TestMethod]
    public void EncodeWhenSourceSetIsInvalidRejectsWithoutWriting()
    {
        ArrayBufferWriter<byte> output = new();
        FileSystemPath source = Parse(@"C:\a");
        Assert.AreSame(FileOperationRequestFailureKind.EmptySources, WindowsFileDrop.Encode([], output));
        Assert.AreSame(FileOperationRequestFailureKind.SourceIsRoot, WindowsFileDrop.Encode([source, Parse(@"D:\")], output));
        Assert.AreSame(FileOperationRequestFailureKind.DuplicateSource, WindowsFileDrop.Encode([source, Parse(@"c:\A")], output));
        Assert.AreSame(FileOperationRequestFailureKind.TooManySources, WindowsFileDrop.Encode(new FileSystemPath[4097], output));
        Assert.AreEqual(0, output.WrittenCount);
    }

    /// <summary>The allocation cap includes all separators and the final extra null.</summary>
    [TestMethod]
    public void EncodeWhenBatchFillsAllocationRejectsOneMoreCodeUnit()
    {
        FileSystemPath[] sources = [.. Enumerable.Range(0, 16)
            .Select(index => Parse(@"C:\" + new string((char)('a' + index), 32764)))];
        sources[15] = Parse(@"C:\" + new string('p', 32753));
        ArrayBufferWriter<byte> output = new();
        Assert.IsNull(WindowsFileDrop.Encode(sources, output));
        Assert.AreEqual(WindowsFileDrop.MaximumBytes, output.WrittenCount);
        sources[15] = Parse(sources[15].CanonicalText + "x");
        Assert.AreSame(FileOperationRequestFailureKind.InvalidOffer, WindowsFileDrop.Encode(sources, output));
        Assert.AreEqual(WindowsFileDrop.MaximumBytes, output.WrittenCount);
    }

    /// <summary>A present but invalid effect can never silently request Copy or Move.</summary>
    [TestMethod]
    public void DecodeWhenPreferenceIsMalformedRefusesEntireOffer()
    {
        byte[] names = Payload("C:\\item\0\0");
        byte[] raw = [2, 0, 0, 0, 0];
        foreach (int length in new[] { 0, 1, 2, 3, 5 })
        {
            Assert.AreSame(FilePasteRequest.InvalidOffer, WindowsFileDrop.Decode(names, raw.AsMemory(0, length), Destination()));
        }
        Assert.AreSame(FilePasteRequest.InvalidOffer, WindowsFileDrop.Decode(names, Effect(0x02000000), Destination()));
    }

    /// <summary>Both supported effects use exactly one little-endian DWORD.</summary>
    [TestMethod]
    public void EncodePreferenceWhenOperationIsNotTransferWritesNothing()
    {
        ArrayBufferWriter<byte> output = new();
        Assert.AreSame(FileOperationRequestFailureKind.InvalidOffer, WindowsFileDrop.EncodePreference(OperationKind.Delete, output));
        Assert.AreEqual(0, output.WrittenCount);
        Assert.IsNull(WindowsFileDrop.EncodePreference(OperationKind.Copy, output));
        Assert.IsNull(WindowsFileDrop.EncodePreference(OperationKind.Move, output));
        CollectionAssert.AreEqual(new byte[] { 1, 0, 0, 0, 2, 0, 0, 0 }, output.WrittenSpan.ToArray());
    }

    /// <summary>Even a syntactically valid name cannot start in the header or at an odd byte.</summary>
    [TestMethod]
    [DataRow(18)]
    [DataRow(21)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void DecodeWhenOffsetWouldExposeOverlappingOrMisalignedNameRejectsOffer(int offset)
    {
        byte[] bytes = new byte[64];
        BinaryPrimitives.WriteInt32LittleEndian(bytes, offset);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(16), 1);
        MemoryMarshal.AsBytes("C:\\item\0\0".AsSpan()).CopyTo(bytes.AsSpan(offset));

        Assert.AreSame(FilePasteRequest.InvalidOffer, WindowsFileDrop.Decode(bytes, Effect(2), Destination()));
    }

    /// <summary>An aligned out-of-range offset is rejected before forming the payload slice.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void DecodeWhenOffsetIsJustPastEndRejectsWithoutSlicing()
    {
        byte[] bytes = Payload("C:\\item\0\0");
        BinaryPrimitives.WriteInt32LittleEndian(bytes, bytes.Length + 2);

        Assert.AreSame(FilePasteRequest.InvalidOffer, WindowsFileDrop.Decode(bytes, Effect(1), Destination()));
    }

    /// <summary>The full item limit is valid for publication and preserves the final name.</summary>
    [TestMethod]
    public void EncodeWhenExactlyAtItemLimitRoundTripsLastItem()
    {
        FileSystemPath[] sources = [.. Enumerable.Range(0, 4096).Select(index => Parse(@"C:\" + index.ToString(CultureInfo.InvariantCulture)))];
        ArrayBufferWriter<byte> output = new();

        Assert.IsNull(WindowsFileDrop.Encode(sources, output));
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            WindowsFileDrop.Decode(output.WrittenSpan, Effect(1), Destination()));

        Assert.HasCount(4096, accepted.Request.Sources);
        Assert.AreEqual(sources[^1].CanonicalText, accepted.Request.Sources[^1].CanonicalText);
    }

    /// <summary>Missing collaborators must be rejected before even an empty payload is interpreted.</summary>
    [TestMethod]
    public void ConvertWhenRequiredInputsAreMissingRejectsBeforeProcessing()
    {
        // Default reference array slots model absent inputs at a runtime boundary.
        IBufferWriter<byte>[] writers = new IBufferWriter<byte>[1];
        OperationKind[] preferences = new OperationKind[1];
        FileSystemPath[] paths = new FileSystemPath[1];
        ArrayBufferWriter<byte> output = new();

        Assert.AreEqual("output", Assert.ThrowsExactly<ArgumentNullException>(
            () => WindowsFileDrop.Encode([], writers[0])).ParamName);
        Assert.AreEqual("output", Assert.ThrowsExactly<ArgumentNullException>(
            () => WindowsFileDrop.EncodePreference(OperationKind.Copy, writers[0])).ParamName);
        Assert.AreEqual("preference", Assert.ThrowsExactly<ArgumentNullException>(
            () => WindowsFileDrop.EncodePreference(preferences[0], output)).ParamName);
        Assert.AreEqual("destination", Assert.ThrowsExactly<ArgumentNullException>(
            () => WindowsFileDrop.Decode([], null, paths[0])).ParamName);
        Assert.AreSame(FileOperationRequestFailureKind.NullSource, WindowsFileDrop.Encode(paths, output));
        Assert.AreEqual(0, output.WrittenCount);
    }

    private static ReadOnlyMemory<byte> Effect(uint value)
    {
        byte[] bytes = new byte[sizeof(uint)];
        BinaryPrimitives.WriteUInt32LittleEndian(bytes, value);
        return bytes;
    }

    private static FileSystemPath Parse(string name)
    {
        return Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(name)).Path;
    }

    private static FileSystemPath Destination()
    {
        return Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"D:\target")).Path;
    }

    private static byte[] Payload(string names)
    {
        byte[] bytes = new byte[20 + (names.Length * 2)];
        BinaryPrimitives.WriteUInt32LittleEndian(bytes, 20);
        BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(16), 1);
        MemoryMarshal.AsBytes(names.AsSpan()).CopyTo(bytes.AsSpan(20));
        return bytes;
    }
}
