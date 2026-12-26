using System;
using System.Threading.Tasks;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

internal sealed class SelectionTestPublication : ISelectionPublication
{
    internal Func<Task<bool>> Publish { get; set; } = static () => Task.FromResult(true);
    internal Action Retire { get; set; } = static () => { };
    internal int Publications { get; private set; }
    internal int Disposals { get; private set; }

    public Task<bool> PublishAsync()
    {
        Publications++;
        return Publish();
    }

    public void Dispose()
    {
        Disposals++;
        if (Disposals == 1)
        {
            Retire();
        }
    }
}
