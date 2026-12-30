using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Checks the OLE import boundary using real local media and a controlled provider.</summary>
[STATestClass]
public sealed class WindowsFileDropReaderTests
{
    /// <summary>Release the two media before consuming the frozen request. Ignore DWORD allocation padding.</summary>
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(5)]
    public void ReadWhenPreferenceIsReadableFreezesOneTransfer(int effect)
    {
        OwnedFileDropOffer source = new() { Effect = effect };
        FileOperationRequestAccepted result = Assert.IsInstanceOfType<FileOperationRequestAccepted>(Read(source));
        Assert.AreEqual(@"C:\資料\写真.jpg", result.Request.Sources.Single().CanonicalText);
        Assert.AreEqual(effect == 2 ? typeof(MoveRequest) : typeof(CopyRequest), result.Request.GetType());
        Assert.AreEqual(1, source.FileReads);
        Assert.AreEqual(1, source.Queries);
        Assert.AreEqual(1, source.PreferenceReads);
        Assert.AreEqual(0, source.Enumerations);
    }

    /// <summary>Release the provider's IUnknown once whether its loan is consumed or rejected.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    [DataRow(16, 0)]
    [DataRow(128, 0)]
    [DataRow(16, 1)]
    public void ReadWhenProviderOwnsMediumReturnsReferenceToProvider(int size, int status)
    {
        object owner = new();
        IntPtr identity = Marshal.GetIUnknownForObject(owner);
        IntPtr memory = Marshal.AllocHGlobal(size);
        try
        {
            STGMEDIUM loan = new() { tymed = TYMED.TYMED_HGLOBAL, unionmember = memory, pUnkForRelease = owner };
            OwnedFileDropOffer source = new() { Loan = loan, PreferenceStatus = status };
            int baseline = Marshal.AddRef(identity);
            _ = Marshal.Release(identity);
            FileOperationRequestCreation result = Read(source);
            int after = Marshal.AddRef(identity);
            _ = Marshal.Release(identity);
            Assert.AreEqual(baseline, after);
            Assert.AreEqual(1, source.PreferenceReads);
            Assert.AreEqual(size == 16 && status == 0, result is FileOperationRequestAccepted);
            Assert.AreEqual(2, Marshal.ReadInt32(memory));
        }
        finally
        {
            Marshal.FreeHGlobal(memory);
            _ = Marshal.Release(identity);
        }
    }

    /// <summary>An unexpected success code cannot authorize enumeration or retain a returned interface.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    [DataRow(1)]
    [DataRow(0x00040000)]
    public void ReadWhenEnumerationReportsOtherSuccessReleasesWithoutReading(int status)
    {
        OwnedFileDropOffer source = new() { QueryStatus = OwnedFileDropOffer.Unavailable, EnumerationStatus = status };
        IntPtr identity = Marshal.GetIUnknownForObject(source);
        try
        {
            int baseline = Marshal.AddRef(identity);
            _ = Marshal.Release(identity);

            Assert.AreSame(FilePasteRequest.InvalidOffer, Read(source));

            int after = Marshal.AddRef(identity);
            _ = Marshal.Release(identity);
            Assert.AreEqual(baseline, after);
            Assert.AreEqual(1, source.Enumerations);
            Assert.AreEqual(0, source.Steps);
        }
        finally
        {
            _ = Marshal.Release(identity);
        }
    }

    /// <summary>A failed second GetData is never absence, including Surface's clipboard contention.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    [DataRow(OwnedFileDropOffer.Busy)]
    [DataRow(OwnedFileDropOffer.Unavailable)]
    [DataRow(1)]
    public void ReadWhenAdvertisedPreferenceFailsRejectsWithoutRetry(int status)
    {
        OwnedFileDropOffer source = new() { PreferenceStatus = status };
        Assert.AreSame(status == OwnedFileDropOffer.Busy ? FilePasteRequest.ClipboardOpenFailed : FilePasteRequest.InvalidOffer,
            Read(source));
        Assert.AreEqual(1, source.FileReads);
        Assert.AreEqual(1, source.Queries);
        Assert.AreEqual(1, source.PreferenceReads);
        Assert.AreEqual(0, source.Enumerations);
    }

    /// <summary>No preference query or subsequent read after a refused file list.</summary>
    [TestMethod]
    [DataRow(OwnedFileDropOffer.Busy, 0)]
    [DataRow(0, -1)]
    [DataRow(0, WindowsFileDrop.MaximumBytes + 1)]
    public void ReadWhenFileMediumIsUnavailableStopsBeforePreference(int status, int size)
    {
        OwnedFileDropOffer source = new() { FileStatus = status, FileSize = size };
        Assert.AreSame(status == OwnedFileDropOffer.Busy ? FilePasteRequest.ClipboardOpenFailed : FilePasteRequest.InvalidOffer,
            Read(source));
        Assert.AreEqual(1, source.FileReads);
        Assert.AreEqual(0, source.Queries);
        Assert.AreEqual(0, source.PreferenceReads);
    }

    /// <summary>Neither a failed query nor an unusable medium can select the Copy default.</summary>
    [TestMethod]
    [DataRow(OwnedFileDropOffer.Busy, 16, 2)]
    [DataRow(1, 16, 2)]
    [DataRow(0, -1, 2)]
    [DataRow(0, 0, 2)]
    [DataRow(0, 65, 2)]
    [DataRow(0, 16, 3)]
    public void ReadWhenPreferenceIsUncertainRefusesOffer(int query, int size, int effect)
    {
        OwnedFileDropOffer source = new() { QueryStatus = query, PreferenceSize = size, Effect = effect };
        Assert.AreSame(query == OwnedFileDropOffer.Busy ? FilePasteRequest.ClipboardOpenFailed : FilePasteRequest.InvalidOffer,
            Read(source));
        Assert.AreEqual(query == 0 ? 1 : 0, source.PreferenceReads);
        Assert.AreEqual(0, source.Enumerations);
    }

    /// <summary>Only consistent absence allows Copy, including a list exactly at the bound.</summary>
    [TestMethod]
    [DataRow(1)]
    [DataRow(256)]
    public void ReadWhenPreferenceIsAbsentDefaultsToCopy(int count)
    {
        ushort[] ids = [.. Enumerable.Range(15, count).Select(value => (ushort)value)];
        OwnedFileDropOffer source = new() { QueryStatus = OwnedFileDropOffer.Unavailable, Formats = ids };
        FileOperationRequestAccepted result = Assert.IsInstanceOfType<FileOperationRequestAccepted>(Read(source));
        _ = Assert.IsInstanceOfType<CopyRequest>(result.Request);
        Assert.AreEqual(0, source.PreferenceReads);
        Assert.AreEqual(1, source.Enumerations);
        Assert.AreEqual(count + 1, source.Steps);
    }

    /// <summary>A missing file format, conflicting preference or incomplete listing is not proof of absence.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void ReadWhenEnumerationIsInconsistentRejectsOffer()
    {
        const int absent = OwnedFileDropOffer.Unavailable;
        Assert.AreSame(FilePasteRequest.ClipboardOpenFailed, Read(new() { QueryStatus = absent, EnumerationStatus = OwnedFileDropOffer.Busy }));
        Assert.AreSame(FilePasteRequest.InvalidOffer, Read(new() { QueryStatus = absent, Formats = [13] }));
        Assert.AreSame(FilePasteRequest.InvalidOffer, Read(new() { QueryStatus = absent, Formats = [15, 0] }));
        Assert.AreSame(FilePasteRequest.InvalidOffer, Read(new() { QueryStatus = absent, Formats = [15, OwnedFileDropOffer.Preference] }));
        Assert.AreSame(FilePasteRequest.ClipboardOpenFailed, Read(new() { QueryStatus = absent, EndStatus = OwnedFileDropOffer.Busy }));
        Assert.AreSame(FilePasteRequest.InvalidOffer, Read(new() { QueryStatus = absent, EndStatus = 0 }));
        Assert.AreSame(FilePasteRequest.InvalidOffer, Read(new() { QueryStatus = absent, EndCount = 1 }));
        OwnedFileDropOffer excess = new() { QueryStatus = absent, Formats = [.. Enumerable.Repeat((ushort)15, 300)] };
        Assert.AreSame(FilePasteRequest.InvalidOffer, Read(excess));
        Assert.AreEqual(257, excess.Steps);
    }

    /// <summary>A cancellation observed between native calls stops further provider work.</summary>
    [TestMethod]
    public void ReadWhenCancelledBetweenCallsStopsAcquisition()
    {
        using CancellationTokenSource query = new();
        OwnedFileDropOffer present = new() { AfterQuery = query.Cancel };
        _ = Assert.ThrowsExactly<OperationCanceledException>(() => Read(present, cancellationToken: query.Token));
        Assert.AreEqual(0, present.PreferenceReads);
        using CancellationTokenSource enumeration = new();
        OwnedFileDropOffer absent = new() { QueryStatus = OwnedFileDropOffer.Unavailable, AfterNext = enumeration.Cancel };
        _ = Assert.ThrowsExactly<OperationCanceledException>(() => Read(absent, cancellationToken: enumeration.Token));
        Assert.AreEqual(1, absent.Steps);
    }

    /// <summary>Neither successful GetData can override cancellation during that call.</summary>
    [TestMethod]
    public void ReadWhenCancelledDuringGetDataStopsBeforeNextPhase()
    {
        using CancellationTokenSource files = new();
        OwnedFileDropOffer first = new() { AfterFiles = files.Cancel };
        _ = Assert.ThrowsExactly<OperationCanceledException>(() => Read(first, cancellationToken: files.Token));
        Assert.AreEqual(0, first.Queries);
        using CancellationTokenSource preference = new();
        OwnedFileDropOffer last = new() { AfterPreference = preference.Cancel };
        _ = Assert.ThrowsExactly<OperationCanceledException>(() => Read(last, cancellationToken: preference.Token));
        Assert.AreEqual(1, last.PreferenceReads);
    }

    /// <summary>Fail a lock on a real, in-bounds allocation without invalidating its handle.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void ReadWhenLockFailsRefusesBeforeQuery()
    {
        int attempts = 0;
        WindowsFileDropMedium medium = new(handle =>
        {
            Assert.AreNotEqual(IntPtr.Zero, handle);
            attempts++;
            return IntPtr.Zero;
        });
        OwnedFileDropOffer source = new();
        Assert.AreSame(FilePasteRequest.InvalidOffer, Read(source, medium: medium));
        Assert.AreEqual(1, attempts);
        Assert.AreEqual(0, source.Queries);
    }

    /// <summary>Registration failure cannot look like a missing preference.</summary>
    [TestMethod]
    public void ReadWhenFormatIsUnregisteredRejectsBeforeProvider()
    {
        OwnedFileDropOffer source = new();
        Assert.AreSame(FilePasteRequest.InvalidOffer, Read(source, preferenceFormat: 0));
        Assert.AreEqual(0, source.FileReads);
    }

    private static FileOperationRequestCreation Read(OwnedFileDropOffer source, ushort preferenceFormat = OwnedFileDropOffer.Preference,
        WindowsFileDropMedium? medium = null, CancellationToken cancellationToken = default)
    {
        // Exercise the generated consumer against a COM producer using the framework's typed structures.
        IntPtr pointer = Marshal.GetComInterfaceForObject<OwnedFileDropOffer, IOwnedFileDropOffer>(source);
        return ReadNative(pointer, preferenceFormat, medium, cancellationToken);
    }

    internal static FileOperationRequestCreation ReadNative(IntPtr pointer, ushort preferenceFormat,
        WindowsFileDropMedium? medium, CancellationToken cancellationToken)
    {
        try
        {
            StrategyBasedComWrappers wrappers = new();
            object native = wrappers.GetOrCreateObjectForComInstance(pointer, CreateObjectFlags.UniqueInstance);
            try
            {
                WindowsFileDropReader reader = new(medium ?? new WindowsFileDropMedium());
                return reader.Read((INativeWindowsFileOffer)native, preferenceFormat, Destination(), cancellationToken);
            }
            finally
            {
                ((ComObject)native).FinalRelease();
            }
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }

    private static FileSystemPath Destination()
    {
        return Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"D:\target")).Path;
    }
}
