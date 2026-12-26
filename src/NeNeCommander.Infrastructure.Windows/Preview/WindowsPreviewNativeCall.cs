namespace NeNeCommander.Infrastructure.Windows.Preview;

internal abstract record WindowsPreviewNativeCall
{
    private WindowsPreviewNativeCall()
    {
    }

    internal static WindowsPreviewNativeCall CreateDecoder { get; } = new CreateDecoderCase();
    internal static WindowsPreviewNativeCall Initialize { get; } = new InitializeCase();
    internal static WindowsPreviewNativeCall FrameCount { get; } = new FrameCountCase();
    internal static WindowsPreviewNativeCall Frame { get; } = new FrameCase();
    internal static WindowsPreviewNativeCall Size { get; } = new SizeCase();
    internal static WindowsPreviewNativeCall PixelFormat { get; } = new PixelFormatCase();
    internal static WindowsPreviewNativeCall CopyPixels { get; } = new CopyPixelsCase();

    private sealed record CreateDecoderCase : WindowsPreviewNativeCall;
    private sealed record InitializeCase : WindowsPreviewNativeCall;
    private sealed record FrameCountCase : WindowsPreviewNativeCall;
    private sealed record FrameCase : WindowsPreviewNativeCall;
    private sealed record SizeCase : WindowsPreviewNativeCall;
    private sealed record PixelFormatCase : WindowsPreviewNativeCall;
    private sealed record CopyPixelsCase : WindowsPreviewNativeCall;
}
