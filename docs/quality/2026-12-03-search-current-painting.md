# Search current painting and deferred render ownership — December 3, 2026

Status: bounded isolated prototype343 verified. Issue536 remains open and ADR0097
proposed. No product activation, accepted design or new release Preview.

## Invariant and mechanism

The existing CommanderWindow painter must read current session authority after selection
reconciliation. A supplied earlier notification cannot revive old focus or a closed surface.
Synchronous view callbacks must not recursively mutate an in-progress WinUI row collection.
A rendering request deferred by that callback still belongs to the requesting ordinary work;
its completion and exact faults must remain behind the existing pane AsyncWorkOwner drain.

Prototype343 keeps one painter and no additional dispatcher or work owner. The App partial
coalesces synchronous render requests, obtains a fresh snapshot after reconciliation and
paints another pass only when reentry requested one. Ordinary command callers await the
shared completion of their deferred pass. The existing CommanderRenderWork join accepts a
Func<Task> in this isolated copy, retaining both rendering and the exact started work.
Void observer entry remains synchronous and preserves its original thrown exception.
The same exception is also delivered to each waiting owned render request.

This extends the prototype beyond607's accepted synchronous Action signature. The earlier
607 unit/mutation score is not claimed as proof for this experimental signature. Ordinary
Application/provider/selection/native-reader/ranking policy and all product files stay unchanged.

## Trials and outcomes

| Attempt | Exact scope and observed result |
| --- | --- |
| 339 | Copies accepted335; only three test files change. Two incorrect FileSystemPath.Name references cause CS1061 and cascading XAML failures. Original source/build logs remain. |
| 340 | Corrects only those test references to exact typed paths. Clean build. Delayed progress repaints old focus; supplied closed palette/settings snapshots revive old controls. Native SelectionChanged callback reentry triggers WinUI collection-modification COMException. All four original failures remain. |
| 341 | Only actual CommanderWindow changes to recapture current values. Three fresh-paint assertions pass, then an omitted final settings-store plan fails shutdown with Queue empty. Reentry still fails. These are not reported as complete successful runs. |
| 342 | Corrects the final settings fixture and adds two deferred-render cases. Three freshness cases pass17conditions. Reentry still fails; both nested success/fault cases lose the original render fault from the requesting owner. |
| 343 | Changes only actual CommanderWindow, its new Rendering partial, and the existing internal render join. The exact342 tests pass; previous actual-window and render-failure cases also pass. |
| 344 | Copies343 and omits only awaiting deferred completion. The exact deferred-success case fails condition6 because the requesting owner loses the render fault. |
| 345 | Copies343 and omits only the reentry guard. The exact reentry case fails with the original native collection-modification exception. |

The final343 result is21groups/140conditions across11processes: four freshness cases/23,
two deferred-render cases/16, previous actual-window11groups/41, and four existing initial
render/work failure cases/60. Both single-omission controls fail as expected; these controls
are causal tests, not a mutation score. All six successful builds have zero warnings/errors.

Deferred tests admit a task from an actual native SelectionChanged callback. The outer
synchronous paint throws its exact error, while the nested pane work remains held without
early defect observation. One terminal Stop closes admission and waits. After work success
or a second exact failure, held final settings still delay completion. The owner observer
and unified Stop each retain every original error once. The previous actual native-preview
and ordinary command/close cases are rerun because this shared painting path changed.

## Commands and source binding

Permanent evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Generated output: D:/NeNeCommander/outputs/search-preview-20261203.
Current source: app-fresh-source-343. All earlier sources and failures remain immutable.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/prepare-app-fresh-339.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 339 -Source app-fresh-source-339
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/prepare-app-fresh-342.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/prepare-app-fresh-343.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 343 -Source app-fresh-source-343
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 343 -Attempt 343-fresh-reentry
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-app-fresh-346.ps1
~~~

The same build entry runs340–345 with the matching app-fresh-source number. The same run
entry executes every exact argument retained in app-probe-stages-* and readback346: four
340, four341, six342, eleven343 and one each344/345. Direct PowerShell derivations340/341
and controls344/345 have complete pre-build source manifests; no test result was overwritten.

