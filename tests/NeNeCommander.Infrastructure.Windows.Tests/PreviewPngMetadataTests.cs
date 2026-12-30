using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;
/// <summary>Ports the admitted metadata profile and its ordered/duplicate/corrupt refusal cases.</summary>
[TestClass]
public sealed class PreviewPngMetadataTests
{
    /// <summary>Known chunks are admitted once before IDAT for both supported channel widths.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(3)]
    [DataRow(4)]
    public async Task MetadataRetainsExactPixelsAndRejectsWrongPlacement(int channels)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2, 4, channels);
        foreach (KeyValuePair<string, byte[]> entry in Metadata(channels))
        {
            byte[] chunk = PreviewPngSamples.Chunk(entry.Key, entry.Value);
            byte[] bytes = WithMetadata(fixture, chunk);
            PreviewDecodeCompleted decoded = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(WindowsPreviewNativeApi.Native).DecodeAsync(bytes, PreviewTestPolicy.Create(), CancellationToken.None).ConfigureAwait(false));
            using PreviewImageLease lease = Assert.IsInstanceOfType<ContentPreviewImage>(decoded.Content).Lease;
            byte[] pixels = new byte[lease.ByteLength];
            lease.CopyTo(pixels);
            CollectionAssert.AreEqual(fixture.Pixels, pixels);
            PreviewTestPolicy.AssertPng(WithMetadata(fixture, chunk, chunk), ContentPreviewContent.ImageInvalid);
            PreviewTestPolicy.AssertPng(WithMetadata(fixture, PreviewPngSamples.Chunk(entry.Key, entry.Value[..^1])), ContentPreviewContent.ImageInvalid);
            PreviewTestPolicy.AssertPng(PreviewPngSamples.Join(chunk, PreviewPngSamples.Chunk("IHDR", fixture.Header), PreviewPngSamples.Chunk("IDAT", fixture.Compressed), PreviewPngSamples.Chunk("IEND", [])), ContentPreviewContent.ImageInvalid);
            PreviewTestPolicy.AssertPng(PreviewPngSamples.Join(PreviewPngSamples.Chunk("IHDR", fixture.Header), PreviewPngSamples.Chunk("IDAT", fixture.Compressed), chunk, PreviewPngSamples.Chunk("IEND", [])), ContentPreviewContent.ImageInvalid);
        }
    }

    /// <summary>Profile disagreements are distinct from malformed metadata and unsupported chunks.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("sRGB", "04", typeof(ContentPreviewImageInvalid))]
    [DataRow("gAMA", "00000000", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("gAMA", "80000000", typeof(ContentPreviewImageInvalid))]
    [DataRow("gAMA", "000186A0", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("sBIT", "000808", typeof(ContentPreviewImageInvalid))]
    [DataRow("sBIT", "080908", typeof(ContentPreviewImageInvalid))]
    [DataRow("PLTE", "", typeof(ContentPreviewImageInvalid))]
    [DataRow("pHYs", "000000010000000102", typeof(ContentPreviewImageInvalid))]
    [DataRow("pHYs", "000000000000000000", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("pHYs", "000000020000000100", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("iCCP", "010203", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("tEXt", "010203", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("zTXt", "010203", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("iTXt", "010203", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("eXIf", "010203", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("acTL", "010203", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("fcTL", "010203", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("fdAT", "010203", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("ABCD", "010203", typeof(ContentPreviewImageUnadmitted))]
    [DataRow("abCD", "010203", typeof(ContentPreviewImageUnadmitted))]
    public void InspectClassifiesMetadata(string name, string hex, Type expected)
    {
        byte[] bytes = WithMetadata(PreviewPngSamples.Create(3, 2, 0, 3), PreviewPngSamples.Chunk(name, Convert.FromHexString(hex)));
        PreviewPngRefused<PreviewPngShape> refused = Assert.IsInstanceOfType<PreviewPngRefused<PreviewPngShape>>(PreviewPngValidator.Inspect(bytes, PreviewTestPolicy.Create(), CancellationToken.None));
        Assert.IsInstanceOfType(refused.Content, expected);
    }

    /// <summary>CRC corruption and ancillary chunks between IDAT segments cannot reach native decoding.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void InspectRejectsCorruptCrcAndInterruptedImageData()
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2, 0, 3);
        byte[] density = PreviewPngSamples.Chunk("pHYs", [.. PreviewPngSamples.Integers(3780, 3780), 1]);
        byte[] corrupted = (byte[])density.Clone();
        corrupted[^1] ^= 1;
        PreviewTestPolicy.AssertPng(WithMetadata(fixture, corrupted), ContentPreviewContent.ImageInvalid);
        PreviewTestPolicy.AssertPng(PreviewPngSamples.Join(PreviewPngSamples.Chunk("IHDR", fixture.Header), PreviewPngSamples.Chunk("IDAT", fixture.Compressed[..1]), density, PreviewPngSamples.Chunk("IDAT", fixture.Compressed[1..]), PreviewPngSamples.Chunk("IEND", [])), ContentPreviewContent.ImageInvalid);
        foreach (KeyValuePair<string, byte[]> entry in Metadata(3).Where(entry => entry.Key is "sRGB" or "gAMA" or "cHRM" or "sBIT"))
        {
            PreviewTestPolicy.AssertPng(WithMetadata(fixture, PreviewPngSamples.Chunk("PLTE", [1, 2, 3]), PreviewPngSamples.Chunk(entry.Key, entry.Value)), ContentPreviewContent.ImageInvalid);
        }
    }

    private static Dictionary<string, byte[]> Metadata(int channels)
    {
        return new Dictionary<string, byte[]>
        {
            ["PLTE"] = [17, 33, 65],
            ["sRGB"] = [0],
            ["gAMA"] = PreviewPngSamples.Integers(45455),
            ["cHRM"] = PreviewPngSamples.Integers(31270, 32900, 64000, 33000, 30000, 60000, 15000, 6000),
            ["sBIT"] = [.. Enumerable.Repeat((byte)8, channels)],
            ["pHYs"] = [.. PreviewPngSamples.Integers(3780, 3780), 1]
        };
    }

    private static byte[] WithMetadata(PreviewPngFixture fixture, params byte[][] chunks)
    {
        return PreviewPngSamples.Join([PreviewPngSamples.Chunk("IHDR", fixture.Header), .. chunks, PreviewPngSamples.Chunk("IDAT", fixture.Compressed), PreviewPngSamples.Chunk("IEND", [])]);
    }
}
