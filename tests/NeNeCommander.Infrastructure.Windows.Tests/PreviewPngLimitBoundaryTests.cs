using System;
using System.Buffers.Binary;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves exact allowed PNG extents and byte caps independently from rejection cases.</summary>
[TestClass]
public sealed class PreviewPngLimitBoundaryTests
{
    /// <summary>Equality at the dimension, pixel and input caps remains admitted in either orientation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(3, 2)]
    [DataRow(2, 3)]
    public void InspectWhenAllLimitsAreExactAcceptsShape(int width, int height)
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(width, height);
        byte[] bytes = fixture.Encoded;
        ImagePreviewLimits image = Assert.IsInstanceOfType<ImagePreviewLimitsAccepted>(ImagePreviewLimits.Create(3, 6, 3)).Limits;
        ContentPreviewPolicy policy = Assert.IsInstanceOfType<ContentPreviewPolicyAccepted>(ContentPreviewPolicy.Create(bytes.Length, PreviewTestPolicy.Create().Text, image)).Policy;

        PreviewPngShape shape = Assert.IsInstanceOfType<PreviewPngAccepted<PreviewPngShape>>(PreviewPngValidator.Inspect(bytes, policy, CancellationToken.None)).Value;

        Assert.AreEqual((uint)width, shape.Width);
        Assert.AreEqual((uint)height, shape.Height);
        Assert.AreEqual(4, shape.PixelBytes);
        Assert.AreEqual(((width * 4L) + 1) * height, shape.RawBytes);
    }

    /// <summary>An actual file at the exact byte cap reaches EOF and native decoding without losing pixels.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(3)]
    [DataRow(4)]
    public async Task ReadAsyncWhenPngExactlyFitsInputCapRetainsImageAsync(int channels)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2, channels: channels);
        byte[] bytes = fixture.Encoded;
        string path = root.Resolve("exact-cap.png");
        File.WriteAllBytes(path, bytes);
        ContentPreviewPolicy policy = PreviewTestPolicy.Create(input: bytes.Length);
        ContentPreviewReadRequest request = ContentPreviewReadRequest.Create(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path, policy);
        WindowsPreviewNativeProbe native = new();
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), WindowsPreviewReadIo.Native, native.Api);

        ContentPreviewReadObserved result = Assert.IsInstanceOfType<ContentPreviewReadObserved>(await port.ReadAsync(request, CancellationToken.None).ConfigureAwait(false));
        using PreviewImageLease lease = Assert.IsInstanceOfType<ContentPreviewImage>(result.Content).Lease;
        byte[] pixels = new byte[lease.ByteLength];
        lease.CopyTo(pixels);

        CollectionAssert.AreEqual(fixture.Pixels, pixels);
        Assert.AreSame(ContentPreviewReadEnd.Eof, result.Observation.End);
        Assert.AreEqual(bytes.Length, result.Observation.PayloadBytes);
        Assert.AreEqual(bytes.Length, result.Observation.ObservedBytes);
        Assert.HasCount(3, native.Released);
    }

    /// <summary>A zero side is invalid before dimension or pixel policy can obscure the classification.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(0, 2)]
    [DataRow(2, 0)]
    public void ParseWhenOneSideIsZeroReportsMalformedShape(int width, int height)
    {
        byte[] header = (byte[])PreviewPngSamples.Create(3, 2).Header.Clone();
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);

        PreviewPngRefused<PreviewPngShape> result = Assert.IsInstanceOfType<PreviewPngRefused<PreviewPngShape>>(PreviewPngShape.Parse(header, PreviewTestPolicy.Create()));

        Assert.AreSame(ContentPreviewContent.ImageInvalid, result.Content);
    }
}
