# Search App render ownership reconciliation — December 3, 2026

Status: bounded isolated composition accepted. Issue536 remains open, ADR0097 proposed.
No production search activation or design/default acceptance.

## Accepted prerequisite and invariant

Issue607 is complete through PR608 and closing PR609, synchronized at main d628c61.
The accepted product and final documentation trees exactly match their reviewed heads.
All 8,112 raw/generated files are permanently retained; the original607worktree/output
are absent. Branches/commits and all unfinished search artifacts remain.

This unit imports main into the536 documentation branch, then connects the exact accepted
CommanderRenderWork and two actual CommanderWindow consumers to immutable experiment318.
The existing _paneWork remains the sole ordinary window owner. Unified selection and the
ranking/content lanes keep their existing owners and common shutdown. Initial rendering
cannot release already-started coordinator work; settings finalization waits for actual
pane and preview completion. No second renderer, owner, dispatcher or action path is added.

## Original causal reproduction and selected proof

Source334 copies all318 inputs and changes only three test files: fixture access to the
existing SettingsSession/listing, a direct test bridge to RenderAfterAsync, and four new
render-failure cases. Original actual rendering methods remain unchanged. Both builds
334 and335 pass with zero warnings/errors. All four334runs fail the exact sixth condition,
Owner retains started task after render failure. Their original source/results stay.
These control processes do not certify orderly cleanup after the failed assertion.

Source335 differs from334 only by adding the exact accepted helper and substituting its
call in the two actual render methods. The entire new test case file remains identical.

| Selected unit | Result |
| --- | --- |
| Existing actual window composition from318 | 11 groups / 41 conditions pass |
| Initial-load rendering with held work, later success or fault | 2 groups / 30 conditions pass |
| Ordinary Refresh rendering with held provider, later success or fault | 2 groups / 30 conditions pass |

The four new cases hold an actual native preview lease on synthetic D fixtures. Ordinary
Refresh drains it before starting the provider/render callback; the initial-load bridge
holds preview and coordinator work independently. After the render error, the real pane
owner stays occupied, new selection is refused, and one terminal Stop closes admission.
Native completion alone does not admit settings while coordinator work remains held.
After both drain, a deliberately held final settings write still delays Stop completion.

The recording owner observer receives every exact render/work exception once. Unified
Stop then returns the same original error objects after complete drain and settings.
This composed Stop policy differs from607's isolated plain-owner probe, whose observer
records the fault while the plain owner drain completes. The new tests assert the actual
unified policy explicitly, including one final placement write and no retained image.

## Commands and bindings

Permanent evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Generated output: D:/NeNeCommander/outputs/search-preview-20261203.
Current source: app-render-source-335. Original control: app-render-source-334.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 334 -Source app-render-source-334
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 334 -Attempt 334-render-after-success
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 335 -Source app-render-source-335
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 335 -Attempt 335-baseline
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 335 -Attempt 335-render-after-success
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-app-render-336.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-app-render-337.ps1
~~~

The same run command executes each of after-fault, intent-success and intent-fault with
its matching334/335 prefix. Stage records retain exact arguments, start/end and exit for
all nine processes. Both original and corrected outputs remain; no test was retried.

Final readback337 binds 2,523 input observations across318/334/335, two clean builds,
12 accepted Domain/Infrastructure consumer pairs and12 actual experimental layer/runtime
consumer pairs. It verifies the exact two final methods and helper against current main,
the complete source differences and every executed binary hash. No owned executable remains.
Application and prior selection/reader/renderer logic remain byte-identical to318.
The536 product source/tests/tooling exactly match acceptedmain; no product suite or CI repeats.

Original336 saved valid JSON but its console projection printed null OrderedDictionary
properties. Its raw experimental list also includes six same-file comparisons with different
path-separator spelling.337 normalizes absolute paths and removes those self-comparisons
from the consumer count; it reruns no source/build/test. Original336 remains unchanged.
Import333's sole PROJECT_STATE merge conflict retains both original histories. Minor failed
read-only path lookups and a command-scoped Git ownership refusal made no product change.

## Review and remaining boundaries

Root directly reviews the exact two-file reconciliation, unchanged four-case controls,
actual native/ordinary wait ordering, complete fault identity and settings guard. No further
required correction is found in this unit; no separate independent verdict is claimed for335.
The independent607 product review remains evidence for607 only.

These are offscreen actual WinUI methods with a test startup seam, scripted ordinary providers
and settings, a nonthrowing recording observer, and an unattached owned Image. The read hold
is before native byte reading while a real lease is owned. No physical keyboard/mouse/IME,
normal production startup, actual ordinary file effects, production fatal-handler recovery,
in-call native cancellation, native/GPU memory bound or accepted visual design is established.

Next investigate fresh painting after reconciliation, including old supplied progress/session
snapshots and synchronous view callbacks. Compare any original-host defect with current main
before deciding on a separate product correction. Actual new picker input/view/focus/IME,
numerical/native resource limits, design handoff and other ADR0097 prerequisites remain.
Keep all unfinished worktrees, source snapshots, generated output and original failures.