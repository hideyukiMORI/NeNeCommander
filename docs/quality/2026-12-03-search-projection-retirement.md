# Retire closed search projection roots — December 3, 2026

Status: isolated Issue536 experiment; ADR0097 remains proposed and product inputs are unchanged.
The resource ledger's frozen408 showed that UnifiedHost retained its last SelectionSource and
CapturedSource after cancellation/Stop. This change removes those two host references through
the existing lifecycle. It neither revokes caller-owned immutable snapshots nor promises GC,
freed bytes, native/GPU release timing or a process memory bound.

## Mechanism and invariant

Only Checks/UnifiedHost.cs changes behavior. RetireInactiveProjection preserves both fields
while the current Application SelectionPickerOpen has the exact projected source and Stop
has not begun. Otherwise it clears both fields, without callbacks, new work or disposal.
It runs at existing Reconcile entry, after that coordinator detects an invalid selection,
at existing DrainLanes entry, and after StopSelection establishes terminal authority.
Retirement therefore precedes downstream payload disposal/cancellation callbacks.

Existing active and pending request owners retain their own exact receipts. They still drain
through the same AsyncWorkOwner pumps; the existing preparation slot and payload/native
cleanup remain unchanged. Reentry can observe cleared host fields but cannot reopen while
pending/cancelling work still owns the scope. After full drain, a new open captures a fresh
source. Old caller results remain historical immutable values and cannot submit/query again.
A read-only observation of an externally revoked Application scope does not mutate these
host fields; the explicit canonical Reconcile call performs retirement.

## Selected proof

418 adds only a field-count probe and actual-window cases to frozen408. The probe reads the
two nullable fields in a test partial/bridge; it is not a production memory API. Both original
418 cancellation and Stop cases fail specifically on retained references after completing
real held-reader cleanup and one final settings write. Neither has an observed worker fault.

419 changes only UnifiedHost.420/421 add/correct tests only; the implementation bytes are
identical across all three. Four successful419 cases and the420 stale case are reused for421.

| Accepted actual-window process | Conditions | Established boundary |
| --- | ---: | --- |
|419-projection-cancel|14|Host roots retire during cancellation; actual reader still drains; reopen uses a new owner.|
|419-projection-stop|7|Terminal authority drops roots before held read completion; one settings write still waits.|
|419-projection-submit|14|Pending action drops roots but cannot launch before actual drain; canonical launch occurs once.|
|419-projection-external|14|Readonly getter leaves fields unchanged; explicit/repeated reconciliation retires them.|
|420-projection-stale|14|Actual passive pane snapshot replacement causes Application reconciliation and field retirement.|
|421-projection-rank|17|Held ranking and native reader survive field retirement; reader completion alone cannot end cancellation.|
|Selected total|80|Six processes/groups; all pass.|

The cancellation/submission/external/stale cases also observe retirement painting and reenter
reconciliation/open attempts. The dual-held case has no published payload to retire: original
420 incorrectly required a retirement-paint notification and fails at condition15 after the
preceding ownership/cleanup checks pass.421 explicitly proves that no notification occurred,
then deliberately Paints the cancelling state to check reentry. That is explicit rendering,
not a claim of automatic notification. The420 source/result/failure and correction record
remain intact. The experimental implementation was not changed in response to that test error.

## Binding, review and remaining work

Readback422b retains the unchanged4324 input observations across408/418/419/420/421, all four
exact source deltas, four clean builds and48 nonself producer/consumer pairs. Accepted610
Domain/Infrastructure producer hashes remain bound. Nine raw runs include six successes,
two original experimental failures and the one test-premise failure. App, Checks and four
layer DLLs plus apphost have retained-artifact hashes/sizes and modification times before
each run; this is not a new runtime module-capture claim. Apphost alone is not program identity.
All1787 accepted product/test/tool inputs match; product diff to main8f1c0f5 is zero and no
owned418–421 process remains. Root review finds no further correction for this selected unit.

422 originally misnamed the count as originalProductReproductions;422b renames that metadata
field to originalExperimentalReproductions and records the original hash. Both418 failures
are isolated search behavior, never main product. Original422 is preserved; no proof reran.

The resource ledger's separate pre-admission candidate/projection materialization remains
unresolved. Next investigate whole-source count/text admission before those new allocations,
without silently trimming candidates, introducing another owner or choosing final numerical
policy. Caller/test-history retention, shared immutable pane graphs, native buffers and
complete-path measurement remain explicit limits. Fresh versus listing-time identity,
provider/format/API policy, final Canvas design and physical input are still prerequisites.
No production migration, final ADR acceptance, new Preview or536 cleanup follows here.

Evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Final immutable source: app-projection-source-421.
Outputs remain under D:/NeNeCommander/outputs/search-preview-20261203/app-selection-<id>.
Original failures, fixtures, sources, generated binaries and all raw evidence are retained.

- pwsh -NoProfile -File <evidence>/build-app-selection.ps1 -Attempt <id> -Source app-projection-source-<id>, ids418/419/420/421: restore/build exit0, zero warnings/errors.
- pwsh -NoProfile -File <evidence>/run-app-selection-probe.ps1 -BuildAttempt <id> -Attempt <run>: exact accepted runs are in the table; original418-cancel/stop and420-rank failures retain full projection-prefixed IDs in stage records.
- pwsh -NoProfile -File <evidence>/readback-projection-422.ps1: exit0;422b is the metadata-only correction described above.

Verification is the affected experimental host/native-read/actual-window boundary under
ADR0061. No product CI/full gate/coverage/mutation or unrelated decoder/performance/input
suite is selected. Successful unchanged cases are reused. Controls are programmatic;
physical keyboard/IME, accessibility/DPI and accepted visual design are not established.
