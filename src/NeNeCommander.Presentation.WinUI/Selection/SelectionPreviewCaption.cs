namespace NeNeCommander.Presentation.WinUI.Selection;

// Localized descriptive text never retains file content, an exception or an image owner.
internal sealed record SelectionPreviewCaption
{
    internal SelectionPreviewCaption(string title, string readNotice, string displayNotice)
    {
        Title = title;
        ReadNotice = readNotice;
        DisplayNotice = displayNotice;
    }

    internal string Title { get; }
    internal string ReadNotice { get; }
    internal string DisplayNotice { get; }
}
