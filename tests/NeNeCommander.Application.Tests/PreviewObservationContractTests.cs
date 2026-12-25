using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves observed counts cannot fabricate EOF, a cap probe or a different request policy.</summary>
[TestClass]
public sealed class PreviewObservationContractTests
{
    /// <summary>Supplies EOF counts and capped reads with exactly one probe byte.</summary>
    public static IEnumerable<object[]> AcceptedCounts()
    {
        return [
            [8, 0, 0, ContentPreviewReadEnd.Eof],
            [8, 8, 8, ContentPreviewReadEnd.Eof],
            [8, 8, 9, ContentPreviewReadEnd.ByteCap],
            [1, 1, 2, ContentPreviewReadEnd.ByteCap],
            [int.MaxValue - 1, int.MaxValue - 1, int.MaxValue, ContentPreviewReadEnd.ByteCap],
            [int.MaxValue - 1, int.MaxValue - 1, int.MaxValue - 1, ContentPreviewReadEnd.Eof],
        ];
    }

    /// <summary>Supplies counts that contradict the requested bound or observed read end.</summary>
    public static IEnumerable<object[]> RejectedCounts()
    {
        return [
            [8, -1, -1, ContentPreviewReadEnd.Eof],
            [8, 9, 9, ContentPreviewReadEnd.Eof],
            [8, 3, 4, ContentPreviewReadEnd.Eof],
            [8, 3, 2, ContentPreviewReadEnd.Eof],
            [8, 7, 8, ContentPreviewReadEnd.ByteCap],
            [8, 9, 10, ContentPreviewReadEnd.ByteCap],
            [8, 8, 8, ContentPreviewReadEnd.ByteCap],
            [8, 8, 10, ContentPreviewReadEnd.ByteCap],
            [int.MaxValue - 1, int.MaxValue - 1, int.MinValue, ContentPreviewReadEnd.ByteCap],
            [int.MaxValue - 1, int.MaxValue, int.MaxValue, ContentPreviewReadEnd.Eof],
        ];
    }

    /// <summary>Accepted observations preserve every original fact and the exact request policy.</summary>
    [TestMethod]
    [DynamicData(nameof(AcceptedCounts))]
    public void CreateWhenCountsAreValidRetainsExactObservation(int cap, int payload, int observed, ContentPreviewReadEnd end)
    {
        ContentPreviewPolicy policy = PreviewContractValues.Policy(cap);
        ContentPreviewObservationCreation result = ContentPreviewObservation.Create(PreviewContractValues.Request(policy), payload, observed, end);
        ContentPreviewObservationAccepted valid = Assert.IsInstanceOfType<ContentPreviewObservationAccepted>(result);
        Assert.AreSame(policy, valid.Observation.Policy);
        Assert.AreSame(end, valid.Observation.End);
        Assert.AreEqual(payload, valid.Observation.PayloadBytes);
        Assert.AreEqual(observed, valid.Observation.ObservedBytes);
    }

    /// <summary>Neither an impossible EOF nor a missing probe may be admitted.</summary>
    [TestMethod]
    [DynamicData(nameof(RejectedCounts))]
    public void CreateWhenCountsContradictReadEndRejectsObservation(int cap, int payload, int observed, ContentPreviewReadEnd end)
    {
        ContentPreviewReadRequest request = PreviewContractValues.Request(PreviewContractValues.Policy(cap));
        _ = Assert.IsInstanceOfType<ContentPreviewObservationRejected>(ContentPreviewObservation.Create(request, payload, observed, end));
    }

    /// <summary>Counts accepted for one cap cannot claim the same capped read under a smaller or larger policy.</summary>
    [TestMethod]
    public void CapCountsRetainTheirExactRequestPolicy()
    {
        foreach (int cap in new[] { 1, 16 })
        {
            _ = Assert.IsInstanceOfType<ContentPreviewObservationRejected>(ContentPreviewObservation.Create(
                PreviewContractValues.Request(PreviewContractValues.Policy(cap)), 8, 9, ContentPreviewReadEnd.ByteCap));
        }
    }

    /// <summary>An impossible trusted-producer case cannot fall back to EOF or byte-cap acceptance.</summary>
    [TestMethod]
    public void CreateWhenTrustedProducerSuppliesUnknownEndFailsClosed()
    {
        ContentPreviewReadRequest request = PreviewContractValues.Request(PreviewContractValues.Policy());
        _ = Assert.ThrowsExactly<InvalidOperationException>(() => ContentPreviewObservation.Create(
            request, 0, 0, new UnsupportedContentPreviewReadEnd()));
    }

    /// <summary>Missing read facts are programmer misuse rather than a successful empty read.</summary>
    [TestMethod]
    public void CreateRejectsAbsentRequestOrEnd()
    {
        ContentPreviewReadRequest request = PreviewContractValues.Request(PreviewContractValues.Policy());
        Assert.AreEqual("request", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewObservation.Create(null!, 0, 0, ContentPreviewReadEnd.Eof)).ParamName);
        Assert.AreEqual("end", Assert.ThrowsExactly<ArgumentNullException>(() => ContentPreviewObservation.Create(request, 0, 0, null!)).ParamName);
    }
}
