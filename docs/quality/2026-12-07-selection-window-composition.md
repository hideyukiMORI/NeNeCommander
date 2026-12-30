# Actual window selection composition — December 7, 2026

Issue: #536, with shared preview #533/#534.
Status: isolated actual App candidate verified; no normal window activation or ADR-0097 acceptance.

## Invariant and candidate

The accepted [ADR-0098](../adr/0098-terminal-drain-state-and-run-ownership.md) remains the
only terminal contract. The candidate connects the existing CommanderSelectionHost and
CommanderRenderCycle to the actual CommanderWindow, retaining the original RenderIntentAsync
callback for filter exit, session dispatch, pointer receipts and rendering. The command owner
still validates and executes the action. A pending preview must actually finish before an
ordinary action proceeds; a worker defect prevents continuation without republishing it.

Rendering reconciles before capturing the current snapshot and joins deferred painting to the
existing CommanderRenderWork. Operation progress uses that same current-frame path. Window
close disables admission, stops pane/rank/preview work and invokes existing session/settings
finalization once after all drains. The same typed terminal task is returned on repeat;
CommanderApplication combines the result with startup drain and withholds normal final close
on a worker defect. Independent cleanup errors retain the existing host exception boundary.

Candidate197 changes three App files: CommanderWindow, CommanderWindowDependencies and
CommanderApplication. It adds CommanderSelectionComposition, CommanderWindowServices and
ContentPreviewDefaults. The composition class creates one existing AsyncWorkOwner for the
pane, shares it with the selection host, and connects one render cycle and native bitmap
renderer. It creates no new lifetime state machine, scheduler or command executor. The
immutable services record transports the existing session, content port and policy; it owns
none of their lifetimes. All callers move to that shape together in the candidate.

The explicit policy values remain the proposed ADR-0097 defaults. A detached Image supplies
only a neutral native resource boundary. No picker input/key, visible layout, automatic pane
preview, final design or normal feature activation is added. Normal repository sources remain
at e55e5da; all six candidate sources live under D:/NeNeCommander/outputs/search-preview-20261207/window-composition-197.

## Original attempts and correction

190 prepares the first four-source candidate.191's real-project build rejects CS8602 in a
constructor lambda capturing the not-yet-assigned selection field; the subsequent XAML type
resolution cascade remains in the same raw log.192 uses a named callback called after
construction, without a null-forgiving suppression. Its actual App build passes with zero
warnings/errors.193/194 build a dedicated native host;195 passes the seven cases below for
that original shape. These successes are retained under their original source scope.

196's unmodified CS-013 engine finds four structural violations: window309/300 logical lines,
constructor45/40 lines and two dependency signatures6/4 parameters.197 moves only App
composition to its named class and groups immutable service dependencies. It keeps the same
canonical objects and callbacks.198 reports zero findings across55App sources: window296,
constructor40 with3parameters, composition14 and services13 logical lines. These are source
metrics, not runtime performance or a general reduction in lifecycle complexity.

199's helper accidentally reads the old190plan and rejects its hash preflight before any
project evaluation, restore or build.200 selects the exact197plan. The original helper and
failure receipt remain; no successful behavior run is repeated for that recording correction.

## Current build and native proof

200 uses the actual App project, normal analyzers/pins and six exact Compile substitutions.
All other production sources remain the actual repository sources. Five project evaluations
place outputs under the isolated D artifacts root and exclude every replaced original.
Locked restore2.862s and Release build48.501s pass with zero warnings/errors.

201 copies those exact App sources and the four normal inward DLL/PDB pairs into the existing
fixed native-host template. Only OnLaunched selects a test driver; test-only construction,
private access and scripted ports/recording observers remain explicit.202locked restore and
native build33.397s pass with zero warnings/errors. The seven case bodies and assertions are
unchanged from195; the dependency factory and private references follow the moved composition.
That actual composition change justifies203's one rerun of these seven dependent cases.

| Case | Conditions | Process elapsed | Observed result |
| --- | ---: | ---: | --- |
| ordinary | 24 | 4.000s | real-final-close |
| ordinary-defect | 24 | 1.000s | controlled-refusal-after-real-cleanup |
| escape | 23 | 2.000s | real-final-close |
| close | 23 | 2.000s | real-final-close |
| close-defect | 24 | 2.000s | controlled-refusal-after-real-cleanup |
| close-image | 19 | 2.000s | real-final-close |
| render-reentry | 19 | 1.000s | controlled-refusal-after-real-cleanup |

