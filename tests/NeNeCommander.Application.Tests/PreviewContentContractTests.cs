using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves content categories match actual read completion and never steal provisional image ownership.</summary>
[TestClass]
public sealed class PreviewContentContractTests
{
    /// <summary>Supplies each interpretation and its independently specified EOF/cap permissions.</summary>
    public static IEnumerable<object[]> InterpretationCases()
    {
        return [
            [ContentPreviewContent.IncompleteSignature, typeof(ContentPreviewReadObserved), typeof(ContentPreviewReadObserved)],
            [ContentPreviewContent.TextInvalid, typeof(ContentPreviewReadObserved), typeof(ContentPreviewReadObserved)],
            [ContentPreviewContent.TextBinary, typeof(ContentPreviewReadObserved), typeof(ContentPreviewReadObserved)],
            [ContentPreviewContent.TextUnsupportedEncoding, typeof(ContentPreviewReadObserved), typeof(ContentPreviewReadObserved)],
            [ContentPreviewContent.ImageInputLimit, typeof(ArgumentException), typeof(ContentPreviewReadObserved)],
            [ContentPreviewContent.ImageInvalid, typeof(ContentPreviewReadObserved), typeof(ArgumentException)],
            [ContentPreviewContent.ImageUnadmitted, typeof(ContentPreviewReadObserved), typeof(ArgumentException)],
            [ContentPreviewContent.ImageDimensionLimit, typeof(ContentPreviewReadObserved), typeof(ArgumentException)],
            [ContentPreviewContent.ImagePixelLimit, typeof(ContentPreviewReadObserved), typeof(ArgumentException)],
            [ContentPreviewContent.ImageChunkLimit, typeof(ContentPreviewReadObserved), typeof(ArgumentException)],
            [ContentPreviewContent.ImageDecoderRefused, typeof(ContentPreviewReadObserved), typeof(ArgumentException)],
            [ContentPreviewContent.ImageMismatch, typeof(ContentPreviewReadObserved), typeof(ArgumentException)],
        ];
    }

    /// <summary>Parser/native image results require EOF, while an input-limit result requires an actual positive cap probe.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DynamicData(nameof(InterpretationCases))]
    public void ObservedAdmitsOnlyCompatibleReadEnd(ContentPreviewContent content, Type eofResult, Type capResult)
    {
        ContentPreviewPolicy policy = PreviewContractValues.Policy();
        AssertObservation(PreviewContractValues.Observation(policy, 16, ContentPreviewReadEnd.Eof), content, eofResult);
        AssertObservation(PreviewContractValues.Observation(policy, 16, ContentPreviewReadEnd.ByteCap), content, capResult);
        _ = Assert.ThrowsExactly<ArgumentException>(() => ContentPreviewReadOutcome.Observed(
            PreviewContractValues.Observation(policy, 0, ContentPreviewReadEnd.Eof), content));
    }

