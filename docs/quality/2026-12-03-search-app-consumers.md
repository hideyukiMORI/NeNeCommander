# Actual App consumers of the unified selection state — December 3, 2026

Status: isolated Issue536 consumer migration. ADR0097 remains proposed; product main9ba16ec is
unchanged. The invariant is one Application SelectionSession for command palette, context menu
and proposed picker states. Existing App views forward the same qualified intents and render
that owner's snapshots; no compatibility state or second command dispatcher is introduced.

## Actual consumer migration and normal build

Normal app-selection-source-290 copies all187tracked App files and the final localized277
Application/Presentation sources. All434Application and155Presentation files are unchanged.
182App files are byte-identical to current product. Four C# files change only old owner/state/
property references: CommanderApplication composition, CommandPaletteView, CommandMenuView
and CommanderWindow's context-menu keyboard property pattern. The project file separately
adapts project/binary references and the exact existing WindowsAppSDK pin for this standalone
composition. Original XAML, resources, themes and package lock input remain unchanged.

The earlier286text scan found7references in3files but missed the property-pattern spelling
in CommanderWindow.289 reproduces that missed reference as CS0117; the missing local assembly
then causes246additional XAML errors and one warning.290 changes that one pattern and builds
the complete actual App/XAML with zero warnings/errors. The normal startup remains intact in
290, but it is not launched against the user's real settings or filesystem.

All four old typed consumers are migrated together. The full prior source/ranking/native
prototype is not inserted into CommanderWindow by this step. New selection states can render
as occupied/hidden old surfaces, but new picker input and its pumps require their own real
host composition. A successful compile is not that integration.

## Actual Window probe and limits of its startup seam

294 executes the actual migrated CommanderWindow, original XAML/PRI/resources, palette/menu
views, pane AsyncWorkOwner and Window.StopAsync using scripted directory/launcher/settings
ports. Nine fixture helpers are unchanged copies. A test-only partial class calls existing
typed host methods and reads controls; no reflection, injected OS keys or alternate dispatch.

The probe adds11files and an explicit test startup seam: the existing Commander's OnLaunched
calls the test composer instead of starting production settings acquisition. Its original
generated Application/XAML metadata and InitializeComponent still run. The test project sets
a selected startup entry. No production WindowsLocalSettingsStore or real file mutation runs.
This means actual CommanderApplication startup, startup cancellation and full App-level close
adapter ownership are not proved by this probe.

Original291 has three test-only C# mistakes and246consequent XAML errors/one warning.292 fixes
them and compiles cleanly, but a separate custom Application exits before a result file with
native exit -1073741189; no managed diagnosis was captured.293's attempt to reference generated
metadata during the first compile pass fails CS0234 with the consequent XAML errors.294 uses
the original Application type and the explicit startup seam instead. Do not assign a proven
native root cause to292 merely because294passes. All original sources/logs/stages remain.

294 passes6groups/18conditions in the actual offscreen1200by800window:

- Original Loaded handling loads both fixture panes; closed command-entry buttons are enabled.
- The old palette displays all canonical commands and owns its original keyboard context.
  Actual TextChanged filters a localized SelectAll title, native selected-row forwarding executes
  the original reducer, and an old consumed palette receipt cannot switch the active pane.
- Palette cancellation hides its surface and releases its keyboard context.
- The actual MenuFlyout uses the migrated context-menu keyboard pattern. An old palette cancel
  cannot close it; current menu cancellation and its queued Closed callback do not restore it.
- Directly supplied picker/pending/cancelling states hide the old palette and keep actual entry
  buttons disabled; completed cancellation re-enables them with no file action. These states
  are deliberately supplied via public coordinator APIs and do not claim real picker/pump drain.
- Actual Window.StopAsync drains its pane owner and completes one scripted placement write.
  The stopped real window refuses a later palette intent; no observed host fault remains.

The probe runs source-level typed events; it does not synthesize physical keyboard, mouse,
IME composition or accessibility clients. It is not visual design acceptance, a release Preview
or evidence that the still-missing new picker keyboard context is implemented. Its actual
window is offscreen, not presented to hide. No unrelated product test or full CI is rerun.

## Commands and binding

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated output root: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 290 -Source app-selection-source-290
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 294 -Source app-selection-source-294
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 294 -Attempt 294
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-app-selection-296.ps1
~~~

All earlier commands/start/end/exit remain in their stage records.296binds6source sets/
4730input observations,3clean builds,12accepted Domain/Infrastructure consumers,6experimental
Application pairs and3experimental Presentation pairs. Normal290/probe294App binaries, their
generated PRI, dependency files, package lock outputs and exact test-startup/source differences
are retained. File hash parity is not runtime module-load tracing. No owned probe remains.
Original295's wrong PRI filename failure remains;296corrects only that record reader.

Direct root review checks the four literal migrations and probe-only startup/bridge additions.
No independent agent verdict is claimed. Product inputs are unchanged; there is no publication,
CI, release/Preview or cleanup eligibility. Keep536open and0097proposed.

## Next composition

The actual App consumers now compile together, and the old surfaces work under the limited
native probe. Next connect ordinary pane preview and picker preview to the same content lane
and the same Application owner, carrying forward responsive focus movement and quiescent return
from the earlier109experiment. Do not restore its former independent SelectionHost authority.

Then connect the prepared ranking/content host to actual App input/view/IME/close ownership;
the current file-local UnifiedHost fixture is not a shipping host. Native path-depth/handle/
decoder/allocation limits, numerical budgets and the approved design handoff remain separate
prerequisites. No default or public API is accepted by these experiments. All unfinished D
sources/output and original failures stay; no approval or cleanup hold exists.
