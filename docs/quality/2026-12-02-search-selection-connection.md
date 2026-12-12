# Visible selection and two-lane connection — December2,2026

Issue536, proposed ADR0097. Status: standalone evidence; no search activation.

## Invariant and mechanism

One experimental coordinator owns current surface, displayed result view and pending
action. Source replacement and close/reopen create fresh authority even on identical
actual pane snapshots. Each ranked candidate retains its exact visible-source candidate/
DirectoryEntry; no label/path/ordinal lookup authorizes dispatch. Submission requires
the exact current displayed view and membership in its complete result. Query updates
revoke old views before cancellation/disposal callbacks; A/B/A cannot revive them.
The initial empty-query view preserves source order and retires when ranking starts.

The common phase closes selection and both lanes before callbacks. The actual
AsyncWorkOwner ordinary task owns both pump drains and final validation, then immediately
calls actual CommanderSession qualified row/Open without an await or external callback
gap. Existing reducer/navigation/launcher remains the only action route. Escape uses
the canonical single interrupt during pending selection and ordinary application work.
Actual palette/context validation is unchanged and receives normal intents after drain.

This evolves host31/visible43 in a separate executable, not the proposed atomic product
CommandPaletteSession-to-SelectionSession migration. Public scopes are read from actual
CommanderSnapshot; private bookmark navigation ownership and real coordinator derivation
remain unproved.

## Results and preserved failures

|Unit|Observed result|
|---|---|
|49|Clean build;23cases/150case assertions pass, then uncompleted scripted Locations catalogs cause the20-second diagnostic watchdog failure. No product defect inferred.|
|50|Optional completed-catalog setup only for Locations; remaining3cases/13case assertions plus1runner guard pass. Host/lane/candidate/owner unchanged. This preliminary26-case result misses the later review defects.|
|51–53|Omitted current-surface, exact-candidate and final-public-scope guards fail their planned assertions.|
|54|Omitted preview wait unexpectedly passes: the original test checked before ranking continuations settled. This is retained as failed detection.|
|Source50 read-only review|Finds both ordinary Refresh Escape entry routes rejected, and old-query candidates accepted using source membership alone.|
|55/56|Both Escape routes fail the exact assertion after the actual pending read and host are cleaned up.|
|57/58|Old alpha result is wrongly submitted after switching to zeta, while new ranking is pending and after completion. Exact assertions fail.|
|59|Restores ordinary Escape through TryStartIntent and requires exact SelectionView/result membership. Drain tests use a completed current ranking and settle the controlled queue after ranking Stop while preview is held.30cases/177case assertions plus1guard pass.|
|60|Implementation unchanged;4new cases/19case assertions plus1guard pass: A/B/A, result membership/forged view, initial-view retirement and cleanup reentry.|
|61–63|Final omitted preview wait, exact view and result membership fail their planned assertions.61 establishes the corrected wait test detects missing actual drain.|
|64|Omitted surface check fails the stale lane-offer assertion. Exact-view validation now independently rejects stale submission, so the originally planned first assertion no longer fails. Both plan/result remain.|
|Final read-only review67|No further required correction in source60. Reviewer did not run tests.|

Current bounded proof:34 distinct cases,196 case assertions and2nonempty-run guards
across59/60. All16 attempts49–64 build with0warnings/errors.59 changes common admission,
so all30 directly consuming cases rerun.60 changes tests only;59's identical implementation
proof is reused. No unrelated product suite, CI, coverage, mutation score, native UI or
new Preview distribution ran.

Cases cover same-pane replacement/reopen; both actual active-side Open routes and singleton
focus/selection; held action/duplicates; callback admission; actual ranking while preview
remains held; final pane/public-scope changes; pending Escape/Stop; cleanup cancellation
faults; busy refusal without consumption; actual palette/context submission;9public scopes;
forged candidates and query-view boundaries. Direct fixture scope/pane injection is
adversarial final-validation evidence, not legitimate competing production routing.

