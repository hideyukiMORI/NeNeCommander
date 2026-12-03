# Search host and actual settings drain — December 2, 2026

Issue #536, proposed ADR-0097. Isolated connection proof; no product changes.

## Invariant and selected scope

The unchanged typed-preview SelectionHost now receives a callback that invokes the
actual accepted CommanderSession.StopAsync, including the actual SettingsSession queue.
Pane, ranking and preview owners finish before that callback begins. A changed final
window placement joins existing ordered settings writes; even absent placement waits
for existing writes. Stop remains one terminal task and all outcomes finish before it
returns. Settings write admission is closed at completion.

The fixture exposes its existing SettingsSession and records its defect callback in a
ConcurrentQueue. The nine original scripted helpers, selection host, pumps, ranking and
canonical604 AsyncWorkOwner remain byte-identical to source82. Application/Domain
behavior comes from the accepted604 normal DLLs, not copied queue implementation.
Initial settings changes enter through actual public CommanderSession sort intent;
storage remains ScriptedSettingsStore. No real user settings or filesystem are touched.

Expected typed storage rejection and unexpected exceptions retain different contracts.
A typed rejection returns normally and leaves SettingsPersistenceFailed, including the
exact rejection/residue, in state and observer. Host CloseAllowed then means the existing
normal-close contract completed; it does not mean preferences were successfully saved.
An unexpected store or settings-observer exception reaches the settings defect observer
and the host's settings outcome. An observer fault after successful storage remains
distinct from storage failure. Store cancellation propagates and retains Cancelled state
without an unexpected-fault notification.

## Results and preserved original failure

Source87 builds clean but its first case stops in the test's terminal-queue assertion:
SelectColorSchemeAsync throws synchronously before Catch(Task) can receive a task.
The original source/logs remain. Source88 changes only that test capture to try/await/
catch, covering both synchronous and asynchronous failure. Host/product logic is unchanged.

88 passes seven cases,58case assertions plus1runner guard, zero warnings/errors:

| Case | Boundary proved |
| --- | --- |
| settings-preview-and-ordered-write | Held preview blocks even queuing final placement; previous sort write precedes final placement; prior completion cannot clear the newer Pending revision; latest sort is retained. |
| settings-null-placement-drain | No active selection and absent placement still await the existing actual queue without adding a write. |
| settings-typed-rejection | Exact typed rejection/residue remains observable under the existing nonthrowing close contract. |
| settings-store-fault | Original store exception survives once, is observed as a defect and closes the actual queue. |
| settings-observer-fault | Original notification exception survives once after successful storage; queue still becomes terminal. |
| settings-preview-and-store-fault | Preview cleanup failure cannot skip the held settings write; both exact exceptions survive once under their owners. |
| settings-cancelled-write | Cancelled store task propagates after full drain, retains its typed state and closes the queue. |

Every case checks repeated Stop identity, one settings finalization, refusal of ordinary
host actions/reopening and actual settings admission after terminal completion. Only
planned scripted writes occur; no file mutation or Shell launch.

Controls89/90 both build clean and exit1 at the planned assertion:

| Attempt | Deliberate defect | Detected assertion |
| --- | --- | --- |
|89|Call actual settings callback without awaiting it|Absent placement still waits for actual existing settings queue|
|90|Start actual settings callback before the owner drains|Held preview prevents final placement from being queued|

These two causal controls are not a mutation score. The original87 failure is test
instrumentation, not a newly found product or host defect. No implementation correction
or broad previous-suite rerun was needed; no new independent review was added for this
test-only connection increment. Earlier host reviews remain bounded to their inputs.

## Evidence and exact invocations

Permanent root: D:/NeNeCommander/evidence/search-design-20261202.
Generated root: D:/NeNeCommander/outputs/search-design-20261202/preview-selection-NN.

All runs use:
pwsh -NoProfile -File
D:/NeNeCommander/evidence/search-design-20261202/run-preview-selection-72.ps1
with -Attempt NN -Source ROOT/SOURCE -SelectedCase CASES.
ROOT means the permanent root above. Controls also pass -ExpectedExit 1.

| Attempt | Source | Cases | Actual result |
| --- | --- | --- | --- |
|87|settings-source-87|All seven names listed above, comma-separated|Clean build; original run exit1 in synchronous terminal-queue check|
|88|settings-source-88|All seven names listed above, comma-separated|Clean build; exit0,7cases/59total assertions|
|89|settings-control-89|settings-null-placement-drain|Clean build; expected exit1|
|90|settings-control-90|settings-preview-and-ordered-write|Clean build; expected exit1|

Each stages-NN.json retains exact expanded dotnet restore/build/run arguments, times
and exit values. settings-plan-87.json records scope; settings-controls-89-90.json
records the planned assertions. settings-readback-91.json matches all four31-input sets,
both normal consumer DLLs and canonical owner, checks unchanged82 implementation/helpers,
and binds the exact87to88 test-only correction and both planned detections.

Repository changes are documentation only: selected verification is links, diff check
and ordinary commit hooks. No product tests, full/deep gate, CI or new Preview ran.

## Remaining boundaries

This proves actual application queue ordering through the prototype callback. It does
not prove real settings serialization/disk installation or the production App's defect
callback, actual window event/placement capture, arbitrary concurrent host entry or
forced process termination. Synthetic placement is a typed value and preview is still
synthetic content. Actual atomic SelectionSession migration/private bookmark latch,
other sources, shared pane/picker preview return, content safety/native lifetime,
numerical limits, input/IME and approved visual handoff remain open.

Keep ADR0097 proposed and536 open. Retain every source, output and original failure.
Next investigate shared pane/picker preview authority and return after quiescence through
the same content lane, before implementing any real content provider.

## December2 shared-owner continuation

The [shared-preview experiment](2026-12-02-search-shared-preview.md) supersedes only this
record's uncomposed pane/picker-return boundary for synthetic content. Source109 composes
the same lane and actual owner/action drain, with fresh pane return and a narrow proposed
pure-movement rule. Real provider content/identity/native and atomic product migration
remain unproved. Settings queue results here retain their scripted-storage limits.
