# Actual CommanderWindow selection ownership — December 3, 2026

Status: isolated Issue #536 experiment. App source318 is the current successful composition.
Product main9ba16ec is unchanged; ADR-0097 remains proposed. This unit connects the previous
pane/picker prototype to the copied real CommanderWindow. It does not activate search.

## Invariant and canonical mechanism

The window's existing _paneWork is injected into UnifiedHost. The host no longer depends
on Fixture: it receives CommanderSession, the existing owner, optional observer, original
dispatch callback and final settings callback. The fixture-only constructor resides in a
separate harness partial. There is no second pane owner in the App composition and no second
selection authority. CommanderSession.CurrentSelectionResults projects the exact immutable
results retained by the existing Application SelectionSession.

Ordinary window ForwardIntent retains its existing qualification, filter exit, pointer
handling and RenderIntentAsync callback. The shared host owns that callback through the same
pane owner, retires content immediately for the seven previously proposed pure movements,
and waits for both lanes before content-consuming actions. Existing palette/menu commands
continue through their original typed submissions. New picker submission still uses the
same Begin/drain/Complete path and final synchronous Application validation.

The actual window's session/progress render entries call reconciliation. New picker action
progress uses the host observer and the window's existing render callback. The copied window
StopAsync reserves one terminal task, closes the window surfaces, then invokes the host's
existing shared stop. Both lanes and the actual pane owner drain before the window's real
CommanderSession.StopAsync placement/settings callback. Repeated Stop returns the same task.
Late queued settings notification cannot rebuild a stopping window.

The experiment links the host/native helpers as a library with the existing test assembly
identity. The App is the sole WinUI process initializer. The previous copied AsyncWorkOwner
file remains retained but is excluded from that library compilation; actual consumers share
the Presentation assembly's byte-identical accepted owner. One temporary Presentation friend
declaration permits the test library to inspect its existing internal ownership boundary.
This is experiment assembly plumbing, not an accepted production project/dependency graph.

## Selected verification and original failures

Standalone313 first passes the three injected-owner/drain cases, then fails a fixture
assumption that raw Escape closes the old command palette. The original palette contract
uses its qualified cancellation. Source314 changes only that test call: all28groups/
173conditions pass, comprising four new injection groups and24affected host groups.
No runtime correction or suppression is attributed to this fixture repair.

Actual App318 passes11groups/41conditions, with one settings write and zero observed faults:

- Real Loaded route and existing palette execution/cancellation and context-menu cancellation.
- Exact shared pane-owner identity and real PNG preparation attached to an owned Image object.
- Actual ordinary cursor input progresses while an obsolete native file handle is still held;
  its close precedes delivery of the current text preview.
- Picker Submit retains the real pane owner until renderer retirement, refuses competing Refresh,
  and reaches the existing launcher exactly once after drain.
- Picker cancellation retains ownership through the real read hold; old palette input cannot
  take that ownership. A staged ordinary Open is cancelled by the actual Escape route.
- The actual progress-observer entry detaches stale preview using current authority even when
  the supplied pane snapshot is old. This case explicitly invokes that observer after a scripted
  pane change; it is not evidence of a native progress event.
- Actual Window.StopAsync waits for independently held ranking and native-render preparation,
  then waits for the actual SettingsSession queue's held scripted store. One finalization,
  synchronous terminal admission and late-notification refusal are observed.

These are two distinct compositions and runs, not a claim that all28 standalone groups ran
inside App318. The earlier native reader/PNG/renderer/pump/ranking source is unchanged and its
bounded evidence remains separately reusable. No new raw-frame, native allocation, leak or
in-call cancellation measurement was made here.

Four final-source omission controls319–322 each alter one file after a clean build:

| Control | Omission | Actual detected boundary |
| --- | --- | --- |
|319|Use a new pane owner instead of the window owner|Existing palette completion becomes unowned by the window's idle check; SelectAll assertion fails before the planned explicit identity assertion.|
|320|Skip ordinary content drain|Actual Open no longer waits for held renderer retirement.|
|321|Skip actual progress-entry reconciliation|The obsolete Image attachment remains at the observer boundary.|
|322|Return window shutdown to the old pane/settings route|The shared search owner never enters its synchronous terminal phase; this is the assertion after the originally planned Stop/wait check.|

Controls319/322 are not falsely reported as hitting their initially planned assertions.
The first control-runner323 stops on319's boundary mismatch;324 reuses that original run and
executes only the remaining three. All four failures are retained. These are causal controls,
not mutation scores; failed processes do not certify successful orderly cleanup.

