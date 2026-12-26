using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Ensures unauthorised paths and over-budget observations never yield a usable prefix.</summary>
[TestClass]
public sealed class DescendantListingTests
{
    /// <summary>The exact count and total path budgets succeed, one additional unit refuses all rows.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow(10000, 100000)]
    [DataRow(8192, 4194304)]
    public void CaptureWhenBudgetExceededDiscardsAllRows(int count, int total)
    {
        WindowsLocalPath root = Parse(@"C:\scope");
        FileObjectIdentity identity = FileObjectIdentity.Create("identity");
        List<DescendantEntry> rows = [];
        int width = total / count;
        for (int index = 0; index < count; index++)
        {
            string name = index.ToString("D6", CultureInfo.InvariantCulture).PadRight(width, 'x');
            rows.Add(DescendantEntry.Create(root, Parse(root.CanonicalText + "\\" + name), identity, identity));
        }
        DescendantListing exact = DescendantListing.Capture(root, rows);
        Assert.AreEqual(SelectionResultStatus.Complete, exact.Status);
        Assert.HasCount(count, exact.Candidates);
        rows.Add(DescendantEntry.Create(root, Parse(@"C:\scope\z"), identity, identity));

        DescendantListing exceeded = DescendantListing.Capture(root, rows);

        Assert.AreEqual(SelectionResultStatus.TraversalLimit, exceeded.Status);
        Assert.HasCount(0, exceeded.Candidates);
    }

    /// <summary>A lexical sibling, duplicate path or mixed root identity cannot qualify a result.</summary>
    [TestMethod]
    public void CaptureWhenRootChangesRejectsUntrustedCandidates()
    {
        WindowsLocalPath root = Parse(@"C:\scope");
        FileObjectIdentity original = FileObjectIdentity.Create("original");
        FileObjectIdentity replacement = FileObjectIdentity.Create("replacement");
        DescendantEntry first = DescendantEntry.Create(root, Parse(@"C:\scope\a"), original, original);
        DescendantEntry second = DescendantEntry.Create(root, Parse(@"C:\scope\b"), replacement, original);

        _ = Assert.ThrowsExactly<ArgumentException>(() => DescendantEntry.Create(root, Parse(@"C:\scope2\a"), original, original));
        Assert.AreEqual(SelectionResultStatus.TraversalFailed, DescendantListing.Capture(root, [first, first]).Status);
        Assert.AreEqual(SelectionResultStatus.TraversalFailed, DescendantListing.Capture(root, [first, second]).Status);
        Assert.AreEqual(SelectionResultStatus.TraversalFailed, DescendantListing.Capture(Parse(@"C:\other"), [first]).Status);
    }

    /// <summary>Ambiguous Windows names cannot identify two independent focus targets.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenNamesDifferOnlyByCaseRejectsWholeSource()
    {
        WindowsLocalPath root = Parse(@"C:\scope");
        FileObjectIdentity origin = FileObjectIdentity.Create("root");
        DescendantEntry upper = DescendantEntry.Create(root, Parse(@"C:\scope\Folder\A.txt"), origin, FileObjectIdentity.Create("one"));
        DescendantEntry lower = DescendantEntry.Create(root, Parse(@"C:\scope\folder\a.txt"), origin, FileObjectIdentity.Create("two"));

        DescendantListing result = DescendantListing.Capture(root, [upper, lower]);

        Assert.AreEqual(SelectionResultStatus.TraversalFailed, result.Status);
        Assert.HasCount(0, result.Candidates);
    }

    /// <summary>A provider cannot publish more components than the native walk admits.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenProviderExceedsDepthRejectsEveryRow()
    {
        WindowsLocalPath root = Parse(@"C:\scope");
        FileObjectIdentity origin = FileObjectIdentity.Create("root");
        string path = root.CanonicalText + string.Concat(System.Linq.Enumerable.Repeat(@"\a", DescendantListing.MaximumDepth));
        DescendantEntry last = DescendantEntry.Create(root, Parse(path), origin, FileObjectIdentity.Create("last"));
        DescendantEntry extra = DescendantEntry.Create(root, Parse(path + @"\b"), origin, FileObjectIdentity.Create("extra"));

        Assert.AreEqual(SelectionResultStatus.Complete, DescendantListing.Capture(root, [last]).Status);
        DescendantListing refused = DescendantListing.Capture(root, [last, extra]);

        Assert.AreEqual(SelectionResultStatus.TraversalLimit, refused.Status);
        Assert.HasCount(0, refused.Candidates);
    }

    /// <summary>Use ordinal relative paths, independent of enumeration order or culture, before assigning ordinals.</summary>
    [TestMethod]
    public void CaptureWhenLeafLabelsTieOrdersByRelativePathBeforeAssigningOrdinals()
    {
        WindowsLocalPath root = Parse(@"C:\scope");
        FileObjectIdentity origin = FileObjectIdentity.Create("root");
        DescendantEntry first = DescendantEntry.Create(root, Parse(@"C:\scope\Z\same"), origin, FileObjectIdentity.Create("first"));
        DescendantEntry last = DescendantEntry.Create(root, Parse(@"C:\scope\a\same"), origin, FileObjectIdentity.Create("last"));

        DescendantListing listing = DescendantListing.Capture(root, [last, first]);

        Assert.HasCount(2, listing.Candidates);
        Assert.AreSame(first, Assert.IsInstanceOfType<DescendantSelectionCandidate>(listing.Candidates[0]).Entry);
        Assert.AreSame(last, Assert.IsInstanceOfType<DescendantSelectionCandidate>(listing.Candidates[1]).Entry);
        Assert.AreEqual(0, listing.Candidates[0].Ordinal);
        Assert.AreEqual(1, listing.Candidates[1].Ordinal);
    }

    /// <summary>Missing provider arguments and false success cannot produce a usable empty listing.</summary>
    [TestMethod]
    public void RefusedWhenReasonIsMissingOrCompleteRejectsInvalidState()
    {
        NullGuardAssertions.AssertStaticNullGuard(typeof(DescendantListing), nameof(DescendantListing.Refused), [null]);
        NullGuardAssertions.AssertStaticNullGuard(typeof(DescendantListing), nameof(DescendantListing.Capture), [null, Array.Empty<DescendantEntry>()]);
        NullGuardAssertions.AssertStaticNullGuard(typeof(DescendantListing), nameof(DescendantListing.Capture), [Parse(@"C:\scope"), null]);

        ArgumentException error = Assert.ThrowsExactly<ArgumentException>(() => DescendantListing.Refused(SelectionResultStatus.Complete));

        Assert.AreEqual("status", error.ParamName);
    }

    private static WindowsLocalPath Parse(string text)
    {
        return Assert.IsInstanceOfType<WindowsLocalPath>(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(text)).Path);
    }
}
