using System;
using System.Globalization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace NeNeCommander.App.Views;

/// <summary>Keeps the current folder visible without changing the path used for navigation.</summary>
public sealed partial class PathCaption : DependencyObject
{
    /// <summary>Identifies the unabridged display path.</summary>
    public static readonly DependencyProperty FullPathProperty = DependencyProperty.RegisterAttached(
        "FullPath", typeof(string), typeof(PathCaption), new PropertyMetadata(null, OnChanged));

    /// <summary>Reads the original path.</summary>
    /// <param name="target">The path label.</param>
    /// <returns>The full path, or empty before binding.</returns>
    public static string GetFullPath(DependencyObject target)
    {
        ArgumentNullException.ThrowIfNull(target);
        return (string?)target.GetValue(FullPathProperty) ?? string.Empty;
    }

    /// <summary>Sets the original path.</summary>
    /// <param name="target">The path label.</param>
    /// <param name="value">Unmodified display text.</param>
    public static void SetFullPath(DependencyObject target, string? value)
    {
        ArgumentNullException.ThrowIfNull(target);
        target.SetValue(FullPathProperty, value);
    }

    private static void OnChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        TextBlock label = (TextBlock)sender;
        label.SizeChanged -= Resize;
        label.SizeChanged += Resize;
        string path = GetFullPath(label);
        ToolTipService.SetToolTip(label, path);
        AutomationProperties.SetName(label, path);
        label.Text = Fit(label, path);
    }

    private static void Resize(object sender, SizeChangedEventArgs args)
    {
        TextBlock label = (TextBlock)sender;
        label.Text = Fit(label, GetFullPath(label));
    }

    private static string Fit(TextBlock label, string path)
    {
        int leaf = path.LastIndexOf('\\');
        if (label.ActualWidth <= 0 || leaf == path.Length - 1)
        {
            return path;
        }
        TextBlock measure = new() { FontFamily = label.FontFamily, FontSize = label.FontSize, FontWeight = label.FontWeight };
        bool Fits(string candidate)
        {
            measure.Text = candidate;
            measure.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            return measure.DesiredSize.Width <= label.ActualWidth;
        }
        if (Fits(path))
        {
            return path;
        }
        if (leaf < 1)
        {
            return ShortName(path, Fits);
        }
        string root = path[1] == ':' ? path[..2] : string.Empty;
        int parent = path.LastIndexOf('\\', leaf - 1);
        string prefix = root.Length == 0 ? "…" : root + @"\…";
        return parent > root.Length && Fits(prefix + path[parent..])
            ? prefix + path[parent..]
            : Fits(prefix + path[leaf..]) ? prefix + path[leaf..] : ShortName(path[(leaf + 1)..], Fits);
    }

    private static string ShortName(string name, Func<string, bool> fits)
    {
        int dot = name.LastIndexOf('.');
        if (dot <= 0 || !fits("…" + name[dot..]))
        {
            return name;
        }
        int[] starts = StringInfo.ParseCombiningCharacters(name[..dot]);
        int low = 0;
        int high = starts.Length;
        while (high - low > 1)
        {
            int mid = low + ((high - low) / 2);
            if (fits(name[..starts[mid]] + "…" + name[dot..]))
            {
                low = mid;
            }
            else
            {
                high = mid;
            }
        }
        return name[..starts[low]] + "…" + name[dot..];
    }
}
