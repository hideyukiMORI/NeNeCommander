# Search semantic observation projection — December 3, 2026

Issue536; ADR0097 remains proposed. The neutral experimental picker previously rendered
rows, text and image attachment without distinguishing whole-query limits or expected
content outcomes. This unit adds one read-only observation from the existing Application
selection owner and shared content lane. It changes no production source, provider,
action route, numerical default or final visual design.

## Invariant and implementation

Current app-state-source-408 derives from native397. The four implementation files are
Checks/SelectionObservation.cs, Checks/WindowRuntime.cs, App/Probe/PickerProbeView.cs and
App/Probe/PickerObservationText.cs. Observe runs on the existing serialized context,
reads the exact Application scope/query/result receipts and qualifies preview requests
through the existing IsContentCurrent. It does not dispatch, reconcile or acquire work.
The view reads that current observation even if its supplied snapshot is old.

The immutable projection distinguishes inactive/waiting/completed-or-limited ranking,
absent/waiting/text/image/refused content, and an already observed worker fault.
Text retains the strict decoder's exact outcome, input EOF/cap and display end. Images
expose dimensions only, with no pixels, handles or render owner. The existing diagnostic
image refusal strings and SelectionResultStatus enum remain experimental contracts;
this does not accept their production API shape. Diagnostic English tags and runtime
failure type names are test instrumentation, not final localized wording.

An old immutable text observation remains historical text after retirement. It grants
no current action or resource authority and is not claimed to revoke bytes already
given to a consumer. Fresh identity at open still cannot certify historical
DirectoryEntry identity. Actual sharing refusal normalizes to ProviderUnavailable;
the view does not invent AccessDenied or IdentityChanged.

## Selected verification and reuse

Original403 changes only the test selector and one new test file. Two separate actual
offscreen CommanderWindow processes fail at condition2: query length limit and observed
empty text have no explicit visible state. The same tests pass405 after the projection.

| Accepted run | Groups | Conditions |
| --- | ---: | ---: |
| 405-state-limit and405-state-empty | 2 | 4 |
| 406-state-matrix | 16 | 34 |
| 406-notice-input | 6 | 12 |
| 406-notice-callback-reentry and406-notice-callback-stop | 2 | 11 |
| 407-state-authority | 1 | 8 |
| 408-state-fault-rank and408-state-fault-content | 2 | 13 |
| Total | 29 | 82 |

The matrix uses actual synthetic local files and native controls: pending ranking,
complete empty results versus whole-query limit, empty/invalid/binary/unsupported text,
character/line/input caps, actual held-read waiting and stale retirement, valid image,
image signature refusal, sharing refusal, missing file, cancellation drain and Stop.
The existing publication/input and synchronous callback cases cover the directly
changed native paint boundary. Unchanged ranking/native/decoder/keyboard suites and
earlier paint benchmarks are not restarted.

407 deliberately cancels the actual Application owner before host Reconcile. The
read-only observation immediately rejects the old published payload, does not mutate
the cancelling owner, and cannot repaint it through a supplied old snapshot. Canonical
reconciliation still owns retirement. This is an injected boundary, not evidence that
the normal product produces this exact external sequence.

Independent review identifies missing direct proof for both new WorkerFailed arms.
408 adds only tests: publication callback failures reach the actual rank/content lane
owner; after Fault settles, the next explicit Paint shows failure without old rows or
content. The exact single exception remains through settings drain and Stop, after
which observation is Inactive/Absent. This proves no automatic fatal-notification or
production fatal-response policy. Final read-only review accepts the correction and
finds no new required change.

All four implementation files are byte-identical405/406/407/408. Later copies add only
new test methods/selectors, so successful405/406/407 units are reused, not repeated.
Two single-omission controls based on408 fail at the intended assertions:
409 removes current content qualification and fails authority condition3;410 restores
the supplied snapshot as view owner and fails matrix condition6. No mutation score is
claimed for these two causal controls.

## Original failures, bindings and commands

Preparation404 fails because a PowerShell Write alias wins over the intended function,
then a CRLF/LF needle fails. No source edits are saved. The outer command still starts
an unchanged original build, which succeeds but is explicitly excluded as redundant.
Both the failed preparation and unnecessary build remain.405 fixes the preparation
name and newline matching in a new source copy. No original result is overwritten.

Readback411 validates9 complete source sets/7754 input observations, every declared
source delta and both exact omission substitutions. Seven selected builds have
zero warnings/errors; the separate404 build is recorded but excluded.84 nonself
producer/consumer pairs bind accepted610 Domain/Infrastructure and the experimental
Application/Presentation/Checks consumers.13 raw runs include9 accepted successes and
four expected original/control failures. Each retained run directory also records
App, Checks and four dependency DLL hashes, byte counts and pre-run modification times;
the often-identical apphost executable hash alone is not the managed program identity.
These are retained-artifact bindings, not a new runtime module-capture claim.

All1787 accepted product/test/tool inputs match exactly; product diff to main is zero.
No owned403–410 executable remains. Independent review and root readback are retained
in app-state-review-412.json. Sources/results/generated output remain because536 is
unfinished; no cleanup eligibility is claimed.

Evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Outputs: D:/NeNeCommander/outputs/search-preview-20261203/app-selection-<attempt>.
Exact stage argv, start/end/exit records are retained per attempt.

- pwsh -NoProfile -File <evidence>/build-app-selection.ps1 -Attempt <id> -Source app-state-source-<id>, ids403/405/406/407/408/409/410;404 excluded as above.
- pwsh -NoProfile -File <evidence>/run-app-selection-probe.ps1 -BuildAttempt <id> -Attempt <run>, with all accepted runs in the table and original403-state-limit/403-state-empty, controls409-state-authority/410-state-matrix.
- pwsh -NoProfile -File <evidence>/readback-app-state-411.ps1 exits0.

This isolated contract investigation selects native projection/ownership proof under
ADR0061. It starts no product CI, full gate, product coverage or product mutation.
Native controls are driven programmatically; physical keyboard/IME, accessibility,
DPI, final labels/layout, complete-pipeline/native resources, accepted numeric/provider
contracts and the requested Claude /design Canvas consultation remain prerequisites.