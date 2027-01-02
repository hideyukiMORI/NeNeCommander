using System;
using System.Collections.Generic;
using NeNeCommander.Application.Windowing;
using NeNeCommander.Presentation.WinUI.Input;

namespace NeNeCommander.Presentation.WinUI.Windowing;

/// <summary>View-only selection. Only confirming a region requests a placement.</summary>
internal sealed class WindowLayoutSelection
{
    internal int Layout { get; private set; } = -1;

    internal int Position { get; private set; }

    internal WindowLayoutZone? Current => Layout < 0 ? null : WindowLayoutZone.Layouts[Layout][Position];

    internal void Clear()
    {
        Layout = -1;
        Position = 0;
    }

    internal bool Navigate(WindowAdjustmentKeyAction action)
    {
        if (action is WindowAdjustmentKeyAction.ChooseLayout choice)
        {
            Layout = choice.Index;
            Position = 0;
            return true;
        }
        if (action == WindowAdjustmentKeyAction.NextLayout)
        {
            Layout = (Layout + 1) % WindowLayoutZone.Layouts.Count;
            Position = 0;
            return true;
        }
        return Current is WindowLayoutZone current && action.WindowAction is WindowAdjustmentAction movement &&
            Move(current, movement);
    }

    private bool Move(WindowLayoutZone current, WindowAdjustmentAction movement)
    {
        bool forward = movement == WindowAdjustmentAction.MoveRight || movement == WindowAdjustmentAction.MoveDown;
        if (!forward && movement != WindowAdjustmentAction.MoveLeft && movement != WindowAdjustmentAction.MoveUp)
        {
            return false;
        }
        IReadOnlyList<WindowLayoutZone> zones = WindowLayoutZone.Layouts[Layout];
        for (int index = 0; index < zones.Count; index++)
        {
            if (IsNeighbor(current, zones[index], movement))
            {
                Position = index;
                return true;
            }
        }
        MoveAlongStrip(current, movement, zones.Count);
        return true;
    }

    private void MoveAlongStrip(WindowLayoutZone current, WindowAdjustmentAction movement, int count)
    {
        bool horizontal = movement == WindowAdjustmentAction.MoveLeft || movement == WindowAdjustmentAction.MoveRight;
        bool forward = movement == WindowAdjustmentAction.MoveRight || movement == WindowAdjustmentAction.MoveDown;
        int span = horizontal ? current.Right - current.Left : current.Bottom - current.Top;
        if (span == WindowLayoutZone.Divisions)
        {
            Position = Math.Clamp(Position + (forward ? 1 : -1), 0, count - 1);
        }
    }

    private static bool IsNeighbor(WindowLayoutZone from, WindowLayoutZone to, WindowAdjustmentAction movement)
    {
        bool sameRow = from.Bottom > to.Top && from.Top < to.Bottom;
        bool sameColumn = from.Right > to.Left && from.Left < to.Right;
        bool horizontal = movement == WindowAdjustmentAction.MoveLeft || movement == WindowAdjustmentAction.MoveRight;
        bool adjoiningX = movement == WindowAdjustmentAction.MoveLeft ? to.Right == from.Left : to.Left == from.Right;
        bool adjoiningY = movement == WindowAdjustmentAction.MoveUp ? to.Bottom == from.Top : to.Top == from.Bottom;
        return horizontal ? sameRow && adjoiningX : sameColumn && adjoiningY;
    }
}
