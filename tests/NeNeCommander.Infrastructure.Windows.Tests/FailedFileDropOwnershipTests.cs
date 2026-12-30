using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>A failed native call transfers no ownership even if output slots contain non-null values.</summary>
[STATestClass]
public sealed class FailedFileDropOwnershipTests
{
    /// <summary>Use a live test-owned pointer as stale output and verify its reference count after refusal.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    [DataRow("files")]
    [DataRow("formats")]
    public void ReadWhenFailedCallLeavesBorrowedReferenceDoesNotRelease(string stage)
    {
        OwnedFileDropOffer owner = new();
        IntPtr pointer = Marshal.GetComInterfaceForObject<OwnedFileDropOffer, IEnumFORMATETC>(owner);
        // Hold a second reference so an incorrect single Release is observable without invalidating the pointer.
        int baseline = Marshal.AddRef(pointer);
        try
        {
            FailedOffer offer = new(stage, pointer);
            IntPtr data = Marshal.GetComInterfaceForObject<FailedOffer, IFailedFileDropOffer>(offer);

            Assert.AreSame(FilePasteRequest.ClipboardOpenFailed, WindowsFileDropReaderTests.ReadNative(data, OwnedFileDropOffer.Preference, null, default));

            int after = Marshal.AddRef(pointer);
            _ = Marshal.Release(pointer);
            Assert.AreEqual(baseline + 1, after);
            Assert.AreEqual(stage, offer.FailedAt);
            Assert.AreEqual(0, owner.Steps);
        }
        finally
        {
            if (Marshal.Release(pointer) > 0)
            {
                _ = Marshal.Release(pointer);
            }
        }
    }

    // Exercise the raw out slots directly. A marshaler may clear them on failure.
    private sealed class FailedOffer : IFailedFileDropOffer
    {
        private readonly string _stage;
        private readonly IntPtr _borrowed;

        internal FailedOffer(string stage, IntPtr borrowed)
        {
            _stage = stage;
            _borrowed = borrowed;
        }

        internal string? FailedAt { get; private set; }

        public int GetData(IntPtr format, IntPtr medium)
        {
            if (_stage == "formats")
            {
                return new WindowsFileDropMedium().Write(medium, new byte[24]);
            }
            FailedAt = "files";
            Marshal.WriteInt32(medium, (int)TYMED.TYMED_HGLOBAL);
            Marshal.WriteIntPtr(medium, 2 * IntPtr.Size, _borrowed);
            return OwnedFileDropOffer.Busy;
        }

        public int QueryGetData(IntPtr format)
        {
            return OwnedFileDropOffer.Unavailable;
        }

        public int EnumFormatEtc(uint direction, IntPtr formats)
        {
            FailedAt = "formats";
            Marshal.WriteIntPtr(formats, _borrowed);
            return OwnedFileDropOffer.Busy;
        }

        public int GetDataHere(IntPtr format, IntPtr medium)
        {
            throw new AssertFailedException();
        }
        public int GetCanonicalFormatEtc(IntPtr format, IntPtr canonical)
        {
            throw new AssertFailedException();
        }
        public int SetData(IntPtr format, IntPtr medium, int release)
        {
            throw new AssertFailedException();
        }
    }
}
