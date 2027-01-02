namespace NeNeCommander.Application.Sessions;

/// <summary>Closed whole-query outcomes; each limit refuses all partial candidates.</summary>
public abstract record SelectionResultStatus
{
    private SelectionResultStatus()
    {
    }

    private protected abstract void RestrictDerivation();

    /// <summary>The whole query completed; its result may be empty.</summary>
    public static SelectionResultStatus Complete { get; } = new CompleteCase();

    /// <summary>The matching work allowance was exhausted.</summary>
    public static SelectionResultStatus WorkLimitReached { get; } = new WorkLimitReachedCase();

    /// <summary>The captured source exceeds the candidate count allowance.</summary>
    public static SelectionResultStatus SourceCountLimit { get; } = new SourceCountLimitCase();

    /// <summary>A source label exceeds the per-label text allowance.</summary>
    public static SelectionResultStatus LabelLengthLimit { get; } = new LabelLengthLimitCase();

    /// <summary>The captured source exceeds the total text allowance.</summary>
    public static SelectionResultStatus TotalTextLimit { get; } = new TotalTextLimitCase();

    /// <summary>The query exceeds the text allowance.</summary>
    public static SelectionResultStatus QueryLengthLimit { get; } = new QueryLengthLimitCase();

    /// <summary>Refuses a partial descendant listing (unsupported).</summary>
    public static SelectionResultStatus TraversalUnsupported { get; } = new TraversalUnsupportedCase();
    private sealed record TraversalUnsupportedCase : SelectionResultStatus { private protected override void RestrictDerivation() { } }
    /// <summary>Refuses a partial descendant listing (denied).</summary>
    public static SelectionResultStatus TraversalDenied { get; } = new TraversalDeniedCase();
    private sealed record TraversalDeniedCase : SelectionResultStatus { private protected override void RestrictDerivation() { } }
    /// <summary>Refuses a partial descendant listing (failed).</summary>
    public static SelectionResultStatus TraversalFailed { get; } = new TraversalFailedCase();
    private sealed record TraversalFailedCase : SelectionResultStatus { private protected override void RestrictDerivation() { } }
    /// <summary>Refuses a partial descendant listing (limit).</summary>
    public static SelectionResultStatus TraversalLimit { get; } = new TraversalLimitCase();
    private sealed record TraversalLimitCase : SelectionResultStatus { private protected override void RestrictDerivation() { } }

    /// <summary>Some entries or subtrees were skipped.</summary>
    public static SelectionResultStatus TraversalSkipped { get; } = new TraversalSkippedCase();
    private sealed record TraversalSkippedCase : SelectionResultStatus { private protected override void RestrictDerivation() { } }

    /// <summary>The chosen distribution is stopped or its running state is unknown.</summary>
    public static SelectionResultStatus TraversalOffline { get; } = new TraversalOfflineCase();
    private sealed record TraversalOfflineCase : SelectionResultStatus { private protected override void RestrictDerivation() { } }

    private sealed record CompleteCase : SelectionResultStatus
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record WorkLimitReachedCase : SelectionResultStatus
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record SourceCountLimitCase : SelectionResultStatus
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record LabelLengthLimitCase : SelectionResultStatus
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record TotalTextLimitCase : SelectionResultStatus
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record QueryLengthLimitCase : SelectionResultStatus
    {
        private protected override void RestrictDerivation()
        {
        }
    }
}
