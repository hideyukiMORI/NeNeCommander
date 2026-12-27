using NeNeCommander.Application.Panes;

namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>Carries the exact displayed list to revalidate at the session boundary.</summary>
internal sealed record MappedFileClipboardAction : KeyboardMappingOutcome
{
    internal MappedFileClipboardAction(FileClipboardBinding binding, PaneSnapshot expected)
    {
        Binding = binding;
        Expected = expected;
    }

    internal FileClipboardBinding Binding { get; }

    internal PaneSnapshot Expected { get; }

    private protected override void RestrictDerivation()
    {
    }
}
