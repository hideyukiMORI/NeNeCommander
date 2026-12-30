using System;
using System.Text;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class PreviewTextEncoding
{
    private PreviewTextEncoding(Encoding decoder, TextPreviewEncoding encoding, int prefixLength)
    {
        Decoder = decoder.GetDecoder();
        Encoding = encoding;
        PrefixLength = prefixLength;
    }

    internal Decoder Decoder { get; }
    internal TextPreviewEncoding Encoding { get; }
    internal int PrefixLength { get; }

    internal static PreviewTextEncoding Detect(ReadOnlySpan<byte> bytes)
    {
        if (bytes.StartsWith(new byte[] { 0xff, 0xfe }))
        {
            return new PreviewTextEncoding(new UnicodeEncoding(false, false, true), TextPreviewEncoding.Utf16Le, 2);
        }

        if (bytes.StartsWith(new byte[] { 0xfe, 0xff }))
        {
            return new PreviewTextEncoding(new UnicodeEncoding(true, false, true), TextPreviewEncoding.Utf16Be, 2);
        }

        int prefix = bytes.StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) ? 3 : 0;
        return new PreviewTextEncoding(new UTF8Encoding(false, true), TextPreviewEncoding.Utf8, prefix);
    }
}
