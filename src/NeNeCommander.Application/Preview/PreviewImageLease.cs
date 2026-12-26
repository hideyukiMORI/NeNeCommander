using System;
using System.Threading;

namespace NeNeCommander.Application.Preview;

/// <summary>Owns a private RGBA8 copy until disposal; aliases share this one lifetime.</summary>
public sealed class PreviewImageLease : IDisposable
{
    private readonly Lock _gate = new();
    private byte[]? _pixels;

    private PreviewImageLease(PreviewImageExtent extent, byte[] pixels)
    {
        Extent = extent;
        _pixels = pixels;
    }

    /// <summary>Gets immutable extent facts, which remain descriptive after disposal.</summary>
    public PreviewImageExtent Extent { get; }

    /// <summary>Gets the exact copy size; it does not report whether ownership is still live.</summary>
    public int ByteLength => Extent.ByteLength;

    /// <summary>Copies the exact caller-supplied straight RGBA8 bytes into a new private owner.</summary>
    /// <param name="extent">Validated extent matching the bytes.</param>
    /// <param name="pixels">Caller-owned bytes, never retained as mutable backing storage.</param>
    /// <returns>The sole new lease owner; later record/reference copies alias this same lifetime.</returns>
    /// <exception cref="ArgumentException">The supplied byte count differs from the extent.</exception>
    public static PreviewImageLease Create(PreviewImageExtent extent, ReadOnlySpan<byte> pixels)
    {
        ArgumentNullException.ThrowIfNull(extent);
        return pixels.Length != extent.ByteLength
            ? throw new ArgumentException("Exact RGBA extent bytes are required.", nameof(pixels))
            : new PreviewImageLease(extent, pixels.ToArray());
    }

    /// <summary>Copies all pixels before concurrent disposal, or refuses without writing after disposal.</summary>
    /// <param name="destination">Caller-owned storage of exactly ByteLength bytes.</param>
    /// <exception cref="ObjectDisposedException">Ownership has retired, regardless of destination length.</exception>
    /// <exception cref="ArgumentException">The live lease received a destination of a different size.</exception>
    public void CopyTo(Span<byte> destination)
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_pixels is null, this);
            if (destination.Length != ByteLength)
            {
                throw new ArgumentException("An exact destination is required.", nameof(destination));
            }
            _pixels.AsSpan().CopyTo(destination);
        }
    }

    internal void RequireLive()
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_pixels is null, this);
        }
    }

    /// <summary>Retires the private reference once; existing consumer copies remain caller-owned.</summary>
    public void Dispose()
    {
        lock (_gate)
        {
            _pixels = null;
        }
    }
}
