using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves public preview limits reject unsafe numeric input before any allocation or read.</summary>
[TestClass]
public sealed class PreviewPolicyContractTests
{
    /// <summary>Both display dimensions are independently positive, with no implicit product cap.</summary>
    [TestMethod]
    [DataRow(0, 1, typeof(TextPreviewLimitsRejected))]
    [DataRow(-1, 1, typeof(TextPreviewLimitsRejected))]
    [DataRow(1, 0, typeof(TextPreviewLimitsRejected))]
    [DataRow(1, -1, typeof(TextPreviewLimitsRejected))]
    [DataRow(1, 1, typeof(TextPreviewLimitsAccepted))]
    [DataRow(int.MaxValue, int.MaxValue, typeof(TextPreviewLimitsAccepted))]
    public void TextLimitsRequirePositiveIndependentBounds(int characters, int lines, Type expectedType)
    {
        TextPreviewLimitsCreation result = TextPreviewLimits.Create(characters, lines);
        Assert.IsInstanceOfType(result, expectedType);
        if (result is TextPreviewLimitsAccepted valid)
        {
            Assert.AreEqual(characters, valid.Limits.MaximumCharacters);
            Assert.AreEqual(lines, valid.Limits.MaximumLines);
        }
    }

    /// <summary>The byte cap leaves representable space for exactly one additional probe.</summary>
    [TestMethod]
    [DataRow(int.MinValue, typeof(ContentPreviewPolicyRejected))]
    [DataRow(-1, typeof(ContentPreviewPolicyRejected))]
    [DataRow(0, typeof(ContentPreviewPolicyRejected))]
    [DataRow(1, typeof(ContentPreviewPolicyAccepted))]
    [DataRow(int.MaxValue - 1, typeof(ContentPreviewPolicyAccepted))]
    [DataRow(int.MaxValue, typeof(ContentPreviewPolicyRejected))]
    public void PolicyReservesProbeByteAndRetainsExactChildLimits(int bytes, Type expectedType)
    {
        ContentPreviewPolicy original = PreviewContractValues.Policy();
        ContentPreviewPolicyCreation result = ContentPreviewPolicy.Create(bytes, original.Text, original.Image);
        Assert.IsInstanceOfType(result, expectedType);
        if (result is ContentPreviewPolicyAccepted valid)
        {
            Assert.AreEqual(bytes, valid.Policy.MaximumInputBytes);
            Assert.AreSame(original.Text, valid.Policy.Text);
            Assert.AreSame(original.Image, valid.Policy.Image);
            ContentPreviewReadRequest request = PreviewContractValues.Request(valid.Policy);
            Assert.AreSame(valid.Policy, request.Policy);
            Assert.AreEqual(@"C:\preview-contract\sample", request.Location.CanonicalText);
        }
    }

    /// <summary>Pixel count must fit exact Int32 RGBA storage even when the dimension is structurally large.</summary>
    [TestMethod]
    [DataRow(0, 1, 1, typeof(ImagePreviewLimitsRejected))]
    [DataRow(1, 0, 1, typeof(ImagePreviewLimitsRejected))]
    [DataRow(1, (int.MaxValue / 4) + 1, 1, typeof(ImagePreviewLimitsRejected))]
    [DataRow(1, 1, 0, typeof(ImagePreviewLimitsRejected))]
    [DataRow(1, 1, 1, typeof(ImagePreviewLimitsAccepted))]
    [DataRow(int.MaxValue, int.MaxValue / 4, int.MaxValue, typeof(ImagePreviewLimitsAccepted))]
    public void ImageLimitsRejectUnrepresentableStorage(int dimension, int pixels, int chunks, Type expectedType)
    {
        ImagePreviewLimitsCreation result = ImagePreviewLimits.Create(dimension, pixels, chunks);
        Assert.IsInstanceOfType(result, expectedType);
        if (result is ImagePreviewLimitsAccepted valid)
        {
            Assert.AreEqual(dimension, valid.Limits.MaximumDimension);
            Assert.AreEqual(pixels, valid.Limits.MaximumPixels);
            Assert.AreEqual(chunks, valid.Limits.MaximumChunks);
        }
    }

    /// <summary>Width, height and total pixels independently qualify the exact RGBA extent.</summary>
    [TestMethod]
    [DataRow(0, 1, 16, typeof(PreviewImageExtentRejected))]
    [DataRow(1, 0, 16, typeof(PreviewImageExtentRejected))]
    [DataRow(5, 1, 16, typeof(PreviewImageExtentRejected))]
    [DataRow(1, 5, 16, typeof(PreviewImageExtentRejected))]
    [DataRow(4, 4, 15, typeof(PreviewImageExtentRejected))]
    [DataRow(4, 4, 16, typeof(PreviewImageExtentAccepted))]
    [DataRow(1, 1, 1, typeof(PreviewImageExtentAccepted))]
    public void ExtentRequiresBothDimensionsAndExactPixelBudget(int width, int height, int pixels, Type expectedType)
    {
        ImagePreviewLimits limits = PreviewContractValues.ImageLimits(4, pixels);
        PreviewImageExtentCreation result = PreviewImageExtent.Create(limits, width, height);
        Assert.IsInstanceOfType(result, expectedType);
        if (result is PreviewImageExtentAccepted valid)
        {
            Assert.AreEqual(width, valid.Extent.Width);
            Assert.AreEqual(height, valid.Extent.Height);
            Assert.AreEqual(width * height * 4, valid.Extent.ByteLength);
        }
    }

    /// <summary>Wide multiplication cannot wrap into acceptance and the largest valid extent needs no pixels allocated.</summary>
    [TestMethod]
    public void ExtentChecksLargeProductBeforeNarrowingToByteLength()
    {
        ImagePreviewLimits limits = PreviewContractValues.ImageLimits(int.MaxValue, int.MaxValue / 4);
        _ = Assert.IsInstanceOfType<PreviewImageExtentRejected>(PreviewImageExtent.Create(limits, int.MaxValue, int.MaxValue));
        PreviewImageExtent extent = Assert.IsInstanceOfType<PreviewImageExtentAccepted>(
            PreviewImageExtent.Create(limits, int.MaxValue / 4, 1)).Extent;
        Assert.AreEqual(int.MaxValue - 3, extent.ByteLength);
    }

    /// <summary>Factories name absent validated components instead of inventing defaults.</summary>
    [TestMethod]
    public void PolicyAndRequestRejectAbsentValidatedComponents()
    {
        ContentPreviewPolicy policy = PreviewContractValues.Policy();
        ContentPreviewReadRequest request = PreviewContractValues.Request(policy);
        Assert.AreEqual("text", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewPolicy.Create(1, null!, policy.Image)).ParamName);
        Assert.AreEqual("image", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewPolicy.Create(1, policy.Text, null!)).ParamName);
        Assert.AreEqual("location", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewReadRequest.Create(null!, policy)).ParamName);
        Assert.AreEqual("policy", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewReadRequest.Create(request.Location, null!)).ParamName);
        Assert.AreEqual("limits", Assert.ThrowsExactly<ArgumentNullException>(() => PreviewImageExtent.Create(null!, 1, 1)).ParamName);
    }
}
