using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>A private COM source with synthetic advisory formats. Never publish to Windows.</summary>
internal sealed class IsolatedPasteSource : IIsolatedPasteSource
{
    internal const int Performed = 0xC200;
    internal const int Succeeded = 0xC201;

    internal IsolatedPasteSource(OwnedFileDropOffer data)
    {
        Inner.Data = data;
    }

    internal TestClipboardSource Inner { get; } = new();
    public bool IsIsolatedMoveTrial => true;
    public uint PerformedFormat { get; init; } = Performed;
    public uint SucceededFormat { get; init; } = Succeeded;

    public uint ReadSequence()
    {
        return Inner.ReadSequence();
    }

    public uint RegisterPreference()
    {
        return Inner.RegisterPreference();
    }

    public int Acquire(out INativeWindowsFileOffer? data)
    {
        return Inner.Acquire(out data);
    }

    public int Publish(INativeWindowsFileOffer data)
    {
        throw new AssertFailedException();
    }

    public int IsCurrent(INativeWindowsFileOffer data)
    {
        throw new AssertFailedException();
    }
}
