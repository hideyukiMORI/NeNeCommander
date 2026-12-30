using System;
using System.Runtime.InteropServices;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Ask Windows for the two delayed Copy formats on the publishing STA, after drain and before OLE shutdown.</summary>
internal sealed class WindowsClipboardCopyRendering
{
    private readonly IWindowsClipboardRenderSource _source;
    private readonly IntPtr _owner;
    private readonly uint _sequence;
    private readonly uint _preference;

    internal WindowsClipboardCopyRendering(IWindowsClipboardRenderSource source, uint sequence, uint preference)
    {
        _source = source;
        _sequence = sequence;
        _preference = preference;
        _owner = source.ReadLocalOwner();
    }

    // Confirm ownership again inside the lock. The earlier OLE check alone cannot protect another writer.
    internal bool TryRender(uint closingSequence)
    {
        if (_owner == IntPtr.Zero || closingSequence != _sequence)
        {
            return false;
        }
        try
        {
            return TryRenderOnce();
        }
        catch (COMException)
        {
            return false;
        }
    }

    private bool TryRenderOnce()
    {
        if (!_source.TryOpen())
        {
            return false;
        }
        bool requested;
        bool closed;
        try
        {
            // Delayed rendering itself can advance the sequence. Require the exact window throughout.
            requested = _source.ReadSequence() == _sequence
                && _source.ReadLocalOwner() == _owner
                && _source.TryRequest(WindowsFileDropMedium.FileList)
                && _source.ReadLocalOwner() == _owner
                && _source.TryRequest(_preference)
                && _source.ReadLocalOwner() == _owner;
        }
        finally
        {
            closed = _source.TryClose();
        }
        return requested && closed;
    }
}
