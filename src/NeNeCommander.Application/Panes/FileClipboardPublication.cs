namespace NeNeCommander.Application.Panes;

/// <summary>Outcome of one clipboard publication. No outcome authorizes a file transfer or deletion.</summary>
public abstract record FileClipboardPublication
{
    /// <summary>Restricts concrete outcomes to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    private FileClipboardPublication()
    {
    }

    /// <summary>No offer was submitted.</summary>
    public static FileClipboardPublication Refused { get; } = new RefusedCase();

    /// <summary>The exact offer was confirmed current after submission. This does not guarantee later ownership.</summary>
    public static FileClipboardPublication Published { get; } = new PublishedCase();

    /// <summary>Submission succeeded but the offer was already superseded.</summary>
    public static FileClipboardPublication Replaced { get; } = new ReplacedCase();

    /// <summary>Submission may have taken effect. Do not retry or compensate.</summary>
    public static FileClipboardPublication Uncertain { get; } = new UncertainCase();

    /// <summary>The marker was confirmed, but cancellation prevented the session from retaining the Cut.</summary>
    public static FileClipboardPublication CutNotRetained { get; } = new CutNotRetainedCase();

    private sealed record CutNotRetainedCase : FileClipboardPublication
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record RefusedCase : FileClipboardPublication
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record PublishedCase : FileClipboardPublication
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record ReplacedCase : FileClipboardPublication
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record UncertainCase : FileClipboardPublication
    {
        private protected override void RestrictDerivation()
        {
        }
    }
}
