using System;
using System.Buffers.Binary;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace NeNeCommander.Infrastructure.Windows.Tests;
// Fixture generation retains the independent MSB/tableless CRC and PNG filter oracles from the accepted preview experiments.
internal static class PreviewPngSamples
{
    internal static byte[] Chunk(string name, byte[] body)
    {
        byte[] result = new byte[body.Length + 12];
        BinaryPrimitives.WriteInt32BigEndian(result, body.Length);
        Encoding.ASCII.GetBytes(name).CopyTo(result, 4);
        body.CopyTo(result, 8);
        uint crc = 0xffffffff;
        foreach (byte item in result.AsSpan(4, body.Length + 4))
        {
            uint reversed = 0;
            for (int bit = 0; bit < 8; bit++)
            {
                reversed = (reversed << 1) | (uint)((item >> bit) & 1);
            }

            crc ^= reversed << 24;
            for (int bit = 0; bit < 8; bit++)
            {
                crc = (crc << 1) ^ ((crc & 0x80000000) == 0 ? 0u : 0x04c11db7u);
            }
        }

        uint final = 0;
        for (int bit = 0; bit < 32; bit++)
        {
            final = (final << 1) | ((~crc >> bit) & 1);
        }

        BinaryPrimitives.WriteUInt32BigEndian(result.AsSpan(body.Length + 8), final);
        return result;
    }

    internal static byte[] Join(params byte[][] chunks)
    {
        return [137, 80, 78, 71, 13, 10, 26, 10, .. chunks.SelectMany(chunk => chunk)];
    }

    internal static byte[] Encode(byte[] header, byte[] compressed)
    {
        return Join(Chunk("IHDR", header), Chunk("IDAT", compressed), Chunk("IEND", []));
    }

    internal static byte[] Compress(byte[] raw)
    {
        using MemoryStream result = new();
        using (ZLibStream zlib = new(result, CompressionLevel.SmallestSize, true))
        {
            zlib.Write(raw);
        }

        return result.ToArray();
    }

    internal static byte[] Integers(params uint[] values)
    {
        byte[] bytes = new byte[values.Length * 4];
        for (int i = 0; i < values.Length; i++)
        {
            BinaryPrimitives.WriteUInt32BigEndian(bytes.AsSpan(i * 4), values[i]);
        }

        return bytes;
    }

    internal static PreviewPngFixture Create(int width, int height, int filter = 0, int channels = 4)
    {
        byte[] header = new byte[13], pixels = new byte[width * height * 4], source = new byte[width * height * channels];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = 8;
        header[9] = channels == 3 ? (byte)2 : (byte)6;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int at = ((y * width) + x) * 4;
                WriteExpectedPixel(pixels.AsSpan(at, 4), x, y, channels);
                pixels.AsSpan(at, channels).CopyTo(source.AsSpan(((y * width) + x) * channels));
            }
        }

        byte[] raw = Filter(source, width * channels, channels, filter);
        return PreviewPngFixture.Create(header, raw, pixels, Compress(raw));
    }

    private static void WriteExpectedPixel(Span<byte> pixel, int x, int y, int channels)
    {
        pixel[0] = (byte)(3 + (x * 17) + (channels == 3 ? y * 7 : 0));
        pixel[1] = (byte)(7 + (y * 23) + (channels == 3 ? x * 3 : 0));
        pixel[2] = (byte)(11 + x + (y * (channels == 3 ? 31 : 1)));
        pixel[3] = channels == 3 ? (byte)255 : (byte)((x * 7) + (y * 13) + 91);
    }

    private static byte[] Filter(byte[] source, int stride, int channels, int filter)
    {
        int height = source.Length / stride;
        byte[] raw = new byte[(stride + 1) * height];
        for (int y = 0; y < height; y++)
        {
            raw[y * (stride + 1)] = (byte)filter;
            for (int x = 0; x < stride; x++)
            {
                raw[(y * (stride + 1)) + x + 1] = FilterSample(x, y);
            }
        }

        return raw;

        byte FilterSample(int x, int y)
        {
            int at = (y * stride) + x;
            int left = x < channels ? 0 : source[at - channels];
            int above = y == 0 ? 0 : source[at - stride];
            int upperLeft = x < channels || y == 0 ? 0 : source[at - stride - channels];
            int predictor = Predict(filter, left, above, upperLeft);
            return unchecked((byte)(source[at] - predictor));
        }
    }

    private static int Predict(int filter, int left, int above, int upperLeft)
    {
        return filter switch
        {
            0 => 0,
            1 => left,
            2 => above,
            3 => (left + above) / 2,
            4 => Paeth(left, above, upperLeft),
            _ => 0
        };
    }

    private static int Paeth(int a, int b, int c)
    {
        int p = a + b - c, pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
        return pa <= pb && pa <= pc ? a : pb <= pc ? b : c;
    }
}
