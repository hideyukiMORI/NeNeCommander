namespace NeNeCommander.Application.Panes;

/// <summary>
/// Identifies the closed kind of file operation the dual-pane session started.
/// </summary>
public abstract record OperationKind
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    /// <summary>Gets the kind for moving the active pane's items to the passive pane.</summary>
    public static OperationKind Move { get; } = new MoveKind();

    /// <summary>Gets the kind for copying the active pane's items to the passive pane.</summary>
    public static OperationKind Copy { get; } = new CopyKind();

    /// <summary>Gets the kind for deleting the active pane's items.</summary>
    public static OperationKind Delete { get; } = new DeleteKind();

    /// <summary>Gets the kind for creating a directory in the active pane's location.</summary>
    public static OperationKind CreateDirectory { get; } = new CreateDirectoryKind();

    /// <summary>Gets the operation to create one empty text file.</summary>
    public static OperationKind CreateTextFile { get; } = new CreateTextFileKind();

    private sealed record CreateTextFileKind : OperationKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Gets the kind for renaming the active pane's focus item inside its own parent.</summary>
    public static OperationKind Rename { get; } = new RenameKind();

    /// <summary>Identifies a rejected paste before a Copy or Move request was admitted.</summary>
    public static OperationKind Paste { get; } = new PasteKind();

    private sealed record PasteKind : OperationKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private OperationKind()
    {
    }

    private sealed record MoveKind : OperationKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record CopyKind : OperationKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record DeleteKind : OperationKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record CreateDirectoryKind : OperationKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record RenameKind : OperationKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
}
