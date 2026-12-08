using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves private image bytes, exact writes and retirement under the compiler-required lock form.</summary>
[TestClass]
public sealed class PreviewImageLeaseContractTests
{
    /// <summary>Neither the input array nor a copied destination aliases the private pixel storage.</summary>
    [TestMethod]
    public void CopyToWhenCallerMutatesBuffersPreservesPrivatePixels()
    {
        byte[] pixels = [1, 2, 3, 4];
        using PreviewImageLease lease = PreviewImageLease.Create(Extent(), pixels);
        pixels[0] = 99;
        byte[] first = new byte[4];
        lease.CopyTo(first);
        first[1] = 98;
        byte[] second = new byte[4];

        lease.CopyTo(second);

        CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4 }, second);
    }

    /// <summary>A live lease rejects short or long destinations before changing their bytes.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(3)]
    [DataRow(5)]
    public void CopyToWhenDestinationHasWrongLengthWritesNothing(int length)
    {
        using PreviewImageLease lease = PreviewImageLease.Create(Extent(), [1, 2, 3, 4]);
        byte[] destination = [.. Enumerable.Repeat((byte)201, length)];

        _ = Assert.ThrowsExactly<ArgumentException>(() => lease.CopyTo(destination));

        Assert.IsTrue(destination.All(value => value == 201));
    }

    /// <summary>All reference aliases retire together; disposal takes precedence over destination validation.</summary>
    [TestMethod]
    public void CopyToWhenDisposedRejectsBeforeDestinationValidation()
    {
        PreviewImageLease lease = PreviewImageLease.Create(Extent(), [1, 2, 3, 4]);
        PreviewImageLease alias = lease;
        byte[] destination = [201, 201, 201, 201];
        alias.Dispose();
        lease.Dispose();

        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => lease.CopyTo(destination));
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => alias.CopyTo([]));
        _ = Assert.ThrowsExactly<ObjectDisposedException>(lease.RequireLive);

        CollectionAssert.AreEqual(new byte[] { 201, 201, 201, 201 }, destination);
        Assert.AreEqual(4, lease.ByteLength);
    }

    /// <summary>A completed copy remains caller-owned after the lease retires.</summary>
    [TestMethod]
    public void DisposeWhenCopyCompletedPreservesConsumerBytes()
    {
        using PreviewImageLease lease = PreviewImageLease.Create(Extent(), [1, 2, 3, 4]);
        byte[] destination = new byte[4];
        lease.CopyTo(destination);

        lease.Dispose();

        CollectionAssert.AreEqual(new byte[] { 1, 2, 3, 4 }, destination);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(lease.RequireLive);
    }

    /// <summary>Simultaneously released operations permit a complete copy or untouched refusal, never a partial write.</summary>
    [TestMethod]
    public async Task CopyToAsyncWhenRetirementCompetesObservesOneWholeOutcomeAsync()
    {
        using PreviewImageLease lease = PreviewImageLease.Create(Extent(), [1, 2, 3, 4]);
        byte[] destination = [201, 201, 201, 201];
        TaskCompletionSource start = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task<bool> copying = CopyAfterAsync(lease, destination, start.Task);
        Task disposing = DisposeAfterAsync(lease, start.Task);

        start.SetResult();
        bool copied = await copying;
        await disposing;

        byte[] expected = copied ? [1, 2, 3, 4] : [201, 201, 201, 201];
        CollectionAssert.AreEqual(expected, destination);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(lease.RequireLive);
    }

    private static async Task<bool> CopyAfterAsync(PreviewImageLease lease, byte[] destination, Task start)
    {
        await start;
        try
        {
            lease.CopyTo(destination);
            return true;
        }
        catch (ObjectDisposedException)
        {
            return false;
        }
    }

    private static async Task DisposeAfterAsync(PreviewImageLease lease, Task start)
    {
        await start;
        lease.Dispose();
    }

    private static PreviewImageExtent Extent()
    {
        ImagePreviewLimits limits = Assert.IsInstanceOfType<ImagePreviewLimitsAccepted>(ImagePreviewLimits.Create(1, 1, 1)).Limits;
        return Assert.IsInstanceOfType<PreviewImageExtentAccepted>(PreviewImageExtent.Create(limits, 1, 1)).Extent;
    }
}