## Inputs, execution and retention

Permanent root: D:/NeNeCommander/evidence/search-design-20261202.
Generated output: D:/NeNeCommander/outputs/search-design-20261202/selection-NN.
All sources, controls, original failures, logs and expanded stage commands are retained.

Actual Application/Domain DLLs are accepted604 normal consumers preserved under
stop-faults-20261202/completed-raw-24/worktree-ignored. Prior readbacks41/46 bind them to
main9ba16ec and accepted App14 hashes; all16 output consumers match. ActualAsyncWorkOwner
matches accepted604 source11. Nine unchanged scripted helpers match visible43; no real
filesystem or Shell operation occurs.

Readback68 checks all16 sets of25–27 inputs, consumer DLLs and identical59→60 implementation.
Reader65 retained a stale True after Contains on empty54 stderr; strict retry66 stopped
on the empty-log issue without a receipt. Both failures remain.68 uses File.ReadAllText
and explicitly proves54's missed detection and64's changed assertion. No behavior rerun;
do not cite65 as final successful proof.

All invocations use pwsh -NoProfile -File
D:/NeNeCommander/evidence/search-design-20261202/run-selection-49.ps1,
followed by -Attempt NN, -Source ROOT/SOURCE, optional -SelectedCase VALUE, and
-ExpectedExit 1 for negative runs. ROOT is the permanent root above.
Stages49–64 retain exact expanded dotnet arguments, timestamps and exits.

|Attempt|Source|SelectedCase|ExpectedExit|
|---|---|---|---|
|49|selection-source-49|omitted (26 requested)|0; actual1|
|50|selection-source-50|selection-block-locations,selection-block-bookmarks,selection-forged-ranking-candidate|0|
|51|selection-control-51|selection-replace-same-pane|1|
|52|selection-control-52|selection-forged-ranking-candidate|1|
|53|selection-control-53|selection-pending-settings|1|
|54|selection-control-54|selection-drain-left-open|1; actual0|
|55|selection-reproduction-55|selection-ordinary-escape-direct|1|
|56|selection-reproduction-55|selection-ordinary-escape-route|1|
|57|selection-reproduction-55|selection-old-query-pending|1|
|58|selection-reproduction-55|selection-old-query-complete|1|
|59|selection-source-59|omitted (30cases)|0|
|60|selection-source-60|selection-view-aba,selection-view-membership,selection-initial-view-retired,selection-view-retirement-reentry|0|
|61|selection-control-61|selection-drain-left-open|1|
|62|selection-control-62|selection-old-query-complete|1|
|63|selection-control-63|selection-view-membership|1|
|64|selection-control-64|selection-replace-same-pane|1|

These are historical invocations, not instructions to overwrite immutable attempts.

## Remaining boundaries

Preview requests are still synthetic strings: exact selected candidate/view authority is
not connected to preview requests/publication. This proves lane lifetime/action quiescence,
not authority to preview a real file. Settings finalization is an injected callback, not
the real settings queue. Connect these through the same sole-owner design next.

Actual atomic selection migration, private bookmark-navigation latch, command/bookmark/
history sources, native input/IME/focus/repeat, arbitrary concurrent calls, numerical
source/text/work/retained limits, preview encoding/formats/native allocation/lifetime and
approved design handoff remain open. No memory/latency/native/product acceptance follows.
Keep0097 proposed and536 open. Preserve unfinished worktree/output and every failure;
no cleanup or permission hold is pending for this increment.

## Later preview connection

The [typed-preview increment](2026-12-02-search-preview-selection.md) supersedes the
string-request limitation for picker requests only. It also exposes a previously untested
deferred-Stop gap in this host shape: queued ranking can start after common stopping.
Original72/73 retains that failure; source74 synchronously starts every lane Stop after
reserving the whole task. Use latest source82 for current prototype work. This dated34-case
record remains historical scoped evidence, not proof of that previously untested boundary.
