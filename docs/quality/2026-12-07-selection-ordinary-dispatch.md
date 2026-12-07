# Original window dispatch through shared selection work — December 7, 2026

Status: seventeen selected cases pass; one additional dual-fault case fails on the unchanged
common AsyncWorkOwner. Preparation remains incomplete for Issue536. This unit does not activate a search
entry, connect the final native view, accept ADR0097/design, or update a dependency.

## Invariant and change

CommanderWindow.RenderIntentAsync already owns exact external-filter completion, the original
typed CommanderSession.HandleAsync call, joined initial rendering and pointer/focus receipts.
The experimental692 host admitted that exact callback, but the migrated internal host had only
an observer argument and performed its own ordinary forwarding. Connecting it directly would
omit the window-specific callback. This gap is found before normal window connection.

CommanderSelectionHost and SelectionActionCoordinator now require the original dispatch callback
for ordinary work and Escape. There is no nullable callback, default dispatch fallback or new
command executor. SelectionSession still owns scope authority, AsyncWorkOwner still owns the
ordinary/interrupt tasks, and selected-result dispatch stays on CompleteSelectionAsync. The host
retains actual content drain, captured-context validation and Escape revocation before invoking
the original callback once. Movement retains its existing nonblocking invalidation policy.

The callback task is awaited with its complete exception set. Ordinary task cancellation stays
cancellation. The App callback, filter/pointer logic, ranking, content port, native decoder,
renderer, captions, resources and package pins are unchanged in this preparatory unit.

## Selected proof

Plan37 selects fourteen new callback-boundary cases plus three existing directly affected
host/observation cases. It covers drain-before-dispatch, changed-context rejection, Escape while
draining, movement without waiting, actual Stop/cancellation, synchronous and multiple task
faults, reentrant admission, typed palette forwarding, null callbacks/tasks, external pane
interrupts, picker cancellation and idle Escape. Final results are recorded after completion.
The two changed production files and four owning test files receive targeted formatting,
the owning Presentation test build, the selected test-DLL filter, and the unmodified CS-013
engine. No App build is selected yet: the App still has no caller of this inactive host API.
Its eventual real callback/view composition requires its own affected proof.

Existing ranking/model/native read/parser/lane/render/caption guarantees retain their unchanged
relevant source inputs. The final shared-contract/security adoption still needs the recorded
canonical and security proof. A focused test result is not that final adoption.

## Main reconciliation and retained attempts

PR615 integrates the independently verified HelpLabelOf refactor as cc72e25. PR616 integrates
its closing records as6606e7; cleanup14 confirms the614worktree/output absent, all442raw files/
134,830,391bytes retained and source branches/commits preserved. Search imports6606e7 with only
the accepted Help method changing outside documentation. The single PROJECT_STATE conflict
retains both histories. Initial35's whole-tail assertion was too strict for the other retained
search state edits; it stopped before writing resolution. The original state/conflict/log and
corrected resolution remain, and no successful product test was repeated for main movement.

The614closing publication helper initially mixed Git's line-ending warning into stdout and
stopped its exact-file-list assertion before staging. The original helper/log remain; separating
stdout/stderr allowed the normal hook/publication to complete. There was no product failure.
Read-only inspection of dependency PR577/597 did not change pins or adopt a runner/framework.

Permanent evidence: D:/NeNeCommander/evidence/search-preview-20261207. Source controls are
ordinary-callback-before-36; plan/commands/inputs/stage logs use selection-ordinary-37 names.
The normal build output remains D:/NeNeCommander/outputs/search-preview-20261207/product-renderer-05.
Keep all unfinished search sources, unique failures, experimental692/690 and earlier controls.

## Current results and additional defect — 09:24 JST

37 passes17cases/0skips and the owning build with0warnings/errors. Format, format-tests,
build and selected test process take18.27/31.28/45.00/4.25seconds respectively. The accepted
sources, TRX and normal test-consumer DLLs are preserved in ordinary-callback-source-38.
These are engineering durations, not product latency. Metric38b measures201sources with
0findings/4unresolved invocation observations; unmodified canonical engine sources and all
five explicit metadata references are bound by ordinary-preflight-38.json.

37's initial metadata parity check failed before metrics: the old App Domain DLL carries
revision8b6b47f, while the new test output carries4457bd1. Domain/Application source inputs
are unchanged; no binary-equivalence claim follows. Metadata38 uses the actual current
normal test consumers with the unchanged normal App WinUI references. An initial diagnostic
build omitted its EvidenceOutput property and wrote53new files under exact D:/bin/Proof,
D:/obj/Proof and D:/locks/Proof.json. Project identity, every creation time and absence of
links/live references identify those task-created outputs. They were preserved by three
same-volume moves to the dedicated ordinary-metrics-38 output, with all53sizes/UTC timestamps
verified and original exact targets absent. The first readback compared a JSON DateTime to
ISO text; its failed comparison changed no file. The corrected tick comparison passes.
No successful product test or diagnostic build was repeated to correct these bookkeeping
issues. All original scripts, logs and relocation records remain.

The new directly affected dual-fault case38b then fails: both original callbacks are observed,
but final Stop contains only one of their two independent exceptions. The existing common
AsyncWorkOwner.RecordFault assigns its most recent defect over the previous one. Its source
is unchanged from main6606e7. This prevents acceptance of the complete callback boundary.
The correction belongs in a separate focused main-based Issue, preserving single-fault
identity, each per-completion observer notification and one task owner. Preserve this red
case and all17successful cases; do not substitute a last-error-only assertion or duplicate
fault owner. No search activation or final unit acceptance has occurred.
