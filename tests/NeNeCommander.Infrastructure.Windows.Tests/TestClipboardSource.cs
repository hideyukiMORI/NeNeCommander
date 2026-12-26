using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Produces private COM wrappers. Never register a Windows format or inspect the system clipboard.</summary>
internal sealed class TestClipboardSource : IWindowsClipboardSource
{
    public bool IsIsolatedMoveTrial { get; init; } = true;
    internal OwnedFileDropOffer Data { get; set; } = new();
    internal Action? DuringMarker { get; init; }
    internal int Registrations { get; private set; }
    internal uint Marker { get; init; } = 0xC456;
    internal uint Preference { get; init; } = OwnedFileDropOffer.Preference;
    internal int Status { get; init; }
    internal Func<OwnedFileDropOffer, OwnedFileDropOffer?> Supply { get; init; } = static value => value;
    internal Action? DuringAcquire { get; init; }
    internal int Calls { get; private set; }
    internal Thread? Apartment { get; private set; }

    internal Func<uint> Sequence { get; init; } = static () => 1;

    public uint ReadSequence()
    {
        return Sequence();
    }

    internal Action? DuringRegistration { get; init; }
    internal Action<INativeWindowsFileOffer>? DuringPublication { get; init; }
    internal Action? DuringCheck { get; set; }
    internal int PublicationStatus { get; set; }
    internal int OwnerStatus { get; set; }
    internal int Publications { get; private set; }
    internal int Checks { get; private set; }
    internal INativeWindowsFileOffer? Published { get; private set; }
    internal INativeWindowsFileOffer? Checked { get; private set; }
    internal Thread? PublicationApartment { get; private set; }
    internal Thread? CheckApartment { get; private set; }

    public int Publish(INativeWindowsFileOffer data)
    {
        Publications++;
        Published = data;
        PublicationApartment = Thread.CurrentThread;
        DuringPublication?.Invoke(data);
        return PublicationStatus;
    }

    public int IsCurrent(INativeWindowsFileOffer data)
    {
        Checks++;
        Checked = data;
        CheckApartment = Thread.CurrentThread;
        DuringCheck?.Invoke();
        return OwnerStatus;
    }

    public uint RegisterLocalCut()
    {
        Registrations++;
        DuringMarker?.Invoke();
        return Marker;
    }

    public uint RegisterPreference()
    {
        DuringRegistration?.Invoke();
        return Preference;
    }

    public int Acquire(out INativeWindowsFileOffer? data)
    {
        Calls++;
        Apartment = Thread.CurrentThread;
        DuringAcquire?.Invoke();
        data = null;
        OwnedFileDropOffer? supplied = Supply(Data);
        if (Status != 0 || supplied is null)
        {
            return Status;
        }

        IntPtr pointer = Marshal.GetComInterfaceForObject<OwnedFileDropOffer, IOwnedFileDropOffer>(supplied);
        try
        {
            StrategyBasedComWrappers wrappers = new();
            data = (INativeWindowsFileOffer)wrappers.GetOrCreateObjectForComInstance(pointer, CreateObjectFlags.UniqueInstance);
            return 0;
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }

    internal static int ReferenceCount(OwnedFileDropOffer offer)
    {
        IntPtr identity = Marshal.GetIUnknownForObject(offer);
        return Marshal.Release(identity);
    }
}
