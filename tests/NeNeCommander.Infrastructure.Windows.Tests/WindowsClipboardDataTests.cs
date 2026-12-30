using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Private COM round trips only. No system clipboard, filesystem access or destructive operation.</summary>
[STATestClass]
public sealed class WindowsClipboardDataTests
{
    private const ushort Preference = 0xC123;
    private const int Unsupported = unchecked((int)0x80004001);

    /// <summary>Changes to the original source array cannot alter the ordered Unicode list or its preference.</summary>
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    public void GetDataWhenSelectionChangesRoundTripsOriginalRequest(int effect)
    {
        FileSystemPath[] paths = [Parse(@"C:\資料\あ😀.txt"), Parse(@"D:\folder")];
        OperationKind preference = effect == 1 ? OperationKind.Copy : OperationKind.Move;
        Assert.IsNull(WindowsClipboardData.Create(paths, preference, Preference, out WindowsClipboardData? data));
        Assert.IsNotNull(data);
        paths[0] = Parse(@"C:\different");
        Array.Clear(paths);

        WithNative(data, native =>
        {
            WindowsFileDropReader reader = new(new WindowsFileDropMedium());
            FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
                reader.Read(native, Preference, Parse(@"D:\target"), CancellationToken.None));
            Assert.AreEqual(effect == 1 ? typeof(CopyRequest) : typeof(MoveRequest), accepted.Request.GetType());
            Assert.HasCount(2, accepted.Request.Sources);
            Assert.AreEqual(@"C:\資料\あ😀.txt", accepted.Request.Sources[0].CanonicalText);
            Assert.AreEqual(@"D:\folder", accepted.Request.Sources[1].CanonicalText);
        });
    }

    /// <summary>Only the two read formats can be enumerated and each enumerator has its own cursor.</summary>
    [TestMethod]
    public void EnumFormatEtcWhenRequestedExposesOnlyTwoReadFormats()
    {
        WithNative(CreateData(), native =>
        {
            Assert.AreEqual(Unsupported, native.EnumFormatEtc(2, out IntPtr writes));
            Assert.AreEqual(IntPtr.Zero, writes);
            VerifyEnumeration(native, 15, Preference);
            VerifyEnumeration(native, 15, Preference);
        });
    }

    /// <summary>The marker has a single constant format. Neither the path list nor a drop effect exists.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public void GetDataWhenLocalCutExposesOnlyMarker()
    {
        const ushort marker = 0xC456;
        WindowsClipboardData? data = WindowsClipboardData.LocalMarker(marker, Preference);
        Assert.IsNotNull(data);
        WithNative(data, native =>
        {
            VerifyEnumeration(native, marker);
            WindowsFileDropMedium reader = new();
            Assert.IsNull(reader.Read(native, marker, out ReadOnlyMemory<byte> payload));
            Assert.IsTrue(payload.Span.SequenceEqual(new byte[4]));
            foreach (ushort format in new ushort[] { 15, Preference })
            {
                IntPtr descriptor = WindowsFileDropMedium.AllocateFormat(format);
                try
                {
                    Assert.AreEqual(OwnedFileDropOffer.Unavailable, native.QueryGetData(descriptor));
                    Assert.IsNotNull(reader.Read(native, format, out _));
                }
                finally
                {
                    Marshal.FreeHGlobal(descriptor);
                }
            }
        });
    }

    private static void VerifyEnumeration(INativeWindowsFileOffer native, params ushort[] expected)
    {
        Assert.AreEqual(0, native.EnumFormatEtc(1, out IntPtr pointer));
        Assert.AreNotEqual(IntPtr.Zero, pointer);
        try
        {
            object wrapper = Marshal.GetUniqueObjectForIUnknown(pointer);
            try
            {
                IEnumFORMATETC cursor = (IEnumFORMATETC)wrapper;
                FORMATETC[] entries = new FORMATETC[3];
                int[] count = new int[1];
                Assert.AreEqual(1, cursor.Next(entries.Length, entries, count));
                Assert.AreEqual(expected.Length, count[0]);
                for (int index = 0; index < expected.Length; index++)
                {
                    Assert.AreEqual(expected[index], unchecked((ushort)entries[index].cfFormat));
                }
                foreach (FORMATETC descriptor in entries.AsSpan(0, expected.Length))
                {
                    Assert.AreEqual(TYMED.TYMED_HGLOBAL, descriptor.tymed);
                    Assert.AreEqual(DVASPECT.DVASPECT_CONTENT, descriptor.dwAspect);
                    Assert.AreEqual(-1, descriptor.lindex);
                    Assert.AreEqual(IntPtr.Zero, descriptor.ptd);
                }
                Assert.AreEqual(1, cursor.Next(1, entries, count));
                Assert.AreEqual(0, count[0]);
            }
            finally
            {
                _ = Marshal.FinalReleaseComObject(wrapper);
            }
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }

    /// <summary>File names, operation and registration must all be valid before an object exists.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenInputIsInvalidNeverExposesPartialData()
    {
        FileSystemPath item = Parse(@"C:\one");
        Assert.AreSame(FileOperationRequestFailureKind.InvalidOffer,
            WindowsClipboardData.Create([item], OperationKind.Delete, Preference, out WindowsClipboardData? data));
        Assert.IsNull(data);
        Assert.AreSame(FileOperationRequestFailureKind.DuplicateSource,
            WindowsClipboardData.Create([item, Parse(@"C:\ONE")], OperationKind.Move, Preference, out data));
        Assert.IsNull(data);
        Assert.AreSame(FileOperationRequestFailureKind.SourceIsRoot,
            WindowsClipboardData.Create([item, Parse(@"D:\")], OperationKind.Move, Preference, out data));
        Assert.IsNull(data);
        foreach (uint format in new uint[] { 0, 15, 0xBFFF, 65536 })
        {
            Assert.AreSame(FileOperationRequestFailureKind.InvalidOffer,
                WindowsClipboardData.Create([item], OperationKind.Copy, format, out data));
            Assert.IsNull(data);
        }
    }

    /// <summary>A refused format produces no owned medium. A writer cannot use a device pointer as data.</summary>
    [TestMethod]
    [DataRow(0, 13, 0x80040064U)]
    [DataRow(1, 1, 0x80040065U)]
    [DataRow(2, 2, 0x8004006BU)]
    [DataRow(3, 0, 0x80040068U)]
    [DataRow(4, 4, 0x80040069U)]
    public void GetDataWhenDescriptorIsUnsupportedMatchesQueryAndClearsOutput(int field, int value, uint expected)
    {
        WindowsClipboardData data = CreateData();
        IntPtr format = WindowsFileDropMedium.AllocateFormat(15);
        IntPtr medium = Marshal.AllocHGlobal(3 * IntPtr.Size);
        try
        {
            int offset = field < 2 ? field * IntPtr.Size : (2 * IntPtr.Size) + ((field - 2) * 4);
            Marshal.WriteInt32(format, offset, value);
            Marshal.WriteIntPtr(medium, IntPtr.Size, format);
            Assert.AreEqual(unchecked((int)expected), data.QueryGetData(format));
            Assert.AreEqual(unchecked((int)expected), data.GetData(format, medium));
            Assert.AreEqual(0, Marshal.ReadInt32(medium));
            Assert.AreEqual(IntPtr.Zero, Marshal.ReadIntPtr(medium, IntPtr.Size));
            Assert.AreEqual(IntPtr.Zero, Marshal.ReadIntPtr(medium, 2 * IntPtr.Size));
        }
        finally
        {
            Marshal.FreeHGlobal(medium);
            Marshal.FreeHGlobal(format);
        }
    }

    /// <summary>GetData allocates independently. Rejected SetData never consumes either offered handle.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow(0)]
    [DataRow(1)]
    public void SetDataWhenOfferedOwnershipLeavesBothMediaWithCaller(int release)
    {
        WithNative(CreateData(), native =>
        {
            IntPtr descriptor = WindowsFileDropMedium.AllocateFormat(Preference);
            IntPtr first = Marshal.AllocHGlobal(3 * IntPtr.Size);
            IntPtr second = Marshal.AllocHGlobal(3 * IntPtr.Size);
            try
            {
                WindowsFileDropMedium.Clear(first);
                WindowsFileDropMedium.Clear(second);
                Assert.AreEqual(0, native.GetData(descriptor, first));
                Assert.AreEqual(0, native.GetData(descriptor, second));
                IntPtr original = Marshal.ReadIntPtr(first, IntPtr.Size);
                Assert.AreNotEqual(IntPtr.Zero, original);
                Assert.AreNotEqual(original, Marshal.ReadIntPtr(second, IntPtr.Size));
                Assert.AreEqual(Unsupported, native.SetData(descriptor, first, release));
                Assert.AreEqual(original, Marshal.ReadIntPtr(first, IntPtr.Size));
                WindowsFileDropMedium reader = new();
                Assert.IsNull(reader.CopyBytes(first, Preference, out ReadOnlyMemory<byte> bytes));
                Assert.AreEqual(2, BitConverter.ToInt32(bytes.Span));
                Assert.AreEqual(Unsupported, native.GetDataHere(descriptor, second));
                Assert.AreEqual(0, native.QueryGetData(descriptor));
            }
            finally
            {
                WindowsFileDropMedium.ReleaseStgMedium(second);
                WindowsFileDropMedium.ReleaseStgMedium(first);
                Marshal.FreeHGlobal(second);
                Marshal.FreeHGlobal(first);
                Marshal.FreeHGlobal(descriptor);
            }
        });
    }

    /// <summary>The source cannot subscribe to foreign code or turn callbacks into file effects.</summary>
    [TestMethod]
    public void DAdviseWhenRequestedRefusesAllConnections()
    {
        const int denied = unchecked((int)0x80040003);
        WithNative(CreateData(), native =>
        {
            Assert.AreEqual(denied, native.DAdvise(IntPtr.Zero, 0, IntPtr.Zero, out uint connection));
            Assert.AreEqual(0U, connection);
            Assert.AreEqual(denied, native.DUnadvise(1));
            Assert.AreEqual(denied, native.EnumDAdvise(out IntPtr connections));
            Assert.AreEqual(IntPtr.Zero, connections);
        });
    }

    /// <summary>Do not narrow an allowed medium mask when reporting an equivalent descriptor.</summary>
    [TestMethod]
    public void GetCanonicalFormatEtcWhenMediaOverlapPreservesRequestedMask()
    {
        WindowsClipboardData data = CreateData();
        IntPtr descriptor = WindowsFileDropMedium.AllocateFormat(Preference);
        IntPtr canonical = WindowsFileDropMedium.AllocateFormat(0);
        try
        {
            int mediumOffset = (2 * IntPtr.Size) + 8;
            Marshal.WriteInt32(descriptor, mediumOffset, 5);
            Assert.AreEqual(0, data.QueryGetData(descriptor));
            Assert.AreEqual(0x40130, data.GetCanonicalFormatEtc(descriptor, canonical));
            Assert.AreEqual(Preference, unchecked((ushort)Marshal.ReadInt16(canonical)));
            Assert.AreEqual(5, Marshal.ReadInt32(canonical, mediumOffset));
            Assert.AreEqual(IntPtr.Zero, Marshal.ReadIntPtr(canonical, IntPtr.Size));
            const int missing = unchecked((int)0x80004003);
            Assert.AreEqual(missing, data.GetCanonicalFormatEtc(IntPtr.Zero, canonical));
            Assert.AreEqual(missing, data.GetCanonicalFormatEtc(descriptor, IntPtr.Zero));
            Assert.AreEqual(missing, data.GetData(descriptor, IntPtr.Zero));
            Assert.AreEqual(missing, data.QueryGetData(IntPtr.Zero));
        }
        finally
        {
            Marshal.FreeHGlobal(canonical);
            Marshal.FreeHGlobal(descriptor);
        }
    }

    /// <summary>Allocation or lock failure returns no ownership and never exposes incomplete bytes.</summary>
    [TestMethod]
    public void WriteWhenMemoryIsUnavailableReturnsEmptyMedium()
    {
        const int failed = unchecked((int)0x8007000E);
        IntPtr medium = Marshal.AllocHGlobal(3 * IntPtr.Size);
        try
        {
            WindowsFileDropMedium.Clear(medium);
            WindowsFileDropMedium noStorage = new(static _ => throw new AssertFailedException(), static (_, _) => IntPtr.Zero);
            Assert.AreEqual(failed, noStorage.Write(medium, [1, 0, 0, 0]));
            Assert.AreEqual(IntPtr.Zero, Marshal.ReadIntPtr(medium, IntPtr.Size));
            WindowsFileDropMedium noAccess = new(static _ => IntPtr.Zero);
            Assert.AreEqual(failed, noAccess.Write(medium, [2, 0, 0, 0]));
            Assert.AreEqual(0, Marshal.ReadInt32(medium));
            Assert.AreEqual(IntPtr.Zero, Marshal.ReadIntPtr(medium, IntPtr.Size));
            Assert.AreEqual(IntPtr.Zero, Marshal.ReadIntPtr(medium, 2 * IntPtr.Size));
        }
        finally
        {
            Marshal.FreeHGlobal(medium);
        }
    }

    private static void WithNative(WindowsClipboardData data, Action<INativeWindowsFileOffer> verify)
    {
        StrategyBasedComWrappers producer = new();
        IntPtr unknown = producer.GetOrCreateComInterfaceForObject(data, CreateComInterfaceFlags.None);
        try
        {
            StrategyBasedComWrappers consumer = new();
            object native = consumer.GetOrCreateObjectForComInstance(unknown, CreateObjectFlags.UniqueInstance);
            try
            {
                verify((INativeWindowsFileOffer)native);
            }
            finally
            {
                ((ComObject)native).FinalRelease();
            }
        }
        finally
        {
            _ = Marshal.Release(unknown);
        }
    }

    private static WindowsClipboardData CreateData()
    {
        Assert.IsNull(WindowsClipboardData.Create([Parse(@"C:\one")], OperationKind.Move, Preference, out WindowsClipboardData? data));
        Assert.IsNotNull(data);
        return data;
    }

    private static FileSystemPath Parse(string path)
    {
        return Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path;
    }
}
