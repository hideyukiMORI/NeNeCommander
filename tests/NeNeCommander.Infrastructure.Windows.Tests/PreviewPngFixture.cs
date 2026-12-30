namespace NeNeCommander.Infrastructure.Windows.Tests;

internal sealed record PreviewPngFixture
{
    private PreviewPngFixture(byte[] header, byte[] raw, byte[] pixels, byte[] compressed)
    {
        Header = header;
        Raw = raw;
        Pixels = pixels;
        Compressed = compressed;
    }

    internal byte[] Header { get; }
    internal byte[] Raw { get; }
    internal byte[] Pixels { get; }
    internal byte[] Compressed { get; }
    internal byte[] Encoded => PreviewPngSamples.Encode(Header, Compressed);

    internal static PreviewPngFixture Create(byte[] header, byte[] raw, byte[] pixels, byte[] compressed)
    {
        return new PreviewPngFixture(header, raw, pixels, compressed);
    }
}
