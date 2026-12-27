namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>One file-list Control binding. Only the keyboard mapper resolves these declarations.</summary>
internal sealed record FileClipboardBinding
{
    private FileClipboardBinding(KeyboardKey key)
    {
        Key = key;
    }

    internal static FileClipboardBinding Copy { get; } = new(KeyboardKey.C);

    internal static FileClipboardBinding Cut { get; } = new(KeyboardKey.X);

    internal static FileClipboardBinding Paste { get; } = new(KeyboardKey.V);

    internal KeyboardKey Key { get; }
}
