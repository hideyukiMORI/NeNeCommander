using System;
using System.Buffers.Binary;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;
/// <summary>Ports the existing strict PNG header, raw-size and filter refusal boundaries.</summary>
[TestClass]
public sealed class PreviewPngProfileTests
{
    /// <summary>Unadmitted color/bit/interlace profiles remain distinct from corruption.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(9, 0)]
    [DataRow(9, 3)]
    [DataRow(9, 4)]
    [DataRow(9, 1)]
    [DataRow(9, 5)]
    [DataRow(9, 7)]
    [DataRow(8, 16)]
    [DataRow(12, 1)]
    public void InspectRejectsUnadmittedProfile(int offset, int value)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2, 0, 3);
        byte[] header = (byte[])fixture.Header.Clone();
        header[offset] = (byte)value;
        PreviewTestPolicy.AssertPng(PreviewPngSamples.Encode(header, fixture.Compressed), ContentPreviewContent.ImageUnadmitted);
    }

    /// <summary>Malformed decoded byte lengths and invalid row filters cannot reach native decoding.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void InspectRejectsRawSizeAndFilterMismatch()
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2, 0, 3);
        PreviewTestPolicy.AssertPng(PreviewPngSamples.Encode(fixture.Header, PreviewPngSamples.Compress(fixture.Raw[..^1])), ContentPreviewContent.ImageInvalid);
        PreviewTestPolicy.AssertPng(PreviewPngSamples.Encode(fixture.Header, PreviewPngSamples.Compress([.. fixture.Raw, 0])), ContentPreviewContent.ImageInvalid);
        byte[] filter = (byte[])fixture.Raw.Clone();
        filter[10] = 5;
        PreviewTestPolicy.AssertPng(PreviewPngSamples.Encode(fixture.Header, PreviewPngSamples.Compress(filter)), ContentPreviewContent.ImageInvalid);
    }

    /// <summary>Dimensions and pixel-count caps are observed before raw or native allocation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(0, 2, typeof(ContentPreviewImageInvalid))]
    [DataRow(4097, 2, typeof(ContentPreviewImageDimensionLimit))]
    [DataRow(1024, 1024, typeof(ContentPreviewImagePixelLimit))]
    public void InspectBoundsDimensions(int width, int height, Type expected)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        byte[] header = (byte[])fixture.Header.Clone();
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        PreviewPngRefused<PreviewPngShape> refused = Assert.IsInstanceOfType<PreviewPngRefused<PreviewPngShape>>(PreviewPngValidator.Inspect(PreviewPngSamples.Encode(header, fixture.Compressed), PreviewTestPolicy.Create(), CancellationToken.None));
        Assert.IsInstanceOfType(refused.Content, expected);
    }
}
