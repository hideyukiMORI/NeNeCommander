using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;
/// <summary>Ports the existing exact compressed-input boundary matrix to the product validator.</summary>
[TestClass]
public sealed class PreviewPngCompressionTests
{
    private static readonly int[] second = [31, 32, 127, 511, 512, 8191, 8192, 8193, 16383, 16384, 16385];

    /// <summary>Rejects trailing bytes, checksum damage, truncation and concatenated streams.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(3, 2)]
    [DataRow(128, 64)]
    public void InspectRequiresExactlyOneCompleteCompressedStream(int width, int height)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(width, height);
        AssertAccepted(fixture.Header, fixture.Compressed);
        foreach (int suffix in Enumerable.Range(1, 17).Concat(second))
        {
            byte[] extra = new byte[suffix];
            Array.Fill(extra, (byte)0x5a);
            AssertInvalid(fixture.Header, [.. fixture.Compressed, .. extra]);
        }

        for (int cut = 1; cut <= 6; cut++)
        {
            AssertInvalid(fixture.Header, fixture.Compressed[..^cut]);
        }

        for (int at = 1; at <= 4; at++)
        {
            byte[] bad = (byte[])fixture.Compressed.Clone();
            bad[^at] ^= 0x5a;
            AssertInvalid(fixture.Header, bad);
        }

        AssertInvalid(fixture.Header, [.. fixture.Compressed, .. PreviewPngSamples.Compress([1])]);
    }

    /// <summary>Every short prefix fails and every byte boundary remains a valid segmented stream.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void InspectPreservesEverySegmentSplitAndRejectsEveryIncompletePrefix()
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        for (int cut = 0; cut < fixture.Compressed.Length; cut++)
        {
            AssertInvalid(fixture.Header, fixture.Compressed[..cut]);
        }

        for (int split = 0; split <= fixture.Compressed.Length; split++)
        {
            byte[] bytes = PreviewPngSamples.Join(PreviewPngSamples.Chunk("IHDR", fixture.Header), PreviewPngSamples.Chunk("IDAT", []), PreviewPngSamples.Chunk("IDAT", fixture.Compressed[..split]), PreviewPngSamples.Chunk("IDAT", []), PreviewPngSamples.Chunk("IDAT", fixture.Compressed[split..]), PreviewPngSamples.Chunk("IDAT", []), PreviewPngSamples.Chunk("IEND", []));
            _ = Assert.IsInstanceOfType<PreviewPngAccepted<PreviewPngShape>>(PreviewPngValidator.Inspect(bytes, PreviewTestPolicy.Create(), CancellationToken.None));
        }
    }

    /// <summary>The guarded stream batches the prefix, preserves exact bytes and throws after exhaustion or cancellation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void CompressedInputPreservesBytesAndExplicitTermination()
    {
        byte[] bytes = [.. Enumerable.Range(0, 20000).Select(i => (byte)i)];
        List<ReadOnlyMemory<byte>> segments = [ReadOnlyMemory<byte>.Empty, bytes.AsMemory(0, 19997), ReadOnlyMemory<byte>.Empty, bytes.AsMemory(19997, 1), bytes.AsMemory(19998)];
        using PreviewPngCompressedInput input = new(segments, CancellationToken.None);
        byte[] buffer = new byte[8193];
        using MemoryStream copied = new();
        Assert.AreEqual(0, input.Read(buffer, 2, 0));
        while (!input.Exhausted)
        {
            int count = input.Read(buffer, 1, 8192);
            Assert.IsTrue(count is > 0 and <= 8192);
            copied.Write(buffer, 1, count);
        }

        CollectionAssert.AreEqual(bytes, copied.ToArray());
        _ = Assert.ThrowsExactly<InvalidDataException>(() => input.Read(buffer, 0, 1));
        using CancellationTokenSource cancellation = new();
        using PreviewPngCompressedInput cancelled = new(segments, cancellation.Token);
        Assert.IsGreaterThan(0, cancelled.Read(buffer));
        cancellation.Cancel();
        OperationCanceledException failure = Assert.ThrowsExactly<OperationCanceledException>(() => cancelled.Read(buffer));
        Assert.AreEqual(cancellation.Token, failure.CancellationToken);
    }

    private static void AssertAccepted(byte[] header, byte[] compressed)
    {
        _ = Assert.IsInstanceOfType<PreviewPngAccepted<PreviewPngShape>>(PreviewPngValidator.Inspect(PreviewPngSamples.Encode(header, compressed), PreviewTestPolicy.Create(), CancellationToken.None));
    }

    private static void AssertInvalid(byte[] header, byte[] compressed)
    {
        PreviewTestPolicy.AssertPng(PreviewPngSamples.Encode(header, compressed), ContentPreviewContent.ImageInvalid);
    }
}
