using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Distinguishes completable UTF-16BE read-cap prefixes from intrinsically invalid bytes.</summary>
[TestClass]
public sealed class PreviewTextPrefixTests
{
    /// <summary>A read cap retains only complete scalars when the final bytes could still form valid text.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("0061", "a")]
    [DataRow("006100", "a")]
    [DataRow("0061D7", "a")]
    [DataRow("0061D8", "a")]
    [DataRow("0061DB", "a")]
    [DataRow("0061E0", "a")]
    [DataRow("0061D800", "a")]
    [DataRow("0061D800DC", "a")]
    [DataRow("0061DBFFDF", "a")]
    [DataRow("0061D800DC00", "a\U00010000")]
    public void DecodeWhenBigEndianPrefixCanCompleteRetainsExactCompleteText(string payload, string expected)
    {
        byte[] bytes = Convert.FromHexString("FEFF" + payload);

        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(bytes, ContentPreviewReadEnd.ByteCap, PreviewTestPolicy.Create()));

        Assert.AreEqual(expected, text.Text);
        Assert.AreSame(TextPreviewEncoding.Utf16Be, text.Encoding);
        Assert.AreSame(TextPreviewDisplayEnd.Full, text.DisplayEnd);
    }

    /// <summary>A byte cap cannot excuse a low-surrogate prefix without a high surrogate, or an incompatible successor.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("0061DC")]
    [DataRow("0061DF")]
    [DataRow("0061D800DB")]
    [DataRow("0061DBFFE0")]
    [DataRow("0061D80000")]
    public void DecodeWhenBigEndianPrefixCannotCompleteRejectsAllText(string payload)
    {
        byte[] bytes = Convert.FromHexString("FEFF" + payload);

        ContentPreviewContent content = PreviewTestPolicy.Decode(bytes, ContentPreviewReadEnd.ByteCap, PreviewTestPolicy.Create());

        Assert.AreSame(ContentPreviewContent.TextInvalid, content);
    }

    /// <summary>The same incomplete bytes become invalid at real EOF rather than accepted as complete text.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("006100")]
    [DataRow("0061D8")]
    [DataRow("0061D800")]
    [DataRow("0061D800DC")]
    public void DecodeWhenBigEndianPrefixEndsAtEofRejectsIncompleteScalar(string payload)
    {
        byte[] bytes = Convert.FromHexString("FEFF" + payload);

        ContentPreviewContent content = PreviewTestPolicy.Decode(bytes, ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create());

        Assert.AreSame(ContentPreviewContent.TextInvalid, content);
    }
}
