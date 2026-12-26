namespace NeNeCommander.Application.Sessions;

/// <summary>One admitted action awaiting owned work drain and final session revalidation.</summary>
public sealed record PendingSelectionAction : SelectionState
{
    private PendingSelectionAction(SelectionPickerOpen open, SelectionResults results, SelectionCandidate candidate)
    {
        Open = open;
        Results = results;
        Candidate = candidate;
    }

    /// <summary>Gets the immutable source identity retained while owned work drains.</summary>
    public SelectionSource Source => Open.Source;

    internal SelectionPickerOpen Open { get; }
    internal SelectionResults Results { get; }
    internal SelectionCandidate Candidate { get; }

    internal static PendingSelectionAction Create(SelectionPickerOpen open, SelectionResults results, SelectionCandidate candidate)
    {
        return new PendingSelectionAction(open, results, candidate);
    }

    private protected override void RestrictDerivation()
    {
    }
}
