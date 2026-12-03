using System.Threading;
using System.Threading.Tasks;

namespace NeNeCommander.Application.Preview;

/// <summary>Provides one provider-neutral preview read route with explicit ownership and cancellation.</summary>
public interface IContentPreviewPort
{
    /// <summary>Reads one fresh held object; successful task return transfers its optional image lease to the caller.</summary>
    /// <param name="request">Validated location and one policy for both interpretations, without historical identity guarantees.</param>
    /// <param name="cancellationToken">Requested cancellation, observed only at explicit owned operation boundaries.</param>
    /// <returns>Revalidated observation, normalized failure or cancellation after resource retirement.</returns>
    /// <remarks>Unexpected, callback and cleanup faults propagate unchanged; cancellation never overrides an independent fault.</remarks>
    public Task<ContentPreviewReadOutcome> ReadAsync(ContentPreviewReadRequest request, CancellationToken cancellationToken);
}
