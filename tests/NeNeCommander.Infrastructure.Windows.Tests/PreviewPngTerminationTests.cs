using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves bounded PNG framing requires one complete ordered body before native acquisition.</summary>
[TestClass]
public sealed class PreviewPngTerminationTests
{
    /// <summary>A CRC-valid header with the wrong payload size is malformed, not native input.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(12)]
    [DataRow(14)]
    public async Task DecodeAsyncWhenHeaderLengthDiffersRefusesBeforeNativeAsync(int length)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        byte[] header = new byte[length];
        fixture.Header.AsSpan(0, Math.Min(length, fixture.Header.Length)).CopyTo(header);

        await AssertRefusedAsync(PreviewPngSamples.Encode(header, fixture.Compressed), typeof(ContentPreviewImageInvalid)).ConfigureAwait(false);
    }

    /// <summary>Duplicate headers, absent data/end, nonempty end and trailing input cannot acquire native resources.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    public async Task DecodeAsyncWhenBodyTerminationIsInvalidRefusesBeforeNativeAsync(int variant)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        byte[] header = PreviewPngSamples.Chunk("IHDR", fixture.Header);
        byte[] data = PreviewPngSamples.Chunk("IDAT", fixture.Compressed);
        byte[] end = PreviewPngSamples.Chunk("IEND", []);
        byte[] input = variant switch
        {
            0 => PreviewPngSamples.Join(header, header, data, end),
            1 => PreviewPngSamples.Join(header, data),
            2 => PreviewPngSamples.Join(header, end),
            3 => PreviewPngSamples.Join(header, data, PreviewPngSamples.Chunk("IEND", [0])),
            4 => [.. PreviewPngSamples.Join(header, data, end), 0],
            5 => PreviewPngSamples.Join(header, data, end, end),
            _ => throw new ArgumentOutOfRangeException(nameof(variant))
        };

        await AssertRefusedAsync(input, typeof(ContentPreviewImageInvalid)).ConfigureAwait(false);
    }

    /// <summary>Out-of-range chromaticities and valid unsupported color profiles retain distinct refusals.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(2147483648u, typeof(ContentPreviewImageInvalid))]
    [DataRow(31271u, typeof(ContentPreviewImageUnadmitted))]
    public async Task DecodeAsyncWhenChromaticityIsOutsideProfileRefusesBeforeNativeAsync(uint whiteX, Type expected)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        byte[] chroma = PreviewPngSamples.Integers(whiteX, 32900, 64000, 33000, 30000, 60000, 15000, 6000);
        byte[] input = PreviewPngSamples.Join(PreviewPngSamples.Chunk("IHDR", fixture.Header), PreviewPngSamples.Chunk("cHRM", chroma), PreviewPngSamples.Chunk("IDAT", fixture.Compressed), PreviewPngSamples.Chunk("IEND", []));

        await AssertRefusedAsync(input, expected).ConfigureAwait(false);
    }

    private static async Task AssertRefusedAsync(byte[] bytes, Type expected)
    {
        WindowsPreviewNativeApi native = new(
            _ => throw new AssertFailedException("Native stream acquisition is forbidden."),
            () => throw new AssertFailedException("Native decoder acquisition is forbidden."),
            _ => throw new AssertFailedException("No native resource may require retirement."), WindowsPreviewNativeResult.Observe);

        PreviewDecodeCompleted outcome = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(native).DecodeAsync(bytes, PreviewTestPolicy.Create(), CancellationToken.None).ConfigureAwait(false));

        Assert.IsInstanceOfType(outcome.Content, expected);
    }
}
