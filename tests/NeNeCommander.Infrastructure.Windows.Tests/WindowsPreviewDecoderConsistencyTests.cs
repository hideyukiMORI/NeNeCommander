using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Uses actual Windows decoding to prove native output must match the previously admitted PNG shape.</summary>
[TestClass]
public sealed class WindowsPreviewDecoderConsistencyTests
{
    /// <summary>A native stream reporting a different width or height cannot publish pixels for the admitted shape.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(4, 2)]
    [DataRow(3, 3)]
    public async Task DecodeAsyncWhenNativeExtentDiffersRefusesImageAsync(int width, int height)
    {
        await AssertNativeRefusalAsync(PreviewPngSamples.Create(width, height).Encoded, ContentPreviewContent.ImageMismatch, 3).ConfigureAwait(false);
    }

    /// <summary>A real grayscale decoder format is not an admitted RGB/RGBA response even when dimensions match.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncWhenNativePixelFormatDiffersRefusesImageAsync()
    {
        byte[] header = (byte[])PreviewPngSamples.Create(3, 2).Header.Clone();
        header[9] = 0;
        byte[] grayscale = PreviewPngSamples.Encode(header, PreviewPngSamples.Compress([0, 17, 34, 51, 0, 68, 85, 102]));

        await AssertNativeRefusalAsync(grayscale, ContentPreviewContent.ImageMismatch, 3).ConfigureAwait(false);
    }

    /// <summary>A native stream that cannot initialize returns the qualified decoder refusal and retires both acquired wrappers.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncWhenNativeStreamIsInvalidRefusesAndRetiresAsync()
    {
        await AssertNativeRefusalAsync([137, 80, 78, 71, 13, 10, 26, 10], ContentPreviewContent.ImageDecoderRefused, 2).ConfigureAwait(false);
    }

    private static async Task AssertNativeRefusalAsync(byte[] nativeBytes, ContentPreviewContent expected, int resources)
    {
        INativePreviewStream? stream = null;
        INativePreviewDecoder? decoder = null;
        List<object> released = [];
        WindowsPreviewNativeApi native = new(_ =>
        {
            stream = WindowsPreviewNativeApi.Native.OpenStream(nativeBytes);
            return stream;
        }, () =>
        {
            WindowsPreviewDecoderAcquisition acquired = WindowsPreviewNativeApi.Native.OpenDecoder();
            decoder = acquired.Decoder;
            return acquired;
        }, resource =>
        {
            WindowsPreviewNativeApi.Native.Release(resource);
            released.Add(resource);
        }, WindowsPreviewNativeResult.Observe);

        PreviewDecodeCompleted outcome = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(native).DecodeAsync(PreviewPngSamples.Create(3, 2).Encoded, PreviewTestPolicy.Create(), CancellationToken.None).ConfigureAwait(false));

        Assert.AreSame(expected, outcome.Content);
        Assert.HasCount(resources, released);
        Assert.IsNotNull(stream);
        Assert.IsNotNull(decoder);
        Assert.AreSame(decoder, released[^2]);
        Assert.AreSame(stream, released[^1]);
        if (resources == 3)
        {
            Assert.AreNotSame(decoder, released[0]);
            Assert.AreNotSame(stream, released[0]);
        }
    }
}
