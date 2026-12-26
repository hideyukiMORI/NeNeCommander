# Owned command and actual notification rendering — December 3, 2026

Status: isolated Issue #536 experiment; ADR-0097 remains proposed. No production source is
changed. The invariant is that the existing Pane AsyncWorkOwner owns the full admitted
application command, while existing render boundaries reconcile current preview authority.
Rendering failure cannot release an already-started command before its real completion.

## Current connection and original correction

Current render-host-source-145 changes the four existing selected/ordinary/pure-movement/
Escape call sites to one RenderIntentAsync wrapper. The same CommanderSession.HandleAsync
runs with the host as ICommanderProgressObserver. The wrapper renders immediately after
starting the task and after successful completion; admission stays in the same Pane owner.
There is no second command dispatcher or polling/universal snapshot observer.

OperationProgressed follows the real Application/gateway callback on the serialized UI
context. SettingsProgressed receives the real SettingsSession completion from a background
thread and posts through the captured actual WinUI synchronization context. Both reconcile
CommanderSession.Current, not an old notification value, before recording the render
boundary. Stop suppresses callbacks before and after reconciliation, including reentrant
Stop. Existing renderer/pixel retirement still runs through the shared content lane.

132 reproduces the previously missing owned-command render connection.133 connects it.
134's new fixture uses a nonexistent PixelLease.IsDisposed property and fails compilation;
135 corrects only that assertion and passes9cases/78conditions.

Independent review identifies a new ownership hole: a start-render exception skips awaiting
the actual task already started.144 adds identical failing reproduction tests over135.
145 changes only OwnedRenderConnection.cs: keep the start-render failure, always await the
actual command, then return both original exceptions if both failed. Without a render
failure, the command's original cancellation/exception classification is rethrown unchanged.
A failed start is not rendered again. Completion-render failure remains an owned defect.
The same reproduction now passes. Final read-only review finds no further required fix.

## Focused results

- 145:12new owned-boundary cases/95conditions. Includes a real pending parent read, exact
  selected launch, async copy progress, progress/start reentrant Stop, actual settings
  completion, unchanged/stale source qualification, two final settings notifications after
  Stop, Escape ownership, start-render/read failures and completion-render failure.
- 152:30existing snapshot/renderer cases/291conditions on the identical implementation.
  Only one fixture condition selects these cases without repeating145's12successes.
- 153:29existing text/image cases/235conditions, directly building source145.
- Final total:71selected cases/621conditions, including the three suite guards.
 123actual decoder starts acquire/release369tracked wrappers.43prepared renderer sources
 are observed retired once after detachment. Three raw visual-tree frames match118's exact,
 detached-black and fresh A/B/A frames. These are finite wrapper/source observations, not
 native/GPU free-time, peak-memory or leak proof.

Six omission controls146–150/155 build cleanly and fail their intended assertions:
remove settings UI marshalling; skip current-owner reconciliation; allow stopped rendering;
omit real observer connection; skip waiting for actual command; lose the original command
exception beside a render exception.149 uses the10second fixture condition watchdog, not
process termination.146 retains the actual SettingsSession observer failure with the inner
serialized-context exception.136's earlier watchdog-only version remains.151 originally
fails CS0168 because its deliberate exception omission leaves the capture unused;155 removes
that capture binding without suppressing warnings and reaches the intended runtime failure.

137–141 were prepared against135 but never run after the ownership correction. Their255
files are retained and excluded from acceptance. No failed result or source is overwritten.

## Commands and binding

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated outputs: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 145 -Source render-host-source-145 -Mode owned
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 152 -Source render-host-source-152 -Mode prior
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 153 -Source render-host-source-145 -Mode retained
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-owned-157.ps1
~~~

Original132/133/134/135/136/144 and controls use the same runner with matching source/attempt
and the exact mode in their stages file. Plan154 maps146–151; preparation156 maps151to155.
run-owned-controls154 verifies146–150, then stops at151's compile failure;155 is run directly.
Readback157 independently verifies all final expected failures, including155.

Readback157 binds16run-input sets/825input observations,14clean builds and42accepted DLL
consumers;134/151 are explicitly separate compile failures.736unchanged126file comparisons,
three raw frames, exact145/152entry reconstruction and exact control transformations pass.
It revalidates the125/127artifact chain and current input manifests. Source files and
referenced consumer DLLs are not claims of runtime module-load tracing. All owned renderer
processes have exited, and src/tests/eng/.github still match main9ba16ec.

The inherited content stdout scope saying unchanged host is stale; final source manifests
and this record establish the changed host. Only its individually verified numerical
case/assertion/decoder records are used. Document links/diff and normal commit hooks are
the repository verification scope; no product gate or CI is started for these documents.

## Explicit limits and next boundary

The application callbacks are real, but directory/launch/copy/settings provider ports are
scripted. CopyHold pauses a fixture provider, not kernel I/O. The stale settings case
deliberately mutates the actual application owner outside the host before releasing a real
pending settings write; it proves latest-owner notification qualification, not another
supported UI command route. CommanderWindow itself is unchanged.

Rendered/action/counter/error lists are experiment diagnostics. QueuedRenderErrors captures
unexpected queued-render exceptions for inspection; no production fatal-exception recovery
or bounded diagnostics storage policy is accepted. The tested command-start failure does
retain its real command lifetime. Ordinary success/cancellation/Stop results do not prove
every possible dispatcher-shutdown/error policy or actual keyboard, pointer or IME behavior.

Next compose the separately measured117source limits and explicit bounded ranking outcomes
with this existing lane/owner. A work limit must not become a successful empty result or an
unexpected worker defect. Preparation reuse, source adapters, private bookmark/atomic
SelectionSession migration, path-depth/native allocation policy and actual input/design
remain open. No product API/default/format/design is accepted, no Preview is distributed,
and536/0097 stay open/proposed. All unfinished D work and original evidence remain.