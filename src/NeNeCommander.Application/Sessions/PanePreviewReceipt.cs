using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Panes;
namespace NeNeCommander.Application.Sessions;
// A captured observation, not a second interaction or action owner.
/// <summary>An identity-qualified pane observation; it grants no action or interaction ownership.</summary>
public sealed class PanePreviewReceipt
{
    internal PanePreviewReceipt(CommanderSession owner, DualPaneSnapshot panes, DirectoryEntry entry)
    { Owner = owner; Left = panes.Left; Right = panes.Right; Side = panes.ActiveSide; Entry = entry; }
    internal CommanderSession Owner { get; }
    internal PaneSnapshot Left { get; }
    internal PaneSnapshot Right { get; }
    /// <summary>Gets the active side at capture.</summary>
    public PaneSide Side { get; }
    /// <summary>Gets the exact focused entry qualified by this receipt.</summary>
    public DirectoryEntry Entry { get; }
    internal bool Retains(CommanderSession owner, DualPaneSnapshot panes)
    {
        return ReferenceEquals(owner, Owner) && panes.ActiveSide == Side &&
        ReferenceEquals(panes.Left, Left) && ReferenceEquals(panes.Right, Right) &&
        panes.Of(Side).Content is PaneContentListed listed &&
        ReferenceEquals(listed.State.FocusItem, Entry.Path);
    }
}
