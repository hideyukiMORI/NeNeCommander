using System;

namespace NeNeCommander.App.Views;

/// <summary>Fits the viewport to complete rows without changing the scroll offset.</summary>
internal static class RowViewport
{
    internal static double Fit(double available, string rowHeightKey)
    {
        double height = (double)Microsoft.UI.Xaml.Application.Current.Resources[rowHeightKey];
        return available < height ? available : Math.Floor(available / height) * height;
    }
}
