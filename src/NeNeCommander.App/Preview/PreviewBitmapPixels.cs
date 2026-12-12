using NeNeCommander.Application.Preview;

namespace NeNeCommander.App.Preview;

// SoftwareBitmapSource requires premultiplied BGRA; the neutral owner remains straight RGBA.
internal static class PreviewBitmapPixels
{
    internal static byte[] CopyPremultipliedBgra(PreviewImageLease pixels)
    {
        byte[] copy = new byte[pixels.ByteLength];
        pixels.CopyTo(copy);
        for (int offset = 0; offset < copy.Length; offset += 4)
        {
            int red = copy[offset];
            int green = copy[offset + 1];
            int blue = copy[offset + 2];
            int alpha = copy[offset + 3];
            if (alpha == 255)
            {
                copy[offset] = (byte)blue;
                copy[offset + 2] = (byte)red;
                continue;
            }
            copy[offset] = (byte)(((blue * alpha) + 127) / 255);
            copy[offset + 1] = (byte)(((green * alpha) + 127) / 255);
            copy[offset + 2] = (byte)(((red * alpha) + 127) / 255);
        }
        return copy;
    }
}
