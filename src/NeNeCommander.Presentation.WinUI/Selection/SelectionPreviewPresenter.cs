using System;
using System.Globalization;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Presentation.WinUI.Selection;

// Read completion and display truncation remain independent, even when the read reached EOF.
internal static class SelectionPreviewPresenter
{
    internal static SelectionPreviewCaption Present(SelectionPreviewObservation observation, Func<string, string> localize)
    {
        ArgumentNullException.ThrowIfNull(observation);
        ArgumentNullException.ThrowIfNull(localize);
        return observation switch
        {
            SelectionPreviewAbsent => new SelectionPreviewCaption(string.Empty, string.Empty, string.Empty),
            SelectionPreviewWaiting => Notice("PreviewWaiting", localize),
            SelectionPreviewWorkerFailed => Notice("PreviewWorkerFailed", localize),
            SelectionPreviewText text => new SelectionPreviewCaption(
                string.Format(CultureInfo.InvariantCulture, localize("PreviewTextFormat"), localize(EncodingKey(text.Text.Encoding))),
                ReadNotice(text.Read, localize), localize(DisplayKey(text.Text.DisplayEnd))),
            SelectionPreviewImage image => new SelectionPreviewCaption(
                string.Format(CultureInfo.InvariantCulture, localize("PreviewImageFormat"), image.Extent.Width, image.Extent.Height),
                ReadNotice(image.Read, localize), string.Empty),
            SelectionPreviewRefused refused => new SelectionPreviewCaption(
                localize(RefusalKey(refused.Content)), ReadNotice(refused.Read, localize), string.Empty),
            SelectionPreviewNotApplicable refused => Notice(TargetKey(refused.Reason), localize),
            SelectionPreviewRejected rejected => Notice(FailureKey(rejected.Failure), localize),
            _ => throw new InvalidOperationException("Unknown preview observation.")
        };
    }

    private static SelectionPreviewCaption Notice(string key, Func<string, string> localize)
    {
        return new SelectionPreviewCaption(localize(key), string.Empty, string.Empty);
    }

    private static string ReadNotice(ContentPreviewObservation read, Func<string, string> localize)
    {
        string key = read.End switch
        {
            ContentPreviewReadEof => "PreviewReadEofFormat",
            ContentPreviewReadByteCap => "PreviewReadCapFormat",
            _ => throw new InvalidOperationException("Unknown preview read end.")
        };
        return string.Format(CultureInfo.InvariantCulture, localize(key), read.PayloadBytes);
    }

    private static string EncodingKey(TextPreviewEncoding encoding)
    {
        return encoding switch
        {
            TextPreviewEncodingUtf8 => "PreviewEncodingUtf8",
            TextPreviewEncodingUtf16Le => "PreviewEncodingUtf16Le",
            TextPreviewEncodingUtf16Be => "PreviewEncodingUtf16Be",
            _ => throw new InvalidOperationException("Unknown preview text encoding.")
        };
    }

    private static string DisplayKey(TextPreviewDisplayEnd end)
    {
        return end switch
        {
            TextPreviewDisplayEndFull => "PreviewDisplayFull",
            TextPreviewDisplayEndCharacters => "PreviewDisplayCharacters",
            TextPreviewDisplayEndLines => "PreviewDisplayLines",
            _ => throw new InvalidOperationException("Unknown preview display end.")
        };
    }

    private static string RefusalKey(ContentPreviewContent content)
    {
        return content switch
        {
            ContentPreviewIncompleteSignature => "PreviewIncompleteSignature",
            ContentPreviewTextInvalid => "PreviewTextInvalid",
            ContentPreviewTextBinary => "PreviewTextBinary",
            ContentPreviewTextUnsupportedEncoding => "PreviewTextUnsupportedEncoding",
            ContentPreviewImageInputLimit => "PreviewImageInputLimit",
            ContentPreviewImageInvalid => "PreviewImageInvalid",
            ContentPreviewImageUnadmitted => "PreviewImageUnadmitted",
            ContentPreviewImageDimensionLimit => "PreviewImageDimensionLimit",
            ContentPreviewImagePixelLimit => "PreviewImagePixelLimit",
            ContentPreviewImageChunkLimit => "PreviewImageChunkLimit",
            ContentPreviewImageDecoderRefused => "PreviewImageDecoderRefused",
            ContentPreviewImageMismatch => "PreviewImageMismatch",
            _ => throw new InvalidOperationException("Unknown preview content refusal.")
        };
    }

    private static string TargetKey(ContentPreviewTargetReason reason)
    {
        return reason == ContentPreviewTargetReason.Root ? "PreviewTargetRoot"
            : reason == ContentPreviewTargetReason.Directory ? "PreviewTargetDirectory"
            : reason == ContentPreviewTargetReason.ExcludedPath ? "PreviewTargetExcluded"
            : throw new InvalidOperationException("Unknown preview target refusal.");
    }

    private static string FailureKey(FileOperationFailureKind failure)
    {
        return failure switch
        {
            _ when failure == FileOperationFailureKind.AccessDenied => "PreviewAccessDenied",
            _ when failure == FileOperationFailureKind.NotFound => "PreviewNotFound",
            _ when failure == FileOperationFailureKind.ProviderUnavailable => "PreviewProviderUnavailable",
            _ when failure == FileOperationFailureKind.IdentityChanged => "PreviewIdentityChanged",
            _ => "PreviewReadFailed"
        };
    }
}
