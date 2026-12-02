using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Supplies a real immutable coordinator result without starting I/O.</summary>
internal static class CommanderRenderTestContext
{
    internal static CommanderSnapshot CreateSnapshot()
    {
        DualPaneSession panes = DualPaneTestContext.CreatePanes(out _, out _, out FileOperationGateway gateway);
        using FileOperationGateway owned = gateway;
        SettingsSession settings = new(new CompletedSettingsStore(), SettingsReadOutcome.Absent(), static _ => { });
        TransientScopeOwners scopes = new(
            new PaneScopeOwners(new AddressEditorSession(),
                new LocationsSession(new PendingDriveCatalog(), new PendingWslDistributionCatalog()),
                new PaneFilterSession()),
            new CommandPaletteSession(), new WindowAdjustmentSession(), new KeyboardHelpSession());
        CommanderSession session = new(panes, settings, scopes, new CommanderBookmarkCommands(panes, settings));
        return session.Current;
    }

    private sealed class CompletedSettingsStore : ISettingsStore
    {
        public Task<SettingsReadOutcome> ReadAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(SettingsReadOutcome.Absent());
        }

        public Task<SettingsWriteOutcome> WriteAsync(UserSettings settings, CancellationToken cancellationToken)
        {
            return Task.FromResult(SettingsWriteOutcome.Succeeded());
        }
    }
}
