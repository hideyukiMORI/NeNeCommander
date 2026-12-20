using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Produces private COM wrappers. Never register a Windows format or inspect the system clipboard.</summary>
internal sealed class TestClipboardSource : IWindowsClipboardSource
{
    internal OwnedFileDropOffer Data { get; set; } = new();
    internal uint Preference { get; init; } = OwnedFileDropOffer.Preference;
    internal int Status { get; init; }
    internal Func<OwnedFileDropOffer, OwnedFileDropOffer?> Supply { get; init; } = static value => value;
    internal Action? DuringAcquire { get; init; }
    internal int Calls { get; private set; }
    internal Thread? Apartment { get; private set; }

    public uint RegisterPreference()
    {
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
