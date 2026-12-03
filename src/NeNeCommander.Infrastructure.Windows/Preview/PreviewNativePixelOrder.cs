using System;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal abstract record PreviewNativePixelOrder
{
    private PreviewNativePixelOrder()
    {
    }

    internal static PreviewNativePixelOrder RedFirst { get; } = new RedFirstCase();
    internal static PreviewNativePixelOrder BlueFirst { get; } = new BlueFirstCase();
    internal static PreviewNativePixelOrder Unadmitted { get; } = new UnadmittedCase();

    internal static PreviewNativePixelOrder Observe(Guid format, PreviewPngShape shape)
    {
        Guid red = shape.PixelBytes == 3 ? new Guid("6fddc324-4e03-4bfe-b185-3d77768dc90d") : new Guid("f5c7ad2d-6a8d-43dd-a7a8-a29935261ae9");
        Guid blue = shape.PixelBytes == 3 ? new Guid("6fddc324-4e03-4bfe-b185-3d77768dc90c") : new Guid("6fddc324-4e03-4bfe-b185-3d77768dc90f");
        return format == red ? RedFirst : format == blue ? BlueFirst : Unadmitted;
    }

    private sealed record RedFirstCase : PreviewNativePixelOrder;
    private sealed record BlueFirstCase : PreviewNativePixelOrder;
    private sealed record UnadmittedCase : PreviewNativePixelOrder;
}
