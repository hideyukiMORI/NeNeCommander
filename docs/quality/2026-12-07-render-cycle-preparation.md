# Serialized rendering cycle preparation — December 7, 2026

Status: fourteen selected cases are accepted locally for Issue536. Eleven independent cases
reuse64/67; three owner-dependent cases pass209 against the accepted main620 contract. Normal
CommanderWindow activation remains pending; isolated composition is recorded separately.
Normal input, final design/ADR0097 and shared security adoption remain pending. Publication is held.

## Invariant and migration

A callback during painting requests a later current-state pass instead of recursively changing
the same view. Every deferred asynchronous caller receives the original rendering outcome;
CommanderRenderWork and the existing AsyncWorkOwner retain already-started coordinator work
through actual drain. The sole ordinary action executor remains unchanged.

CommanderRenderCycle migrates the retained experimental App692 rendering coordination. It
reconciles before capturing the current immutable CommanderSnapshot, coalesces finite synchronous
requests and completes deferred callers after the requested passes finish or the frame fails.
The synchronous caller keeps the exact original failure, including an AggregateException
container. Reset clears pending state after failure. Stop during reconciliation prevents capture;
Stop during paint finishes that frame's pending outcome and prevents another pass.

The final implementation uses a synchronously completed Task exception boundary, following the
existing rendering callback approach. A narrowly caught OperationCanceledException is retained
until Render rethrows it; this preserves the original object rather than losing it behind a
cancelled Task. RenderAsync retains the existing cancellation classification. This neither
reclassifies rendering cancellation as a defect nor changes CommanderRenderWork's established
cancellation/fault precedence. No broad catch, allowlist change or suppression remains.

The class orders rendering and owns no worker, dispatcher, timer, pane action or view. Its caller
must serialize access on the UI context. Cross-thread synchronization and fairness for endless
reentry are not claimed. Actual window composition remains a separate atomic change. No existing
production implementation, dependency, numerical policy, resource or preexisting test changes.

## Current selected proof

Ten core cases cover fresh capture after reconciliation, coalescing without recursive painting,
multiple pending async callers, exact paint/reconciliation failures, reset, Stop during reconcile/
paint, initial asynchronous failure and two exact cancellation/classification boundaries. Three
real-owner cases start work inside painting and invoke Stop reentrantly before the outer frame
fails. Immediate work, held success and held failure all preserve ownership; both independent
original errors survive held failure. One additional case preserves the original multi-error
aggregate container and both leaves for synchronous/deferred callers.

64passes13cases/0skips after the changed exception boundary, with0warnings/errors. Its product
format/test format/build/test process times are5.68/5.90/21.85/2.73seconds; runner time608ms.
Final review then identifies the distinct aggregate-wrapper identity boundary. Only its new
independent case runs in67:1case/0skips, clean build; format/build/test times5.48/12.32/2.37seconds,
runner359ms. Every2021input used by64remains unchanged and all3normal production DLLs exactly
match64, so those13successes are reused. These are engineering times, not rendering latency.

Canonical subset68measures203Presentation/App Preview sources with0findings and4unresolved
invocation observations. Engine/reference/source hashes are retained; this is not a whole-repo
gate. Binding69matches2022current inputs, all2017pre-unit inputs unchanged and five new source/
test files. Three normal test-consumer pairs match their producers. Final sources/four DLLs/TRX
remain in `D:/NeNeCommander/evidence/search-preview-20261207/render-cycle-source-69`; the13-case
source/DLL/TRX snapshot remains in render-cycle-tested-64. The69console inherits an old literal
four-file label; its checked added-file list and actual snapshot contain five, as read back.

Earlier60/61eleven-case proof remains labelled with its old broad-catch implementation and does
not establish the final source. Existing render-join/owner/ranking/parser/native/renderer/caption
source guarantees are reused within their original consumers. New test binaries imply no current
App/native binary identity. No App caller changes yet, so no App build/native run is selected.
Actual composition needs its own dependent proof. No unrelated behavior, mutation, coverage,
independent review, full/deep CI or release run is added.

## Commands and retained attempts

Permanent evidence: `D:/NeNeCommander/evidence/search-preview-20261207`.
Normal output: `D:/NeNeCommander/outputs/search-preview-20261207/product-renderer-05`.
Plans56/63/66precede their selected changes. Commands/inputs/stages retain expanded arguments,
environment, start/end, duration, exit and raw output.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-render-cycle-57.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-render-cycle-59.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-render-cycle-60.ps1
pwsh -NoProfile -File ./eng/conformance.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-render-cycle-64.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-render-cycle-67.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-render-cycle-static-68.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-render-cycle-69.ps1
```

57passes both formats, then build rejects two ignored TrySet returns (IDE0058).59explicitly
discards them and passes product format; test build rejects one expected/actual assertion order
(MSTEST0017).60corrects that order and first passes11cases. Original source/logs remain.

Normal save62then correctly rejects the broad exception catch (CS-017); no commit is created.
63replaces that boundary, preserving original failures and the existing cancellation contract.
Conformance64passes112rules before its changed13cases run. Current metrics68and binding69pass.
57/59/60/61/62and pre-change63sources remain; no gate was weakened or failing result discarded.
Only changed inputs invalidated their directly dependent proof.

## Publication hold and continuation

Query-caption5fadfc8 passed normal hooks locally, but automatic review rejected push/PR-body
update55before execution. It cited insufficient explicit approval for this payload/destination
despite the repository's standing normal-publication authorization. No push/PR update or alternate
retry occurred. The pending question names those nine files, prepared body55, the existing
NeNeCommander destination and Draft613. This later rendering unit is independently local.

Normal local saving follows. Actual window/view composition, Canvas consultation, isolated
physical keyboard/focus/IME and final adoption remain unfinished. Keep all unfinished output and
original evidence. This is a publication hold, not a cleanup rejection; no cleanup is due.

## Main620 dependency refresh — December 7, 17:44 JST

The original64/67 results above retain their original scope. Accepted main620 changes the
AsyncWorkOwner consumed directly by the three CommanderRenderCycleOwnershipTests cases;
those three successes cannot be carried forward using source identity of the render cycle alone.
209 therefore runs only these three cases against the already-built normal185 test assembly.
They all pass, with zero failures/skips; process3.588s and runner762ms. No rebuild is performed.
The remaining eleven standalone cases use unchanged relevant inputs and reuse64/67.

```powershell
dotnet D:/NeNeCommander/worktrees/issue-536-search-design/tests/NeNeCommander.Presentation.WinUI.Tests/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.Presentation.WinUI.Tests.dll --filter FullyQualifiedName~CommanderRenderCycleOwnershipTests --report-trx --report-trx-filename render-owner-209.trx --results-directory D:/NeNeCommander/outputs/search-preview-20261207/render-owner-209
```

Exit0. Receipt209 records the expanded arguments, exact test DLL/PDB and start/end. Binding210
confirms all2,027engineering inputs and three actual normal test-consumer pairs still match187;
it hashes and retains the original three-case TRX in the permanent evidence root. The exact
production/test binaries and sources remain in187's existing snapshot. No unrelated tests,
full gate, performance result or new feature acceptance is inferred. Separate actual-window
composition proof is recorded in [its quality record](2026-12-07-selection-window-composition.md).
