using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class WindowsPreviewImageRead
{
    private readonly WindowsPreviewImageRequest _request;
    private readonly byte[] _owned;
    private readonly WindowsPreviewNativeApi _native;
    private readonly CancellationToken _cancellation;
    private INativePreviewStream? _stream;
    private INativePreviewDecoder? _decoder;
    private INativePreviewFrame? _frame;
    internal WindowsPreviewImageRead(WindowsPreviewImageRequest request, byte[] owned, WindowsPreviewNativeApi native, CancellationToken cancellation)
    {
        _request = request;
        _owned = owned;
        _native = native;
        _cancellation = cancellation;
    }

    internal async Task<PreviewDecodeOutcome> RunAsync()
    {
        Task<PreviewDecodeOutcome> decoding = DecodeAsync();
        Task completion = decoding;
        await completion.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        Task<OperationCanceledException?> frame = ReleaseAsync(_frame);
        Task<OperationCanceledException?> decoder = ReleaseAsync(_decoder);
        Task<OperationCanceledException?> stream = ReleaseAsync(_stream);
        Task retirement = Task.WhenAll(frame, decoder, stream);
        await retirement.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        List<Exception> failures = [];
        PreviewDecodeOutcome? outcome = null;
        if (decoding.Exception is AggregateException decodeFailure)
        {
            failures.AddRange(decodeFailure.InnerExceptions);
        }
        else
        {
            outcome = await decoding.ConfigureAwait(false);
        }

        if (outcome is PreviewDecodeCancellationFault cancellationFault)
        {
            failures.Add(cancellationFault.Failure);
        }

        await CollectReleaseAsync(frame, failures).ConfigureAwait(false);
        await CollectReleaseAsync(decoder, failures).ConfigureAwait(false);
        await CollectReleaseAsync(stream, failures).ConfigureAwait(false);
        if (failures.Count != 0)
        {
            if (outcome is PreviewDecodeCompleted { Content: ContentPreviewImage image })
            {
                image.Lease.Dispose();
            }

            ThrowFailures(failures);
        }

        return outcome ?? throw new InvalidOperationException("Decode completed without an outcome.");
    }

    private static void ThrowFailures(List<Exception> failures)
    {
        if (failures.Count == 1)
        {
            ExceptionDispatchInfo.Capture(failures[0]).Throw();
        }

        throw new AggregateException("Image decode and retirement failed.", failures);
    }

    private static async Task CollectReleaseAsync(Task<OperationCanceledException?> release, List<Exception> failures)
    {
        if (release.Exception is AggregateException failure)
        {
            failures.AddRange(failure.InnerExceptions);
        }
        else if (await release.ConfigureAwait(false) is OperationCanceledException cancellation)
        {
            failures.Add(cancellation);
        }
    }

    private async Task<PreviewDecodeOutcome> DecodeAsync()
    {
        // Capture synchronous native defects in the awaited task, as the existing render-work join does.
        // The invocation and all immediate retirement calls stay on this I/O worker; no dispatcher turn is added.
        return await InvokeDecodeAsync().ConfigureAwait(false);
    }

    private Task<PreviewDecodeOutcome> InvokeDecodeAsync()
    {
        try
        {
            return Task.FromResult(ReadPixels());
        }
        catch (OperationCanceledException failure)
        {
            return Task.FromResult<PreviewDecodeOutcome>(PreviewDecodeCancellationFault.Create(failure));
        }
    }

    private async Task<OperationCanceledException?> ReleaseAsync(object? resource)
    {
        return await InvokeReleaseAsync(resource).ConfigureAwait(false);
    }

    private Task<OperationCanceledException?> InvokeReleaseAsync(object? resource)
    {
        try
        {
            if (resource is not null)
            {
                _native.Release(resource);
            }
        }
        catch (OperationCanceledException failure)
        {
            return Task.FromResult<OperationCanceledException?>(failure);
        }

        return Task.FromResult<OperationCanceledException?>(null);
    }

    private PreviewDecodeOutcome ReadPixels()
    {
        if (_cancellation.IsCancellationRequested)
        {
            return PreviewDecodeOutcome.Cancelled;
        }

        _stream = _native.OpenStream(_owned) ?? throw new InvalidOperationException("Native memory stream acquisition returned no wrapper.");
        if (_cancellation.IsCancellationRequested)
        {
            return PreviewDecodeOutcome.Cancelled;
        }

        WindowsPreviewDecoderAcquisition acquisition = _native.OpenDecoder();
        _decoder = acquisition.Decoder;
        _ = WindowsPreviewNativeResult.Observe(WindowsPreviewNativeCall.CreateDecoder, acquisition.HResult);
        INativePreviewDecoder decoder = _decoder ?? throw new InvalidOperationException("Successful decoder acquisition returned no wrapper.");
        return _cancellation.IsCancellationRequested ? PreviewDecodeOutcome.Cancelled : ReadFrame(decoder, _stream);
    }

    private PreviewDecodeOutcome ReadFrame(INativePreviewDecoder decoder, INativePreviewStream stream)
    {
        if (WindowsPreviewNativeResult.Observe(WindowsPreviewNativeCall.Initialize, decoder.Initialize(stream, 0)) == WindowsPreviewNativeStatus.Refused)
        {
            return Refused();
        }

        if (_cancellation.IsCancellationRequested)
        {
            return PreviewDecodeOutcome.Cancelled;
        }

        if (WindowsPreviewNativeResult.Observe(WindowsPreviewNativeCall.FrameCount, decoder.GetFrameCount(out uint frames)) == WindowsPreviewNativeStatus.Refused)
        {
            return Refused();
        }

        if (frames != 1)
        {
            return PreviewDecodeOutcome.Completed(ContentPreviewContent.ImageMismatch);
        }

        int acquired = decoder.GetFrame(0, out _frame);
        if (WindowsPreviewNativeResult.Observe(WindowsPreviewNativeCall.Frame, acquired) == WindowsPreviewNativeStatus.Refused)
        {
            return Refused();
        }

        INativePreviewFrame frame = _frame ?? throw new InvalidOperationException("Successful frame acquisition returned no wrapper.");
        return _cancellation.IsCancellationRequested ? PreviewDecodeOutcome.Cancelled : ReadFramePixels(frame);
    }

    private PreviewDecodeOutcome ReadFramePixels(INativePreviewFrame frame)
    {
        if (WindowsPreviewNativeResult.Observe(WindowsPreviewNativeCall.Size, frame.GetSize(out uint width, out uint height)) == WindowsPreviewNativeStatus.Refused)
        {
            return Refused();
        }

        if (width != _request.Shape.Width || height != _request.Shape.Height)
        {
            return PreviewDecodeOutcome.Completed(ContentPreviewContent.ImageMismatch);
        }

        if (WindowsPreviewNativeResult.Observe(WindowsPreviewNativeCall.PixelFormat, frame.GetPixelFormat(out Guid format)) == WindowsPreviewNativeStatus.Refused)
        {
            return Refused();
        }

        PreviewNativePixelOrder order = PreviewNativePixelOrder.Observe(format, _request.Shape);
        if (order == PreviewNativePixelOrder.Unadmitted)
        {
            return PreviewDecodeOutcome.Completed(ContentPreviewContent.ImageMismatch);
        }

        if (_cancellation.IsCancellationRequested)
        {
            return PreviewDecodeOutcome.Cancelled;
        }

        uint stride = checked(width * (uint)_request.Shape.PixelBytes), count = checked(stride * height);
        byte[] pixels = new byte[checked((int)(width * height * 4))];
        int copied = frame.CopyPixels(IntPtr.Zero, stride, count, pixels);
        return WindowsPreviewNativeResult.Observe(WindowsPreviewNativeCall.CopyPixels, copied) == WindowsPreviewNativeStatus.Refused ? Refused() : PreviewNativePixels.Complete(pixels, _request, order, _cancellation);
    }

    private static PreviewDecodeOutcome Refused()
    {
        return PreviewDecodeOutcome.Completed(ContentPreviewContent.ImageDecoderRefused);
    }
}
