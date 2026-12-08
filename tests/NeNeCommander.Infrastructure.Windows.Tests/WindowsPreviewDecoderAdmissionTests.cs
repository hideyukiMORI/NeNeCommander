using System;
using System.Buffers.Binary;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves the real decoder refuses untrusted input before acquiring any native resource.</summary>
[TestClass]
public sealed class WindowsPreviewDecoderAdmissionTests
{
    /// <summary>Valid chunk framing cannot hide an oversized decoded scanline stream.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncWhenCompressedShapeIsInvalidRefusesBeforeNativeAsync()
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        byte[] input = PreviewPngSamples.Encode(fixture.Header, PreviewPngSamples.Compress([.. fixture.Raw, 0]));

        PreviewDecodeCompleted refused = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(ForbiddenNative()).DecodeAsync(input, PreviewTestPolicy.Create(), CancellationToken.None).ConfigureAwait(false));

        Assert.AreSame(ContentPreviewContent.ImageInvalid, refused.Content);
    }

    /// <summary>Even a valid image cannot acquire native storage beyond the request's encoded-byte cap.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncWhenInputExceedsCapRefusesBeforeNativeAsync()
    {
        byte[] input = PreviewPngSamples.Create(3, 2).Encoded;

        PreviewDecodeCompleted refused = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(ForbiddenNative()).DecodeAsync(input, PreviewTestPolicy.Create(input: input.Length - 1), CancellationToken.None).ConfigureAwait(false));

        Assert.AreSame(ContentPreviewContent.ImageInputLimit, refused.Content);
    }

    /// <summary>Header dimension and pixel limits reject before a native decoder sees the bytes.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(4097, 2, typeof(ContentPreviewImageDimensionLimit))]
    [DataRow(1024, 1024, typeof(ContentPreviewImagePixelLimit))]
    public async Task DecodeAsyncWhenExtentExceedsPolicyRefusesBeforeNativeAsync(int width, int height, Type expected)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        byte[] header = (byte[])fixture.Header.Clone();
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        byte[] input = PreviewPngSamples.Encode(header, fixture.Compressed);

        PreviewDecodeCompleted refused = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(ForbiddenNative()).DecodeAsync(input, PreviewTestPolicy.Create(), CancellationToken.None).ConfigureAwait(false));

        Assert.IsInstanceOfType(refused.Content, expected);
    }

    /// <summary>Cancellation of an otherwise valid input wins before native acquisition.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncWhenCancelledRefusesBeforeNativeAsync()
    {
        byte[] input = PreviewPngSamples.Create(3, 2).Encoded;
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();

        PreviewDecodeOutcome outcome = await new WindowsPreviewImageDecoder(ForbiddenNative()).DecodeAsync(input, PreviewTestPolicy.Create(), cancellation.Token).ConfigureAwait(false);

        _ = Assert.IsInstanceOfType<PreviewDecodeCancelled>(outcome);
    }

    private static WindowsPreviewNativeApi ForbiddenNative()
    {
        return new WindowsPreviewNativeApi(
            _ => throw new InvalidOperationException("Native stream acquisition is forbidden."),
            () => throw new InvalidOperationException("Native decoder acquisition is forbidden."),
            _ => throw new InvalidOperationException("No native resource may require retirement."), WindowsPreviewNativeResult.Observe);
    }
}
