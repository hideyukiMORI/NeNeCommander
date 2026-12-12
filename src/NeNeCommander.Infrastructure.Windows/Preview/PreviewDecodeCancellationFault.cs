using System;

namespace NeNeCommander.Infrastructure.Windows.Preview;
// An unrelated cancellation exception is a defect, not the producer's explicit Cancelled outcome.
internal sealed record PreviewDecodeCancellationFault : PreviewDecodeOutcome
{
    private PreviewDecodeCancellationFault(OperationCanceledException failure)
    {
        Failure = failure;
    }

    internal OperationCanceledException Failure { get; }

    internal static PreviewDecodeCancellationFault Create(OperationCanceledException failure)
    {
        return new PreviewDecodeCancellationFault(failure);
    }
}
