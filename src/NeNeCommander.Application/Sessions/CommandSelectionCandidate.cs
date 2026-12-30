using NeNeCommander.Application.Commands;

namespace NeNeCommander.Application.Sessions;

/// <summary>One catalog candidate whose availability is checked again before action.</summary>
public sealed record CommandSelectionCandidate : SelectionCandidate
{
    private CommandSelectionCandidate(int ordinal, CommandCandidate command) : base(ordinal)
    {
        Command = command;
    }

    /// <summary>Gets the exact immutable command captured from the owning source.</summary>
    public CommandCandidate Command { get; }


    internal static CommandSelectionCandidate Create(int ordinal, CommandCandidate command)
    {
        return new CommandSelectionCandidate(ordinal, command);
    }

    private protected override void RestrictDerivation()
    {
    }
}
