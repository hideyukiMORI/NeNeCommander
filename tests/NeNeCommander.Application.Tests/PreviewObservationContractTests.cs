using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves observed counts cannot fabricate EOF, a cap probe or a different request policy.</summary>
[TestClass]
public sealed class PreviewObservationContractTests
{
    /// <summary>Supplies independently specified count boundaries and their exact expected creation cases.</summary>
    public static IEnumerable<object[]> CountCases()
    {
        return [
            [8, -1, -1, ContentPreviewReadEnd.Eof, typeof(ContentPreviewObservationRejected)],
            [8, 9, 9, ContentPreviewReadEnd.Eof, typeof(ContentPreviewObservationRejected)],
            [8, 0, 0, ContentPreviewReadEnd.Eof, typeof(ContentPreviewObservationAccepted)],
            [8, 8, 8, ContentPreviewReadEnd.Eof, typeof(ContentPreviewObservationAccepted)],
            [8, 3, 4, ContentPreviewReadEnd.Eof, typeof(ContentPreviewObservationRejected)],
            [8, 3, 2, ContentPreviewReadEnd.Eof, typeof(ContentPreviewObservationRejected)],
            [8, 7, 8, ContentPreviewReadEnd.ByteCap, typeof(ContentPreviewObservationRejected)],
            [8, 9, 10, ContentPreviewReadEnd.ByteCap, typeof(ContentPreviewObservationRejected)],
            [8, 8, 8, ContentPreviewReadEnd.ByteCap, typeof(ContentPreviewObservationRejected)],
            [8, 8, 10, ContentPreviewReadEnd.ByteCap, typeof(ContentPreviewObservationRejected)],
            [8, 8, 9, ContentPreviewReadEnd.ByteCap, typeof(ContentPreviewObservationAccepted)],
            [1, 1, 2, ContentPreviewReadEnd.ByteCap, typeof(ContentPreviewObservationAccepted)],
            [int.MaxValue - 1, int.MaxValue - 1, int.MaxValue, ContentPreviewReadEnd.ByteCap, typeof(ContentPreviewObservationAccepted)],
            [int.MaxValue - 1, int.MaxValue - 1, int.MaxValue - 1, ContentPreviewReadEnd.Eof, typeof(ContentPreviewObservationAccepted)],
            [int.MaxValue - 1, int.MaxValue - 1, int.MinValue, ContentPreviewReadEnd.ByteCap, typeof(ContentPreviewObservationRejected)],
            [int.MaxValue - 1, int.MaxValue, int.MaxValue, ContentPreviewReadEnd.Eof, typeof(ContentPreviewObservationRejected)],
        ];
    }

    /// <summary>EOF contains exactly the admitted bytes; a byte-cap observation contains one more positive-read byte.</summary>
    [TestMethod]
    [DynamicData(nameof(CountCases))]
    public void CreateRequiresActualReadEndCounts(int cap, int payload, int observed, ContentPreviewReadEnd end, Type expectedType)
    {
        ContentPreviewPolicy policy = PreviewContractValues.Policy(cap);
        ContentPreviewObservationCreation result = ContentPreviewObservation.Create(PreviewContractValues.Request(policy), payload, observed, end);
        Assert.IsInstanceOfType(result, expectedType);
        if (result is ContentPreviewObservationAccepted valid)
        {
            Assert.AreSame(policy, valid.Observation.Policy);
            Assert.AreSame(end, valid.Observation.End);
            Assert.AreEqual(payload, valid.Observation.PayloadBytes);
            Assert.AreEqual(observed, valid.Observation.ObservedBytes);
        }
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
