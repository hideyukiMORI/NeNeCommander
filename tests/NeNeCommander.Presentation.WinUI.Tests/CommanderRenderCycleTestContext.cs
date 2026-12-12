using System;
using System.Collections.Generic;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Tests;

internal sealed class CommanderRenderCycleTestContext
{
    internal CommanderRenderCycleTestContext()
    {
        Cycle = new CommanderRenderCycle(Capture, () => Stopped, () => Reconcile(), RecordPaint);
    }

    internal CommanderRenderCycle Cycle { get; }
    internal CommanderSnapshot Current { get; set; } = CommanderRenderTestContext.CreateSnapshot();
    internal bool Stopped { get; set; }
    internal Action Reconcile { get; set; } = static () => { };
    internal Action<CommanderSnapshot> Paint { get; set; } = static _ => { };
    internal List<CommanderSnapshot> Painted { get; } = [];
    internal int Reads { get; private set; }

    private CommanderSnapshot Capture()
    {
        Reads++;
        return Current;
    }

    private void RecordPaint(CommanderSnapshot snapshot)
    {
        Painted.Add(snapshot);
        Paint(snapshot);
    }
}
