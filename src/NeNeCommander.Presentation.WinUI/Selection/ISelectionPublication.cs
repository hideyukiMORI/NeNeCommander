using System;
using System.Threading.Tasks;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal interface ISelectionPublication : IDisposable
{
    public Task<bool> PublishAsync();
}