Original316 fails because the library project also globbed App XAML. Original317 removes
that accidental XAML input, then exposes duplicate SDK auto-initializer types from linking
an executable.318 uses a library and leaves initialization to App; warnings-as-errors remain.
The preparation315 shell/orchestration syntax failures occurred before creating source or
running a build and are recorded. Unrun reader325 is retained;326 uses the observed control
boundaries. No original failure output is replaced.

## Commands, bindings and retention

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated output root: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
& D:/NeNeCommander/evidence/search-preview-20261203/prepare-window-host-313.ps1
& D:/NeNeCommander/evidence/search-preview-20261203/prepare-injected-checks-313.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-localized-selection.ps1 -Attempt 313 -Source window-host-source-313 -Mode host
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-localized-selection.ps1 -Attempt 314 -Source window-host-source-314 -Mode host
& D:/NeNeCommander/evidence/search-preview-20261203/prepare-app-host-316.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 316 -Source app-host-source-316
& D:/NeNeCommander/evidence/search-preview-20261203/prepare-app-host-317.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 317 -Source app-host-source-317
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 318 -Source app-host-source-318
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 318 -Attempt 318
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-host-controls-323.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/resume-app-host-controls-324.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-app-host-326.ps1
~~~

The two small314/318 derivations were authored directly by PowerShell; their exact sources
and complete pre-build manifests, not preparation scripts alone, are authoritative.
Stage records retain commands, arguments, start/end and exit. Readback326 binds9input sets/
7,157file observations,7clean builds and2preserved failed builds. It verifies38accepted
Domain/Infrastructure consumer pairs,19experimental Application pairs,12Presentation pairs
and5test-runtime/App pairs. App executable hashes match each run record.

Relative to299, Application changes only the coordinator's result projection and Presentation
only its experiment friend declaration. Reader, decoder, PNG, pixels, renderer, pump,
ranking/preparation and accepted AsyncWorkOwner files remain exact. Relative toApp294, the
only ordinary App C# file changed is CommanderWindow.xaml.cs; its project and test entry/
composition/check files also change. Readback326 verifies those exact file lists, all four
single-file controls, unique authored fixtures, zero running owned processes and no product
input difference from main. The shared runtime keeps diagnostic lists; no process-memory
bound follows from this composition.

Root directly reviews injection, callback admission, reconciliation, terminal reservation and
the exact deltas/control outcomes. No independent agent verdict is claimed for this unit.
Only documents are saved in the search branch; no product build/full CI/release Preview,
publication or cleanup eligibility is claimed. All unfinished sources, outputs and failures stay.

## Limits and next focused work

The App uses the existing test-only startup seam and typed partial bridge. Scripted ports
supply ordinary directory actions and settings; native preview reads only fresh D-side
fixtures. The Image is an owned unattached test object, not a new product layout or a visually
verified search pane. Explicit preview/Open/Query/Submit calls do not prove automatic focus
preview, a real new picker view, physical keyboard input, IME or production startup.

Direct source review leaves an important next boundary: the copied RenderAfterAsync and
RenderIntentAsync start coordinator work and call RenderSession before awaiting that work.
A start-render exception may therefore escape the window's work ownership. Earlier145 proved
containment in its isolated wrapper, not in these actual window methods. Reproduce this
against the unchanged original host path before deciding on a separate product correction.
Also qualify painting after reconciliation: the preview uses fresh authority, but this unit
does not certify every supplied pane/session snapshot as fresh for the rest of the view.
Synchronous failures while stopping view/placement adapters are not covered here.

All previous numeric/default/API/design, native memory/path-depth, NTFS identity, narrow PNG
subset and in-call cancellation limits remain. Issue536 stays open and ADR0097 proposed.
Continue authorized work until hide says Stop; retain all unfinished D work and original
failures and record the next completed unit. No approval or cleanup hold exists.

## 07:19 JST stopped after original-host reproduction

The next original RenderAfterAsync/RenderIntentAsync boundary is reproduced in source331:
four actual-App cases release ownership/admit settings early, and two also lose later work
faults. Separate Issue607 fixes the two original consumers through internal CommanderRenderWork;
18unit cases,4/4branches,9/9Complete mutation and4actual-App cases/44conditions pass. The code
is d773d5c in DraftPR608, not merged/imported here. app-host-source318 remains unchanged and
does not claim that correction is connected. Exact evidence and preserved failures are in
the linked December3stop handoff and Issue607quality record. hide requests stopping at07:19;
no further experiment/Ready/merge/cleanup proceeds until explicit resume.
