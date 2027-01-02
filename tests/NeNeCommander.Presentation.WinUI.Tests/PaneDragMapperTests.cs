using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Panes;
using NeNeCommander.Presentation.WinUI.Input;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Guards the local and external drag matrix from ADR-0111.</summary>
[TestClass]
public sealed class PaneDragMapperTests
{
    /// <summary>An unknown volume cannot turn a gesture into a destructive transfer.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public void LocalWhenUnmodifiedRequiresVolumeEvidence()
    {
        Assert.AreSame(OperationKind.Move, PaneDragMapper.Local(PanePointerModifier.None, true));
        Assert.AreSame(OperationKind.Copy, PaneDragMapper.Local(PanePointerModifier.None, false));
        Assert.IsNull(PaneDragMapper.Local(PanePointerModifier.None, null));
    }

    /// <summary>Explicit local actions never change into a different action.</summary>
    [TestMethod]
    public void LocalWhenModifiedHonorsOnlySingleModifiers()
    {
        Assert.AreSame(OperationKind.Copy, PaneDragMapper.Local(PanePointerModifier.Control, null));
        Assert.AreSame(OperationKind.Move, PaneDragMapper.Local(PanePointerModifier.Shift, null));
        Assert.IsNull(PaneDragMapper.Local(PanePointerModifier.ControlShift, true));
        Assert.IsNull(PaneDragMapper.Local(PanePointerModifier.Other, false));
    }

    /// <summary>External offers cannot request Move, even explicitly.</summary>
    [TestMethod]
    public void ExternalWhenMoveRequestedRefusesWithoutFallback()
    {
        Assert.AreSame(OperationKind.Copy, PaneDragMapper.External(PanePointerModifier.None));
        Assert.AreSame(OperationKind.Copy, PaneDragMapper.External(PanePointerModifier.Control));
        Assert.IsNull(PaneDragMapper.External(PanePointerModifier.Shift));
        Assert.IsNull(PaneDragMapper.External(PanePointerModifier.ControlShift));
        Assert.IsNull(PaneDragMapper.External(PanePointerModifier.Other));
    }
}