All seven processes exit0 and all156conditions pass. Four reach actual final window close;
three observe the worker defect, finish cleanup and withhold final close before fixture cleanup.
Every case receives two own-window system-close events but starts one drain and saves one final
settings document. Repeated direct Stop calls return the same window terminal task.

Ordinary dispatch waits for held preview retirement and calls the original file launcher once
with the exact captured path. Escape and preview failure prevent that launch. Picker cases
include a real ranking pump and current candidate, plus the shared preview lane. Closing waits
for both held pane and preview work, and final settings remain held separately. The image case
uses the real SoftwareBitmapSource and verifies detachment and pixel retirement before cleanup.
The real color-scheme event reenters the actual command callback during painting: a held refresh
remains owned after the frame fails, and both original paint/read errors survive with one owner
notification. No successful current case is inferred from195 alone.

## Correspondence and static limits

204 verifies the six candidate source files through the actual Release App workspace and
changes none. It retains five known duplicate generated XAML document observations; these are
not silently treated as an empty/skipped workspace.198's source-only metrics retain six
unresolved invocations: five references requiring generated XAML members and one nameof.
The window constructor is among those observations. Normal compilation resolves the generated
parts; this subset metric result is not a whole-product semantic/conformance gate.

205 verifies all2,027repository engineering hashes unchanged, all1,006normal handwritten
Compile/PDB inputs, all68native handwritten PDB inputs and12producer/consumer DLL pairs.
All55App handwritten sources match the native host except the declared OnLaunched entry.
The24canonical metric-engine sources match both current source and the retained tool's PDB.
All seven results match the actual executed EXE/App DLL and their original receipts.
The raw203result scope string still says candidate192 because the original driver label was
retained; it is not the input identity. Annotation207 records this stale label explicitly.
The203run binary hashes,201source and205PDB/caller bindings identify the actual197/200candidate.
No raw result or successful test is rewritten or repeated for that description correction.

The six candidate files, five normal DLL/PDB pairs and native EXE/DLL/PDB are retained in
D:/NeNeCommander/evidence/search-preview-20261207/window-composition-accepted-205.
Native source201, all original source/build/runtime failures,192/195's earlier successes and
all raw outputs remain. Source correspondence does not assert whole normal/native PE identity.

The native host uses controlled ports and a recording observer, not production fatal reporting.
No actual file content decoder, ordinary startup/settings persistence, physical keys/IME,
clipboard/scrolling, visible/DPI/accessibility layout, timing bound, release or full gate is
claimed. Final normal adoption still needs Canvas/ADR-0097 and the required feature/security
proof. Core/parser/ranking/renderer unit proof is reused only within its existing source scopes.

## Commands and continuation

Expanded arguments, cwd, inputs, start/end/duration and exits are in the matching records.
The following commands select the final candidate; earlier failed attempts remain191/196/199.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/build-window-composition-200.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/build-window-native-202.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-window-native-203.ps1 -Scenario ordinary
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-window-native-203.ps1 -Scenario ordinary-defect
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-window-native-203.ps1 -Scenario escape
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-window-native-203.ps1 -Scenario close
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-window-native-203.ps1 -Scenario close-defect
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-window-native-203.ps1 -Scenario close-image
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-window-native-203.ps1 -Scenario render-reentry
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/format-window-composition-204.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/bind-window-composition-205.ps1
```

All exit0.198's direct metric tool invocation and exact manifests are recorded in its stage
receipt. Normal local document saving follows with the existing commit hook. No external
publication is attempted: the earlier research publication139 remains a separate fixed
unanswered payload. Main620is complete and cleaned; all search work remains unfinished and
retained. No active native process or completed-task cleanup hold remains.

## Direct render-owner dependency check

After main620 changed the shared owner,209 reruns the three existing render-cycle ownership
cases against normal185's already-built assemblies:3passed,0failed,0skipped. The other eleven
standalone render-cycle cases reuse unchanged64/67inputs. [Render-cycle evidence](2026-12-07-render-cycle-preparation.md#main620-dependency-refresh--december-7-1744-jst)
records the exact command and210binding. This supplements the seven203actual-window cases;
it does not repeat them or broaden their stated native limits.
