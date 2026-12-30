using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Presentation.WinUI.Tests;

internal sealed class ScriptedSelectionPreviewPort : IContentPreviewPort
{
    internal List<ContentPreviewReadRequest> Requests { get; } = [];
    internal List<CancellationToken> Tokens { get; } = [];
    internal Func<ContentPreviewReadRequest, CancellationToken, Task<ContentPreviewReadOutcome>> Read { get; set; } =
        static (_, _) => Task.FromResult(ContentPreviewReadOutcome.NotApplicable(ContentPreviewTargetReason.Directory));

    public Task<ContentPreviewReadOutcome> ReadAsync(ContentPreviewReadRequest request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        Tokens.Add(cancellationToken);
        return Read(request, cancellationToken);
    }
}
