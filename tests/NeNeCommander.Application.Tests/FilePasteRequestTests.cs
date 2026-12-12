using System;
using System.Globalization;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves application admission independently of native file-list decoding.</summary>
[TestClass]
public sealed class FilePasteRequestTests
{
    private static readonly FileSystemPath Destination = GatewayTestContext.ParsePath(@"D:\target");

    /// <summary>Only a transfer with a complete ordered source list is admissible.</summary>
    [TestMethod]
    public void CreateWhenOfferIsInvalidRefusesBeforeRequestCreation()
    {
        Assert.AreSame(FilePasteRequest.InvalidOffer, FilePasteRequest.Create([], OperationKind.Move, Destination));
        Assert.AreSame(FilePasteRequest.InvalidOffer, FilePasteRequest.Create([@"C:\a"], OperationKind.Delete, Destination));
        Assert.AreSame(FilePasteRequest.InvalidOffer, FilePasteRequest.Create([@"C:\a", "relative"], OperationKind.Copy, Destination));
        AssertRejected([@"C:\a", @"D:\"], FileOperationRequestFailureKind.SourceIsRoot);
        AssertRejected([@"C:\a", @"c:\A"], FileOperationRequestFailureKind.DuplicateSource);
        AssertRejected([@"d:\TARGET"], FileOperationRequestFailureKind.DestinationIsSource);
    }

    /// <summary>At the count limit every name is captured. Additional names cause whole-offer refusal.</summary>
    [TestMethod]
    public void CreateWhenItemLimitIsReachedFreezesAllNamesInOrder()
    {
        string[] names = [.. Enumerable.Range(0, 4096).Select(index => @"C:\" + index.ToString(CultureInfo.InvariantCulture))];
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            FilePasteRequest.Create(names, OperationKind.Move, Destination));
        MoveRequest move = Assert.IsInstanceOfType<MoveRequest>(accepted.Request);

        Assert.AreSame(FilePasteRequest.InvalidOffer, FilePasteRequest.Create([.. names, @"C:\extra"], OperationKind.Move, Destination));
        Array.Clear(names);
        Assert.HasCount(4096, move.Sources);
        Assert.AreEqual(@"C:\0", move.Sources[0].CanonicalText);
        Assert.AreEqual(@"C:\4095", move.Sources[^1].CanonicalText);
        Assert.AreSame(Destination, move.Destination);
    }

    /// <summary>Reject missing required arguments before any domain parsing.</summary>
    [TestMethod]
    public void CreateWhenArgumentsAreAbsentGuardsEachBoundary()
    {
        string[] names = [@"C:\source"];
        NullGuardAssertions.AssertStaticNullGuard(typeof(FilePasteRequest), nameof(FilePasteRequest.Create), [null, OperationKind.Copy, Destination]);
        NullGuardAssertions.AssertStaticNullGuard(typeof(FilePasteRequest), nameof(FilePasteRequest.Create), [names, null, Destination]);
        NullGuardAssertions.AssertStaticNullGuard(typeof(FilePasteRequest), nameof(FilePasteRequest.Create), [Array.Empty<string>(), OperationKind.Copy, null]);
    }

    /// <summary>Copy must never produce a request that can remove a source.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public void CreateWhenCopyRequestedCannotUpgradeToMove()
    {
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            FilePasteRequest.Create([@"C:\source"], OperationKind.Copy, Destination));

        CopyRequest copy = Assert.IsInstanceOfType<CopyRequest>(accepted.Request);
        Assert.AreSame(Destination, copy.Destination);
        Assert.AreEqual(@"C:\source", copy.Sources[0].CanonicalText);
    }

    private static void AssertRejected(string[] names, FileOperationRequestFailureKind reason)
    {
        FileOperationRequestRejected rejected = Assert.IsInstanceOfType<FileOperationRequestRejected>(
            FilePasteRequest.Create(names, OperationKind.Copy, Destination));
        Assert.AreSame(reason, rejected.Kind);
    }
}
