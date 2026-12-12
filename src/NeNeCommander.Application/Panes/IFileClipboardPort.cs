using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Panes;

/// <summary>Acquires one bounded offer against the captured destination. A refusal also owns its release.</summary>
internal interface IFileClipboardPort
{
    public Task<IFilePasteOffer> AcquireAsync(FileSystemPath destination, CancellationToken cancellationToken);
}
