using System;
using System.Threading;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal static class PreviewPngCrc
{
    internal static PreviewPngOutcome<uint> Calculate(ReadOnlySpan<byte> values, CancellationToken cancellationToken)
    {
        ReadOnlySpan<uint> table = [0x00000000u, 0x1db71064u, 0x3b6e20c8u, 0x26d930acu, 0x76dc4190u, 0x6b6b51f4u, 0x4db26158u, 0x5005713cu, 0xedb88320u, 0xf00f9344u, 0xd6d6a3e8u, 0xcb61b38cu, 0x9b64c2b0u, 0x86d3d2d4u, 0xa00ae278u, 0xbdbdf21cu];
        uint crc = 0xffffffff;
        for (int index = 0; index < values.Length; index++)
        {
            if ((index & 4095) == 0 && cancellationToken.IsCancellationRequested)
            {
                return PreviewPngOutcome<uint>.Cancelled;
            }

            crc ^= values[index];
            crc = (crc >> 4) ^ table[(int)(crc & 15)];
            crc = (crc >> 4) ^ table[(int)(crc & 15)];
        }

        return PreviewPngOutcome<uint>.Accepted(~crc);
    }
}
