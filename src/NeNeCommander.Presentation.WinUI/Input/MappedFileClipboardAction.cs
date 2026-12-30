using System;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>Carries the exact displayed list to revalidate at the session boundary.</summary>
internal sealed record MappedFileClipboardAction : KeyboardMappingOutcome
{
    internal MappedFileClipboardAction(FileClipboardBinding binding, PaneSnapshot expected, Action onAdmitted)
    {
        Binding = binding;
        Expected = expected;
        OnAdmitted = onAdmitted;
    }

    internal FileClipboardBinding Binding { get; }

    internal PaneSnapshot Expected { get; }

    internal Action OnAdmitted { get; }

    private protected override void RestrictDerivation()
    {
    }
}
