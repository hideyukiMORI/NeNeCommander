using System;
using System.Buffers.Binary;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves encoded PNG framing and read termination are admitted before native allocation.</summary>
[TestClass]
public sealed class PreviewPngContainerTests
{
    /// <summary>A truncated first chunk never reaches a native decoder, including an incomplete CRC.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(7)]
    [DataRow(11)]
    [DataRow(12)]
    [DataRow(24)]
    public async Task DecodeAsyncWhenFirstChunkIsTruncatedRefusesBeforeNativeAsync(int chunkBytes)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        byte[] header = PreviewPngSamples.Chunk("IHDR", fixture.Header);
        byte[] bytes = PreviewPngSamples.Join(header[..chunkBytes]);

        PreviewDecodeCompleted refused = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(ForbiddenNative()).DecodeAsync(bytes, PreviewTestPolicy.Create(), CancellationToken.None));

        Assert.AreSame(ContentPreviewContent.ImageInvalid, refused.Content);
    }

    /// <summary>Unsigned lengths cannot overflow or claim bytes beyond the actual captured chunk.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(14L)]
    [DataRow(2147483648L)]
    [DataRow(4294967295L)]
    public async Task DecodeAsyncWhenChunkLengthExceedsPayloadRefusesBeforeNativeAsync(long declaredLength)
    {
        byte[] header = PreviewPngSamples.Chunk("IHDR", PreviewPngSamples.Create(3, 2).Header);
        BinaryPrimitives.WriteUInt32BigEndian(header, checked((uint)declaredLength));
        byte[] bytes = PreviewPngSamples.Join(header);

        PreviewDecodeCompleted refused = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(ForbiddenNative()).DecodeAsync(bytes, PreviewTestPolicy.Create(), CancellationToken.None));

        Assert.AreSame(ContentPreviewContent.ImageInvalid, refused.Content);
    }

    /// <summary>The exact default chunk cap still admits one complete validated image.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void InspectWhenChunkCountEqualsCapAcceptsWholeImage()
    {
        byte[] bytes = ChunkedImage(512);

        PreviewPngAccepted<PreviewPngShape> accepted = Assert.IsInstanceOfType<PreviewPngAccepted<PreviewPngShape>>(PreviewPngValidator.Inspect(bytes, PreviewTestPolicy.Create(), CancellationToken.None));

        Assert.AreEqual(3u, accepted.Value.Width);
        Assert.AreEqual(2u, accepted.Value.Height);
    }

    /// <summary>One extra otherwise valid chunk refuses the whole image before native acquisition.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncWhenChunkCountExceedsCapRefusesBeforeNativeAsync()
    {
        byte[] bytes = ChunkedImage(513);

        PreviewDecodeCompleted refused = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(ForbiddenNative()).DecodeAsync(bytes, PreviewTestPolicy.Create(), CancellationToken.None));

        Assert.AreSame(ContentPreviewContent.ImageChunkLimit, refused.Content);
    }

    /// <summary>Image data and end markers cannot precede the mandatory header even with valid framing.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("IDAT")]
    [DataRow("IEND")]
    public async Task DecodeAsyncWhenHeaderIsNotFirstRefusesBeforeNativeAsync(string firstChunk)
    {
        byte[] bytes = PreviewPngSamples.Join(PreviewPngSamples.Chunk(firstChunk, []));

        PreviewDecodeCompleted refused = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(ForbiddenNative()).DecodeAsync(bytes, PreviewTestPolicy.Create(), CancellationToken.None));

        Assert.AreSame(ContentPreviewContent.ImageInvalid, refused.Content);
    }

    /// <summary>Every nonempty PNG signature prefix has an explicit incomplete outcome before native acquisition.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    [DataRow(6)]
    [DataRow(7)]
    public async Task DecodeAsyncWhenPngSignatureIsIncompleteRefusesBeforeNativeAsync(int length)
    {
        byte[] signature = [137, 80, 78, 71, 13, 10, 26, 10];
        byte[] bytes = signature[..length];
        PreviewContentDecoder decoder = new(ForbiddenNative());

        PreviewDecodeCompleted refused = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await decoder.DecodeAsync(bytes, ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(), CancellationToken.None));

        Assert.AreSame(ContentPreviewContent.IncompleteSignature, refused.Content);
    }

    /// <summary>A read cap refuses even a complete-looking PNG because unread bytes remain outside its captured input.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncWhenPngReadEndsAtCapRefusesBeforeNativeAsync()
    {
        byte[] bytes = PreviewPngSamples.Create(3, 2).Encoded;
        PreviewContentDecoder decoder = new(ForbiddenNative());

        PreviewDecodeCompleted refused = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await decoder.DecodeAsync(bytes, ContentPreviewReadEnd.ByteCap, PreviewTestPolicy.Create(), CancellationToken.None));

        Assert.AreSame(ContentPreviewContent.ImageInputLimit, refused.Content);
    }

    /// <summary>A cancelled content request cannot acquire native resources or expose an input result.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncWhenContentRequestIsCancelledReturnsOnlyCancelledAsync()
    {
        byte[] bytes = PreviewPngSamples.Create(3, 2).Encoded;
        PreviewContentDecoder decoder = new(ForbiddenNative());
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();

        PreviewDecodeOutcome outcome = await decoder.DecodeAsync(bytes, ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(), cancellation.Token);

        _ = Assert.IsInstanceOfType<PreviewDecodeCancelled>(outcome);
    }

    private static byte[] ChunkedImage(int chunkCount)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        byte[] empty = PreviewPngSamples.Chunk("IDAT", []);
        return PreviewPngSamples.Join([PreviewPngSamples.Chunk("IHDR", fixture.Header),
            PreviewPngSamples.Chunk("IDAT", fixture.Compressed), .. Enumerable.Repeat(empty, chunkCount - 3),
            PreviewPngSamples.Chunk("IEND", [])]);
    }

    private static WindowsPreviewNativeApi ForbiddenNative()
    {
        return new WindowsPreviewNativeApi(
            _ => throw new InvalidOperationException("Native stream acquisition is forbidden."),
            () => throw new InvalidOperationException("Native decoder acquisition is forbidden."),
            _ => throw new InvalidOperationException("No native resource may require retirement."), WindowsPreviewNativeResult.Observe);
    }
}
