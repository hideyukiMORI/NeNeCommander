using System;

namespace NeNeCommander.Application.Preview;

internal static class PreviewTextInputCompatibility
{
    internal static void Require(ContentPreviewObservation observation, ContentPreviewText content)
    {
        long encoded = EncodedBytes(content);
        bool compatible = content.DisplayEnd is TextPreviewDisplayEndFull
            ? FullFits(observation, content, encoded)
            : TruncatedFits(observation, content, encoded);
        if (!compatible)
        {
            throw new ArgumentException("Text completion cannot arise from the admitted byte count.", nameof(content));
        }
    }
    private static bool FullFits(ContentPreviewObservation observation, ContentPreviewText content, long encoded)
    {
        return observation.End is ContentPreviewReadEof
            ? FullEofFits(observation.PayloadBytes, content, encoded)
            : FullCappedFits(observation.PayloadBytes, content, encoded);
    }
    private static bool FullEofFits(int bytes, ContentPreviewText content, long encoded)
    {
        return UsesUtf16(content) ? bytes == encoded + 2 : bytes == encoded + 3 || (!StartsWithBom(content) && bytes == encoded);
    }
    private static bool FullCappedFits(int bytes, ContentPreviewText content, long encoded)
    {
        if (content.Encoding is TextPreviewEncodingUtf16Le && content.Text.Length == 0 && bytes == 2)
        {
            return false;
        }
        long pendingCr = 0;
        if (content.Text.EndsWith('\r'))
        {
            pendingCr = UsesUtf16(content) ? 2 : 1;
        }
        long minimumPrefix = UsesUtf16(content) ? 2 : StartsWithBom(content) ? 3 : 0;
        // A capped prefix can withhold one CR plus up to three incomplete scalar bytes.
        // UTF-8 additionally has an optional three-byte BOM; UTF-16 has its required two-byte BOM.
        return bytes >= encoded + minimumPrefix + pendingCr && bytes <= encoded + 7;
    }
    private static bool TruncatedFits(ContentPreviewObservation observation, ContentPreviewText content, long encoded)
    {
        long prefix = UsesUtf16(content) ? 2 : StartsWithBom(content) ? 3 : 0;
        return (!UsesUtf16(content) || observation.End is not ContentPreviewReadEof || observation.PayloadBytes % 2 == 0) && observation.PayloadBytes >= encoded + prefix + OmittedBytes(observation, content);
    }
    private static int OmittedBytes(ContentPreviewObservation observation, ContentPreviewText content)
    {
        if (content.DisplayEnd is TextPreviewDisplayEndCharacters)
        {
            int units = content.Text.Length == observation.Policy.Text.MaximumCharacters ? 1 : 2;
            return UsesUtf16(content) ? units * 2 : units;
        }
        // NEL/LS/PS can flush a preceding CR and exceed the line cap in one UTF-16 unit.
        return UsesUtf16(content) || (observation.End is ContentPreviewReadByteCap && content.Text.EndsWith('\r')) ? 2 : 1;
    }
    private static bool UsesUtf16(ContentPreviewText content)
    {
        return content.Encoding is TextPreviewEncodingUtf16Le or TextPreviewEncodingUtf16Be;
    }
    private static bool StartsWithBom(ContentPreviewText content)
    {
        return content.Text.StartsWith('\uFEFF');
    }
    private static long EncodedBytes(ContentPreviewText content)
    {
        if (UsesUtf16(content))
        {
            return (long)content.Text.Length * 2;
        }
        long count = 0;
        foreach (char value in content.Text)
        {
            count += Utf8CodeUnitBytes(value);
        }
        return count;
    }
    private static int Utf8CodeUnitBytes(char value)
    {
        return value < 0x80 ? 1 : value < 0x800 || char.IsSurrogate(value) ? 2 : 3;
    }
}
