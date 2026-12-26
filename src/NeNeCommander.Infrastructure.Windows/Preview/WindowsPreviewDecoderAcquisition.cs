namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed record WindowsPreviewDecoderAcquisition
{
    private WindowsPreviewDecoderAcquisition(int hresult, INativePreviewDecoder? decoder)
    {
        HResult = hresult;
        Decoder = decoder;
    }

    internal int HResult { get; }
    internal INativePreviewDecoder? Decoder { get; }

    internal static WindowsPreviewDecoderAcquisition Create(int hresult, INativePreviewDecoder? decoder)
    {
        return new WindowsPreviewDecoderAcquisition(hresult, decoder);
    }
}
