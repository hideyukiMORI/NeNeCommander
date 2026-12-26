using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves admitted BGR/BGRA output expands to exact RGBA pixels without losing overlapping packed bytes.</summary>
[TestClass]
public sealed class PreviewNativePixelConversionTests
{
    /// <summary>Both blue-first native formats preserve every independent expected color and alpha value.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(3)]
    [DataRow(4)]
    public void CompleteWhenNativePixelsAreBlueFirstReturnsExactRgba(int channels)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2, channels: channels);
        WindowsPreviewImageRequest request = Request(fixture);
        Guid format = channels == 3 ? new Guid("6fddc324-4e03-4bfe-b185-3d77768dc90c") : new Guid("6fddc324-4e03-4bfe-b185-3d77768dc90f");
        PreviewNativePixelOrder order = PreviewNativePixelOrder.Observe(format, request.Shape);
        byte[] nativePixels = BlueFirst(fixture.Pixels, channels);

        PreviewDecodeCompleted outcome = Assert.IsInstanceOfType<PreviewDecodeCompleted>(PreviewNativePixels.Complete(nativePixels, request, order, CancellationToken.None));
        using PreviewImageLease lease = Assert.IsInstanceOfType<ContentPreviewImage>(outcome.Content).Lease;
        byte[] copied = new byte[lease.ByteLength];
        lease.CopyTo(copied);

        Assert.AreSame(PreviewNativePixelOrder.BlueFirst, order);
        CollectionAssert.AreEqual(fixture.Pixels, copied);
        Assert.AreEqual(3, lease.Extent.Width);
        Assert.AreEqual(2, lease.Extent.Height);
    }

    /// <summary>Cancellation after native copying cannot create a publishable image lease.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void CompleteWhenCancelledReturnsNoImage()
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();

        _ = Assert.IsInstanceOfType<PreviewDecodeCancelled>(PreviewNativePixels.Complete(BlueFirst(fixture.Pixels, 4), Request(fixture), PreviewNativePixelOrder.BlueFirst, cancellation.Token));
    }

    /// <summary>Red-first native formats preserve packed RGB and exact RGBA without swapping channels.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(3)]
    [DataRow(4)]
    public void CompleteWhenNativePixelsAreRedFirstReturnsExactRgba(int channels)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2, channels: channels);
        WindowsPreviewImageRequest request = Request(fixture);
        Guid format = channels == 3 ? new Guid("6fddc324-4e03-4bfe-b185-3d77768dc90d") : new Guid("f5c7ad2d-6a8d-43dd-a7a8-a29935261ae9");
        PreviewNativePixelOrder order = PreviewNativePixelOrder.Observe(format, request.Shape);
        byte[] nativePixels = new byte[fixture.Pixels.Length];
        for (int pixel = 0; pixel < fixture.Pixels.Length / 4; pixel++)
        {
            fixture.Pixels.AsSpan(pixel * 4, channels).CopyTo(nativePixels.AsSpan(pixel * channels, channels));
        }

        PreviewDecodeCompleted outcome = Assert.IsInstanceOfType<PreviewDecodeCompleted>(PreviewNativePixels.Complete(nativePixels, request, order, CancellationToken.None));
        using PreviewImageLease lease = Assert.IsInstanceOfType<ContentPreviewImage>(outcome.Content).Lease;
        byte[] copied = new byte[lease.ByteLength];
        lease.CopyTo(copied);

        Assert.AreSame(PreviewNativePixelOrder.RedFirst, order);
        CollectionAssert.AreEqual(fixture.Pixels, copied);
        Assert.AreEqual(3, lease.Extent.Width);
        Assert.AreEqual(2, lease.Extent.Height);
    }

    private static WindowsPreviewImageRequest Request(PreviewPngFixture fixture)
    {
        ContentPreviewPolicy policy = PreviewTestPolicy.Create();
        PreviewPngShape shape = Assert.IsInstanceOfType<PreviewPngAccepted<PreviewPngShape>>(PreviewPngValidator.Inspect(fixture.Encoded, policy, CancellationToken.None)).Value;
        return WindowsPreviewImageRequest.Create(shape, policy);
    }

    private static byte[] BlueFirst(byte[] expectedRgba, int channels)
    {
        byte[] native = new byte[expectedRgba.Length];
        for (int pixel = 0; pixel < expectedRgba.Length / 4; pixel++)
        {
            native[pixel * channels] = expectedRgba[(pixel * 4) + 2];
            native[(pixel * channels) + 1] = expectedRgba[(pixel * 4) + 1];
            native[(pixel * channels) + 2] = expectedRgba[pixel * 4];
            if (channels == 4)
            {
                native[(pixel * channels) + 3] = expectedRgba[(pixel * 4) + 3];
            }
        }
        return native;
    }
}