Readback346 binds6,750input observations/eight sets, six clean builds and one preserved failed
build,36accepted Domain/Infrastructure consumers,36actual experimental consumers and all27
executed binary hashes. It checks all seven complete source deltas, both omission outcomes,
zero remaining owned executables and zero product/test/tooling difference from maind628c61.
Application, previous Presentation files except the render join, and runtime/native pipeline
remain exact to335. Root directly reviews freshness, coalescing, exception propagation,
completion ordering, stopping and exact controls; no independent review verdict is claimed.

## Limits and next work

Old snapshots are deliberately supplied through a partial test bridge. The native callback
is a test subscription that forwards an ordinary intent. These adversarial boundaries do not
establish occurrence through unmodified normal product wiring; no separate product defect
or main correction is inferred. Any such correction first needs original-main reachability
and its own Issue/verification. The observer route now paints the whole current session;
its extra cost has not been measured or accepted as a production default.

Offscreen WinUI uses scripted ordinary providers/settings, synthetic D fixtures, a recording
fault observer and an unattached Image. No physical input, IME, production fatal-handler
recovery, normal startup, actual ordinary file effects, final design, native/GPU resource bound
or complete search acceptance is established. Finite callbacks do not establish fairness
against a malicious callback that continuously requests another render.

Before accepting this lifecycle design, also exercise already-completed nested work while its
render is pending and stopping during that callback. Actual new picker view/input/focus/IME,
source/resource/numerical limits and Claude /design Canvas handoff remain. Continue authorized
work until hide says Stop; retain all unfinished sources/output and original failures.

## Immediate work completion and reentrant Stop — evidence348–350

Source348 copies343 and changes only two test files: a new ImmediateRenderingCase and its
entry selection. No experimental App/Presentation/Application/runtime behavior changes.
Two actual WinUI cases pass16conditions. A native SelectionChanged callback starts an
already-completed task, then calls Stop twice while its render is deferred. The existing
pane owner is still occupied, the terminal task is shared and final settings have not begun.
The in-progress synchronous frame finishes or throws its exact injected color-event error.
Only after owned rendering completes does the held settings write start. Late notifications
cannot restart ownership or finalization. Both success and fault outcomes match exactly.

The new cases combine with unchanged343's21groups/140conditions as23groups/156conditions.
Readback350 verifies2,537input observations over343/348/349, two clean builds,24consumer
pairs, all four new run binaries and zero owned processes/product changes. Full343 tests
are reused because348 changes only the two named test files; they were not repeated.

Control349 omits only awaiting the render completion. Its immediate-success run passes;
the original harness expectation of early release is therefore a failed expectation, not a
successful causal control. The actual AsyncWorkOwner registers CompleteRun with
started.GetAwaiter().OnCompleted; on this synchronous UI stack, the pending completion
callback retains ownership even with the await omitted.350's wording "completing phase"
means this pending callback, not a claim that OwnedRun.IsCompleting is already true.
Review353 records that precision correction without changing original output or rerunning.

The same349 binary's immediate-fault run fails condition6: its owner omits the original
render error. That is the discriminating control. Both original success and failure remain;
no source, build or result is overwritten. There is no timing bound or mutation-score claim.

Exact new entries are build-app-selection.ps1 -Attempt348/-Attempt349 with matching
app-fresh-source directories, run-app-selection-probe.ps1 -BuildAttempt348/-BuildAttempt349
with each immediate-success/immediate-fault suffix, and readback-app-fresh-350.ps1. Full
commands/arguments are retained in the stage JSON; the same paths/prefix as above apply.

Current immutable source is app-fresh-source-348. Root direct review accepts these finite
immediate-completion/Stop boundaries. Normal product reachability, full-session paint cost,
unbounded hostile callback fairness and all earlier physical-input/design/native-resource
limits remain. Next prepare the actual picker input/view and obtain the specifically
requested Claude /design Canvas handoff; no product/search/ADR acceptance follows here.
