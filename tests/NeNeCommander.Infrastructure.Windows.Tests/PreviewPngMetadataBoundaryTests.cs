using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves admitted metadata endpoints and malformed/profile distinctions with CRC-valid chunks.</summary>
[TestClass]
public sealed class PreviewPngMetadataBoundaryTests
{
    /// <summary>Maximum palette/rendering/density values and minimum significant bits are valid metadata.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("sRGB", "03")]
    [DataRow("sBIT", "010101")]
    [DataRow("pHYs", "7FFFFFFF7FFFFFFF01")]
    [DataRow("PLTE", "")]
    public void InspectWhenMetadataIsAtAdmittedBoundaryAcceptsImage(string name, string hex)
    {
        byte[] body = name == "PLTE" ? new byte[768] : Convert.FromHexString(hex);

        PreviewPngShape shape = Assert.IsInstanceOfType<PreviewPngAccepted<PreviewPngShape>>(PreviewPngValidator.Inspect(Input(name, body), PreviewTestPolicy.Create(), CancellationToken.None)).Value;

        Assert.AreEqual(3u, shape.Width);
        Assert.AreEqual(2u, shape.Height);
        Assert.AreEqual(3, shape.PixelBytes);
    }

    /// <summary>Independent density bounds and the largest signed profile value retain their distinct refusal.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("pHYs", "800000000000000101", typeof(ContentPreviewImageInvalid))]
    [DataRow("pHYs", "000000018000000001", typeof(ContentPreviewImageInvalid))]
    [DataRow("gAMA", "7FFFFFFF", typeof(ContentPreviewImageUnadmitted))]
    public void InspectWhenMetadataExceedsProfileKeepsExactRefusal(string name, string hex, Type expected)
    {
        PreviewPngRefused<PreviewPngShape> result = Assert.IsInstanceOfType<PreviewPngRefused<PreviewPngShape>>(PreviewPngValidator.Inspect(Input(name, Convert.FromHexString(hex)), PreviewTestPolicy.Create(), CancellationToken.None));

        Assert.IsInstanceOfType(result.Content, expected);
    }

    /// <summary>Two chromaticity disagreements cannot cancel each other into a false standard-profile match.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(31271u, 32901u)]
    [DataRow(2147483647u, 32900u)]
    public void InspectWhenChromaticityDiffersRetainsUnadmittedProfile(uint whiteX, uint whiteY)
    {
        byte[] body = PreviewPngSamples.Integers(whiteX, whiteY, 64000, 33000, 30000, 60000, 15000, 6000);

        PreviewPngRefused<PreviewPngShape> result = Assert.IsInstanceOfType<PreviewPngRefused<PreviewPngShape>>(PreviewPngValidator.Inspect(Input("cHRM", body), PreviewTestPolicy.Create(), CancellationToken.None));

        Assert.AreSame(ContentPreviewContent.ImageUnadmitted, result.Content);
    }

    private static byte[] Input(string name, byte[] body)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2, channels: 3);
        return PreviewPngSamples.Join(PreviewPngSamples.Chunk("IHDR", fixture.Header), PreviewPngSamples.Chunk(name, body), PreviewPngSamples.Chunk("IDAT", fixture.Compressed), PreviewPngSamples.Chunk("IEND", []));
    }
}
