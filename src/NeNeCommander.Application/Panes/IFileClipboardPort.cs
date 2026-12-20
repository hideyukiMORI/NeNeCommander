using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Panes;

/// <summary>Acquires one bounded offer against the captured destination. A refusal also owns its release.</summary>
public interface IFileClipboardPort
{
    /// <summary>Retain one offer until disposed. Never dispatch file operations or substitute another clipboard on cancellation.</summary>
    public Task<IFilePasteOffer> AcquireAsync(FileSystemPath destination, CancellationToken cancellationToken);
}