    /// <summary>Empty EOF means full empty UTF-8 text; encoding/truncation/refusal facts cannot be fabricated.</summary>
    [TestMethod]
    public void EmptyEofRequiresExactEmptyTextFacts()
    {
        ContentPreviewObservation empty = PreviewContractValues.Observation(PreviewContractValues.Policy(), 0, ContentPreviewReadEnd.Eof);
        ContentPreviewContent valid = ContentPreviewContent.Text(string.Empty, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full);
        AssertObservation(empty, valid, typeof(ContentPreviewReadObserved));
        ContentPreviewContent[] invalid = [
            ContentPreviewContent.Text("x", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full),
            ContentPreviewContent.Text(string.Empty, TextPreviewEncoding.Utf16Le, TextPreviewDisplayEnd.Full),
            ContentPreviewContent.Text(string.Empty, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters),
            ContentPreviewContent.Text(string.Empty, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines),
        ];
        foreach (ContentPreviewContent content in invalid)
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => ContentPreviewReadOutcome.Observed(empty, content));
        }
    }

    /// <summary>Rejected image facts leave the exact producer lease live, and successful record copies alias one lifetime.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void ImageTransferRejectsWrongPolicyOrIncompleteReadWithoutRetiringCallerPixels()
    {
        ContentPreviewPolicy policy = PreviewContractValues.Policy();
        PreviewImageExtent extent = Assert.IsInstanceOfType<PreviewImageExtentAccepted>(PreviewImageExtent.Create(policy.Image, 2, 2)).Extent;
        byte[] pixels = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16];
        using PreviewImageLease lease = PreviewImageLease.Create(extent, pixels);
        ContentPreviewImage image = Assert.IsInstanceOfType<ContentPreviewImage>(ContentPreviewContent.Image(lease));
        ContentPreviewObservation[] refused = [
            PreviewContractValues.Observation(policy, 0, ContentPreviewReadEnd.Eof),
            PreviewContractValues.Observation(policy, 16, ContentPreviewReadEnd.ByteCap),
            PreviewContractValues.Observation(PreviewContractValues.Policy(image: PreviewContractValues.ImageLimits(1, 16)), 16, ContentPreviewReadEnd.Eof),
            PreviewContractValues.Observation(PreviewContractValues.Policy(image: PreviewContractValues.ImageLimits(4, 3)), 16, ContentPreviewReadEnd.Eof),
        ];
        byte[] copied = new byte[16];
        foreach (ContentPreviewObservation observation in refused)
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => ContentPreviewReadOutcome.Observed(observation, image));
            lease.CopyTo(copied);
            CollectionAssert.AreEqual(pixels, copied);
        }
        ContentPreviewObservation eof = PreviewContractValues.Observation(policy, 16, ContentPreviewReadEnd.Eof);
        ContentPreviewReadObserved accepted = Assert.IsInstanceOfType<ContentPreviewReadObserved>(ContentPreviewReadOutcome.Observed(eof, image));
        ContentPreviewReadObserved alias = accepted with { };
        Assert.AreSame(image, alias.Content);
        Assert.AreSame(lease, Assert.IsInstanceOfType<ContentPreviewImage>(alias.Content).Lease);
        Assert.AreSame(extent, image.Extent);
        lease.Dispose();
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => ContentPreviewContent.Image(lease));
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => ContentPreviewReadOutcome.Observed(eof, image));
        CollectionAssert.AreEqual(pixels, copied);
    }

    /// <summary>A lease cannot advertise pixels absent from or extra to its exact extent.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(3)]
    [DataRow(5)]
    public void ImageLeaseRequiresExactSourceLength(int length)
    {
        PreviewImageExtent extent = Assert.IsInstanceOfType<PreviewImageExtentAccepted>(
            PreviewImageExtent.Create(PreviewContractValues.ImageLimits(1, 1), 1, 1)).Extent;
        _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewImageLease.Create(extent, new byte[length]));
    }

    /// <summary>Terminal outcomes retain canonical categories without inventing observed content.</summary>
    [TestMethod]
    public void TerminalOutcomesPreserveExactFailureOrTargetReason()
    {
        _ = Assert.IsInstanceOfType<ContentPreviewReadCancelled>(ContentPreviewReadOutcome.Cancelled());
        foreach (FileOperationFailureKind failure in new[] { FileOperationFailureKind.AccessDenied, FileOperationFailureKind.NotFound,
            FileOperationFailureKind.IdentityChanged, FileOperationFailureKind.ProviderUnavailable })
        {
            Assert.AreSame(failure, Assert.IsInstanceOfType<ContentPreviewReadFailed>(ContentPreviewReadOutcome.Failed(failure)).Failure);
        }
        foreach (ContentPreviewTargetReason reason in new[] { ContentPreviewTargetReason.Root, ContentPreviewTargetReason.Directory, ContentPreviewTargetReason.ExcludedPath })
        {
            Assert.AreSame(reason, Assert.IsInstanceOfType<ContentPreviewReadNotApplicable>(ContentPreviewReadOutcome.NotApplicable(reason)).Reason);
        }
    }

    /// <summary>Missing content components are programmer misuse, never empty data or cancellation.</summary>
    [TestMethod]
    public void ContentFactoriesRejectAbsentComponents()
    {
        ContentPreviewObservation observation = PreviewContractValues.Observation(PreviewContractValues.Policy(), 1, ContentPreviewReadEnd.Eof);
        Assert.AreEqual("text", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewContent.Text(null!, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full)).ParamName);
        Assert.AreEqual("encoding", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewContent.Text("a", null!, TextPreviewDisplayEnd.Full)).ParamName);
        Assert.AreEqual("displayEnd", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewContent.Text("a", TextPreviewEncoding.Utf8, null!)).ParamName);
        Assert.AreEqual("lease", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewContent.Image(null!)).ParamName);
        Assert.AreEqual("extent", Assert.ThrowsExactly<ArgumentNullException>(() => PreviewImageLease.Create(null!, [])).ParamName);
        Assert.AreEqual("observation", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewReadOutcome.Observed(null!, ContentPreviewContent.TextInvalid)).ParamName);
        Assert.AreEqual("content", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewReadOutcome.Observed(observation, null!)).ParamName);
        Assert.AreEqual("failure", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewReadOutcome.Failed(null!)).ParamName);
        Assert.AreEqual("reason", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewReadOutcome.NotApplicable(null!)).ParamName);
    }

    private static void AssertObservation(ContentPreviewObservation observation, ContentPreviewContent content, Type expectedType)
    {
        if (expectedType == typeof(ContentPreviewReadObserved))
        {
            ContentPreviewReadObserved outcome = Assert.IsInstanceOfType<ContentPreviewReadObserved>(ContentPreviewReadOutcome.Observed(observation, content));
            Assert.AreSame(observation, outcome.Observation);
            Assert.AreSame(content, outcome.Content);
        }
        else
        {
            Assert.AreEqual(typeof(ArgumentException), expectedType);
            _ = Assert.ThrowsExactly<ArgumentException>(() => ContentPreviewReadOutcome.Observed(observation, content));
        }
    }
}
