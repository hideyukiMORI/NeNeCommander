using System;
using System.Buffers;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

// Only test-owned HGLOBALs. Never register a format or ask Windows for the current clipboard.
internal sealed class OwnedFileDropOffer : IOwnedFileDropOffer, IEnumFORMATETC
{
    internal const ushort Preference = 0xC123;
    internal const int Unavailable = unchecked((int)0x80040064);
    internal const int Busy = unchecked((int)0x800401D0);

    internal string ItemPath { get; init; } = @"C:\資料\写真.jpg";
    internal int FileStatus { get; init; }
    internal int QueryStatus { get; init; }
    internal int PreferenceStatus { get; init; }
    internal int EnumerationStatus { get; init; }
    internal int EndStatus { get; init; } = 1;
    internal uint EndCount { get; init; }
    internal ushort[] Formats { get; init; } = [15];
    internal int FileSize { get; init; }
    internal int PreferenceSize { get; init; } = 16;
    internal int Effect { get; init; } = 2;
    internal STGMEDIUM? Loan { get; init; }
    internal Func<IntPtr, IntPtr, int, int>? Receive { get; init; }
    internal Action? AfterFiles { get; init; }
    internal Action? AfterPreference { get; init; }
    internal Action? AfterQuery { get; init; }
    internal Action? AfterNext { get; init; }

    internal int FileReads { get; private set; }
    internal int Queries { get; private set; }
    internal int PreferenceReads { get; private set; }
    internal int Enumerations { get; private set; }
    internal int Steps { get; private set; }

    public int GetData(ref FORMATETC format, out STGMEDIUM medium)
    {
        medium = default;
        ushort id = ReadId(format);
        if (id == 15)
        {
            FileReads++;
            if (FileStatus != 0)
            {
                return FileStatus;
            }
            medium = WriteFiles();
            AfterFiles?.Invoke();
            return 0;
        }

        Assert.AreEqual(Preference, id);
        PreferenceReads++;
        if (PreferenceStatus < 0 || (PreferenceStatus != 0 && Loan is null))
        {
            return PreferenceStatus;
        }
        medium = Loan ?? Allocate(PreferenceSize);
        if (PreferenceSize >= sizeof(int))
        {
            Marshal.WriteInt32(medium.unionmember, Effect);
        }
        AfterPreference?.Invoke();
        return PreferenceStatus;
    }

    public int QueryGetData(ref FORMATETC format)
    {
        Assert.AreEqual(Preference, ReadId(format));
        Queries++;
        AfterQuery?.Invoke();
        return QueryStatus;
    }

    public int EnumFormatEtc(DATADIR direction, out IEnumFORMATETC? formats)
    {
        Assert.AreEqual(DATADIR.DATADIR_GET, direction);
        Enumerations++;
        formats = EnumerationStatus < 0 ? null : this;
        return EnumerationStatus;
    }

    public int Next(int count, FORMATETC[] formats, int[]? fetched)
    {
        Assert.AreEqual(1, count);
        Assert.IsNotNull(fetched);
        int index = Steps++;
        AfterNext?.Invoke();
        if (index == Formats.Length)
        {
            fetched[0] = (int)EndCount;
            return EndStatus;
        }
        formats[0].cfFormat = unchecked((short)Formats[index]);
        formats[0].ptd = Marshal.AllocCoTaskMem(12);
        fetched[0] = 1;
        return 0;
    }

    public void GetDataHere(ref FORMATETC format, ref STGMEDIUM medium)
    {
        throw new AssertFailedException();
    }

    public int GetCanonicalFormatEtc(ref FORMATETC formatIn, out FORMATETC formatOut)
    {
        throw new AssertFailedException();
    }

    public int SetData(IntPtr format, IntPtr medium, int release)
    {
        return Receive?.Invoke(format, medium, release) ?? throw new AssertFailedException();
    }

    public int Skip(int count)
    {
        throw new AssertFailedException();
    }

    public int Reset()
    {
        throw new AssertFailedException();
    }

    public void Clone(out IEnumFORMATETC copy)
    {
        throw new AssertFailedException();
    }

    private static ushort ReadId(FORMATETC format)
    {
        Assert.AreEqual(IntPtr.Zero, format.ptd);
        Assert.AreEqual(DVASPECT.DVASPECT_CONTENT, format.dwAspect);
        Assert.AreEqual(-1, format.lindex);
        Assert.AreEqual(TYMED.TYMED_HGLOBAL, format.tymed);
        return unchecked((ushort)format.cfFormat);
    }

    private STGMEDIUM WriteFiles()
    {
        ArrayBufferWriter<byte> data = new();
        FileSystemPath item = Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(ItemPath)).Path;
        Assert.IsNull(WindowsFileDrop.Encode([item], data));
        int size = FileSize == 0 ? data.WrittenCount : FileSize;
        STGMEDIUM medium = Allocate(size);
        if (size >= data.WrittenCount)
        {
            Marshal.Copy(data.WrittenSpan.ToArray(), 0, medium.unionmember, data.WrittenCount);
        }
        return medium;
    }

    private static STGMEDIUM Allocate(int size)
    {
        // Negative size returns TYMED_NULL. Zero returns a null HGLOBAL.
        return new STGMEDIUM
        {
            tymed = size < 0 ? TYMED.TYMED_NULL : TYMED.TYMED_HGLOBAL,
            unionmember = size <= 0 ? IntPtr.Zero : Marshal.AllocHGlobal(size)
        };
    }
}
