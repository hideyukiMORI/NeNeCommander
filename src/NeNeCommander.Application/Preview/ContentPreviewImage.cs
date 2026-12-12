namespace NeNeCommander.Application.Preview;

/// <summary>References one image lease; record copies alias its lifetime rather than creating another owner.</summary>
public sealed record ContentPreviewImage : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewImage(PreviewImageLease lease)
    {
        Lease = lease;
    }
    /// <summary>Gets the sole lease; ownership transfer follows the read task, not record copying.</summary>
    public PreviewImageLease Lease { get; }
    /// <summary>Gets extent facts from the lease, never from a separate inconsistent size.</summary>
    public PreviewImageExtent Extent => Lease.Extent;
}
