using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

internal sealed class PreviewNativeCallProbe
{
    private readonly Func<WindowsPreviewNativeCall, int, WindowsPreviewNativeStatus> _observe;
    private readonly List<WindowsPreviewNativeCall> _calls = [];
    private readonly List<object> _released = [];
    internal IReadOnlyList<WindowsPreviewNativeCall> Calls => _calls;
    internal IReadOnlyList<object> Released => _released;
    internal INativePreviewStream? Stream { get; private set; }
    internal INativePreviewDecoder? Decoder { get; private set; }
    internal object? Frame { get; private set; }
    internal WindowsPreviewNativeApi Api => new(OpenStream, OpenDecoder, Release, Observe);

    internal PreviewNativeCallProbe(Func<WindowsPreviewNativeCall, int, WindowsPreviewNativeStatus> observe)
    {
        _observe = observe;
    }

    private INativePreviewStream? OpenStream(byte[] bytes)
    {
        Stream = WindowsPreviewNativeApi.Native.OpenStream(bytes);
        return Stream;
    }

    private WindowsPreviewDecoderAcquisition OpenDecoder()
    {
        WindowsPreviewDecoderAcquisition acquired = WindowsPreviewNativeApi.Native.OpenDecoder();
        Decoder = acquired.Decoder;
        return acquired;
    }

    private WindowsPreviewNativeStatus Observe(WindowsPreviewNativeCall call, int result)
    {
        Assert.AreEqual(0, result, "The underlying native call must succeed before applying the controlled observation.");
        _calls.Add(call);
        return _observe(call, result);
    }

    private void Release(object resource)
    {
        if (resource is INativePreviewFrame)
        {
            Frame = resource;
        }
        WindowsPreviewNativeApi.Native.Release(resource);
        _released.Add(resource);
    }
}
