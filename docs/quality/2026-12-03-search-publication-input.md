# Search publication notifications and native input — December 3, 2026

Status: bounded isolated prototype362 verified. Issue536 remains open and ADR0097 proposed.
No production search, accepted design, entry binding or new release Preview is enabled.

## Invariant and canonical mechanism

Application SelectionSession remains the only query/result/candidate authority. A native
view keeps exact presentation receipts, never authorizing actions from a row index or label.
Rank and content publication must update the current painter automatically. Retiring content
must clear its old text/image before a replacement finishes. Publication rendering completion
and faults remain within the existing PumpLane AsyncWorkOwner; no timer, new dispatcher,
per-keystroke task or second work owner is added.

The existing Payload now owns one view-publication callback and one retirement callback.
PublishAsync first qualifies publication and attaches any native presentation, rechecks
whether that callback retired the payload, then awaits the current painter. The pump had
already installed exact retirement ownership before invoking any callback. Dispose revokes
fields, detaches/releases the native presentation and content, and calls the retirement
observer while retaining every cleanup failure. Reentry may replace or stop the request;
post-publication checks never dispose a replacement payload. UnifiedHost notifies the existing
CommanderWindow painter, which reads current authority and coalesces synchronous reentry.

A test-only neutral panel attaches real TextBox/ListView/TextBlock and the existing Image to
the actual copied CommanderWindow. Native TextChanged and SelectionChanged use exact current
query/results/candidate objects. Rendering suppresses synchronous feedback; an ordinal equality
check also discards a later native TextChanged echo of the already committed query. Composition
start/end handlers hold intermediate text and commit final text. Their test seam calls the same
handler bodies directly; it is not a physical IME exercise. No final key mapping/layout or
keyboard-focus contract is established by this panel.

## Trials and results

| Attempt | Observed result |
| --- | --- |
| 358 | Adds only the neutral panel, its test bridge and tests to348. Clean build. Original runtime has no publication notification; actual result rows stay empty at condition1. |
| 359 | Adds owned publication/retirement notifications and the existing painter connection. Automatic ranking/text assertions pass. Condition6 assumes TextChanged is synchronous with a native property setter and fails before the event is delivered; this fixture error remains. A strict preparation replacement first found two signatures instead of one, was recorded, then completed before the input manifest/build. |
| 360 | Python preparation omitted UTF-8, failed decoding cp932 before any edit, and the shell lacked an exit guard. It consequently built an exact359 copy unnecessarily. The build/source are retained; no additional test run or new evidence is claimed. Subsequent preparation uses explicit UTF-8 and a checked exit code. |
| 361 | Test-only change waits exact query/result identity and uses a held rank to observe retirement. Two real native echo defects appear: composition completion submits twice, and painting a reentrant query later resubmits that query. Publication fault and publication-Stop-fault cases pass3+4conditions. |
| 362 | Adds the committed-text equality guard in the test view and a direct retirement case. New input6groups/12conditions, reentry1/7, retirement1/6 and impacted actual-window baseline11/41 pass. |
| 363 | Only publication completion wait is omitted. Fault case fails condition2 because terminal drain loses the exact rendering error. |
| 364 | Only content view notification is omitted. Input case fails condition4 because real file content is never painted automatically. |
| 365 | Only retirement notification is omitted. Retirement case fails condition3 because old text remains while the replacement read is held. |

The current unit is21groups/73conditions:362's19/66 plus the unchanged361 fault cases2/7.
Their runtime/publisher/painter inputs are exact;362 only changes a text-dedup guard outside
their empty-query/no-TextChanged paths and adds tests. Those successful cases are reused.
The11/41 baseline is rerun because it directly consumes changed shared content lifecycle and
actual-window render/close callbacks. Other earlier successful units are not rerun or added to
this number. Partial failing runs remain failures. The three controls are causal comparisons,
not a mutation score or whole-product gate.

Input cases prove current ranking, native selection of real synthetic text/image content,
immediate retirement after the actual text event, stale held-read rejection, exact Unicode
text, the explicit composition-handler seam and terminal late-input rejection. Retirement
alone clears text without another explicit render request and retains the unchanged ranking.
A callback can replace a query without stale rows or native echo work. A callback fault,
including one thrown after reentrant Stop, reaches final shutdown exactly once; settings waits
for owned completion and its own held write. The previous actual-window baseline preserves
ordinary command/menu behavior, canonical action drain, cancellation and two-lane shutdown.

## Commands, input binding and review

Evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Output: D:/NeNeCommander/outputs/search-preview-20261203.
Current immutable source: app-notice-source-362. All original sources/results are retained.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 362 -Source app-notice-source-362
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 362 -Attempt 362-notice-input
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 362 -Attempt 362-notice-callback-reentry
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 362 -Attempt 362-notice-retire
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 362 -Attempt 362-baseline
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-app-notice-366.ps1
~~~

The same build entry runs358–365 with the matching app-notice-source directory. The same
run entry executes358/359-notice-input,361-notice-input/callback-reentry/callback-fault/
callback-stop-fault,363-notice-callback-fault,364-notice-input and365-notice-retire, with the
exact full arguments/start/end/exit stored in app-probe-stages-* and readback366. Each
independent process uses fresh synthetic D fixtures; there is no shared-desktop input injection.
All eight builds have zero warnings/errors;360 is the recorded redundant preparation failure.

Readback366 verifies7,639input observations over9sets (348 plus358–365), all8complete source
deltas,96nonself reference/consumer DLL pairs and13binary-bound runs. Application and
Presentation inputs remain exact348. Domain/Infrastructure consumers match the retained
accepted dependencies. No owned executable remains and product/test/tooling inputs are exact
maind628c61. Preparation359/360 records, original failing results and raw logs remain.

Root review367 checks authority before callbacks, publish-after-attachment reentry, exact
payload retirement, awaiting notification completion, all-error cleanup, query echo suppression,
terminal admission and source/test bindings. No further correction is required for this finite
mechanical unit. No independent review or accepted production conformance is claimed.

## Limits and next work

The panel uses neutral native defaults and may overlap existing content; it is a mechanical
fixture, not a visual handoff or usability result. Image attachment is to this test panel,
not an accepted product layout. Property assignment is not real typing, clipboard paste or
physical keyboard/IME. No focus cycle, Enter/Escape composition routing, screen-reader order,
layout/DPI/theme acceptance or production fatal-handler recovery is proved. The original
native-memory, PNG/provider-format, numerical-budget and full progress-paint-cost limits remain.
The requested Claude /design Canvas brief remains unsent while its intended endpoint is unknown.

Next inspect the actual input-context route for the new selection scope and measure the cost
of full-session notification painting with representative bounded data. Preserve one canonical
selection authority and native editing; do not introduce unaccepted entry keys or final styling.
Design/physical-input proof and the remaining resource/numerical prerequisites still precede
ADR0097 acceptance. Continue until hide says Stop; keep unfinished536 and all unique artifacts.
