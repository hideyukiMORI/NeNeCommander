using System;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Presentation.WinUI.Panes;

// Owns the requested split for one window. A temporary squeeze never overwrites the preference.
internal sealed class PaneWidth
{
    private const double Equal = 0.5;
    private const double Step = 0.05;
    private double _fraction = Equal;

    internal double LeftFraction(double available, double minimum)
    {
        if (!double.IsFinite(available) || available <= 0 || !double.IsFinite(minimum) || minimum <= 0)
        {
            return Equal;
        }
        double lower = Math.Min(Equal, minimum / available);
        return Math.Clamp(_fraction, lower, 1 - lower);
    }

    internal void Drag(double position, double available, double minimum)
    {
        if (double.IsFinite(position) && CanAdjust(available, minimum))
        {
            SetFraction(position / available, available, minimum);
        }
    }

    internal bool Forward(UserIntent intent, double available, double minimum)
    {
        if (intent == UserIntent.EqualizePanes)
        {
            _fraction = Equal;
            return true;
        }
        if (intent != UserIntent.MoveDividerLeft && intent != UserIntent.MoveDividerRight)
        {
            return false;
        }
        if (CanAdjust(available, minimum))
        {
            double step = intent == UserIntent.MoveDividerLeft ? -Step : Step;
            SetFraction(LeftFraction(available, minimum) + step, available, minimum);
        }
        return true;
    }

    private static bool CanAdjust(double available, double minimum)
    {
        return double.IsFinite(available) && minimum > 0 && available > 2 * minimum;
    }

    private void SetFraction(double requested, double available, double minimum)
    {
        double lower = minimum / available;
        _fraction = Math.Clamp(requested, lower, 1 - lower);
    }
}
