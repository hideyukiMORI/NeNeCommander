# Picker preview selection ownership — December2,2026

Issue536, proposed ADR0097. Standalone proof; no content-provider or product activation.

## Invariant and scope

The same prototype coordinator now admits preview only from the exact current
SelectionSurface, displayed SelectionView and candidate belonging to its complete result.
Submit and SelectPreview share one CanSelect predicate. Each accepted preview selection
has a fresh immutable owner carrying the exact candidate and typed VisibleCandidate/
DirectoryEntry. Query text, labels, path spelling and ordinals grant no preview authority.
The existing one-active/latest-pending PumpLane carries that owner in its request; result
installation checks the exact current selection/view/source. A/B/A cannot revive a payload.

Query updates enter the common Replacing phase and revoke view/selected authority before
any lane cancellation or disposal callback. Both ranking and preview transitions occur
under that phase. New ranking may progress while cancelled preview remains blocked.
Reentrant selection replacement retains only the latest qualified request. Preview/action
quiescence still uses the actual canonical604 AsyncWorkOwner and actual CommanderSession
row/Open after real lane cleanup. No second provider or per-selection task is introduced.

This is picker preview-request ownership only. Fake payloads perform no content read.
A typed listed entry is not proof that the underlying file is unchanged; the separate
fresh-handle/content observation/provider boundary remains required. Shared pane/picker
preview return, actual settings queue and atomic production selection migration remain open.

## Original failure, correction and results

Source72 passes10cases/52assertions, then fails reentrant window Stop. Diagnostic73 keeps
identical implementation and observes rankingStarts=1 even though Stop succeeded, reopen
was refused and no payload remained. StopCore had deferred starting lane Stop until an
initial await, allowing an already queued ranking request to begin after common stopping.

Source74 reserves the one complete Stop task before any external callback, synchronously
starts pane/ranking/preview Stop, then supplies all three tasks to the async all-outcome
observer. Each lane therefore closes its pending admission in the current turn.
Diagnostic74 records rankingStarts=0; reverting only this block in control78 restores1.
The original72/73 failure and all results remain immutable.

74 passes25cases/134case assertions plus1runner guard, zero warnings/errors. This includes
the14 new preview cases,2 new queued/reentrant Stop cases and9 directly affected existing
selection/view/ordinary-Escape/window/left-right-Open cases. The earlier whole34-case unit
is not claimed as rerun or fully reaccepted on this changed host.

Read-only review79 finds no additional required implementation correction. It identifies
the need to combine multiple lane failures and a remaining held lane before claiming
all-outcome evidence. Source82 changes only test registration and one new case: independent
ranking cancellation, held-preview cleanup and injected settings failures survive exactly
once; settings waits for the last real drain, all owners/payloads finish, failed Stop stays
terminal.1case/10case assertions plus1guard passes. The unchanged74 implementation proof
is reused. Total current scope:26distinct cases,144case assertions and2runner guards.

|Control|Single change|Detected assertion|
|---|---|---|
|75|Omit preview CanSelect|Equal candidate fields cannot authorize preview.|
|76|Omit preview invalidation on query change|Query change must cancel the prior selected preview once.|
|77|Substitute first source item for the chosen typed target|Exact displayed candidate/original entry must reach the worker.|
|78|Restore deferred lane Stop|Stopped transition must start no new ranking and must drain old preview.|

All four controls compile clean and exit1 at the planned assertion. These are causal
controls, not a mutation score. No unrelated product tests, full gate, CI or native UI runs.

## Evidence and exact invocations

Permanent root: D:/NeNeCommander/evidence/search-design-20261202.
Output root: D:/NeNeCommander/outputs/search-design-20261202/preview-selection-NN.
All source copies, controls, scripts, inputs, stage commands and original logs remain.

Invoke history uses pwsh -NoProfile -File
D:/NeNeCommander/evidence/search-design-20261202/run-preview-selection-72.ps1,
then -Attempt NN -Source ROOT/SOURCE, optional -SelectedCase VALUE and -ExpectedExit 1
for negative cases. ROOT is the permanent root above.

|Attempt|Source|SelectedCase|ExpectedExit|
|---|---|---|---|
|72|preview-source-72|omitted (22requested)|0; actual1 retained|
|73|preview-reproduction-73|preview-query-stop-reentry|1|
|74|preview-source-74|omitted (25cases)|0|
|75|preview-control-75|preview-forged-admission|1|
|76|preview-control-76|preview-query-retires|1|
|77|preview-control-77|preview-exact-target|1|
|78|preview-control-78|preview-query-stop-reentry|1|
|82|preview-source-82|preview-multiple-stop-faults|0|

Stages retain the exact expanded restore/build/run arguments, times and exits. These are
historical commands, not instructions to overwrite attempts.

Readback81 validates seven28–29input sets, unchanged canonical604 owner/nine helper files
and all actual Application/Domain consumers against accepted604 retained DLLs and earlier
readbacks41/46/68. Readback83 validates all30inputs for82, all unchanged74 implementation/
dependency files, its normal consumers and the test-only extension. Initial reader80
stopped under StrictMode on an empty Measure-Object.Sum before creating a receipt;
failure80 remains,81 explicitly totals from zero. No behavior rerun for reader correction.
All eight executable attempts build with zero warnings/errors.

## Remaining boundaries

Actual file reads, fresh handle/identity/change observations, encoding/formats/native
decoder integrity/allocation/lifetime and security policy are not implemented by these
fake payloads. Shared pane/picker preview ownership and return after quiescence remain
uncomposed. Settings remains an injected callback;82's third failure is not actual queue
evidence. Private bookmark navigation ownership, real atomic SelectionSession migration,
other source validators, native input/IME/focus/repeat, concurrent public entry, numerical
limits and approved design handoff remain open. Keep0097 proposed and536 open.

Next connect the existing actual SettingsSession.StopAsync queue boundary through normal
application actions in the same isolated fixture. Preserve all original sources/output;
unfinished search requires no cleanup and has no outstanding permission hold.

## December2 settings-boundary continuation

[Actual settings connection](2026-12-02-search-settings-drain.md) supersedes only this
record's injected-settings limitation: source88 connects the unchanged host to actual
CommanderSession/SettingsSession using scripted storage. Its seven new cases and two
controls do not change or rerun the earlier26-case preview unit. Real disk/App/window
behavior and all other native/product-migration requirements remain open.
