using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Preview;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves shipped captions keep read limits, display limits and refusal facts distinct.</summary>
[TestClass]
public sealed class SelectionPreviewPresenterTests
{
    /// <summary>EOF does not erase display truncation; a full display does not imply EOF.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public void PresentWhenReadAndDisplayEndsVaryPreservesIndependentFacts(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        TextPreviewDisplayEnd[] ends = [TextPreviewDisplayEnd.Full, TextPreviewDisplayEnd.Characters, TextPreviewDisplayEnd.Lines];
        TextPreviewEncoding[] encodings = [TextPreviewEncoding.Utf8, TextPreviewEncoding.Utf16Le, TextPreviewEncoding.Utf16Be];
        string[] encodingNames = ["UTF-8", "UTF-16 LE", "UTF-16 BE"];
        foreach (TextPreviewDisplayEnd end in ends)
        {
            for (int index = 0; index < encodings.Length; index++)
            {
                ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(
                    ContentPreviewContent.Text("A\r\nB", encodings[index], end));
                SelectionPreviewCaption eof = SelectionPreviewPresenter.Present(new SelectionPreviewText(text, Read(ContentPreviewReadEnd.Eof)), catalog.Get);
                SelectionPreviewCaption capped = SelectionPreviewPresenter.Present(new SelectionPreviewText(text, Read(ContentPreviewReadEnd.ByteCap)), catalog.Get);

                Assert.Contains(encodingNames[index], eof.Title);
                Assert.AreEqual(eof.Title, capped.Title);
                Assert.AreEqual(eof.DisplayNotice, capped.DisplayNotice);
                Assert.AreNotEqual(eof.ReadNotice, capped.ReadNotice);
                Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, catalog.Get("PreviewReadEofFormat"), 512), eof.ReadNotice);
                Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, catalog.Get("PreviewReadCapFormat"), 1024), capped.ReadNotice);
                string displayKey = end == TextPreviewDisplayEnd.Full ? "PreviewDisplayFull"
                    : end == TextPreviewDisplayEnd.Characters ? "PreviewDisplayCharacters" : "PreviewDisplayLines";
                Assert.AreEqual(catalog.Get(displayKey), eof.DisplayNotice);
                Assert.AreEqual("A\r\nB", text.Text);
            }
        }
    }

    /// <summary>Every interpreter refusal is translated distinctly without a partial-content claim.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public void PresentWhenContentRefusedUsesDistinctTranslatedReasons(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        HashSet<string> titles = new(StringComparer.Ordinal);
        foreach (object[] row in SelectionObservationTests.Refusals())
        {
            ContentPreviewContent content = Assert.IsInstanceOfType<ContentPreviewContent>(row[0]);
            ContentPreviewObservation read = Read(content is ContentPreviewImageInputLimit ? ContentPreviewReadEnd.ByteCap : ContentPreviewReadEnd.Eof);
            SelectionPreviewCaption caption = SelectionPreviewPresenter.Present(SelectionPreviewRefused.Create(content, read), catalog.Get);

            Assert.IsFalse(string.IsNullOrWhiteSpace(caption.Title));
            Assert.IsTrue(titles.Add(caption.Title));
            Assert.IsFalse(string.IsNullOrWhiteSpace(caption.ReadNotice));
            Assert.AreEqual(string.Empty, caption.DisplayNotice);
            Assert.DoesNotContain(content.GetType().Name, caption.Title);
        }
        Assert.HasCount(12, titles);
    }

    /// <summary>Targets and filesystem refusals do not acquire byte-read claims or exception details.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public void PresentWhenReadUnavailableHasNoReadOrDisplayClaim(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        HashSet<string> targets = new(StringComparer.Ordinal);
        ContentPreviewTargetReason[] reasons = [ContentPreviewTargetReason.Root,
            ContentPreviewTargetReason.Directory, ContentPreviewTargetReason.ExcludedPath];
        foreach (ContentPreviewTargetReason reason in reasons)
        {
            SelectionPreviewCaption caption = SelectionPreviewPresenter.Present(new SelectionPreviewNotApplicable(reason), catalog.Get);
            Assert.IsTrue(targets.Add(caption.Title));
            Assert.AreEqual(string.Empty, caption.ReadNotice);
            Assert.AreEqual(string.Empty, caption.DisplayNotice);
        }
        FileOperationFailureKind[] failures = [FileOperationFailureKind.AccessDenied, FileOperationFailureKind.NotFound,
            FileOperationFailureKind.ProviderUnavailable, FileOperationFailureKind.IdentityChanged, FileOperationFailureKind.Inspection,
            FileOperationFailureKind.Reentrant, FileOperationFailureKind.Conflict, FileOperationFailureKind.Copy,
            FileOperationFailureKind.Move, FileOperationFailureKind.Verification, FileOperationFailureKind.Delete, FileOperationFailureKind.ConfirmationRequired];
        HashSet<string> titles = new(StringComparer.Ordinal);
        foreach (FileOperationFailureKind failure in failures)
        {
            SelectionPreviewCaption caption = SelectionPreviewPresenter.Present(new SelectionPreviewRejected(failure), catalog.Get);
            Assert.IsFalse(string.IsNullOrWhiteSpace(caption.Title));
            _ = titles.Add(caption.Title);
            Assert.AreEqual(string.Empty, caption.ReadNotice);
            Assert.AreEqual(string.Empty, caption.DisplayNotice);
            Assert.DoesNotContain(failure.GetType().Name, caption.Title);
        }
        Assert.HasCount(5, titles);
    }

    /// <summary>Absence invokes no resource lookup and waiting cannot display a completed-read caption.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public void PresentWhenNoContentKeepsAbsenceWaitingAndDefectDistinct(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        SelectionPreviewCaption absent = SelectionPreviewPresenter.Present(new SelectionPreviewAbsent(),
            _ => throw new InvalidOperationException("Absent content must not resolve text."));
        SelectionPreviewCaption waiting = SelectionPreviewPresenter.Present(new SelectionPreviewWaiting(), catalog.Get);
        SelectionPreviewCaption failed = SelectionPreviewPresenter.Present(new SelectionPreviewWorkerFailed(), catalog.Get);

        Assert.AreEqual(string.Empty, absent.Title);
        Assert.AreEqual(string.Empty, absent.ReadNotice);
        Assert.AreEqual(string.Empty, absent.DisplayNotice);
        Assert.AreEqual(catalog.Get("PreviewWaiting"), waiting.Title);
        Assert.AreEqual(catalog.Get("PreviewWorkerFailed"), failed.Title);
        Assert.AreNotEqual(waiting.Title, failed.Title);
        Assert.AreEqual(string.Empty, waiting.ReadNotice);
        Assert.AreEqual(string.Empty, failed.ReadNotice);
        Assert.AreEqual(string.Empty, waiting.DisplayNotice);
        Assert.AreEqual(string.Empty, failed.DisplayNotice);
    }

    /// <summary>Image dimensions come from immutable facts and later localization leaves old captions unchanged.</summary>
    [TestMethod]
    public void PresentWhenLanguageChangesUsesCurrentCatalogWithoutRetainingResources()
    {
        ContentPreviewObservation read = Read(ContentPreviewReadEnd.Eof);
        PreviewImageExtent extent = Assert.IsInstanceOfType<PreviewImageExtentAccepted>(
            PreviewImageExtent.Create(read.Policy.Image, 7, 11)).Extent;
        SelectionPreviewImage image = new(extent, read);
        SelectionPreviewCaption english = SelectionPreviewPresenter.Present(image, PresentationResourceCatalog.English.Get);
        string saved = english.Title;
        PresentationResourceCatalog japanese = new("ja-JP");
        SelectionPreviewCaption translated = SelectionPreviewPresenter.Present(image, japanese.Get);

        Assert.AreEqual("Image preview: 7 × 11 pixels", english.Title);
        Assert.AreEqual("画像プレビュー: 7 × 11 ピクセル", translated.Title);
        Assert.AreEqual(saved, english.Title);
        Assert.AreEqual(string.Empty, translated.DisplayNotice);
        Assert.AreSame(extent, image.Extent);
    }

    /// <summary>Empty capped text describes only the display limit, without claiming that the file is empty or complete.</summary>
    [TestMethod]
    public void PresentWhenCappedTextHasNoCompleteScalarDoesNotClaimAnEmptyFile()
    {
        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(
            ContentPreviewContent.Text(string.Empty, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full));
        SelectionPreviewCaption caption = SelectionPreviewPresenter.Present(
            new SelectionPreviewText(text, Read(ContentPreviewReadEnd.ByteCap, 1)), PresentationResourceCatalog.English.Get);

        Assert.AreEqual("Text preview (UTF-8)", caption.Title);
        Assert.AreEqual("The display limit did not shorten the text.", caption.DisplayNotice);
        Assert.AreEqual("Read limit reached. Bytes read: 1; more data was observed.", caption.ReadNotice);
    }

    private static ContentPreviewObservation Read(ContentPreviewReadEnd end, int maximumInputBytes = 1024)
    {
        TextPreviewLimits text = Assert.IsInstanceOfType<TextPreviewLimitsAccepted>(TextPreviewLimits.Create(128, 16)).Limits;
        ImagePreviewLimits image = Assert.IsInstanceOfType<ImagePreviewLimitsAccepted>(ImagePreviewLimits.Create(16, 256, 16)).Limits;
        ContentPreviewPolicy policy = Assert.IsInstanceOfType<ContentPreviewPolicyAccepted>(ContentPreviewPolicy.Create(maximumInputBytes, text, image)).Policy;
        ContentPreviewReadRequest request = ContentPreviewReadRequest.Create(DualPaneTestContext.ParsePath(@"C:\preview.txt"), policy);
        int payload = end == ContentPreviewReadEnd.Eof ? Math.Min(512, maximumInputBytes) : maximumInputBytes;
        int observed = end == ContentPreviewReadEnd.Eof ? payload : payload + 1;
        return Assert.IsInstanceOfType<ContentPreviewObservationAccepted>(
            ContentPreviewObservation.Create(request, payload, observed, end)).Observation;
    }
}
