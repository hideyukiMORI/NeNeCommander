namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>ADR-0104 proof only. The system clipboard source deliberately does not supply advisory formats.</summary>
internal interface IIsolatedPasteSource : IWindowsClipboardSource
{
    public uint PerformedFormat { get; }
    public uint SucceededFormat { get; }
}
