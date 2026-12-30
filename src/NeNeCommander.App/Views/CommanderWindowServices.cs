using System;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.App.Views;

/// <summary>Groups the window's command coordinator and bounded content services without owning their lifetimes.</summary>
public sealed record CommanderWindowServices
{
    private CommanderWindowServices(CommanderSession session, IContentPreviewPort contentPreview, ContentPreviewPolicy contentPreviewPolicy)
    {
        Session = session;
        ContentPreview = contentPreview;
        ContentPreviewPolicy = contentPreviewPolicy;
    }

    /// <summary>Gets the existing command and session coordinator.</summary>
    public CommanderSession Session { get; }

    /// <summary>Gets the sole bounded content observation port.</summary>
    public IContentPreviewPort ContentPreview { get; }

    /// <summary>Gets the explicit shared content limits.</summary>
    public ContentPreviewPolicy ContentPreviewPolicy { get; }

    /// <summary>Captures already composed services without starting work or creating another owner.</summary>
    /// <param name="session">Existing command and session coordinator.</param>
    /// <param name="contentPreview">Sole bounded content observation port.</param>
    /// <param name="contentPreviewPolicy">Explicit shared content limits.</param>
    /// <returns>The immutable service references.</returns>
    public static CommanderWindowServices Create(CommanderSession session, IContentPreviewPort contentPreview, ContentPreviewPolicy contentPreviewPolicy)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(contentPreview);
        ArgumentNullException.ThrowIfNull(contentPreviewPolicy);
        return new CommanderWindowServices(session, contentPreview, contentPreviewPolicy);
    }
}
