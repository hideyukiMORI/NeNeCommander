namespace NeNeCommander.Application.Sessions;

/// <summary>A candidate captured by one source; only that exact reference authorizes publication or action.</summary>
public abstract record SelectionCandidate
{
    private protected SelectionCandidate(int ordinal)
    {
        Ordinal = ordinal;
    }

    /// <summary>Gets the candidate position in its captured source, independent of result ranking.</summary>
    public int Ordinal { get; }

    private protected abstract void RestrictDerivation();
}
