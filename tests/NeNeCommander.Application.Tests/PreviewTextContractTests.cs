using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves strict scalar syntax and observable display/byte facts through the public content factory.</summary>
[TestClass]
public sealed class PreviewTextContractTests
{
    /// <summary>Allowed controls, complete scalars and CRLF survive without normalization.</summary>
    [TestMethod]
    [DataRow("")]
    [DataRow("a")]
    [DataRow("é")]
    [DataRow("漢")]
    [DataRow("😀")]
    [DataRow("\t")]
    [DataRow("\r")]
    [DataRow("\n")]
    [DataRow("a\r\nb")]
    [DataRow("a\rb")]
    [DataRow("a\nb")]
    [DataRow("a\u0085b")]
    [DataRow("a\u2028b")]
    [DataRow("a\u2029b")]
    [DataRow("\u00A0")]
    public void FullUtf8PreservesExactDisplayAndEncodedByteCount(string text)
    {
        int bytes = Encoding.UTF8.GetByteCount(text);
        ContentPreviewReadObserved outcome = PreviewContractValues.Observe(text, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, bytes, ContentPreviewReadEnd.Eof);
        ContentPreviewText content = Assert.IsInstanceOfType<ContentPreviewText>(outcome.Content);
        Assert.AreEqual(text, content.Text);
        Assert.AreSame(TextPreviewEncoding.Utf8, content.Encoding);
        Assert.AreSame(TextPreviewDisplayEnd.Full, content.DisplayEnd);
        if (bytes > 0)
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe(text, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, bytes - 1, ContentPreviewReadEnd.Eof));
        }
    }

    /// <summary>Incomplete scalars and disallowed C0/C1 controls cannot become display content.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("a\0")]
    [DataRow("\u001F")]
    [DataRow("\u007F")]
    [DataRow("\u0084")]
    [DataRow("\u0086")]
    [DataRow("\u009F")]
    public void TextRejectsInvalidScalarsAndControls(string text)
    {
        _ = Assert.ThrowsExactly<ArgumentException>(() => ContentPreviewContent.Text(text, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full));
    }

    /// <summary>Constructs malformed UTF-16 at runtime so attribute metadata cannot replace isolated surrogates.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(0xD800, "")]
    [DataRow(0xDC00, "")]
    [DataRow(0xD800, "a")]
    public void TextRejectsInvalidScalarSequences(int codeUnit, string suffix)
    {
        string text = new((char)codeUnit, 1);
        text += suffix;
        Assert.AreEqual((char)codeUnit, text[0]);
        _ = Assert.ThrowsExactly<ArgumentException>(() => ContentPreviewContent.Text(text, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full));
    }

    /// <summary>UTF-16 display requires its two-byte BOM and exact complete code units.</summary>
    [TestMethod]
    [DataRow("")]
    [DataRow("a")]
    [DataRow("😀")]
    public void FullUtf16RequiresBomAndExactUnitBytes(string text)
    {
        int bytes = Encoding.Unicode.GetByteCount(text) + 2;
        foreach (TextPreviewEncoding encoding in new[] { TextPreviewEncoding.Utf16Le, TextPreviewEncoding.Utf16Be })
        {
            ContentPreviewReadObserved accepted = PreviewContractValues.Observe(text, encoding, TextPreviewDisplayEnd.Full, bytes, ContentPreviewReadEnd.Eof);
            Assert.AreSame(encoding, Assert.IsInstanceOfType<ContentPreviewText>(accepted.Content).Encoding);
            _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe(text, encoding, TextPreviewDisplayEnd.Full, bytes - 1, ContentPreviewReadEnd.Eof));
        }
    }

    /// <summary>Display limits count CRLF once, refuse surplus lines and retain scalar-safe character truncation.</summary>
    [TestMethod]
    public void ObservedEnforcesIndependentCharacterAndLogicalLineLimits()
    {
        _ = PreviewContractValues.Observe("a\r\nb", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 4, ContentPreviewReadEnd.Eof, characters: 4);
        _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe("abcde", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 5, ContentPreviewReadEnd.Eof, characters: 4));
        foreach (string text in new[] { "a\nb\nc", "a\r\nb\r\nc", "\u0085\u2028", "\u2029\r" })
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe(text, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, Encoding.UTF8.GetByteCount(text), ContentPreviewReadEnd.Eof));
        }
        _ = PreviewContractValues.Observe("abc", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, 16, ContentPreviewReadEnd.Eof, characters: 4);
        _ = PreviewContractValues.Observe("abcd", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, 16, ContentPreviewReadEnd.Eof, characters: 4);
        _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe("ab", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, 16, ContentPreviewReadEnd.Eof, characters: 4));
        _ = PreviewContractValues.Observe("a\nb", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, 16, ContentPreviewReadEnd.Eof);
        _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe("abc", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, 16, ContentPreviewReadEnd.Eof));
        _ = PreviewContractValues.Observe(string.Empty, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, 4, ContentPreviewReadEnd.Eof, characters: 1);
        _ = PreviewContractValues.Observe(string.Empty, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, 1, ContentPreviewReadEnd.Eof, lines: 1);
    }

    /// <summary>Supplies the twelve previously reproduced impossible trusted-producer combinations.</summary>
    public static IEnumerable<object[]> ImpossibleFacts()
    {
        return [
            ["a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, 1, 1, 2, ContentPreviewReadEnd.Eof],
            ["", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, 1, 1, 2, ContentPreviewReadEnd.Eof],
            ["a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 2, 8, 2, ContentPreviewReadEnd.Eof],
            ["a", TextPreviewEncoding.Utf16Le, TextPreviewDisplayEnd.Full, 5, 8, 2, ContentPreviewReadEnd.Eof],
            ["\uFEFF", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 3, 8, 2, ContentPreviewReadEnd.Eof],
            ["a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, 2, 1, 1, ContentPreviewReadEnd.Eof],
            ["a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 9, 8, 2, ContentPreviewReadEnd.ByteCap],
            ["a", TextPreviewEncoding.Utf16Be, TextPreviewDisplayEnd.Full, 10, 8, 2, ContentPreviewReadEnd.ByteCap],
            ["\r", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 1, 8, 2, ContentPreviewReadEnd.ByteCap],
            ["", TextPreviewEncoding.Utf16Le, TextPreviewDisplayEnd.Full, 2, 8, 2, ContentPreviewReadEnd.ByteCap],
            ["\uFEFF", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, 4, 1, 2, ContentPreviewReadEnd.Eof],
            ["\r", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, 2, 8, 2, ContentPreviewReadEnd.ByteCap],
        ];
    }

    /// <summary>False completeness, missing omitted bytes and impossible capped tails stay refused.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DynamicData(nameof(ImpossibleFacts))]
    public void ObservedRejectsImpossibleProducerFacts(string text, TextPreviewEncoding encoding,
        TextPreviewDisplayEnd display, int bytes, int characters, int lines, ContentPreviewReadEnd end)
    {
        _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe(text, encoding, display, bytes, end, characters, lines));
    }

    /// <summary>Full display can end before input EOF, including the seven-byte BOM/CR/incomplete-scalar tail.</summary>
    [TestMethod]
    public void CappedFullDisplayPreservesAdmittedTailBoundaries()
    {
        _ = PreviewContractValues.Observe("bounded", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 7, ContentPreviewReadEnd.ByteCap);
        _ = PreviewContractValues.Observe("\uFEFF", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 6, ContentPreviewReadEnd.Eof);
        _ = PreviewContractValues.Observe("a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 4, ContentPreviewReadEnd.Eof);
        _ = PreviewContractValues.Observe("a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 8, ContentPreviewReadEnd.ByteCap);
        _ = PreviewContractValues.Observe("\uFEFF", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 10, ContentPreviewReadEnd.ByteCap);
        _ = PreviewContractValues.Observe("\r", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, 8, ContentPreviewReadEnd.ByteCap);
        foreach (TextPreviewEncoding encoding in new[] { TextPreviewEncoding.Utf16Le, TextPreviewEncoding.Utf16Be })
        {
            _ = PreviewContractValues.Observe("a", encoding, TextPreviewDisplayEnd.Full, 9, ContentPreviewReadEnd.ByteCap);
            _ = PreviewContractValues.Observe("\r", encoding, TextPreviewDisplayEnd.Full, 9, ContentPreviewReadEnd.ByteCap);
            _ = PreviewContractValues.Observe("a", encoding, TextPreviewDisplayEnd.Characters, 6, ContentPreviewReadEnd.Eof, characters: 1);
            _ = PreviewContractValues.Observe("", encoding, TextPreviewDisplayEnd.Characters, 6, ContentPreviewReadEnd.Eof, characters: 1);
            _ = PreviewContractValues.Observe("\r", encoding, TextPreviewDisplayEnd.Lines, 6, ContentPreviewReadEnd.ByteCap);
            _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe("a", encoding, TextPreviewDisplayEnd.Characters, 7, ContentPreviewReadEnd.Eof, characters: 1));
        }
        _ = PreviewContractValues.Observe("\r", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, 3, ContentPreviewReadEnd.ByteCap);
        _ = PreviewContractValues.Observe("\uFEFF", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, 7, ContentPreviewReadEnd.Eof, characters: 1);
    }
}
