using System;
using System.Collections.Generic;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

internal sealed class WindowsPreviewNativeProbe
{
    private readonly List<object> _released = [];
    internal WindowsPreviewNativeApi Api => new(OpenStream, OpenDecoder, Release, WindowsPreviewNativeResult.Observe);
    internal INativePreviewStream? Stream { get; private set; }
    internal INativePreviewDecoder? Decoder { get; private set; }
    internal object? Frame { get; private set; }
    internal Action? AfterStream { get; init; }
    internal Action? AfterDecoder { get; init; }
    internal Action<object>? AfterRelease { get; init; }
    internal IReadOnlyList<object> Released => _released;

    private INativePreviewStream? OpenStream(byte[] bytes)
    {
        Stream = WindowsPreviewNativeApi.Native.OpenStream(bytes);
        AfterStream?.Invoke();
        return Stream;
    }

    private WindowsPreviewDecoderAcquisition OpenDecoder()
    {
        WindowsPreviewDecoderAcquisition acquired = WindowsPreviewNativeApi.Native.OpenDecoder();
        Decoder = acquired.Decoder;
        AfterDecoder?.Invoke();
        return acquired;
    }

    private void Release(object resource)
    {
        if (resource is INativePreviewFrame)
        {
            Frame = resource;
        }
        WindowsPreviewNativeApi.Native.Release(resource);
        _released.Add(resource);
        AfterRelease?.Invoke(resource);
    }
}
