using System;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.Preview;
// One native acquisition/result/retirement boundary. Tests may substitute the same ABI calls, never a second decoder.
internal sealed class WindowsPreviewNativeApi
{
    private readonly Func<byte[], INativePreviewStream?> _stream;
    private readonly Func<WindowsPreviewDecoderAcquisition> _decoder;
    private readonly Action<object> _release;
    private readonly Func<WindowsPreviewNativeCall, int, WindowsPreviewNativeStatus> _result;
    internal WindowsPreviewNativeApi(Func<byte[], INativePreviewStream?> stream, Func<WindowsPreviewDecoderAcquisition> decoder, Action<object> release, Func<WindowsPreviewNativeCall, int, WindowsPreviewNativeStatus> result)
    {
        _stream = stream;
        _decoder = decoder;
        _release = release;
        _result = result;
    }

    internal static WindowsPreviewNativeApi Native { get; } = new(CreateStream, CreateDecoder, ReleaseNative, WindowsPreviewNativeResult.Observe);

    internal INativePreviewStream? OpenStream(byte[] bytes)
    {
        return _stream(bytes);
    }

    internal WindowsPreviewDecoderAcquisition OpenDecoder()
    {
        return _decoder();
    }

    internal WindowsPreviewNativeStatus Observe(WindowsPreviewNativeCall call, int hresult)
    {
        return _result(call, hresult);
    }

    internal void Release(object value)
    {
        _release(value);
    }

    private static INativePreviewStream? CreateStream(byte[] bytes)
    {
        return WindowsPreviewNativeMethods.SHCreateMemStream(bytes, (uint)bytes.Length);
    }

    private static WindowsPreviewDecoderAcquisition CreateDecoder()
    {
        Guid clsid = new("e018945b-aa86-4008-9bd4-6777a1e40c11"), iid = typeof(INativePreviewDecoder).GUID;
        int hresult = WindowsPreviewNativeMethods.CoCreateInstance(in clsid, IntPtr.Zero, 1, in iid, out INativePreviewDecoder? decoder);
        return WindowsPreviewDecoderAcquisition.Create(hresult, decoder);
    }

    private static void ReleaseNative(object value)
    {
        if (value is not ComObject wrapper)
        {
            throw new InvalidOperationException("A unique generated COM wrapper is required.");
        }

        wrapper.FinalRelease();
    }
}
