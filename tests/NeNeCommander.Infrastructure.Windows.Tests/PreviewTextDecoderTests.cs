using System;
using System.Text;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;
/// <summary>Retains strict whole-prefix text validation and independent display/read termination.</summary>
[TestClass]
public sealed class PreviewTextDecoderTests
{
    /// <summary>Invalid or unsupported tails cannot be hidden by an earlier display cap.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("6162FF", typeof(ContentPreviewTextInvalid))]
    [DataRow("616200", typeof(ContentPreviewTextBinary))]
    [DataRow("6162C080", typeof(ContentPreviewTextInvalid))]
    [DataRow("6162EDA080", typeof(ContentPreviewTextInvalid))]
    [DataRow("FFFE6100620000D8", typeof(ContentPreviewTextInvalid))]
    [DataRow("FEFF00610062DC00", typeof(ContentPreviewTextInvalid))]
    [DataRow("FFFE000061000000", typeof(ContentPreviewTextUnsupportedEncoding))]
    [DataRow("0000FEFF00000061", typeof(ContentPreviewTextUnsupportedEncoding))]
    public void DecodeValidatesBeyondDisplayLimit(string hex, Type expected)
    {
        ContentPreviewContent content = PreviewTestPolicy.Decode(Convert.FromHexString(hex), ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(characters: 1));
        Assert.IsInstanceOfType(content, expected);
    }

    /// <summary>All supported encodings retain exact complete scalar text.</summary>
    [TestMethod]
    [DataRow("UTF8")]
    [DataRow("UTF8BOM")]
    [DataRow("UTF16LE")]
    [DataRow("UTF16BE")]
    public void DecodePreservesCompleteText(string kind)
    {
        string expected = "a😀\r\nb内容";
        Encoding encoding = kind switch
        {
            "UTF16LE" => new UnicodeEncoding(false, true, true),
            "UTF16BE" => new UnicodeEncoding(true, true, true),
            _ => new UTF8Encoding(kind == "UTF8BOM", true)
        };
        byte[] bytes = [.. encoding.GetPreamble(), .. encoding.GetBytes(expected)];
        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(bytes, ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create()));
        Assert.AreEqual(expected, text.Text);
        Assert.AreEqual(TextPreviewDisplayEnd.Full, text.DisplayEnd);
    }

    /// <summary>Partial signatures and trailing scalar prefixes differ from final invalid bytes.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("EF")]
    [DataRow("EFBB")]
    [DataRow("FF")]
    [DataRow("FE")]
    [DataRow("FFFE00")]
    public void DecodeByteCapRetainsIncompleteSignature(string hex)
    {
        Assert.AreSame(ContentPreviewContent.IncompleteSignature, PreviewTestPolicy.Decode(Convert.FromHexString(hex), ContentPreviewReadEnd.ByteCap, PreviewTestPolicy.Create()));
    }

    /// <summary>Truncation never splits a surrogate pair or CRLF and does not skip validation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void DecodeKeepsScalarAndLineBoundaries()
    {
        byte[] bytes = Encoding.UTF8.GetBytes("a😀b");
        ContentPreviewText scalar = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(bytes, ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(characters: 2)));
        Assert.AreEqual("a", scalar.Text);
        Assert.AreEqual(TextPreviewDisplayEnd.Characters, scalar.DisplayEnd);
        ContentPreviewText lines = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(Encoding.UTF8.GetBytes("a\r\nb"), ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(lines: 1)));
        Assert.AreEqual("a", lines.Text);
        Assert.AreEqual(TextPreviewDisplayEnd.Lines, lines.DisplayEnd);
        ContentPreviewText partial = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode([0x61, 0xf0, 0x9f, 0x98], ContentPreviewReadEnd.ByteCap, PreviewTestPolicy.Create()));
        Assert.AreEqual("a", partial.Text);
        Assert.AreEqual(TextPreviewDisplayEnd.Full, partial.DisplayEnd);
        Assert.AreSame(ContentPreviewContent.TextInvalid, PreviewTestPolicy.Decode([0x61, 0xf0, 0x9f, 0x98], ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create()));
    }

    /// <summary>An already-cancelled interpreter has no content outcome.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void DecodeReturnsExplicitCancellation()
    {
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        _ = Assert.IsInstanceOfType<PreviewDecodeCancelled>(PreviewTextDecoder.Decode([0x61], ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(), cancellation.Token));
    }
}
