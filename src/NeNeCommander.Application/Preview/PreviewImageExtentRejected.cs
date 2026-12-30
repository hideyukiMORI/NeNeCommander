namespace NeNeCommander.Application.Preview;

/// <summary>Indicates that the supplied numbers violate the image-preview extent contract.</summary>
public sealed record PreviewImageExtentRejected : PreviewImageExtentCreation
{
    private protected override void RestrictDerivation()
    {
    }

    internal PreviewImageExtentRejected()
    {
    }
}
