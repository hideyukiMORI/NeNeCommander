# Ordinary-pane preview connection — December 8, 2026

Issue: #536; shared preview requirements #533/#534. Status: bounded connection proof complete; saving on Draft #613.
Baseline: local `82aefbb`, published functional/test head `3f69803`, accepted main `75bb180`.

## Outcome and boundary

hide resumed milestone development at 07:19 JST and authorized continuous investigation,
implementation, relevant tests/measurements and optional orchestration until a new stop.
The earlier 01:07 stop is historical. GitHub currently has no milestones; the current
project checkpoint and #564 basic-operation list identify search/shared preview as the
unfinished connected work. Existing PR metadata does not turn older branches into a queue.

Connect F4 from the ordinary file list to a read-only preview of its exact focused entry.
Use the same content lane, port, decoder, renderer and native content view as F3. A new
request captures a fresh receipt; pane/input ownership changes retire the old preview.
Within preview focus, Escape or its close button dismisses only the exact receipt and
returns focus without changing marks or opening the file. File-list Escape keeps its
existing command precedence. Late close/view callbacks cannot dismiss/detach a replacement.

SelectionSession and CommanderSelectionCommands retain admission. CommanderSelectionHost,
SelectionWorkLanes, AsyncWorkOwner and CommanderRenderCycle retain work and terminal drain.
One App attachment owner moves the shared Image between pane and picker hosts. Existing
strict text/PNG/provider/resource policy is unchanged. Neutral native controls and existing
semantic resources are used, with no final visual-design acceptance. No automatic following,
persisted visibility, new format/provider, zoom, recursive/content search or release is added.

## Selected proof

- Focused host tests: exact receipt, dismiss while read/preparation is held, stale close,
  replacement, cancellation and continued terminal-drain ownership.
- Mapper and direct key/help/label consumers: F4, Ctrl+F4, repeat, editor/IME ownership.
- Normal App build and actual offscreen nonactivating WinUI control proof: text/PNG,
  pane-to-picker transfer, late detached close, focus target, no stale content and cleanup.
- Targeted formatting, direct responsibility review and normal Commit hook.

Reuse unchanged input/parser/decoder/drive/ranking and lifecycle primitive evidence from
[the preceding connection record](2026-12-07-search-connection.md). No unrelated mutation,
transfer suite or full/deep workflow is selected merely for this UI connection. The remaining
whole-feature integration decision is separate. Direct callbacks and offscreen controls do
not establish physical keys, IME, visible DPI/accessibility or final Canvas acceptance.

## Initial investigation and attempts

- Read AGENTS, current state and workflow completely, then affected architecture, command,
  layout, coding, test/quality, security, keyboard and design contracts. Inspected live
  Issues #536/#533/#534/#564 and Draft #613 plus clean working-tree/worktree state.
- Sandbox Git initially rejected different Windows ownership. Read-only Git commands use
  a command-local exact safe.directory, not a global trust change. Sandbox gh could not
  read the existing authentication config; the approved `gh api .../milestones --paginate`
  returned no milestones. A few exploratory wildcard/path reads named nonexistent paths;
  subsequent exact-file/rg --glob reads corrected them. These are discovery failures,
  not product or gate failures.
- Background Claude /design was invoked with the historic Canvas URL and local Canvas
  artifact name, using only synthetic product context. Its current skill returns access
  consent/revoke guidance. Follow-up actual ToolSearch found DesignSync and Docs tools,
  but no Canvas/Artifact creator. DesignSync manages component-library projects, not a
  new Canvas. One Docs guide call was denied by the CLI tool allowlist; it was not retried.
  No account permission, consent, migration, synchronization or unrelated browser action
  occurred. No repository source was sent and no Canvas was created. Ordinary prose advice
  is retained as advice only; unsupported/failed preview stays explicit in the shared view,
  rather than adopting the advice's incompatible suggestion to hide that view entirely.
- Exact Claude requests, responses, session and exit receipts are in
  `D:/NeNeCommander/outputs/search-pane-preview-20261208/design-consult`.
  The first invocation and its discovery follow-up both exited 0. Native input isolation
  remains required; hide's absence does not authorize shared-desktop input injection.

## Execution log

Implementation and verification receipts will be added here as each bounded unit finishes.
Working/raw artifacts: `D:/NeNeCommander/outputs/search-pane-preview-20261208`.
Retain this unfinished worktree and evidence. No completed-task cleanup is due.

## Connected implementation and original failures

The normal App now forwards F4 to the existing host and renders an exact-receipt dock.
CommanderSelectionView owns native surfaces; SelectionViewContent instantiates one shared
content template and SelectionPreviewAttachment alone moves its Image parent. Old native
retirement cannot clear the current parent. File-list movement closes the dock without an
automatic follow-up read. Opening F3 retires the pane view and keeps the same content lane.
The close button initially owns focus; native Tab cycles to available read-only content.

Independent read-only review found one concrete input defect: native Enter/Space activation
of the close/cancel button was not retained by the shared repeat guard, so a held activation
could reach file open/selection after return. The new regression fails against the old guard.
The existing guard now retains those native preview presses; text editing/composition and
arrow/page/Tab/copy ownership remain native. Review of the corrected source and original/
corrected test receipts found no unresolved blocking issue at 07:37:53 JST. The reviewer
made no edits and ran no tests. Its remaining native attachment/Tab questions are proved below.

Original attempts remain distinct:

- `app-build-01` failed IDE0005 on one unused import. Removing it yields `app-build-02`,
  warning/error zero. The inward layers already built successfully; unchanged builds were
  reused. The final Tab-cycle/guard App build is `app-build-03`.
- `focused-tests-01`: 108 pass, one failure, zero skipped. The failure compared the fresh
  aggregate DualPaneSnapshot wrapper by reference. Its constituent immutable left/right
  pane snapshots and active side are the actual preservation contract. The corrected
  assertion passes separately in `focused-regression-before-01`; the product did not change.
  That same run intentionally reproduces the review's held-activation defect as its other
  failing case. `input-tests-02` passes 26 direct input cases after the guard correction.
- `native-result-01` obtains actual text but fails a combined read-only/positive-size
  assertion before an explicit layout barrier; it did not record which size was zero.
  The harness now calls UpdateLayout before measuring. `native-result-02` records a visible
  read-only 921.6 x 119.2 text viewport, but fails because the desktop TryMoveFocus overload
  requires a loaded SearchRoot. This is a probe API error, not a product exception. The
  corrected probe supplies the actual window content; `native-result-03` passes all 33
  conditions. The earlier failures are not relabelled as successful runs.
- The direct Claude browser lookup also reported an unavailable browser host. No browser
  page, unrelated tab or desktop was read. Canvas consultation remains an environmental
  limit; the background CLI advice is not an accepted Canvas handoff.

## Selected results and reuse

| Unit | Original result |
| --- | --- |
| F4/receipt and direct consumers (`focused-tests-01`) | 108/109 pass; corrected wrapper assertion separately passes. Unchanged successful bodies are reused. |
| Corrected input guard (`input-tests-02`) | 26/26 pass, zero skips; includes native preview Enter/Space, F4/Ctrl+F4/repeat and shared menu/command-entry guard consumers. |
| Final native connection (`native-result-03`) | 33/33 conditions pass, no worker defects, process exits 0 after normal Stop. |
| Targeted whitespace (`format-01`) | Exit 0; retains the known design-time workspace-load warning. No diagnostic suppression or source removal. |
| Copied native input binding | Changed App source/XAML/three-locale resources and the four actual inward DLLs match the final product inputs. `native-input-binding.json` records this bounded comparison. |
| Direct responsibility review | Native surface orchestration moves out of CommanderWindow into named owners; new responsibilities remain small. No unrelated census, refactor or mandatory additional review loop. |

The native run uses current normal App sources plus an explicit test startup and private
observation bridges, real D-owned UTF-8/PNG files and the actual reader/decoder/renderer.
Listing/settings/launcher are scripted, no external application is launched, and no keyboard
or mouse input is injected. Native focus traversal verifies the framework's direct route,
not physical key delivery/IME. Task-owned probes exit; hide's beta.6/settings remain untouched.
Source-menu candidate semantics, parser/decoder/resource limits and accepted work/drain
primitives did not change. Their preceding successful evidence remains applicable. No full/
deep CI, all-layer mutation, unrelated destructive tests or performance experiment ran here.

Exact command arguments, start/end timestamps, elapsed durations and exits are retained in
`app-build-*.json`, `focused-tests-01.json`, `focused-regression-before-01.json`,
`input-tests-02.json`, `format-01.json`, `native-restore-01.json`, `native-build-*.json` and
`native-run-*.json`, alongside their complete original logs/TRX/native facts. The commands are:

```powershell
# The first normal App build also built its inward dependencies.
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
# Subsequent App-only corrections reuse the successful unchanged inward builds.
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false -p:BuildProjectReferences=false
# Exact class/method filters and TRX names are in each matching receipt.
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter '<receipt filter>' --report-trx --report-trx-filename '<receipt name>' --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
# input-tests-02 omits BuildProjectReferences=false because the guard source changed.
$changed = Get-Content -Raw D:/NeNeCommander/outputs/search-pane-preview-20261208/changed-csharp.json | ConvertFrom-Json
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include $changed --verbosity minimal
dotnet restore D:/NeNeCommander/outputs/search-pane-preview-20261208/native-source/App/NeNeCommander.App.csproj --locked-mode -p:Configuration=Release -p:EvidenceOutput=D:/NeNeCommander/outputs/search-pane-preview-20261208/native-build -nr:false
dotnet build D:/NeNeCommander/outputs/search-pane-preview-20261208/native-source/App/NeNeCommander.App.csproj -c Release --no-restore -p:EvidenceOutput=D:/NeNeCommander/outputs/search-pane-preview-20261208/native-build -nr:false
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-NativeProbe.ps1 -Label 03
```

The retained `prepare-native.py` records fixture/source preparation. Native-02 adds only
layout observation and native-03 fixes the test SearchRoot; product code is unchanged.
This is a usable connected Draft trial, not main integration, final design, full feature
acceptance or release. Preserve #536/#533/#534 and Draft #613 until their remaining acceptance.

## Interactive Canvas correction and rule integration

hide corrected the consultation mode at 07:52 JST: use the real design skills in a
skill-enabled session. The noninteractive `/design` results above establish only
that earlier mode's limitation, not general Canvas unavailability.

The installed artifact skill's headless note identifies `claude -p` as missing its
artifact interface. A dedicated interactive CLI session (terminal attached, no
`--print`, default tools, session-only installed design plugin, normal automatic
permission checking and no Chrome integration) successfully invoked
`Skill(design:design-system)` and `Skill(design:design-handoff)`. Its current Claude
Artifacts guide returned the account's Design type. Creation and version-qualified
`publish_files` updates produced the real private [Canvas](https://claude.ai/artifact/7NBsXh8uRr84eb7HJqPwcQ),
with six boards and a design-system extension/handoff. Final publication version
`1796684818-bf4b` reports seven content files (index plus six boards), owner audience,
and successful application over the preceding version. All six indexed board files
exist locally. The interactive session exited normally after its final response.

The synthetic brief supplied behavior, not repository source. Engineering corrected
illustrative limits, non-file source behavior, F3 selection following versus explicit
F4, close-button initial focus and movement retirement before the final handoff.
The resulting requirements are labelled separately from proposed styling. The design
has text/structure checks, but no rendered visual inspection; neither that inspection
nor final user/design acceptance is claimed. No new token values or proposed visual
layout are adopted by this receipt.

Files remain under `design-consult/interactive` in this task's D output: request,
`design-system-extend.md`, `design-handoff.md`, six `.dc.html` boards, `canvas.json`,
`session-receipt.json` (public skill/publish facts, no internal reasoning) and
`final-response.txt`. Session: `b0955f68-7f09-49ad-ac4b-8690bd30e906`.

hide then requested durable Canvas rules. Issue #625 / PR #626 adds the sole procedure
in [DESIGN_HANDOFF](../DESIGN_HANDOFF.md#claude-canvas-consultation). It is squash-merged
as accepted main `ce3143a`, with doc-only diff/link review and normal Commit checks;
no product suite/CI was selected for that rule change. Main is synchronized. This
Draft takes in that accepted documentation; the product changes remain on Draft #613.

## Long-path layout refusal and correction

A directly affected native layout gap remained after the F4 connection: a long
wrapped path could consume the content viewport. The selected outcome is to keep
the exact path available while retaining the close button and read-only body inside
the picker/dock. The existing two TextBlocks remain the only display mechanism.
No focus/input handler, model, read/decoder/provider policy or final style changes.

`layout-result-01` measures eight cells: F3/F4 × short/510-unit synthetic path ×
1200x800/800x600 physical window size, at the unchanged observed scale 1.25. Path
text is assigned only after the actual preview loads, so this measures display
geometry rather than claiming a real 510-unit filesystem-path read. Two narrow/
long-path cells fail: the F4 text starts at y=456.8 with height 32 beyond its dock;
the F3 text starts at y=499.2 beyond a 472.8-high client. Close controls remain inside.
The original 27-pass/2-fail facts and all measured rectangles are retained.

The two path labels now use existing native one-line character ellipsis. Their full
Text is unchanged and explicitly bound to the tooltip. `layout-result-02` passes
45/45 conditions across the same eight cells, adding full-tooltip and native
TextBlockAutomationPeer-name equality. Narrow long-path content now matches the
short-path viewport (F4 y=326.4, F3 y=368.8, each height 32). This proves those native
bounds and peer values, not physical Tab, actual tooltip popup, screen-reader speech,
all scales or final visual acceptance. The original target/control test bodies are
unchanged and reused; there is no replay of the preceding 33 successful conditions.

Selected commands and original timing/results are in `layout-restore-01.json`,
`layout-build-01/02.json`, `layout-run-01/02.json` and `app-build-04.json`:

```powershell
dotnet restore D:/NeNeCommander/outputs/search-pane-preview-20261208/native-layout-source/App/NeNeCommander.App.csproj --locked-mode -p:Configuration=Release -p:EvidenceOutput=D:/NeNeCommander/outputs/search-pane-preview-20261208/native-layout-build -nr:false
dotnet build D:/NeNeCommander/outputs/search-pane-preview-20261208/native-layout-source/App/NeNeCommander.App.csproj -c Release --no-restore -p:EvidenceOutput=D:/NeNeCommander/outputs/search-pane-preview-20261208/native-layout-build -nr:false
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-LayoutProbe.ps1 -Label 01
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-LayoutProbe.ps1 -Label 02
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false -p:BuildProjectReferences=false
```

Both native builds and the normal App build pass with zero warnings/errors. Normal
App build 04 took 45.61 s; native final run 02 took 19.82 s and exited 0 with no worker defects.
These are total verification durations, not UI latency guarantees. `prepare-layout.py`
retains the initial probe preparation; the final probe source adds tooltip/peer assertions.
`layout-input-binding.json` matches the same 17 bounded App/resource/inward-DLL inputs,
including the final XAML. Original native 03 source/build and layout 01 facts are retained.
A later read-only Git status used the wrong working directory and failed; the corrected
explicit repository read follows. This was a metadata-discovery error, not a product test.

## Native text retention — December 8, 08:26 onward

hide reaffirmed authorization for all necessary responses during this unit. The selected
outcome is to preserve native selection and scroll position when the unchanged preview
is rendered again, and to clear/replace the display when content actually changes.
SelectionPreviewView remains the single native content owner shared by F3 and F4.
No reader, parser, resource policy, keyboard route, visual token or dependency changes.

A fresh browser-only Canvas attempt reported `The browser access host is unavailable`
before creating a usable tab. The artifact remains created/published, with visual review
unperformed. Local boards depend on the artifact runtime; a partial static HTML rendering
is not substituted for proof of the published Canvas. No shared-desktop input was used.

`prepare-text.py` copies the already-bound native layout App into `native-text-source`
and creates a separate D-owned UTF-8 file containing 156,100 UTF-16 units. The real reader
admits 65,536 units with its character-limit result. The native TextBox and its actual
ScrollViewer are observed through direct APIs, at the unchanged 1.25 scale and 1200x800
physical window size. The copied 17 App/resource/inward-DLL inputs match the prior binding
before the product correction (`text-input-binding.json`). Listing/settings/launcher remain
scripted. No physical keyboard, clipboard, popup, screen reader or visible-DPI proof is claimed.

Original results remain separate:

- `text-result-01`: 26/30 conditions pass. Both pane and picker lose their 20-unit selection
  and shift horizontal scroll by 12 native layout units after an unchanged Render.
- `text-result-02`: 28/32 pass. Added pre-render observations prove that native scrolling
  itself retains selection. The control has 293 CR and no LF, while the admitted model has
  293 LF and no CR; raw strings differ although normalized display content is identical.
  The existing `_text.Text` comparison consequently assigns the same logical text again.
- The shared view now remembers the last successfully assigned model string. It compares
  that string before assigning native Text, and clears the reference on detach. Native
  line-ending normalization no longer triggers an unnecessary setter. This adds no text
  transformation or second content reader.
- `text-result-03` proves the corrected pane/picker selection and scroll checks, including
  unchanged-render retention. Its additional text-to-PNG transition does not complete.
  The external runner records `timeout-retained` after 49.82 s; a later process result at
  08:32:03 records a transition TimeoutException and no worker faults. The exact process
  is absent at 08:32:15. This whole run is not labelled a pass, crash or successful drain.
  The earlier completed condition facts remain available; the unresolved transition is
  narrowed into a separate diagnostic instead of replaying all successful conditions.

All three text builds so far and normal `app-build-05` pass with zero warnings/errors.
The normal App build takes 47.32 s, reusing unchanged inward builds. `text-format-01`
passes with the known workspace-load warning, without suppression. Original sources are
saved as `text-probe-01/02/03.cs`, `text-product-before.cs` and `text-fixture-03.cs` in the
existing task output. `prepare-text-diagnostic.py`, `correct-text-render.py` and
`prepare-transition.py` retain the exact preparation/correction steps. The fourth probe
build adds transition-stage/read diagnostics and omits successful scroll-condition replay.

Exact arguments, timestamps and outcomes remain in `text-restore-01.json`,
`text-build-*.json`, `text-run-*.json`, `app-build-05.json` and `text-format-01.json`:

```powershell
dotnet restore D:/NeNeCommander/outputs/search-pane-preview-20261208/native-text-source/App/NeNeCommander.App.csproj --locked-mode -p:Configuration=Release -p:EvidenceOutput=D:/NeNeCommander/outputs/search-pane-preview-20261208/native-text-build -nr:false
dotnet build D:/NeNeCommander/outputs/search-pane-preview-20261208/native-text-source/App/NeNeCommander.App.csproj -c Release --no-restore -p:EvidenceOutput=D:/NeNeCommander/outputs/search-pane-preview-20261208/native-text-build -nr:false
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-TextProbe.ps1 -Label 01
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-TextProbe.ps1 -Label 02
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-TextProbe.ps1 -Label 03
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false -p:BuildProjectReferences=false
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.App/Views/SelectionPreviewView.cs --verbosity minimal
```

The following diagnosis and final source review determine the Draft checkpoint for this correction.
Unchanged ranking, parser/native decoder and work-owner proof is reused. No full/deep CI,
unrelated transfer test or additional mutation is selected for this native text setter fix.

The narrowed transition diagnosis completes as `text-result-04` (10/10, process exit 0,
10.57 s). Its real reader logs text, PNG, then text, and the native surface clears and
restores the expected body. `text-result-05` restores the original F4/read/scroll/close
and F3/read/scroll sequence before that transition: 12/12 pass, exit 0, 3.42 s. These
are distinct diagnostic scopes, not retries relabelling 03. No further product change
occurred after the model-string comparison correction. Both diagnostic builds pass
with zero warnings/errors. Their original commands are the same build/probe paths
above with labels 04 and 05; `prepare-transition-prelude.py` retains the sequence change.

The original 03 timeout's exact cause is not established. Its run overlapped the formatter,
while 04/05 did not, but that correlation is not a measured cause or a latency guarantee.
It remains an unresolved native timing observation for whole-feature acceptance. The
completed 27 condition facts in 03, the separate 04/05 transition results and normal App
build support saving the narrow correction on the Draft; they are not combined into one
synthetic complete native run. This does not claim final technical or feature acceptance.

`text-input-binding-final.json` matches all 17 current product/native inputs, including
the four DLLs from normal App build 05. Only SelectionPreviewView differs from the
original binding. Source review finds one small framework rendering cache, cleared on
retirement, with no alternate reader or policy. Preserve all failed/incomplete originals,
the active worktree and task output. Publication remains Draft #613; no new cleanup is due.

## Remaining acceptance work started — December 8, 08:43

The correction is published as `c1e3ca4` on Draft #613. Its normal hook passes 112
conformance rules and 28 adversarial mappings, secret/supply-chain and message checks.
The GitHub connector cannot update this PR body (`403 Resource not accessible by
integration`); the existing authenticated CLI applies the prepared body and confirms
that the PR is still Draft at the exact head. No merge or release occurs.

The existing interactive Claude session invokes `design:design-handoff` again for
render verification. Its actual Artifact guide/get/list interfaces confirm owner-only
access and the same seven content hashes. The hosted type runtime changed independently:
current version is `1796686533-1ba6`, while last content publication is `1796684818-bf4b`.
No render/screenshot/export tool is exposed; `artifact-emulator` is absent from the active
skills. A local search finds only a deleted/trash copy, which is not reactivated. No
replacement runtime, browser/desktop action, new Canvas or content change is made.
`design-consult/interactive/render-verification.md` records the actual tool names and
unperformed visual checks. The interactive session exits normally, code 0.

Physical-key/IME proof still needs an identified isolated Windows session/VM. Hyper-V's
Get-VM command is installed, but its read-only inventory request is denied by the host's
OS authorization policy. No VM is accessed, started or modified, and no permissions or
shared-desktop input are changed. Authorization for the task does not establish this
missing environmental capability.

The completed bounded trials do not establish the entire new decoder/selection contract's
coverage or security integration. The accepted migration plan identifies the new
untrusted-content boundary and replacement of existing palette/context admission with
the shared owner. Those real consumers justify one canonical/security integration run
under ADR-0061, beyond the isolated view correction. The exact candidate includes main
`ce3143a`; unchanged units will be reused, and failures will be repaired at their affected
boundary before deciding whether broader rerun is necessary.

```powershell
gh workflow run security-deep-review.yml --repo hideyukiMORI/NeNeCommander --ref docs/536-search-design
```

[Deep review 47947049265](https://github.com/hideyukiMORI/NeNeCommander/actions/runs/47947049265)
starts at 08:43:08 JST on `c1e3ca48bc85162ef872eaabcfefdbb101a2fe2f`. The immediate run-list
lookup is empty before indexing; direct run readback confirms `in_progress` and the exact
head. Deep review includes the full gate, so no separate quality workflow is dispatched.
The run remains pending; starting it is not a successful result or acceptance of design,
physical input, the unexplained native deadline, main integration or release.


## Native image geometry — December 8, 08:51–08:57

The remaining image-fit question selects six cells only: ordinary-pane F4 and picker
F3 for portrait 1024x4096, landscape 4096x1024 and square 2048x2048 RGBA PNGs. Each
has the accepted 4,194,304 pixels. `prepare-image.py` generates synthetic files under
`image-fixtures`, copies the already-bound native text source without bin/obj, and
replaces only the test startup/fixture. Actual held-file admission, PNG decoder,
shared Image and renderer run at 800x600 physical window size and observed scale 1.25.
No physical input, shared clipboard, user settings or external launcher is used.

Locked restore passes (9.87 s), and the dedicated probe build passes with zero
warnings/errors (101.54 s). `image-result-01` exits 1 after 8.59 s: 47/48 conditions
pass, all six images/hosts/close controls stay inside their measured containers,
all six requested reads complete, and no worker exception is observed. Original
failure `picker-alpha.png-uniform-aspect` compares an absolute ratio difference
against 0.01. Its tiny portrait layout box is 7.200012x27.200012 native units, for a
1024x4096 source at 1.25 scale; the short-axis difference is 0.500011 physical pixels.

`analyze-image-geometry.py` reanalyses those original rectangles in physical pixels,
without replaying the native process or changing product code. All six short-axis
errors are at most 0.500012 pixels and all use native `Stretch.Uniform`. The original
01 failure remains intact; `image-geometry-analysis-01.json` is a separate geometry
analysis, not a relabelled passing run or a measurement of rasterized content pixels.
It supports containment and a layout box consistent within one physical pixel;
visual pixel/aspect inspection, other scales/locales and final design are unproved.
No protected coverage/mutation threshold or product limit changes.

`image-input-binding-final.json` matches the preceding 17 source/resource/inward-DLL
bindings, including the current text correction. The five directly relevant image/
view sources were also compared to product before the build. `image-restore-01.json`,
`image-build-01.json` and `image-run-01.json` retain exact arguments, start/end/duration
and original exits; trace and result retain each observed extent and rectangle.

```powershell
dotnet restore D:/NeNeCommander/outputs/search-pane-preview-20261208/native-image-source/App/NeNeCommander.App.csproj --locked-mode -p:Configuration=Release -p:EvidenceOutput=D:/NeNeCommander/outputs/search-pane-preview-20261208/native-image-build -nr:false
dotnet build D:/NeNeCommander/outputs/search-pane-preview-20261208/native-image-source/App/NeNeCommander.App.csproj -c Release --no-restore -p:EvidenceOutput=D:/NeNeCommander/outputs/search-pane-preview-20261208/native-image-build -nr:false
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-ImageProbe.ps1 -Label 01
python D:/NeNeCommander/outputs/search-pane-preview-20261208/analyze-image-geometry.py
```

The previous text 03 deadline lacks transition-state observations; static path review
cannot establish its cause after the fact. Existing 04/05 results stay separate and
no further timing replay was selected. Deep review 47947049265 is still executing
its main step at 08:56 JST, with no internal completed-unit count available. Physical
input/IME still awaits an identified isolated environment; Canvas render remains
unavailable. These limits keep Draft #613 open and the active artifacts retained.


## Three-language layout and source heading — December 8, 09:02 onward

The next actual acceptance boundary is native text/limit/close geometry and the
accessible names in Japanese, English and Simplified Chinese. `prepare-locale.py`
copies the existing bound text probe and chooses one closed InterfaceLanguage in
its scripted in-memory settings. The real window-scoped ResourceContext reads the
shipped PRI; OS language, persisted settings and shared clipboard are untouched.
Each process owns an offscreen nonactivating 800x600 window at observed scale 1.25.
The real UTF-8 reader again yields the 65,536-unit character-limit observation.

Original `locale-result-ja/en/zh-01` each records 23/24 successful conditions and
exit 1, solely because the probe compares `ja-JP`/`en-US`/`zh-Hans` case-sensitively
against the PRI's `JA-JP`/`EN-US`/`ZH-HANS`. Their actual labels and peer names are
localized correctly. Preserve these original results. Later probe comparison uses
OrdinalIgnoreCase; this corrects the language-tag assertion, not product behavior.

The raw rectangles also expose insufficient body space. `prepare-native-capture.py`
adds only RenderTargetBitmap capture of the probe's own content. The separate
`locale-result-capture-ja-01` passes 8 conditions and exits 0 in 4.12 s, producing
782x591 pane/picker images. Visual inspection shows the F4 close control unobscured;
its oversized text box is clipped by native layout, so box overlap alone is not
proof of painted overlap. The narrow F3 text body, however, is almost entirely
clipped after its long source description consumes multiple header lines. These
are native view renders, not captures of hide's shared desktop or physical-input proof.

The selected correction changes one existing TextBlock to native one-line ellipsis,
with its full Text bound to the tooltip and retained in the TextBlock peer. Three
existing source-format resources put source kind and canonical count/loaded-only/
retained qualifiers before the path. The separate visible scope description keeps
names-only, no-recursion and no-content-search wording. No source/session/ranking,
reader, decoder, focus, command, token or dependency mechanism changes. ADR-0097
records this bounded trial correction without accepting final visual design.

The new count-before-path regression fails in all three locales before correction
(`source-order-before-01`, 0/3); `source-tests-01` then passes all 13 source-caption
cases, including filtered, partial, retained and other source kinds, zero skips.
Normal `app-build-06` passes with zero warnings/errors in 28.50 s; probe build 03
passes with zero warnings/errors in 27.09 s. Earlier locale builds 01/02 also pass.
`locale-result-source-ja/en/zh-01` each passes 18/18 and exits 0. The three corrected
native captures visibly retain the first full text line, all three preview notices
and Cancel; the source label is ellipsized and its complete tooltip/peer value is
proved. This remains a compact neutral layout, not final visual acceptance or a
claim about all window sizes, scales, tooltips, IME or screen-reader speech.

Unchanged F4 locale results are reused. The prior raw F3 geometry is not relabelled
as the new geometry; the changed source heading's three new cells own that proof.
`locale-input-binding-final.json` binds the same 17 App/resource/inward-DLL inputs;
only the XAML and three locale files differ from the previous binding. All original
sources, failures, captures, traces, exact commands and per-unit timestamps remain
under the existing task output. The scripts retain preparation and original probe
sources; no production or user file is used as a generated evidence destination.

```powershell
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~SelectionSourcePresenterTests --report-trx --report-trx-filename source-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false -p:BuildProjectReferences=false
dotnet build D:/NeNeCommander/outputs/search-pane-preview-20261208/native-locale-source/App/NeNeCommander.App.csproj -c Release --no-restore -p:EvidenceOutput=D:/NeNeCommander/outputs/search-pane-preview-20261208/native-locale-build -nr:false
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-LocaleProbe.ps1 -Label source-ja-01 -Language ja-JP
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-LocaleProbe.ps1 -Label source-en-01 -Language en-US
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-LocaleProbe.ps1 -Label source-zh-01 -Language zh-Hans
```

Deep review 47947049265 remains live in its main step at 09:18 JST. One attempt to
read its running job log returns BlobNotFound; subsequent job reads still establish
in_progress, so it is not restarted or treated as terminal. The pending run binds
c1e3ca4. This later XAML/resource/test change has its affected App/source-caption/
native proof above; unchanged C# production, dependency, parser and ownership
inputs remain reusable. Do not claim the pending whole run passed the changed
inputs, or restart unchanged full/mutation units solely for this new revision.
Physical input/IME, Canvas rendering/final acceptance and text03's unexplained
native timeout remain separate required limits. Preserve the active Draft and outputs.

## Whole-feature validation and corrected compatibility tests — December 8, 09:32 JST

The explicitly selected deep review [47947049265](https://github.com/hideyukiMORI/NeNeCommander/actions/runs/47947049265)
completed with failure. Its canonical run passed conformance, negative gate/security
proofs, theme parity, locked restore, formatting, Release build and external record
closure. Tests reported 5,001 total: 4,977 passed, four failed and 20 environmental
skips. Coverage, dependency audit, repeated adversarial runs and mutation did not run.
The original full-run failure is retained; no second full gate is dispatched.

All four failed assertions describe the pre-connection shape: the direct window
AsyncWorkOwner moved into CommanderSelectionComposition; the FileList binding count
became 61; plain F3/F4 now enter the picker/preview and cancel a pending g chord.
The tests now protect the one composition/one async owner with no raw Task fields,
exact mappings, retained Ctrl sorting and NavigationSurface/editor pass-through.
No production behavior changes. Focused keyboard classes pass 18/18 (14.30 s), and
the architecture ownership test passes 1/1 (27.41 s), zero skips. Locked architecture
restore passes (3.95 s); targeted whitespace passes (16.48 s) with the known design-time
workspace warning. Successful unaffected tests and gate units remain reusable.

Exact commands, arguments, start/end/elapsed values and exits are in
`stale-keyboard-tests-01.json`, `stale-architecture-restore-01.json`,
`stale-architecture-tests-01.json` and `stale-tests-format-01.json`, with their logs
and TRX under the existing D task output. The commands use the existing recorded
runner, `dotnet test --project <owning test project> -c Release --no-restore
-p:BuildProjectReferences=false -- --filter <three Keyboard classes or
AsyncLifecycleOwnershipTests>`, and targeted `dotnet format whitespace`.

CodeQL completed successfully as an analysis, but API readback reports 11 open
findings (six warnings and five notes; no reported security severity). Raw job log,
deep-review report, analysis metadata and alerts are retained in
`deep-review-47947049265`. Their semantic review is unfinished; analysis success does
not clear findings or establish acceptance. Native physical-key/IME isolation,
Canvas render acceptance and the earlier unexplained text03 timeout also remain.

At 09:32 JST hide prioritized aligning the Issue/branch/commit/push/PR/merge policy
and operation with other NeNe repositories. Preserve this corrected Draft unit and
its outputs; resume unfinished validation after that policy task. No main merge,
release or completed-task cleanup is claimed.


## CodeQL semantic review and narrow corrections — December 8, 10:09 JST

The Git lifecycle task finished as PR #628 / main `6067c43`; normal merge `c7ef98b`
incorporates its policy into this existing Draft without product changes. Search work
continues under #536, with integration acceptance still blocked.

The eleven alerts from analysis 2339879707 have now been read against their actual
owners. The following is semantic review, not a dismissed-alert baseline or a claim
that another CodeQL run passed. No alert, query, severity or compiler setting changes.

| Alert | Finding and current treatment |
| --- | --- |
| 161 | The image-lease test could skip explicit Dispose if CopyTo/assertion throws. Add a using declaration while retaining the explicit early Dispose being tested. |
| 162/163 | AsyncWorkOwner's second stopped checks follow CompleteRun, which calls disposal/defect callbacks. Existing ordinary/Escape disposal-reentry cases demonstrate Stop can occur there. Retain both guards and clarify their reason in comments. Removing them would reopen admission after Stop. |
| 164 | InvalidatePreview can dispose a published native presentation and reenter host Stop. The new OpenWhenPreviewRetirementStopsHostRejectsBeforePreparingSourceAsync proves source preparation is refused, all resources retire and finalization runs once. Retain the stopped/exact-state check. This is a counterexample to the condition being constant, not proof that both disjuncts are individually indispensable. |
| 165 | The null-conditional equality was already false for an absent candidate. State non-null explicitly before reading availability/intent, preserving unavailable and unlisted-command refusal. |
| 166 | PreviewNativePixels deliberately nulls its provisional lease only after successful result construction. Its finally owns failure cleanup; an ordinary using would dispose the successfully transferred image. Retain the existing transfer and document it. Actual successful pixel-copy/retirement cases verify a live returned lease. |
| 167 | Preserve the base Task await needed by SuppressThrowing and subsequent fault collection/retirement; use an implicitly converted named Task instead of an explicit cast. Do not apply SuppressThrowing to Task<T>. |
| 168 | Optional Select suggestion in the compressed-input fixture's suffix allocation loop; no input-bound/resource defect identified. Unchanged, disposition pending. |
| 169 | Optional Where suggestion in the native source-menu type-pattern loop. The current pattern validates the Tag and binds its typed value together. Unchanged, disposition pending. |
| 170 | Optional Where suggestion in incremental reference-identity fault deduplication. Preserve progressive deduplication and original order; no lost-fault defect identified. Unchanged, disposition pending. |
| 171 | Concatenation suggestion in the pre-existing long-path fixture, whose largest selected canonical length is 1,996. No production-path change or unbounded input was identified. Record separately; no unrelated path rewrite or destructive-suite expansion. |

SEC-013 still requires a fix or constitutional decision for retained findings. The
counterexamples and style observations above are review evidence for that decision,
not a waiver, suppression or completed security gate. No new accepted rule is inferred.
The available retained local CodeQL is 2.27.5; CI used 2.27.6. Version discovery only
ran `codeql.exe version --format=json`; no old-tool analysis substitutes for current CI.

Selected correction proof is 49 distinct passing cases with zero skips: image-lease/
palette/selection 12 (`codeql-application-tests-01`, 35.18 s), explicit unknown/
unavailable and accepted-command boundaries 2 (`codeql-command-boundary-tests-01`,
3.43 s), host/reentry 12 (`codeql-presentation-tests-01`, 17.51 s), and native image/
original-fault/retirement 23 (`codeql-native-tests-02`, 7.84 s). The last group follows
its owning Infrastructure build (`codeql-native-build-01`, 4.51 s, zero warnings/errors).

The initial `codeql-native-tests-01` passed 23 cases but used BuildProjectReferences=false
before that owning source was rebuilt. It is preserved as an old-binary observation and
is not evidence for the new conversion. The explicit build and 02 result correct this
specific stale-input problem; this is not a blanket repeat of successful proof. The
Application run built its production dependency; Presentation production changed only
comments, and its newly compiled host test uses unchanged executable ownership behavior.

The first targeted formatter (`codeql-format-01`, 14.92 s, process code 2) found LF where
the repository requires CRLF. Only the seven edited C# files' line endings were corrected;
`codeql-format-02` passes in 15.91 s with the existing workspace-loading warning. No behavior
changed during that correction, so successful cases are reused. `git diff --check` passes.
All exact dotnet argument arrays, start/end/elapsed and exits remain in the named JSON
receipts and logs under the existing task output; the four successful test TRX files
retain each case. No full/deep rerun, mutation, physical input or final design proof is
claimed by this correction. Remaining coverage/security disposition and environmental
acceptance still keep Draft #613 open.


## Normal preview contract proof and first coverage result — December 8, 10:21 JST

Correction `5471bb0` is pushed on the existing Draft after the normal hook passes 112
rules and 28 threat mappings. The explicitly selected Application coverage unit then
runs 1,738 tests successfully with zero skips, but the protected package branch rate
is 0.8980244044160371, below 1.0. Test-process success does not make that coverage pass.
`coverage-application-01` (9.20 s), its XML/TRX and `application-01-summary.json` preserve
this original failure. The summary binds the tested revision and missing lines. The
misses belong to the new selection/search/preview contract, not an old transfer suite.

The next bounded unit ports the meaningful public preview-contract cases from the
retained December 3 observation/outcome/text evidence into ordinary MSTest. It adds six
test/helper files, with no production, policy, default or decoder change. Its acceptance
is exact numeric admission, EOF/probe counts, retained policy, strict scalar/control
text, byte/display/line compatibility, closed interpretation/read-end combinations,
and provisional image ownership on rejected transfer. The original twelve impossible
text facts remain separate readable cases. The existing ThreatId ADV-027 mapping now
names the public content-contract proof as well as the decoder/adapter proof.

Original `preview-contract-tests-01` stops at IDE0048 on a test constant (3.25 s); the
required parentheses fix that test expression. Run 02 compiles but records 102 passes
and three failures (7.31 s): isolated surrogate strings in DataRow metadata arrive as
replacement text, so they are not the intended malformed UTF-16 input. The corrected
three cases build their exact code units at runtime and assert the first unit before
calling the public factory. `preview-scalar-tests-03` passes 3/3 (7.01 s). No production
text parser is changed to accommodate the incorrect fixture; both originals remain.

The first targeted coverage run, `coverage-preview-contract-01`, passes 112/112 in
5.15 s. All measured Preview classes except ContentPreviewObservation have branch rate
1.0; Observation is 11/12 branches. Its missing defense is the impossible trusted-friend
read-end case. Following the existing Unsupported* test pattern, a test-only derived
case proves this fails closed with InvalidOperationException. No external derivation or
new production variant is enabled. The affected observation unit alone then passes
19/19 and 12/12 branches in `coverage-preview-observation-02` (8.94 s). The other Preview
units' production/test inputs are unchanged and their successful results are reused.
These per-unit results do not create a synthetic whole-Application coverage percentage.

Targeted whitespace passes on the first five files (`preview-contract-format-01`,
15.31 s), then the two files touched by the final observation case
(`preview-observation-format-02`, 15.21 s); both retain the known workspace warning.
`git diff --check` passes. The named JSON files retain complete dotnet commands,
arguments, start/end/duration and original exits, with XML and TRX beside them. Coverage
uses the unchanged canonical `eng/coverage.settings`; no exclusion or threshold changes.

All preview production sources are unchanged from `5471bb0`. Remaining Application
selection/action/ranking proof is the next unit; whole-layer coverage is still unaccepted.
The earlier CodeQL dispositions, remaining security/mutation work, physical input/IME,
Canvas acceptance and unexplained native timeout remain open. Preserve the Draft and
unfinished D-drive evidence; no release, main integration or cleanup is claimed.


The first contract commit attempt stops at CS-002: boolean parameters in the new
fixture/helpers violate the repository's closed-state rule, including test sources.
Nothing is committed by that attempt. The fixtures now pass the existing typed
ContentPreviewReadEnd and expected result Type, while the malformed scalar uses an
actual suffix string as input. Original logs/results remain; this shared helper change
requires a fresh affected contract run. The observation branch counts above are also
corrected from an incorrectly doubled transcription to the XML's 11/12 then 12/12.


Final `coverage-preview-contract-03` recompiles the corrected typed fixtures and passes
113/113 cases, zero skips, in 8.90 s. All 60 measured Preview classes have branch rate
1.0 in this single new report. This includes case records with no conditional branches;
it is a Preview-namespace diagnostic, not the protected whole-Application percentage.
Final targeted whitespace (`preview-contract-format-03`, 15.41 s) passes. No further
production/helper change is made after those results.

## Coverage-policy consultation requested by hide (December 8, 10:30 JST)

hide requested an expert-persona review of the policy behind 1,738 passing
Application tests with 89.80% branch coverage. This is an advisory review, not
acceptance of a lower threshold or an amendment to QLT-008/TST-009. The independent
QA/test-design reviewer read the rules, checker and representative source without
editing files or running tests. The current agent independently compared the same
contracts and primary testing guidance.

Both assessments recommend reconsidering a mechanical whole-layer 100% requirement,
while retaining this candidate's unaccepted coverage result. The measured run took
9.204 seconds; its immediate problem is not machine execution time. The tradeoff is
whether every final branch warrants a durable test, particularly where a closed type
or immutable identity already prevents the state. Coverage measures execution rather
than assertion strength, interleaving combinations or physical native input.

The actual gaps are mixed. Foreign/stale pane receipts, ranking cancellation/resource
limits, malformed text and read/display count compatibility need meaningful owning
behavior proof. The newly added Preview contracts are useful. The unknown ReadEnd
case cannot be constructed by ordinary non-friend external code; its existing trusted
friend fail-closed test still has value and is not recommended for deletion. History
identity after exact immutable pane identity is a candidate for a reachability review,
not an established unreachable branch or permission to remove a guard.

The recommended policy direction is responsibility-based acceptance: prove all
reachable critical success/refusal/boundary decisions; allow explicit compiler or
invariant evidence for genuinely unreachable defenses; review remaining ordinary
connection/presentation gaps against their actual risk. Keep raw coverage visible.
A universal replacement percentage of 90% or 95% is not justified by this observation.
A separate ADR must define any new acceptance mechanism and its positive/negative
checker proof before an executable policy change. Existing destructive safety,
resource/input bounds, ownership, cancellation and assertion-strength proof remain.

Sources checked directly: [Google Testing Blog, Code Coverage Best Practices](https://testing.googleblog.com/2020/08/code-coverage-best-practices.html) and
[Martin Fowler, Test Coverage](https://martinfowler.com/bliki/TestCoverage.html).
The first source's universal-number warning and the second's use of coverage to locate
missing tests support the advice; neither establishes this repository's safe percentage.

No gate, exclusion, threshold, product source or acceptance state changed for this
consultation, and no product tests ran. The 89.80% figure belongs to revision 5471bb0;
whole-Application coverage after the additional contract tests is not yet measured.
The two pending Application authority/cancellation test files predate the consultation;
selection-authority-tests-02 passed 14/14 in 5.84 seconds, with its original failed
compilation attempt retained. They remain uncommitted pending the normal bounded
verification and record update. The Draft remains blocked from integration.

## Applied policy and Application authority/cancellation unit — December 8, 11:10 JST

hide's subsequent instruction, "最適な運用条件に整えて", activates the reviewed
coverage model through Issue #629 / PR #630 and accepted ADR-0101. Main daf08b4 is
integrated into this Draft as 9ca442e. The earlier advisory-only consultation and
100% cutoff failure retain their original dates; current acceptance follows the
workflow's coverage gap review. No old result is relabeled and this policy does not
accept the unfinished feature. The policy's own task record and Issue completion
own its 48 tooling proofs, review, integration and completed cleanup.

This bounded unit adds PanePreviewAuthorityTests and SelectionCancellationContractTests
at the Application owner. The outcome is direct proof that ordinary preview follows
only the focused visible entry under exact pane/input authority, and cancellation
retains its source/action until the exact completion while Stop is permanent. It adds
no production path, provider access, decoder, limit, dispatch or native behavior.

| Responsibility | Evidence and acceptance |
|---|---|
| Capture focused entry without affecting marks or reading content | Focus/mark movement, empty/unlisted pane and active-side cases assert exact entry, unchanged pane references and no operation calls. |
| Reject obsolete/foreign pane observations | Foreign commander, changed side/either pane, focus revision and help/adjustment/locations/palette/filter input owners reject old/new capture. A trusted malformed receipt also fails closed at the existing internal boundary. |
| Own picker cancellation until its exact completion | Escape retains source, rejects copied/stale completion, blocks underlying pane input and restores focus only while that source remains current. |
| Prevent retired action/owner reuse | Cancelled completion dispatches nothing, duplicate completion does not revive it, stale cancellation cannot close a replacement and Stop permanently rejects later admission. |

The original selection-authority-tests-01 fails compilation on fixture expectations
and unused symbols, before tests run; it remains in the output record. The corrected
selection-authority-tests-02 passes 14/14, zero skips, at 10:30:21.524–10:30:27.367 JST
(5.839 s). Exact command:

```powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter "FullyQualifiedName~PanePreviewAuthorityTests|FullyQualifiedName~SelectionCancellationContractTests" --report-trx --report-trx-filename selection-authority-tests-02.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
```

The tested input was fc896e1 plus these two files. The only later committed change
through 9ca442e imports policy/tools; the product/dependency diff is empty and the two
local files remain unchanged. Reuse that test result rather than running it again for
the policy merge. The new tests exercise actual public owner transitions; they do not
call compile-time structural members or create uninitialized private state.

The selected format command passes at 11:09:13.212–11:09:27.170 JST (13.955 s):

```powershell
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/PanePreviewAuthorityTests.cs tests/NeNeCommander.Application.Tests/SelectionCancellationContractTests.cs --verbosity minimal
```

It retains the known workspace-loading warning with exit 0; no file changes. Commands,
raw logs, start/end/duration JSON and TRX remain under the existing pane-preview output.
The current agent reviewed the exact tests against CommanderSelectionCommands,
PanePreviewReceipt, SelectionSession and CommanderSession completion. No product or
shared test helper changed, and the successful Preview/parser/lifecycle evidence is
not rerun for these added owner assertions. Normal Commit checks remain required.

This accepts only the named authority/cancellation test unit. It neither establishes a
new whole-Application percentage nor closes ranking-session publication, remaining
security/CodeQL/mutation, physical input/IME, Canvas or the original native timeout.
The next actual gap is SelectionRankingSession's conversion of pipeline completion,
limits and cancellation into the exact query-owned public result; pipeline ranking/
preparation behavior already has owning tests and should be reused where unchanged.

## Ranking-session public outcome proof — December 8, 11:18 JST

The selected unit closes the public conversion boundary identified above. Seven
SelectionRankingSessionTests exercise the real owner with the default policy: exact
query/candidate rank identity, warm-query replacement and no-match, 129-unit query
refusal, a later 32,768-unit label refusing all rows, foreign-source rejection with
recovery, cancellation between slices and cancellation at the final return yield.
The existing CapabilityOwnerContext holds actual continuations deterministically;
there are no sleeps, timing races or production changes. Cancelled outcomes carry no
partial result; recovery retains the correct exact query and candidate.

`ranking-session-tests-01` passes 7/7, zero skips, at 11:16:58.973–11:17:13.633 JST
(14.657 s including compilation). `ranking-session-format-01` passes at
11:17:34.274–11:17:48.565 JST (14.288 s), with the known workspace-load warning.
The only edit after behavioral execution normalizes this new file's line endings;
its semantic input is unchanged. Exact commands:

```powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~SelectionRankingSessionTests --report-trx --report-trx-filename ranking-session-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/SelectionRankingSessionTests.cs --verbosity minimal
```

The original 5471bb0 owning-layer coverage identified unexecuted wrapper methods.
This unit resolves their critical observable behavior; no new whole-layer percentage
is claimed. Reuse unchanged SelectionRankingPipelineTests and
SelectionSourcePreparationTests from the successful owning-layer execution for
ranking/scalar semantics, all five configurable limits, exact work-budget boundary,
cold/warm equivalence and retired-ticket refusal. The other three public limit
mappings are direct same-named state-to-status conversions with one shared empty
candidate construction; source review plus those pipeline and SelectionResults
contract tests establishes their behavior without constructing large default-limit
workloads solely for coverage. Query and label default refusals exercise that common
public conversion. A future changed mapping requires affected proof again.

The CreateResult default is unreachable through this owner: the loop leaves only
on a non-Pending pipeline status, Cancelled returns before CreateResult, and the
private pipeline setter assigns only its known terminal cases. Retain the fail-closed
throw; do not manufacture private state to cover it. RetireSource is a direct call to
the already-proved preparation-slot retirement; it revokes cache retention, while
cancellation and host publication remain separately owned. It does not cancel a
calculation by itself. Public null preconditions remain ordinary framework guards.

The current agent reviewed the new assertions, the unchanged owner and pipeline,
and their directly consumed result/preparation contracts. No shared fixture changes,
whole-suite replay, new coverage measurement or mutation run is selected for this
test-only unit. Original result receipts/logs/TRX remain in the existing task output.
The next unfinished unit is retained CodeQL findings under SEC-013; security/mutation,
physical keyboard/IME, Canvas and the earlier native timeout remain open. Draft #613
is not accepted for integration and no completed-task cleanup is due.

## CodeQL location review and source-label reentry — December 8, 11:25 JST

An independent read-only ownership review checked the actual four retained warning/
resource locations against source and original test receipts. It made no edits and
ran no tests. It found one evidence-location mismatch in the earlier table: alert 164
is the second Open check, after labels(open.Source) and source capture (analysis
c1e3ca4 line 94; current line 96). The earlier preview-retirement test returns at the
first check with labelFactories=0, so it did not establish the warned condition.
Retain that test as evidence for the first boundary; the earlier attribution is corrected.

SelectionHostSourceReentryTests now invokes Stop from the label factory itself.
The factory runs once, both captured candidate labels are read, then Open returns
null with SelectionStopped, the same terminal task, one finalization, no result or
preview, and zero render publication, read, launch or reported defect. This is an
actual counterexample to the stopped condition being constant at the alert location.
It does not claim each disjunct is individually indispensable or that deletion of the
combined guard was mutation-tested. The product adds only a comment naming the
callback boundary; executable behavior is unchanged.

`source-reentry-tests-01` passes 1/1, zero skips, at 11:22:39.177–11:22:53.587 JST
(14.407 s). `source-reentry-format-01` passes at 11:24:27.080–11:24:44.696 JST
(17.614 s), with the existing workspace-loading warning. Commands:

```powershell
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~SelectionHostSourceReentryTests --report-trx --report-trx-filename source-reentry-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Presentation.WinUI.Tests/SelectionHostSourceReentryTests.cs src/NeNeCommander.Presentation.WinUI/Selection/CommanderSelectionHost.cs --verbosity minimal
```

For alerts 162/163, the unchanged ordinary/Escape rows of
AsyncWorkOwnerStartingCleanupTests.StartWhenPriorDisposalStopsOwnerRejectsReplacement
reach the actual warned second checks. They assert refusal plus exact disposal counts
(1/2), which also detect admitting an unnecessary replacement cancellation allocation.
Reuse the original successful results: the owner executable and those tests did not
change. Do not remove the initial or post-callback checks to satisfy constant-condition
analysis; they own different reentry boundaries.

For alert 166, 17 existing native pixel-oracle cases establish the returned image
lease remains live and exact. Native wrapper-failure tests do not directly establish
lease cleanup on a CreateImage result-construction failure. The reviewer suggested a
simpler non-null lease with try-return/catch-Dispose/rethrow. The selected experiment
`pixel-transfer-tests-01` fails during compilation with CA2000 on lease creation at
11:23:57.328–11:24:02.428 JST (5.098 s); zero tests execute. Exact attempted command:

```powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter FullyQualifiedName~WindowsContentPreviewImageTests --report-trx --report-trx-filename pixel-transfer-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
```

That proposed product change is fully restored to the committed null-transfer/finally
implementation; git diff --exit-code confirms no remaining pixel-owner difference.
No suppression, unconditional using, alternate owner or analyzer-hiding extraction
is adopted. Existing success/failure evidence for the restored executable remains
applicable; do not rerun it just because an unaccepted alternative failed compilation.
Its original log and failure receipt are preserved separately from successful tests.

The independent review closes the evidence-location question, not CodeQL acceptance.
SEC-013 and ADR-0031 still require resolution under the actual rules; the four alerts
remain open, analysis has not been rerun, and comments/counterexamples do not certify
zero findings. The existing Draft stays blocked. This correction does not accept
remaining style notes, mutation/security proof, physical input, final design or release.

## Proposed CodeQL disposition decision — December 8, 11:28 JST

[ADR-0102](../adr/0102-evidence-based-codeql-disposition.md) proposes resolving the
actual contradiction through visible, evidence-based nondefect review. It retains
all queries/source, raw alerts, successful analysis/readback and every actual defect
blocker. It would replace only the raw-zero interpretation for established nondefects;
no dismissal, baseline, severity change, suppression or scanner-hiding rewrite is
proposed. The exact-location correction and failed CA2000 experiment above motivate
it. Remaining style suggestions need their own assessment and are not pre-accepted.

This is a proposed document and ADR-index link, with local-link and diff review only.
No current rule, executable gate, finding status or feature acceptance changes.
Normal reviewed ADR acceptance and an atomic canonical-document migration remain
necessary before using the proposal. hide's standing necessary-work/publication
instructions continue; no new manual approval requirement is invented by this draft.
The feature remains blocked under the current rules while independent validation
can continue.

## Preview input-boundary gaps — December 8, 11:47 JST

Permanent adoption of the CodeQL proposal was rejected by automatic approval review:
continuing development authorization was not specific enough for that security
acceptance-boundary change. The command never started. The revised inactive proposal
and exact scope are in Issue #631 / [Draft #632](https://github.com/hideyukiMORI/NeNeCommander/pull/632),
with both independent policy-review corrections: all owned findings are accounted for,
and fixes stay pending until applicable successful analysis/readback. An explicit
approval question was presented to hide at 11:40:01 JST; no answer is recorded yet.
No adoption is retried or inferred. The earlier ADR-0102 text in this branch remains
proposed; #632 owns the revised proposal. Current SEC-008/013 and ADR-0031 still apply.

Independent of that pending decision, the unfinished preview input proof continues.
The earlier full review never reached coverage. Select the nine Infrastructure
Preview test classes to locate actual reader/decoder gaps, not to produce a whole-layer
percentage. Compare source/dependency/coverage-setting inputs against 5471bb0: unchanged.
The collection also rebuilds the restored original input after the failed ownership
experiment; no product source is changed. `coverage-infrastructure-preview-01` passes
103/103, zero skips, at 11:40:41.398–11:41:08.379 JST (26.979 s including build/collection).
The existing Read-BranchCoverageReport validates the original XML at 11:41:59–11:42:03.
Its scope receipt explicitly says filtered tests, behaviorAcceptance=requires-review.
It identifies 159 Preview gap locations, including uncovered nonbranch lines and
structural/native/cancellation defenses; the count is not an assertion of 159 defects.

Two critical observable gaps select new owning tests:

- PreviewTextPrefixTests: 19 cases distinguish completable UTF-16BE byte-cap suffixes
  from impossible surrogate prefixes, retain exact complete text and encoding, and
  reject the same incomplete bytes at real EOF. No replacement text or split scalar
  is accepted.
- PreviewPngContainerTests: 22 cases refuse truncated first chunks/CRC and unsigned
  lengths beyond the captured input, admit exactly 512 valid chunks and refuse 513,
  require IHDR first, classify all seven nonempty signature prefixes, reject PNG at
  the read cap and honor cancellation. Refusal cases use an existing-style forbidden
  native API; any stream/decoder acquisition or retirement makes the test fail.

`text-prefix-tests-01` passes 19/19 at 11:44:23.158–11:44:34.435 JST (11.276 s).
`png-container-tests-01` stops before execution on IDE0058: one typed Assert return
was not explicitly discarded. Correct only that test expression. Run 02 passes 22/22
at 11:46:16.709–11:46:23.505 JST (6.795 s); preserve the original compile failure.
`preview-boundaries-format-01` passes at 11:46:33.007–11:46:46.383 JST (13.373 s), with
the known workspace warning. There are no production or shared-fixture changes.

Exact commands (the recorded runner retains all arguments, times, logs and exits):

```powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter FullyQualifiedName~Preview --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output D:/NeNeCommander/outputs/search-pane-preview-20261208/coverage/infrastructure-preview-01.cobertura.xml --report-trx --report-trx-filename coverage-infrastructure-preview-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~PreviewTextPrefixTests --report-trx --report-trx-filename text-prefix-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~PreviewPngContainerTests --report-trx --report-trx-filename png-container-tests-02.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewTextPrefixTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewPngContainerTests.cs --verbosity minimal
```

The 103 successful original cases are not repeated after adding independent tests.
No new percentage is synthesized from these executions and no 100% target is pursued.
Other relevant gaps still need their behavior/structural disposition, particularly
native failure/cancellation and held-read outcomes. Existing native/resource proofs
are reused only for the boundaries they actually exercise. CodeQL/adversarial/mutation,
isolated physical input, Canvas/design and the original native timeout stay unfinished.
No full/deep CI, feature integration, release or completed-task cleanup occurs here.

## Held-read cancellation and refusal proof — December 8, 11:54 JST

The current coverage report leaves the composed byte-reader/held-file refusal and
cancellation path unexercised. Select those observable contracts plus the changed
adapter's OS-error translation. The owning path remains WindowsContentPreviewPort →
WindowsHeldPreviewRead/WindowsPreviewByteReader and WindowsPreviewImageRead. This unit
adds three independent test files; production, dependency and shared fixture inputs
remain unchanged. Existing successful decoder/pixel/admission tests remain reusable.

- WindowsPreviewReadCancellationTests: five cases prove already-cancelled entry,
  native-adapter owned cancellation, exact typed I/O cancellation/access refusals,
  and cancellation after the actual EOF read. The port closes its handle, keeps file
  bytes unchanged, stops further reads and never acquires a native decoder. The
  adapter alone does not close its caller-owned handle.
- WindowsPreviewPublicationRefusalTests: four real-port cases cancel after native
  stream/decoder acquisition or after all three native resources retire, or change
  the injected local-drive observation after retirement. No image is published;
  the exact cancellation/provider outcome, release count/order endpoint, file-handle
  closure and unchanged source bytes are asserted. The native decoder itself is real.
- WindowsPreviewFailureNormalizationTests: three cases prove UnauthorizedAccess,
  extraction of an inner Win32 not-found reason from IOException, and propagation of
  an unexpected original OperationCanceledException rather than fabricated cancellation.

The first selected run, held-preview-outcomes-tests-01, executes 12 cases at
11:52:42.075–11:52:48.627 JST (6.550 s): eight pass and four image cases fail. The test's
AfterRelease callback attempted an interface type check on an already FinalRelease'd
COM object, causing ObjectDisposedException. Its source snapshot and full original
failure are retained. Replace only that new callback's observation with an explicit
retirement count; this requires no product or shared-probe change. The four affected
cases pass in held-preview-publication-tests-02 at 11:53:15.744–11:53:22.249 JST (6.503 s),
zero skips. Reuse the unchanged eight successes instead of rerunning them.

held-preview-outcomes-format-01 passes at 11:53:40.162–11:53:52.245 JST (12.080 s),
with the known workspace-load warning. Exact commands:

```powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter "FullyQualifiedName~WindowsPreviewReadCancellationTests|FullyQualifiedName~WindowsPreviewPublicationRefusalTests|FullyQualifiedName~WindowsPreviewFailureNormalizationTests" --report-trx --report-trx-filename held-preview-outcomes-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results

dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~WindowsPreviewPublicationRefusalTests --report-trx --report-trx-filename held-preview-publication-tests-02.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results

dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsPreviewReadCancellationTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsPreviewPublicationRefusalTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsPreviewFailureNormalizationTests.cs --verbosity minimal
```

Review keeps the observed proof narrow. These cases establish refusal/publication,
real native retirement and handle closure; they do not expose the provisional managed
pixel lease to assert its disposal directly. The held owner retains the image until
its try/finally transfer decision, disposing it on every non-observed outcome. Its
internal observation-rejection defense is structurally unreachable from the sole
byte reader: the buffer caps payload, observes at most one cap-probe byte, and Finish
admits only EOF/ByteCap; the existing six real-byte-count cases and Application
observation-compatibility tests prove those producer/consumer invariants. The guard
remains. PreviewReadBuffer.Finish's Continue alternative cannot come from its sole
caller, which returns only when progress != Continue. No private-state injection or
coverage-only invocation is added.

Other relevant gaps remain open for review: later native call refusal/mismatch and
cancellation boundaries, exceptional OS observations and metadata revalidation. This
unit does not claim complete gap acceptance, a new coverage percentage, CodeQL/mutation,
physical-input or final-design acceptance. Draft #613 remains blocked. Draft #632's
inactive security-policy proposal still awaits hide's explicit response; no adoption
or scanner-state change is attempted. No completed-task cleanup is due.

## Native acquisition/output and metadata refusal — December 8, 12:04 JST

Continue the same measured-gap review with no product or dependency change. First,
try a managed implementation of the existing generated COM interfaces to observe
individual ABI calls. native-call-boundaries-before-01 stops before executing tests
at 11:57:23.487–11:57:27.294 JST (3.806 s) with SYSLIB1097. The required GeneratedComClass
attributes are confirmed by the [official diagnostic reference](https://learn.microsoft.com/en-us/dotnet/fundamentals/syslib-diagnostics/syslib-cominterfacegenerator).
Adding those declarations produces SYSLIB1062 in run before-02 at
11:58:00.512–11:58:04.055 JST (3.543 s): its generated code requires AllowUnsafeBlocks.
SEC-014 allows that only in Infrastructure.Windows, not its test project. No unsafe
setting, suppression, native-interface option or security rule is changed. Preserve
both attempted sources and failures under the existing output, then remove the two
uncommitted trial files. None of their 13 intended cases executed, and they establish
no product defect or pass. A future boundary redesign, if necessary, needs a separate
ADR rather than silently widening SEC-014 for test convenience.

The adopted alternative uses WindowsPreviewNativeApi's existing injection and real
Windows COM wrappers, so no managed ABI implementation or second decoder is needed:

- WindowsPreviewAcquisitionFailureTests: six cases prove absent stream, successful
  HRESULT 0/1 without a decoder, failed decoder acquisition with a real provisional
  wrapper (payload-specific and unknown HRESULTs), and unexpected stream-callback
  cancellation. They assert original exception/type/HRESULT, stop-before-decoder,
  and the exact actual-resource retirement sequence. No content can be published.
- WindowsPreviewDecoderConsistencyTests: four cases substitute a real native stream
  with different width/height, grayscale pixel format, or an invalid PNG header.
  The input supplied to the managed validator stays valid. The actual native owner
  returns ImageMismatch or ImageDecoderRefused and retires its acquired wrappers.
  This is explicit native-boundary fault injection, not a claim that the normal
  immutable-byte path substitutes streams or admits grayscale.
- WindowsPreviewMetadataChangeTests: two cases change only Hidden attributes on
  the test-owned file during the first actual payload read. Real same-handle facts
  detect the change before publication. Text and fully decoded image both return
  IdentityChanged, close the held handle, retain identical file bytes, and retire
  all three acquired native wrappers for the image. No shared file or OS setting
  is used; the existing isolated-root harness owns creation and removal.

native-acquisition-failure-tests-01 fails compilation on one unused System.Linq
import at 11:59:58.697–12:00:02.630 JST (3.932 s), with zero tests executed. Remove only
that import. Run 02 passes 6/6 at 12:00:15.106–12:00:21.809 JST (6.702 s).
native-decoder-consistency-tests-01 passes 4/4 at 12:01:52.522–12:01:59.104 JST (6.582 s).
held-preview-metadata-tests-01 passes 2/2 at 12:02:44.715–12:02:51.699 JST (6.984 s).
All have zero skips. native-refusal-proof-format-01 passes at
12:03:43.624–12:03:56.250 JST (12.623 s), with the known workspace warning.

Exact commands, also retained with full argument/time/exit receipts:

```powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~WindowsPreviewAcquisitionFailureTests --report-trx --report-trx-filename native-acquisition-failure-tests-02.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results

dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~WindowsPreviewDecoderConsistencyTests --report-trx --report-trx-filename native-decoder-consistency-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results

dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~WindowsPreviewMetadataChangeTests --report-trx --report-trx-filename held-preview-metadata-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results

dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsPreviewAcquisitionFailureTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsPreviewDecoderConsistencyTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsPreviewMetadataChangeTests.cs --verbosity minimal
```

These twelve successes add proof without repeating unchanged successes or inventing
a whole-layer percentage. The original NativeResultsKeepCallQualifiedRefusals still
proves accepted/recognized/unknown HRESULT classification for every call kind; the
new real-initialization case establishes one composed refusal path. Individual
later-call HRESULT/cancellation injection and malformed frame-wrapper output are
not claimed executed by that combination. Their residual coverage assessment remains
separate from the now-proved native dimensions/format/initialization, acquisition,
retirement and actual metadata-change behavior. Existing exceptional-retirement and
17 exact-pixel successes remain reusable. Feature acceptance, CodeQL policy decision,
required mutation/adversarial work, physical input and Canvas/design remain open.

## PNG termination, pixel order and text display gaps — December 8, 12:14 JST

Resolve the remaining directly observable interpreter gaps in the original filtered
Infrastructure report; production, shared fixtures and dependency inputs are unchanged.
This adds 26 cases in three new test files, without collecting a synthetic percentage
or replaying the 103 original successes and subsequent independent successful units.

PreviewPngTerminationTests proves ten hostile-input outcomes before native acquisition:
CRC-valid IHDR payload sizes 12/14, repeated header, missing IEND, IEND before IDAT,
nonempty IEND, one trailing byte, repeated IEND, out-of-range cHRM and valid-but-unadmitted
chromaticity. The native API fails the test if any resource is acquired or retired.
PreviewNativePixelConversionTests proves exact BGR/BGRA → RGBA colors/alpha against
the independent fixture oracle, including packed RGB expansion over its own source
buffer, and cancellation after copying before image publication. Shape and policy
come from normal successful PNG validation; no invalid private state is constructed.

PreviewTextDisplayBoundaryTests proves thirteen text outcomes: preserve trailing CR
at real EOF, defer it at ByteCap, retain neither half of CRLF when the character cap
is crossed, count lone CR/NEL/U+2028/U+2029 as line breaks, reject DEL/C1 controls even
beyond the display limit, and preserve Tab. Typed content/end assertions distinguish
binary classification, complete text and display truncation. The ByteCap case uses
an actual input-length cap, not inconsistent producer facts.

png-termination-pixel-tests-01 passes 13/13 at 12:08:55.588–12:09:02.657 JST (7.068 s).
text-display-boundary-tests-01 passes 13/13 at 12:11:56.279–12:12:03.478 JST (7.198 s).
Both have zero skips. png-termination-pixel-format-01 passes at
12:09:47.383–12:10:00.210 JST (12.824 s). The text-format receipt below retains its
exact time and result. Both format checks keep the known workspace warning separate.

```powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter "FullyQualifiedName~PreviewNativePixelConversionTests|FullyQualifiedName~PreviewPngTerminationTests" --report-trx --report-trx-filename png-termination-pixel-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results

dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~PreviewTextDisplayBoundaryTests --report-trx --report-trx-filename text-display-boundary-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results

dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewNativePixelConversionTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewPngTerminationTests.cs --verbosity minimal

dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewTextDisplayBoundaryTests.cs --verbosity minimal
```

The same review dispositions group structural gaps by actual producer/consumer:

- PreviewPngCompressedInput's CanSeek/CanWrite and unsupported Length/Position/Flush/
  Seek/SetLength/Write satisfy Stream's nonseekable read-only shape. Its sole product
  consumer is ZLibStream in decompression mode; it uses Read/CanRead, not those write
  or seek operations. Existing byte-preservation, suffix, every-split and incomplete-
  prefix tests prove the input path. Do not invoke unused throwing overrides merely
  to turn their nonbranch lines green.
- PreviewPngMetadata.ValidateBody's default is excluded by Validate → IsKnown and
  immutable chunk.Type. All six known kinds are explicitly mapped, and actual unknown
  chunks are already refused. PreviewReadBuffer.Finish's nonterminal alternative is
  excluded by its sole caller's progress != Continue condition, as recorded above.
- PreviewTextScalars' unpaired-high/low/incomplete defenses consume only the strict
  UTF8Encoding/UnicodeEncoding decoders constructed privately by PreviewTextEncoding.
  Public malformed-byte, incomplete-prefix and scalar-limit tests retain those
  boundaries. PreviewTextConversion's no-progress guard receives at most 256 input
  bytes and a 256-char output span from those encodings; scalar output is bounded
  and a complete scalar fits. No supplied decoder or alternate encoding can enter.
  Keep these useful fail-closed guards; do not fabricate private decoder state.
- PreviewNativePixels' extent rejection is excluded by the successfully validated
  immutable PNG shape and the same request policy. The byte/pixel limits and native
  size comparison execute before conversion. Its transfer-failure finally remains
  visible and distinct from the now-proved successful live lease and cancellation.
  This structural review does not individually resolve CodeQL alert 166.

These are bounded gap dispositions, not complete Infrastructure/feature acceptance.
Cancellation arriving inside synchronous parsing/CRC/pixel loops, exceptional native
OS reads and later individual native-call responses still need their final semantic
assessment alongside the recorded successful refusal/retirement evidence. There is
no new promise that a synchronous Windows codec call can be interrupted. No global
coverage cutoff, new exclusion, suppression, unsafe setting or security acceptance
rule is changed. Draft #613, CodeQL proposal #632 and environmental/design limits
retain their existing status; no merge, release or completed-task cleanup occurs.
text-display-boundary-format-01: start 12/08/2026 12:13:53, end 12/08/2026 12:14:05, 12.835 s, exit 0.

## Real OS refusal and remaining native gap assessment — December 8, 12:23 JST

WindowsPreviewOperatingSystemFailureTests adds two actual OS-boundary cases. A
write-only File.OpenHandle causes the real RandomAccess adapter to return typed
AccessDenied, preserves the sentinel buffer/file and leaves handle ownership with
its caller. A missing leaf through the real port returns NotFound before any payload
or decoder callback and does not create the leaf. No ACL, shared fixture, product,
dependency or native interface changes are needed.

native-os-refusal-tests-01 stops at IDE0230 before execution (12:19:56–12:19:59,
3.299 s). Change the new fixture's byte literal to a UTF-8 literal. Run 02 executes
two cases (12:20:14–12:20:21, 6.094 s): missing-leaf passes; the access case reaches
all refusal/ownership/buffer assertions but its final File.ReadAllText conflicts
with the fixture's still-open write handle. Explicitly dispose that caller-owned
handle after asserting IsClosed == false, then verify file contents. Run 03 selects
only that failed case and passes 1/1, zero skips (12:20:34–12:20:40, 5.980 s).
The earlier missing-leaf success remains valid. Format 01 passes in 12.046 s with
the known workspace-loading warning. Full receipts/logs/TRX remain in the task output.

```powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~WindowsPreviewOperatingSystemFailureTests --report-trx --report-trx-filename native-os-refusal-tests-02.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~NativeReadAsyncWhenHandleDeniesReadReturnsAccessDeniedAsync --report-trx --report-trx-filename native-os-refusal-tests-03.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsPreviewOperatingSystemFailureTests.cs --verbosity minimal
```

The remaining native gaps are assessed by contract, not percentage:

- Pure parsing cancellation polls occur every 4,096 CRC bytes, 256 text input bytes,
  bounded chunk/decompression iterations and 16,384 converted pixels. Private buffers
  and request limits bound work. Mid-loop scheduling is not deterministically injected;
  entry cancellation and cancellation after actual I/O/native acquisition/retirement
  prove no canceled publication through the port. This supports cooperative bounded
  cancellation, not a wall-clock deadline or interruption of a synchronous WIC call.
- Every Initialize/FrameCount/Frame/Size/PixelFormat/CopyPixels result goes through the
  same tested call-qualified HRESULT classifier before use. Actual initialization
  refusal, dimensions/format mismatch and full successful pixel reads are composed
  proof. Frame-count != 1, successful missing-frame wrappers and later per-call HRESULT
  failures remain unexecuted native protocol defenses. The fixed PNG decoder consumes
  validated immutable one-image input, and every acquired wrapper belongs to the same
  unconditional retirement join. Retain the fail-closed branches and the explicit
  injection limitation; no redesign or unsafe test setting is justified by a percentage.
- Read failures use the existing OS classifier and held-resource scope; the new real
  OS cases complement the already-proved typed refusal, actual metadata change and
  final publication revalidation. Unexpected defects remain defects, not empty content.

These gap dispositions accept the stated interpreter/reader behavior for the bounded
trial; they do not discharge security analysis, required mutation/adversarial proof,
physical input, final design or full feature acceptance. The source-specific action
review next reuses existing Presentation command/source proofs and examines actual
bookmark/history navigation gaps. Draft #613 and inactive policy Draft #632 remain
blocked; no integration, release or completed-task cleanup occurs.

## Source navigation and Application gap disposition — December 8, 12:28 JST

The original Application report does not observe bookmark/history dispatch through
CompleteSelectionAsync. Presentation's unchanged SelectionSourceConnectionTests and
SelectionCommandProjectionTests already prove localized command capture, unavailable
refusal, exact-source lookup and single canonical SelectAll dispatch. Their diff from
the completed CI input c1e3ca4 is empty; reuse those successes. Their bookmark/history
cases prove projection and no implicit reads, not navigation, so add the missing
owning-layer action proof rather than rerunning or duplicating command coverage.

BookmarkSelectionNavigationTests proves left/right dispatch to the exact configured
path once, unchanged passive pane, no settings writes, rejection of an equal copied
candidate and no bookmark content preview. A separate real SelectionSession case
replaces UserSettings with an equal but different immutable snapshot before consumption:
no candidate escapes, the owner closes, and fresh capture can use the current settings.
That case tests the selection-owner contract; it does not claim settings-file I/O.
HistorySelectionNavigationTests proves all three reverse-order visits in an A/B/A
history retain distinct candidate/chronological identities, each navigates its exact
path once and cannot preview content. A pane-owner replacement before completion
rejects the retained visit without another directory read.

The remaining matching gap concerns actual competing subsequences. Five explicit,
independently counted SelectionRankingSpanTests prove later narrower matches, earliest
equal-width matches, three-scalar alternatives and prohibition on reusing a prefix
backwards. Assertions include tier/gap/start/length and exact target identity.

source-navigation-tests-01 passes 7/7, zero skips (12:25:29.244–12:25:35.808 JST,
6.563 s). ranking-span-tests-01 passes 5/5, zero skips (12:27:25.490–12:27:31.407 JST,
5.915 s). Their format checks pass in 11.864 s and 12.112 s respectively, retaining
the known workspace warning. Production, shared fixtures and dependencies are unchanged.
Exact commands and receipts remain in the existing output; no new percentage is claimed.

```powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter "FullyQualifiedName~BookmarkSelectionNavigationTests|FullyQualifiedName~HistorySelectionNavigationTests" --report-trx --report-trx-filename source-navigation-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~SelectionRankingSpanTests --report-trx --report-trx-filename ranking-span-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/BookmarkSelectionNavigationTests.cs tests/NeNeCommander.Application.Tests/HistorySelectionNavigationTests.cs --verbosity minimal
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/SelectionRankingSpanTests.cs --verbosity minimal
```

Review of remaining Application locations, including nonbranch lines, groups them
by the actual invariant:

- RestrictDerivation overrides are compile-time closure members, not runtime actions.
  Sealed private cases define the source/status unions; unknown-kind defaults remain
  defensive. SelectionCandidates' nongeneric enumerator delegates to the same owned
  reference iterator, with no separate storage or mutation. Ordinary public null/range
  preconditions and copied result rejection have the earlier contract proof.
- After exact source and pane/settings identity revalidation, immutable captured pane
  entries, bookmark references and history visit indexes cannot independently change.
  Their additional availability checks stay fail-closed. Copied/stale candidate refusal,
  the new settings replacement and pane replacement tests establish the entry boundary;
  no private indexes or impossible live source are fabricated to execute each defense.
- Pipeline phase transitions own preparation/query/cursor creation before consumption,
  complete preparation before ResetCursor, and fill exactly MatchedCandidates before
  sorting/publication. Null-state, missing-result and unknown-phase throws preserve
  those invariants. Cold/warm, all limit, cancellation, empty-source, sorting and source
  retirement proofs are reused from SelectionRankingPipelineTests and
  SelectionSourcePreparationTests. PreparationSlot's foreign/replacement defenses retain
  the sole host's cancelled-predecessor/serialized-publication boundary; direct callers
  must not reinterpret a different preparation as the same retained calculation.
- Dynamic matching begins only after a complete greedy subsequence and after contiguous
  matching failed. Therefore its no-start and contiguous-result defenses are not normal
  paths. During increasing-index traversal an equal span implies a later/equal start,
  so the earlier-start arm cannot replace an equal-span winner. The explicit new ties
  and smaller-span cases prove the observable decision; retain the defensive comparison.
- Preview scalar/extent/policy/content contracts use the earlier 113-case unit and
  corrected observation measurement, not this navigation run. The exact measured input,
  original 89.80% failure and later proof remain distinct.

The selected Application responsibilities now have a recorded measured-gap disposition.
This accepts their behavior evidence, not a new whole-layer score or overall integration.
The next unmeasured owning boundary is Presentation selection/preview lifecycle and
its directly changed input/render consumers; select those existing tests for one
coverage collection. Domain is unchanged. Security-policy approval, CodeQL, required
mutation/adversarial work, physical input and final design remain unresolved. No new
full/deep dispatch, merge, release or completed-task cleanup is selected.

The first source-navigation commit attempt is rejected by CS-002 before commit:
BookmarkSelectionNavigationTests used a boolean mode parameter for left/right data.
Replace it with the established string side-name fixture pattern; no product or
assertion changes. source-navigation-tests-02 selects only those two changed cases
and passes 2/2 (12:29:57.560–12:30:03.822 JST, 6.261 s); the other ten successes are
unchanged. source-navigation-format-02 passes at 12:30:34 (12.366 s). Original hook
failure remains in source-navigation-commit-01.log. Exact corrective test command:

```powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~CompleteSelectionWhenBookmarkIsCurrentNavigatesCapturedPaneOnceAsync --report-trx --report-trx-filename source-navigation-tests-02.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
```

The separately selected Presentation collection passes 450/450, zero skips at
12:29:26.634–12:29:38.776 JST (12.138 s). Its executable input remains 840181b;
the pending Application test additions do not participate in this project's build.
The existing Read-BranchCoverageReport validates presentation-selection-01.cobertura.xml
and preserves the complete .integrity.json plus a .scope.json identifying the filter.
This is filtered evidence and not a whole-layer percentage. Gap review remains pending.

```powershell
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter "FullyQualifiedName~Selection|FullyQualifiedName~Preview|FullyQualifiedName~AsyncWork|FullyQualifiedName~CommanderRender|FullyQualifiedName~Keyboard|FullyQualifiedName~PaneInputOwnership" --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output D:/NeNeCommander/outputs/search-pane-preview-20261208/coverage/presentation-selection-01.cobertura.xml --report-trx --report-trx-filename coverage-presentation-selection-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
```

## Presentation gap review and selected mutation diagnostic — December 8, 12:35 JST

The 450-case collection leaves four observable ownership cases without direct proof.
SelectionPublicationBoundaryTests now proves label-factory and per-label exceptions
close the attempted source, preserve the exact exception, permit a fresh opening and
start no preview/launch. It proves a foreign synchronization context is refused before
work, and a false publication retires once without fault while its lane accepts the
next request. publication-boundary-tests-01 stops before tests at IDE0046 (2.439 s);
rewrite only the new fixture's condition as the required conditional expression.
Run 02 passes 4/4, zero skips (12:33:38.702–12:33:43.980 JST, 5.277 s). Format 01
passes (12.011 s), with the known workspace warning. No product/shared helper changed.

```powershell
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~SelectionPublicationBoundaryTests --report-trx --report-trx-filename publication-boundary-tests-02.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Presentation.WinUI.Tests/SelectionPublicationBoundaryTests.cs --verbosity minimal
```

Other measured gaps are reviewed without rerunning unrelated consumers:

- The filtered collection omits CommandEntryPresentationTests; its source/tests and
  CommandEntryPresenter/Presentation are unchanged from the completed c1e3ca4 CI input.
  Reuse that result for button count/labels/ordinary-input projection. The selection
  keyboard tests and the earlier four corrected keyboard/architecture cases cover
  the changed F3/F4 contexts; unrelated key-repeat/context alternatives are not new gaps.
- Preview/query/source presenters cover every admitted translated status in three
  locales. Remaining switch defaults are excluded by closed Application/Presentation
  case types and producer validation; the report shows the actual throwing lines.
  Projection Name/Detail use those four candidate types; non-command SearchText is
  exactly Name, already checked for visible names, bookmark categories and history paths.
  A command needs the captured command projection; foreign-command rejection has the
  existing CommandProjection proof. No unknown subclass or impossible state is invented.
- View state owns its captured source. Application admission ensures the captured pane
  is listed, and immutable snapshots preserve that fact for InitialSelection. Empty
  results keep Selected absent; Move's empty branch returns without effect. Existing
  bounds/query-change/copy/owner tests establish selection authority; right/left choice
  directly reads the source's corresponding immutable snapshot, not the active OS focus.
- SelectionPreviewPublication is created/owned before preparation, owned by one lane
  before Attach, and retired only after that lane clears Published. Its double-own and
  double-dispose throws are guards on this sole path. Existing real-host image tests
  prove cancellation during preparation, reentrant retirement from Attach, live-pixel
  transfer and release on faults. The new false-publication case resolves the ordinary
  rejected-publication branch; direct calls on already-retired owners are not product
  flows. Ranking publication has the same lane ownership plus Application's exact query.
- Host rechecks after label/retirement/render callbacks retain their reentrancy purpose;
  Stop and source-replacement witnesses, current/stale query tests, cancelled action
  drain and ordinary callback tests remain reusable. Retaining those checks is required,
  including the pending CodeQL locations; no coverage result individually disposes them.
  Lane creation uses a fresh AsyncWorkOwner and installs its pump immediately, so the
  initial TryStart rejection and absent preview after EnsurePreview are structural
  defenses. Unknown work completion is excluded by the closed completion types.
- SelectionWorkFaults.Capture invokes an Action through a Task.CompletedTask wrapper;
  its not-completed guard cannot be reached by a conforming synchronous callback.
  Exact cancellation/producer/retirement/multiple-fault identities and joined completion
  already have controlled-scheduler proof. The added context test proves rejection
  at the outer serialized boundary; no timing-based race is introduced.

This resolves the selected Presentation coverage gaps as bounded behavior evidence.
It does not prove physical keyboard/IME, all native UI environments or final design,
change security acceptance, or claim whole-layer coverage/mutation success.

The next assertion-strength unit is a focused Infrastructure Preview mutation
**diagnostic**: the new untrusted text/PNG admission, byte/resource limits and native
ownership require checking whether relevant condition changes are detected. Select
only Preview production files and Preview tests. Keep the canonical Complete/vstest
configuration, no baseline/exclusion and Infrastructure break-at 90. The installed
pinned tool's own help confirms --mutate and --test-case-filter. This diagnostic does
not produce or substitute for a whole-layer score, and no Domain/destructive suites
or already successful full-gate fixtures are selected. Stop after the actual report
and relevant survivor review; record unrelated/equivalent survivors without suppressing
or manipulating the score. An unexecuted required acceptance tier remains pending.

```powershell
# Working directory: tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate "**/Preview/*.cs" --test-case-filter FullyQualifiedName~Preview --break-at 90 --output D:/NeNeCommander/outputs/search-pane-preview-20261208/mutation-preview-01 --skip-version-check
```

The focused mutation run reached 698 selected mutants after initial coverage at
12:37:32 JST. The original log also retains its 44 NoCoverage cases, compilation
errors and unchanged built-in/mutate-scope filtering. This is not a completed score;
no current completion count or ETA is exposed by its configured console reporter.
Infrastructure test/binary inputs stay untouched until the tool restores them.

Select the required three consecutive adversarial executions for the changed
Application selection/preview responsibilities and Presentation selection/preview,
input and work-owner boundaries. Those six units use their existing built binaries;
no Infrastructure project is referenced or rebuilt by them. Their relevant inputs
are fixed at f6c5f69. This repetition is the selected security requirement, not a retry
of a failed run. The three Infrastructure Preview repeats follow only after mutation
has finished and restored its binary. Keep all nine units distinct and stop on a real
failure; do not rerun unrelated destructive/provider suites or synthesize a full deep
review result from these scoped records.

## Mutation findings and boundary assertions — December 8, 12:50 JST

The first Preview-only diagnostic completes at 12:39:56.825 JST after 187.430 s,
exit 2 and score 78.84%, below the unchanged Infrastructure break-at 90. Its raw
report records 577 killed, eight timeout, 113 survived, 44 no-coverage, 95 compiler
rejections and 110 tool-ignored mutations in the selected files. These are the
tool's distinct statuses, not a whole-layer acceptance score. No timeout is
presented as an individually observed behavioral assertion. Keep the original
failed log/report; no threshold, source/test exclusion or baseline changes.

Survivor review identifies concrete missing input examples in the canonical
interpreter: short nonsignature text, space, conversion-block continuation,
two-line counting, exact PNG limits and metadata endpoints, and red-first native
pixel formats. Add 31 meaningful cases in four new test classes and the existing
PreviewNativePixelConversionTests. They assert exact text/encoding/termination,
whole-input rejection after a display cap, precise PNG classification/shape and
independently generated RGBA bytes. The short-text cases also forbid every native
image acquisition callback. No production source, shared fixture, dependency or
policy changes.

preview-mutation-gaps-tests-01 passes 20/20, zero skips at
12:47:45.977–12:48:01.310 JST (15.331 s); run 02 passes the other 11/11 at
12:49:05.436–12:49:17.250 JST (11.812 s). The first targeted format verification
fails only the new LF line endings (11.516 s); its original diagnostics remain.
Normalize those endings after the running mutation restores its inputs, then
recheck formatting without repeating unchanged successful behavioral tests.

```powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter "FullyQualifiedName~PreviewContentClassificationTests|FullyQualifiedName~PreviewTextChunkBoundaryTests|FullyQualifiedName~PreviewPngLimitBoundaryTests" --report-trx --report-trx-filename preview-mutation-gaps-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter "FullyQualifiedName~PreviewPngMetadataBoundaryTests|FullyQualifiedName~CompleteWhenNativePixelsAreRedFirstReturnsExactRgba" --report-trx --report-trx-filename preview-mutation-gaps-tests-02.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewContentClassificationTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewTextChunkBoundaryTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewPngLimitBoundaryTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewPngMetadataBoundaryTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewNativePixelConversionTests.cs --verbosity minimal
```

A second diagnostic uses the identical Preview-only command above with output
mutation-preview-02 and the 31 added cases. Its decision is whether these concrete
incorrect behaviors are now detected, not whether arbitrary additional tests can
raise a percentage. Compare actual mutant status/locations, retain residual gaps
and stop this diagnostic after that review. It does not replace a required whole-
layer mutation result or resolve overall integration acceptance.

The six selected adversarial units completed successfully: 76 Application cases
and 39 Presentation cases, each three consecutive times, zero failures/skips.
Original start/end/elapsed/commands are in adversarial-application-01/02/03 and
adversarial-presentation-01/02/03 JSON/log/TRX. Infrastructure's three Preview
repeats remain pending while the mutation tool owns its test binary.

The independent dependency observation originally exits 1 because the Domain.Tests
assets file is absent. It reports no vulnerable direct/transitive packages for
the other nine projects, but the original whole-solution command is not a success.
A locked restore of Domain.Tests (1.577 s) followed by that project's separate
audit (1.119 s) succeeds with no reported vulnerabilities. The package/lock inputs
are unchanged; no Domain product tests or unrelated feature suites are run.

```powershell
dotnet package list --project NeNeCommander.slnx --vulnerable --include-transitive --format json --output-version 1 --no-restore
dotnet restore tests/NeNeCommander.Domain.Tests/NeNeCommander.Domain.Tests.csproj --locked-mode
dotnet package list --project tests/NeNeCommander.Domain.Tests/NeNeCommander.Domain.Tests.csproj --vulnerable --include-transitive --format json --output-version 1 --no-restore
```

The current GitHub readback retains both feature #613 and inactive policy #632 as
Draft with Integration acceptance blocked. Pending CodeQL policy adoption still
requires hide's specific approval; no rejected adoption action is retried. No
merge, release, shared-desktop injection or completed-task cleanup occurs here.

The second diagnostic completes at 12:53:05.882 JST (183.704 s), exit 2 and
83.29%. Selected-file statuses are 611 killed, seven timeout, 82 survived,
42 no-coverage, 95 compiler rejections and 110 tool-ignored. Of the earlier
undetected mutations, 32 survived and one no-coverage now become killed. One
previous timeout becomes killed; one other no-coverage becomes survived. Actual
production source/mutant identities are unchanged. The added assertions detect
short-text misclassification, wrong RGB format/order, metadata boundary errors,
chroma parity, zero/extents/byte caps, chunk-tail truncation, line counting and
space rejection. This is concrete assertion improvement, still below 90 and not
an accepted mutation tier. The original and follow-up reports remain separate.

Residual review distinguishes ordinary input gaps from defenses and equivalent
changes. Unsigned CRC right shifts remain identical; checked native dimensions
are bounded by the validated shape; unsupported Stream write/seek members are
not called by the sole decompressor. Encoder emit-preamble choices do not change
GetDecoder behavior. Empty HashSet initialization versus a default element does
not add an admitted PNG chunk type. These observations do not alter or dismiss
mutant statuses. Other cancellation/late native-publication and exact native
input-cap locations still need direct assessment. They remain pending, not a
blanket equivalent classification or percentage exemption. Stop the broad
Preview diagnostic here; select any further proof from those concrete boundaries.

CRLF normalization and the missing method-separation blank line produce successful
preview-mutation-gaps-format-02 at 12:53:50.553 JST (11.614 s), retaining the known
workspace warning. No test semantics change, so the successful 31 cases are reused.
After Stryker restores its binaries, adversarial-infrastructure-01/02/03 each pass
221/221, zero skips. Their durations are 7.915, 3.273 and 3.276 s, ending
12:54:23.693, 12:54:26.985 and 12:54:30.278 JST. All nine selected repeated units
are complete. The final Infrastructure source input is f6c5f69 plus the recorded
31 test-only cases; only whitespace changes after its successful build.

```powershell
# Three consecutive iterations, with matching 01/02/03 output names.
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-build --no-restore -- --filter "TestCategory=Adversarial&FullyQualifiedName~Preview" --report-trx --report-trx-filename adversarial-infrastructure-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
```

Final diff review finds only the five named test files and this task record;
the owning test methods remain bounded, assertions use public/internal contracts,
and no private state is fabricated. A discovery read for a guessed
eng/verify-mutation.ps1 path fails because no such entry exists; the actual canonical
entry remains eng/deep-review.ps1. This read failure executes no gate. All
integration/native/design/security limits above remain unchanged.

## Cancellation admission and exact native byte cap — December 8, 13:00 JST

Continue from published f2be692. Residual mutation review identifies three actual
entry-boundary gaps: cancellation before partial-PNG classification, cancellation
before root/provider shortcuts, and PNG equality at the native decoder's input cap.
The invariant is that cancelled admission returns cancellation without image/read
acquisition, and an exactly fitting valid file reaches EOF and the one native
decoder with unchanged pixels. PreviewContentDecoder, WindowsContentPreviewPort
and WindowsPreviewImageDecoder remain the sole owners; no product changes.

PreviewCancellationAdmissionTests adds two partial/full-signature ByteCap cases
and three syntax-only root/provider cases, with payload/native callbacks forbidden.
PreviewPngLimitBoundaryTests adds actual test-owned RGB and RGBA files exactly at
the byte cap through WindowsContentPreviewPort. It proves exact pixels, EOF,
admitted/observed byte equality and retirement of all three native wrappers.
preview-admission-tests-01 passes 7/7 (12:58:52.693–12:59:03.673 JST, 10.980 s).
Targeted format 01 passes (15.629 s) with the known workspace warning. Existing
successful bodies, fixtures and production inputs are unchanged and reusable.

Select one narrower assertion-strength diagnostic at only the three reported
admission spans. The installed pinned tool's help confirms array glob patterns
and span selection. Keep Complete/vstest and break-at 90; no baseline or gate
configuration changes. Its result only answers whether the three prior incorrect
entry decisions are now detected, not a whole-Preview/layer mutation claim. The
same Preview tests run for meaningful positive and refusal consumers. New-case
adversarial repetition follows binary restoration; the completed nine units above
are not replayed. Two read-only discovery commands used an invalid Windows glob
and a wrong relative security-policy path; both fail before any mutation/validation
and are corrected by rg --files and the existing canonical config.

```powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter "FullyQualifiedName~PreviewCancellationAdmissionTests|FullyQualifiedName~ReadAsyncWhenPngExactlyFitsInputCapRetainsImageAsync" --report-trx --report-trx-filename preview-admission-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewCancellationAdmissionTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewPngLimitBoundaryTests.cs --verbosity minimal
# From tests/NeNeCommander.Infrastructure.Windows.Tests:
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate "['**/PreviewContentDecoder.cs{19..23}','**/WindowsContentPreviewPort.cs{37..37}','**/WindowsPreviewImageDecoder.cs{22..25}']" --test-case-filter FullyQualifiedName~Preview --break-at 90 --output D:/NeNeCommander/outputs/search-pane-preview-20261208/mutation-preview-admission-01 --skip-version-check
```

The first restricted diagnostic tests zero mutants and cannot calculate a score,
although it exits 0 after 54.092 s. It is invalid evidence, not a successful
mutation unit. The CLI help's example was incorrectly treated as a command-line
array and its spans as line numbers. The [official configuration reference](https://stryker-mutator.io/docs/stryker-net/configuration/)
clarifies repeated --mutate arguments and character indices. Run 02 computes exact
source-character spans from the three existing statements and records both source
text and patterns in mutation-preview-admission-scope-02.json; no product change.

Run 02 completes at 13:03:31.689 JST (55.747 s), exit 0: ten killed and one survived,
90.91% for only those admission spans. Prior survivors 4512, 5206 and 5301 are now
killed. The remaining 5210 changes ConfigureAwait(false) to true; these current
worker/null-context observations do not distinguish that scheduler change. Retain
its survived status and the production ConfigureAwait contract. No whole-Preview
or whole-layer score is inferred, and the earlier 83.29% failure remains unchanged.
The exact corrected command and selected character bounds are in the run receipt.

The three new-case adversarial units each pass 7/7 with no skips; original commands,
start/end/durations and results remain in adversarial-preview-admission-01/02/03.
They execute only the added cases after restored binaries, so the prior successful
76/39/221-case repeated units remain reused. No broader retry or CI dispatch occurs.
A read-only ADR glob attempt also fails on Windows path syntax; rg --files then
locates the exact ADR-0097/0098 owners. This does not change the validation outcome.

## Native refusal and cancellation proof boundary — December 8, 13:14 JST

The remaining CopyPixels/native-stage mutants represent an observable risk: a
qualified native refusal must not publish an image and cancellation checkpoints
must stop further calls while retiring every acquired wrapper once. Existing
normalizer tests prove HRESULT classification; initial-acquisition tests prove
cleanup, but they do not observe each later native call's refused response.

The first test-only decorating attempt cannot compile: SYSLIB1097 requires
GeneratedComClass for managed implementations of the generated COM interfaces.
The rejected four source files are preserved under native-call-witness-rejected;
no compiler suppression, unsafe setting, generated COM server or project change is
adopted. preview-native-call-tests-01 fails before execution (5.944 s).

A second attempt uses the already permitted native-stream substitution boundary.
Its first build fails CS0029 because Assert.IsNotNull returns void (6.331 s); the
corrected test executes actual Initialize, GetFrameCount, GetFrame, GetSize,
GetPixelFormat and CopyPixels. Both a one-byte-short decompressed PNG payload and
an invalid four-zero-byte zlib payload return successful CopyPixels on this host.
The expected-refusal assertion therefore fails in runs 02/03 (9.857/9.279 s).
These are failed fault-injection fixtures, not observed product failures or passes.
Both source variants and original logs/TRX remain. They demonstrate why native
acceptance cannot replace the existing strict managed prevalidation. Do not keep
searching arbitrary corrupt payloads or require all Windows versions to exhibit
this permissive behavior. The unaccepted test leaves the product test project.

Extend the existing WindowsPreviewNativeApi, not the COM interfaces: it already
owns injectable acquisition/retirement, and will also own call-qualified result
observation. Its sole normal composition keeps WindowsPreviewNativeResult.Observe
unchanged. Move all seven image-owner observations through this one boundary and
atomically supply the same classifier at existing test composition sites. No
second decoder, duplicate classification table, public contract, native ABI,
unsafe allowance, dependency or suppression is added. The new controlled proof
uses actual native calls/unique wrappers and injects only the observed result or
cancellation at the declared boundary. A normal control must retain exact pixels.

Select build plus all directly consuming Preview tests once, new native boundary
cases and their three adversarial repetitions, a scoped assertion diagnostic for
the changed native-result path, and targeted format/diff/conformance. Reuse
unchanged Application/Presentation, strict text/PNG parser and earlier UI geometry
proof by their actual contracts; this internal adapter extension cannot change
those semantics. It does invalidate the changed native result-path proof, which
will be replaced explicitly. Feature/CodeQL/native-input/design acceptance remains
blocked independently; this work changes no security policy or integration rule.

The adopted result seam adds one readonly classifier delegate to the existing
native API constructor (four parameters total). Its Native composition and all
15 existing test constructor sites use the unchanged
WindowsPreviewNativeResult.Observe; the seven image-owner calls now reach it
through that API. The controlled probe uses real native calls and real unique
COM wrappers, records each call, then supplies a known HRESULT to the same
classifier or triggers the explicitly owned cancellation/exception. The normal
control asserts all seven calls and exact independently generated RGBA pixels.
No managed COM implementation, new unsafe setting or test-only production branch
is required.

preview-native-call-tests-02 builds successfully, then all 14 cases fail in the
new test's post-release type inquiry: Generated COM wrappers reject interface
queries after FinalRelease with ObjectDisposedException. This is a probe error.
Record stream/decoder identity on acquisition and frame identity before release,
then assert exact references/order afterwards, as the existing ownership probe
does. Production is unchanged by this correction. Run 03 passes 14/14, zero skips
at 13:18:39.116–13:18:48.370 JST (9.253 s). It covers the normal control, six payload
refusals, five established cancellation checkpoints and two original unexpected
callback-cancellation exceptions, with no later calls and exact one-time cleanup.
The API does not promise cancellation inside a synchronous native call or between
every metadata query.

preview-native-consumers-tests-01 selects the actual result-path/default-composition
and constructor/helper consumers: existing real RGB/RGBA/filter/metadata images,
acquisition/response mismatch, publication refusal, changed-file rejection,
exact input cap, original native failures, and the affected refusal compositions.
It passes 99/99, zero skips at 13:19:42.693–13:19:48.107 JST (5.411 s). Pure text
conversion/ranking/render suites whose contracts do not consume the result seam
are reused. New-case successes are not replayed in this consumer filter.
preview-native-result-format-01 passes (17.462 s), retaining the known workspace
warning. Source review finds all seven calls use the same API owner and no
production caller can select a different classifier from the Native composition.

A read-only independent review is requested only for the concrete trust-boundary
question: whether this extension weakens native-result classification/ownership
or overstates the new tests. No reviewer edits or runs tests. While the test binary
is owned by the tool, collect one diagnostic of only WindowsPreviewImageRead and
WindowsPreviewNativeApi using existing Preview tests and the unchanged 90 threshold.
Stop after assessing actual native refusal/cancellation mutations and remaining
uncovered defenses; do not convert this scoped result into full-layer acceptance.

```powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter FullyQualifiedName~WindowsPreviewNativeCallBoundaryTests --report-trx --report-trx-filename preview-native-call-tests-02.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
# Run 03 adds BuildProjectReferences=false, reusing the unchanged successful product build.
# The exact 99-case filter and changed formatting inputs are retained in matching receipts.
# From tests/NeNeCommander.Infrastructure.Windows.Tests:
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate "**/Preview/WindowsPreviewImageRead.cs" --mutate "**/Preview/WindowsPreviewNativeApi.cs" --test-case-filter FullyQualifiedName~Preview --break-at 90 --output D:/NeNeCommander/outputs/search-pane-preview-20261208/mutation-preview-native-result-01 --skip-version-check
```

## Native result review and retirement proof — December 8, 13:30 JST

The independent read-only review of 0198428 plus the native-result delta found no
unresolved product-correctness issue at 13:23:55 JST. All seven call kinds, HRESULT
arguments and decision order remain intact; acquired decoder/frame ownership
precedes observation. Existing exception/cancellation precedence and retirement
remain intact. The reviewer explicitly limits the 14 cases to controlled result
observation after successful real native calls: these are not WIC-produced failed
HRESULT observations. Subsequent edits below add only tests, leaving that reviewed
production delta unchanged.

mutation-preview-native-result-01 completed at 13:21:56.409 JST, after 79.885 s,
exit 2: 65 killed, 15 survived, five no-coverage and 12 compile-error mutants;
76.47% is below 90. The raw failed diagnostic remains a failure. The result-path
refusal predicates and the established post-call cancellation decisions are
killed. Remaining locations are reviewed by responsibility, not excluded:

- The two SuppressThrowing awaits and seven ConfigureAwait changes do not differ
  under this owner's synchronous native callbacks and immediately completed or
  faulted tasks. No asynchronous native operation or incomplete release task is
  admitted. Keep the joins and affinity contract; these survivors remain counted.
- Removing disposal of a completed image before propagating a retirement failure
  does not publish that image. Its lease owns only a private managed byte array,
  with no pool/native handle; after the throw neither lease nor backing storage
  escapes. Retain explicit prompt disposal. Existing failure-identity/aggregation
  tests prove propagation and native cleanup, not observation of this private array.
- Removing checked expressions cannot overflow after immutable shape admission:
  positive dimensions and pixels no greater than Int32.MaxValue / 4 precede exact
  native width/height equality. PixelBytes is only 3 or 4. Keep checked defenses.
- The null-outcome guard follows a closed typed result or a rethrown fault, and the
  null-frame defense depends on a broken successful WIC out-result. A valid admitted
  PNG yields one frame. These defensive branches remain; the current result seam
  does not inject arbitrary frame metadata or null successful out-parameters.
  No fabricated private state, managed COM server or alternate ABI is introduced.
- Aggregate diagnostic wording is not asserted; original exception objects/order
  are. Initial cancellation and actual FinalRelease were meaningful missing
  observations and receive the three tests below.

adversarial-native-result-01 fails 14/14 with MissingMethodException for the added
four-argument native API constructor after the mutation tool's restoration. It is
an execution-DLL inconsistency, not successful adversarial proof. A normal targeted
Rebuild regenerates the owning test project and dependencies (native-result-binary-
restore-01, 12.720 s, zero warnings/errors). The same 14 cases then pass three
consecutive times with no skips in adversarial-native-result-restored-01/02/03.
The previous 99 successful consuming cases are not replayed: source and assertions
are unchanged, and their successful pre-mutation normal build remains identified.

WindowsPreviewNativeRetirementTests adds three concrete observations: exact native
wrapper retirement, foreign-object rejection, and an already-cancelled valid image
request at the image-owner entry. The first probe uses an ordinary interface type
check after release; it fails 1/3 because that check does not revisit the wrapper's
runtime query. Preserve native-retirement-probe-01.cs and the original failed TRX.
The correction uses the public IDynamicInterfaceCastable query directly, proving
it succeeds before Native.Release and throws ObjectDisposedException afterwards.
Microsoft's [ComObject implementation](https://raw.githubusercontent.com/dotnet/runtime/v10.0.0/src/libraries/System.Runtime.InteropServices/src/System/Runtime/InteropServices/Marshalling/ComObject.cs)
identifies that query's released-state guard. Direct idempotent FinalRelease in the
test's finally protects cleanup even if the tested production release is mutated.
There is no reflection, unsafe code or private state inspection. The corrected
single case passes in preview-native-retirement-tests-02 (8.853 s), and all three
cases pass three consecutive times in adversarial-native-retirement-01/02/03.

The initial repetition wrapper fails parameter binding before starting any test;
passing dotnet arguments as the existing recorder's array fixes it. The first
new-file formatting check fails mixed line endings. CRLF normalization alone
corrects preview-native-retirement-format-02 (15.617 s, exit 0, known design-time
workspace-load warning). Earlier production/test formatting remains unchanged.
Read-only discovery also included an unsupported Windows wildcard and a guessed
lease filename; exact rg --glob/--files corrected them without modifying product.

The only selected follow-up assertion diagnostic targets the initial cancellation
statement and ReleaseNative, with the new three cases. Its exact character spans,
source text and command are in mutation-native-retirement-scope-01.json and the
matching run receipt. It does not replace the failed 76.47% file diagnostic or
83.29% Preview diagnostic, create a combined score, or establish whole-layer
mutation acceptance. No full/deep CI or unrelated suite is repeated.

Exact execution commands, start/end, duration and results remain in the named JSON
receipts and logs/TRX under the existing task output. The additional commands are:

```powershell
dotnet build tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -t:Rebuild -nr:false
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -p:BuildProjectReferences=false -- --filter FullyQualifiedName~WindowsPreviewNativeRetirementTests --report-trx --report-trx-filename preview-native-retirement-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
# Corrected failed case only: filter FullyQualifiedName~NativeReleaseRetiresTheGeneratedWrapper.
# Consecutive adversarial units use --no-build --no-restore and each exact class filter.
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsPreviewNativeRetirementTests.cs --verbosity minimal
```

The native-result unit remains on Draft #613. The proposed CodeQL policy in Draft
#632 remains inactive and awaits the already-requested explicit approval after
automatic approval review rejected adoption. Existing security rules, pending
native keyboard/IME and Canvas/design acceptance, failed diagnostics and overall
feature integration blockers remain unchanged. Retain unfinished work/evidence;
no completed-task cleanup is due.

mutation-native-retirement-01 finishes at 13:31:25.939 JST in 55.920 s, exit 0:
four killed, zero survivors/no-coverage among the selected executable mutants,
100% only for the two stated spans. This includes prior initial-cancellation
no-coverage 5365 and FinalRelease-removal survivor 5427; 12 compiler-rejected
mutants remain reported and are not successful executions. The normal target
Rebuild after this diagnostic (native-result-binary-restore-02) succeeds with zero
warnings/errors; successful unchanged test iterations are retained without replay.
The bounded native-result change and its evidence are ready to save on the Draft;
this is not whole-feature integration acceptance.

## Current-tree CodeQL and API readback — December 8, 14:15 JST

The selected remaining unit reanalyzes the current search/preview candidate with
CI's CodeQL 2.27.6 and the unchanged security-and-quality suite. Both runs inspect
the actual clean worktree at 23ff655, all 1,881 owned C# files, using build-mode none
and the sole canonical obj exclusion. No source allowlist, Git archive, query
change, alert suppression or full/deep workflow is introduced. The official tool
bundle/version/download receipt and SHA check remain in codeql-tool-download-01
and codeql-version-01. Database, tool and temporary output stay under this task's
D-drive output. Product source, project files and dependency locks do not change.

Run 01 finishes extraction in 448.926 s and produces 164 rules / eight findings,
but its model lacks 62 types and five namespaces, including the SDK Roslyn
references used by repository tools. The original SARIF records 401 compilation
notifications, three cs/extraction-error notifications and 39 affected-file
extraction diagnostics. Preserve this incomplete-reference result; it is not the
accepted comparison. Its additional RecursionGraph coalesce finding is not treated
as a product defect or corrected by rewriting that unchanged source.

Run 02 exposes the two already-pinned SDK Roslyn assemblies to buildless discovery
under the ignored artifacts/codeql-existing-references directory. Their actual SDK
paths, assembly versions and hashes are in codeql-sdk-references-02.json. This does
not add a project dependency or change the canonical source/query configuration.
Extraction takes 1,014.724 s; query evaluation/export takes 171.559 s. Both exit 0,
with the same 1,881 expected/extracted source files and 164 reporting rules. The
final source/head/path-set check confirms the candidate stayed unchanged throughout.

The additional missing-Roslyn model errors and RecursionGraph finding disappear.
Eight unresolved types still remain. The raw SARIF retains 121 compilation notices
(eng 10, src 74, tests 37), 20 affected-file extraction diagnostics and 317 extraction
messages; it has no cs/extraction-error notification. These include the buildless
view's missing generated native implementations and XAML symbols, and whole-tree
entry-point/type-resolution limitations. Normal compiler/native proof is separate.
Automatic buildless package fallback is a query-model heuristic, not proof that
its chosen metadata matches every pinned product dependency. Do not call the model
fully resolved or infer security acceptance from CLI/query completion.

The seven current findings correspond to prior alerts 162/163/166/168/169/170/171.
Source corrections for 161/165/167 no longer produce findings. Alert 164 is also
absent, but its stopped guard remains: this is an observed analysis difference,
not another behavior fix or evidence that the guard can be removed. Existing
exact-location reentry and ownership proof remains relevant. codeql-review-02.json
retains each current location, compilation diagnosis and bounded interpretation;
codeql-review-01.json and both unmodified SARIF originals remain alongside it.

The first upload request is rejected by automatic approval before execution: the
review considered destination verification and confidential egress authorization
insufficient. Additional read-only checks establish the exact destination as the
existing public hideyukiMORI/NeNeCommander repository, the published head as 23ff655,
and all 1,881 SARIF artifacts as exactly its tracked C# paths, with no foreign
artifact path or inline artifact contents. The same posting action is then accepted
under standing publication authorization; no different route, sanitized finding
set, new destination or broadened permission is used. The preflight and upload
receipts retain this distinction. This resolves only the upload rejection, not the
separate pending security-policy adoption in Draft #632.

GitHub processes the unmodified compressed SARIF successfully. Analysis 2341332225
is bound to refs/heads/docs/536-search-design and full head
23ff655542e822a59ec9b6d85be38ec4714ef880, category /language:csharp, analysis_key
(default), with 164 rules / seven results and empty API error/warning fields.
The all-page branch readback confirms seven open alerts. GitHub marks 161/164/165/167
fixed at 14:14:08 JST without dismissal; preserve the interpretation of unchanged
164 above. The earlier CI analysis used a different analysis_key. Its original
11-result report and failed deep-review outcome are retained; neither is rewritten
as a successful run. API processing success does not erase local model diagnostics.

Exact commands, start/end/durations and raw outputs remain in codeql-create-01/02,
codeql-analyze-01/02, codeql-complete-01/02 and codeql-upload/readback receipts:

```powershell
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-CodeqlCurrent.ps1
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-CodeqlCurrentWithSdk.ps1
gh api --method POST repos/hideyukiMORI/NeNeCommander/code-scanning/sarifs --input D:/NeNeCommander/outputs/search-pane-preview-20261208/codeql-upload-payload-02.json
# Read the returned SARIF processing status, then its analyses_url and every page of
# code-scanning/alerts for refs/heads/docs/536-search-design, both open and all states.
```

No product suite, coverage, mutation, full/deep CI or release is repeated for this
analysis/evidence update. Existing selected successful proof is reused by unchanged
inputs. Seven raw findings and their required constitutional disposition still
block integration under current rules. Draft #632's proposed policy remains
inactive pending the existing explicit approval request. Whole-feature mutation,
isolated physical keyboard/IME, Canvas visual/design acceptance and the original
native text-transition timing observation remain separate unfinished boundaries.
Retain the unfinished worktrees/output; no completed-task cleanup is due.
## Original-Task native transition diagnosis — December 8, 14:23 JST

Read-only review of the unresolved text03 observation identifies two limits in its
diagnostics: ProbeIdle observes only the ordinary-pane work owner, not completed
selection/preview work, and later text04/05 introduced an async reader wrapper while
adding trace output. Their success does not establish the original timeout's cause.
No product defect is inferred from either difference alone.

One bounded diagnostic preserves the original directly returned read Task and adds
observations of that exact Task's status, preview outcome/failure, selected row and
native image attachment. It uses the saved historical product baseline, not current
feature acceptance: all 17 App/resource/inward-DLL bindings match the original final
text record before copying to native-transition-diagnostic-source. Only its two
probe files change. The earlier source/build/result artifacts are left intact. The
workload keeps the original F4 long-text/scroll/render/close and F3 text/scroll/render
prelude, then PNG selection and return to text. Previously successful scroll assertions
are not replayed as a new suite. No formatter, other build or load generator overlaps.

The plan names the decision and stops after one run, retaining the existing 12-second
condition watchdog and 45-second external timeout. Restore succeeds in 1.278 s;
build succeeds in 25.377 s with zero warnings/errors. At 14:22:21.995–14:22:25.979 JST,
the diagnostic passes 12/12 conditions and exits 0 (3.984 s). All four original read
Tasks complete; the observed preview reaches image with a connected native source,
then text with that source removed, and normal cancellation/Stop finishes with no
worker defects. No keyboard/mouse injection or user-owned trial process is involved.

The direct-return path can therefore complete this sequence in the observed run.
The original timeout is not reproduced or explained, and remains unresolved for
whole-feature acceptance. This is not a replacement pass, a causal comparison of
wrappers, a load experiment or a latency guarantee. Do not keep replaying it merely
to accumulate successes. No production correction is justified by this observation.

transition-diagnostic-plan-01.json preserves the decision, input correspondence,
workload and stopping condition. transition-diagnostic-restore/build/run-01 and
transition-diagnostic-result-01.json plus its trace preserve exact commands, times
and facts. The native command is:

```powershell
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-TransitionDiagnostic.ps1 -Label 01
```

The existing recorder runs dotnet restore --locked-mode and dotnet build -c Release
--no-restore for native-transition-diagnostic-source/App/NeNeCommander.App.csproj,
with EvidenceOutput set to native-transition-diagnostic-build; their JSON receipts
retain the full argument arrays. No product source, normative rule or integration
acceptance changes. Retain this diagnostic with the unfinished #536 evidence.
## Selection admission assertion diagnostic — December 8, 14:28 JST

After preserving the unresolved native timing boundary, select the remaining
assertion-strength question for SelectionSession's single admission state owner:
exact query/result/source receipts, qualified submission, cancellation and stop,
including the original palette/context consumers migrated into this owner. Existing
behavior/coverage proofs are retained; no mutation result for this owner is claimed.

One Complete/VSTest diagnostic mutates only Sessions/SelectionSession.cs and uses
its directly consuming selection, palette, source-navigation and admission tests.
The unchanged Application threshold is 95. mutation-selection-admission-plan-01.json
records the sixteen named test classes and exact argument array. Stop after the
selected report and relevant survivor assessment; equivalent/structural mutants
stay counted, and a focused score never becomes whole-layer acceptance. No unrelated
transfer/provider, Domain mutation or full/deep workflow is selected.
The initial diagnostic completes at 14:29:16.934 JST (49.862 s), exit 2: 79 killed,
16 survived and one no-coverage, score 82.29% against 95. The file also retains 25
compiler-rejected and 32 tool-ignored mutants. This is an actual failed scoped run.
Its filter was selected too broadly by class name: SelectionSessionTests and
PaneSelectionSessionTests concern ordinary pane marks, and ranking/preparation
classes do not establish this admission owner's assertions. Conversely, the actual
palette catalog/dispatch tests were omitted. Their original successful behavior
proof exists. Correct this selection error before claiming missing product proof;
retain the full original filter and result rather than relabelling that run.

SelectionAdmissionAuthorityTests adds six focused ADV-014 cases: refusal when
another input scope owns precedence or a picker already exists; cancellation after
pane authority changes without obsolete focus; exact result reference after a
same-query republication; current-query/result/candidate preview authority with a
positive control and initially empty query; and cancelled action completion after
pane change without restoring obsolete focus. All states/results arise through
existing owners/publication APIs; no private state or unknown case is fabricated.
The initial seven-case file passes 7/7 (5.584 s) after a normal Rebuild (7.710 s,
zero warnings/errors). Review removes its redundant stale-submission case because
that branch already has detection evidence; the saved original seven-case source
and original result remain distinct. Six unchanged new cases remain in the commit.

The follow-up selects the original 17 undetected mutants' ten merged character
spans and exactly these six cases plus three existing palette cancel/catalog/
dispatch witnesses. Exact spans, source text, original IDs and arguments are in
mutation-selection-admission-scope-02.json and plan-02. Run 02 completes at
14:37:22.088 JST (33.923 s), exit 0: 22 killed, one survived, zero no-coverage,
95.65% only for this narrowed scope. Source/location/replacement correspondence
confirms all 17 formerly undetected mutants are now killed. No score is combined
with the failed original or represented as a whole-Application result.

Residual 5507 always discards the valid focus after pending cancellation. The
initial run already killed this exact mutant through
SelectionCancellationContractTests.CompleteWithCancelledTokenRetiresPendingActionWithoutDispatchAsync.
That test's source matches the original report, and the production source, pinned
tool/configuration and relevant dependencies are unchanged. Reuse that successful
witness; the smaller follow-up did not select it. Keep the raw survivor and 95.65%
score rather than rerunning another round merely to remove it from the display.
mutation-selection-admission-review-02.json retains the exact match and witness.

The normal targeted Rebuild after mutation succeeds in 6.887 s with zero warnings/
errors. An initial repetition wrapper incorrectly passes its argument array through
pwsh -File as one string; it exits before executing tests (0.403 s), preserved as
adversarial-selection-admission-01. Passing the actual array directly to the existing
recorder corrects the invocation. corrected-01/02/03 then each pass 6/6 with zero
skips, consecutively at 14:40:05.584–14:40:22.802 JST (4.997 / 2.774 / 2.733 s).
The new-file whitespace check passes in 5.240 s, retaining the known design-time
workspace warning. No production source or shared test helper changes.

Exact commands are retained as argument arrays in each named receipt under the
existing task output. They use the existing recorder with dotnet build -t:Rebuild,
dotnet test --no-build --no-restore selecting SelectionAdmissionAuthorityTests,
and dotnet format whitespace --verify-no-changes --include for that single file.
The mutation commands keep stryker-config.json, Complete, VSTest and break-at 95;
plan-01/02 retain their exact filters and mutate arguments.

The latest CodeQL analysis remains explicitly tied to 23ff655. It predates this new
test file and is not relabelled as current whole-tree analysis; preserve its seven
raw alerts/readback and consolidate remaining changes before any needed final
analysis. The prior product/native/coverage witnesses remain relevant because their
inputs are unchanged. Current CodeQL policy, required wider mutation acceptance,
physical-input/Canvas/design and unresolved text03 timing boundaries still block
whole-feature integration. No full/deep CI, release or completed-task cleanup runs.

## Ranking continuation and native dispatcher progress — December 8, 15:08 JST

Continue from c6e27f9. The remaining actual scheduling boundary is selected before
measurement: determine whether the bounded visible-source defaults occupy the UI
context enough to require an owner correction. Use the existing nonactivating
WinUI harness, current App sources and four normal inward assemblies. Synthetic
folders isolate ranking and rendering from filesystem content reads; no input is
injected. Three workloads run once each: 100 names of 24 units, 10,000 of 24 units,
and 10,000 of 240 units. F3/empty, exact numeric tail, 128-unit unsuccessful query,
empty-query reuse and Escape use the real mapper/control/host/render path.

ranking-measurement-plan-01 records that a synchronous stage or observed dispatcher
interval above 100 ms triggers investigation, not a product SLA or test cutoff.
All three processes exit 0 and their 30 result/cancellation conditions pass. The
long-name case takes 381.462 ms to open with results and 651.317 ms for its exact
tail query. Its latter pulse interval reaches 612.995 ms. The original short-name
maximum-count idle interval and cancel interval also contain deferred layout or
phase-log time; they are not attributed to ranking. Every raw sample is retained,
including explicit endpoint tags. An endpoint is not a native timer tick. The
10-ms timer's actual intervals and per-stage quantiles are single-run observations,
not user-latency percentiles or physical-key/visible-paint proof.

A single separate paired diagnostic removes result painting from the measured
interval. After normal picker cancellation and settled layout, the same exact
captured source/query goes through the current public RankAsync once on the native
UI context and once through a harness-only Task.Run, using fresh preparation owners.
Phase logging precedes the interval clock. UI calculation takes 512.650 ms with no
native timer tick during that calculation; the sole interval ends at its endpoint.
The worker calculation takes 169.344 ms with a maximum interval of 16.153 ms,
against a settled-idle maximum of 18.481 ms. Exact result/query/candidate identities
match in both modes; five conditions pass and the process exits 0 in 7.148 s.
Order, JIT, caches, GC and machine contention preclude a general speed ratio.
This supports a scheduling correction, not another matcher or a larger work cap.

The [Task.Yield guidance](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.yield?view=net-10.0)
explains why posting back to a UI context need not allow input/rendering to progress.
The sole SelectionRankingSession now awaits its between-slice completion with
[ForceYielding](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.configureawaitoptions?view=net-10.0),
without ContinueOnCapturedContext. Production uses an already-completed wait;
an internal controlled wait retains deterministic cancellation-boundary proof.
The asynchronous continuation policy is identical in both cases. The exact source
preparation ticket is captured before the first yield. Its slot already serializes
Begin/Read/Retain/Retire with one Lock and checks ticket identity. The per-request
pipeline and admitted completed preparation expose no concurrent mutation route.
SelectionRankingDriver still awaits from the owning UI context, and the existing
lane owns the actual calculation task, current publication and terminal drain.
No production Task.Run, second scheduler/ranker, delay, suppression, dependency,
input key, numeric limit, source contract or resource policy is introduced.
ADR-0097 records this bounded continuation correction.

Original attempts remain distinct:

- ranking-measurement-build-01 fails on a missing probe-only App.Preview import;
  its absent local assembly then causes cascading XAML diagnostics. Probe source
  01 is retained. Build 02 adds that import and explicit endpoint tags, and passes
  with zero warnings/errors. No product change belongs to this harness correction.
- ranking-scheduling-regression-before-01 fails compilation on an unused test
  import. Removing that import yields before-02: the single deterministic case
  fails because the old calculation posts to a deliberately held caller context.
  It cancels and drains the old work before asserting, leaving no pending task.
- ranking-continuation-consumers-01 stops before tests at NETSDK1064. Its generated
  assets still name CodeQL's working package cache. A targeted locked restore
  restores the ordinary cache without changing locks/dependencies; consumers-02
  then executes successfully. The normal App has the same stale-assets condition
  and receives its targeted locked restore before the successful normal build.

Selected corrected results:

| Unit | Result |
| --- | --- |
| Ranking continuation/cancellation/source preparation | 15/15, no skips; 7.772 s. The new two cases prove no post to a held UI context and that even a completed wait moves later slices off that context. Existing between-slice/final-yield cancellation cases use explicit held/released tasks, preserving their assertions. |
| Thirteen direct host-consumer classes | 85/85, no skips; 9.821 s. Includes source reentry, query/result identity, ordinary dispatch, publication, preview replacement and terminal drain. |
| Normal App build | Zero warnings/errors; 25.229 s, with current inward inputs. |
| Corrected native long-name process | 10/10 conditions, no worker defects, normal Stop and process exit 0; 5.843 s. |
| Affected adversarial units | Application 10/10 and Presentation 17/17, each three consecutive runs, six of six units complete. Durations are 2.839/3.633/2.890 s and 2.866/2.968/3.297 s. This refreshes only the existing selected security-integration evidence invalidated by this continuation change. |
| Three-file whitespace check | Exit 0, 13.724 s; the existing workspace-load warning remains recorded. |

The corrected native process keeps the original long-name probe bytes and refreshes
only the actual four inward DLLs from the successful normal App output. Its source
and bounded binary correspondence are in ranking-continuation-input-binding-01;
the modified product source is retained alongside it before commit. Original
sources, builds and results remain untouched. This is the one planned corrected
process; smaller successful baselines and the separate causal comparison are not
replayed. Observations for the same long-name workload are:

| Normal native stage | Original completion / longest pulse interval | Corrected completion / longest pulse interval |
| --- | --- | --- |
| F3 with empty query | 381.462 / 381.512 ms | 428.358 / 41.973 ms |
| Exact numeric-tail query | 651.317 / 612.995 ms | 1,132.920 / 22.834 ms |
| 128-unit unsuccessful query | 224.396 / 180.227 ms | 193.743 / 19.499 ms |
| Empty-query preparation reuse | 59.017 / 43.931 ms | 104.153 / 27.689 ms |

Native timer progress is retained during computation, but some total result times
increase, including the exact-tail query. Do not call this an overall speedup or
claim a bounded response time from one observation. All original/corrected results
are complete with the expected exact rows; no work is skipped or partial order
accepted. Stop the performance experiment at this supported scheduling decision;
further speed tuning requires a separate concrete purpose.

Exact argument arrays, start/end times and raw outputs remain in the named JSON
receipts/logs/TRX under the existing task output. The preparation scripts, three
plans and native input-binding records identify each candidate. Commands include:

```powershell
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-RankingMeasurement.ps1
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-RankingScheduling.ps1
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-RankingCorrected.ps1
# Each separate native source uses its recorded EvidenceOutput path and locked restore.
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
# Exact three-class/13-class and adversarial filters are in the corresponding receipts.
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter '<recorded filter>' --report-trx --report-trx-filename '<recorded name>' --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter '<recorded filter>' --report-trx --report-trx-filename '<recorded name>' --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
# Adversarial repetitions additionally use --no-build and the recorded category filter.
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Search/SelectionRankingSession.cs tests/NeNeCommander.Application.Tests/SelectionRankingSessionTests.cs tests/NeNeCommander.Application.Tests/SelectionRankingSchedulingTests.cs --verbosity minimal
```

Direct responsibility/ownership review finds one changed continuation boundary;
no shared helper, result algorithm or alternate owner changes. The selected tests
exercise the new scheduling behavior and actual consumers. Earlier matcher,
source-bound, admission, preview parser/native-resource and unrelated successful
proof remains applicable by unchanged inputs. Earlier ranking-specific analysis is
not relabelled as proof of this new continuation. No mutation score, new coverage
percentage, full/deep CI or release is claimed here. CodeQL 23ff655 predates this
source change and the added tests; its seven raw alerts remain preserved. The
pending policy decision, wider mutation acceptance, isolated physical input/IME,
Canvas visual/design acceptance and original text03 timing cause still block
whole-feature integration. Retain the unfinished worktree/evidence; no completed
task cleanup is due.

## Ranking responsibility mutation unit — December 8, 15:26 JST

After saving 20ccf03, inspect the remaining selected mutation acceptance. The
initial whole-Application scope was too broad under the current workflow's
within-layer selection rule. The accepted beta.6 record also illustrates distinct
responsibility scores without inventing a whole-layer score; it is supporting
historical context, not new authorization or a threshold waiver.

mutation-application-acceptance-01 starts at 15:16:04.434 JST and reaches its initial
1,813-test run. It is interrupted through its own execution session before any
mutation score/report. The session exits 1; its original running receipt and log
remain untouched. A separate cancellation receipt records the scope correction
and confirms no matching task-owned mutation/test process remains. The ordinary
Application test-project Rebuild then passes with zero warnings/errors in 23.175 s.
The initial count is discovery, not a claim that 1,813 tests passed. No result is
combined with the corrected unit or silently relabelled.

The corrected unit mutates all files of Application/Search and uses the five test
classes that directly import that responsibility: SelectionRankingPipelineTests,
SelectionRankingSpanTests, SelectionSourcePreparationTests,
SelectionRankingSessionTests and SelectionRankingSchedulingTests. Its 47 cases
cover rank/order, source/query/work bounds, preparation ownership, cancellation and
the corrected continuation. The same Complete/VSTest configuration, 95 threshold,
operators and compiler-generated exclusions remain; no method spans, baseline or
new exclusions are introduced. This is a complete selected responsibility unit,
not the whole Application layer or completed feature/security acceptance. Source/
action admission and preview contracts retain their separate acceptance evidence.

mutation-ranking-unit-plan-01 preserves the decision, exact argument array and
stopping condition. Run 01 starts at 15:20:06.460 JST on unchanged 20ccf03 product/tests.
It selects 462 executable mutants and records 28 no-coverage cases. In-progress
counts are not emitted by this reporter; live execution and current child processes
are verified without inferring completion percentage or ETA. The original in-progress observation is retained separately from the final result
below; the unit was not restarted when output observation yielded.
## Ranking assertion correction and retained failure — December 8, 15:49 JST

The complete selected ranking unit ends at 15:30:19.261 JST, 612.802 s, exit 2:
323 killed, 46 timeout, 93 survived and 28 no-coverage; score 75.31% against 95.
Its 20 compile-error and 112 ignored mutants remain in the raw report. The normal
Application test-project Rebuild then succeeds in 17.791 s, zero warnings/errors.
No mutation run or score is represented as whole-Application acceptance.

Two new test files add 27 cases at the existing ranking/preparation owners:
SelectionRankingOracleTests checks all 255 binary labels through length seven
against all 31 queries through length four, 7,905 pairs. The independent oracle
uses ordinary substring search, exhaustive windows and a simple greedy subsequence
check; it does not use the production failure table, dynamic cursor or comparator.
It checks exact candidate identity, tier, gap, start, length, stable total order
and completed-source count. The exhaustive binary domain is finite proof, not
universal Unicode proof. SelectionRankingBoundaryTests separately covers literal
unpaired UTF-16, exact source/query/total limits, two-row order, stale preparation
reads, cumulative producer admission, invalid policies and bounded slice charging.

Original attempts are retained rather than retried into a false clean history:

- oracle-boundaries-01 stops before tests on two IDE0305 collection forms. The
  corrected source preserves the same cases. Run 02 passes 17/22, with five
  malformed-text fixture failures: unpaired surrogates in attribute strings are
  encoded as replacements before the test sees them. Constructing those strings
  inside the body and asserting their actual code units fixes the fixture;
  boundaries-03 passes 17/17 in 9.331 s. The five successful oracle cases from run
  02 remain independent. Original source snapshots and TRX/logs are retained.
- additional-boundaries-01 passes 3/3 in 9.882 s. A later review separates the
  oracle's contiguous-tier calculation to keep the changed methods within CS-013;
  the cases and expected values are unchanged. No production mechanism changes.
- the mutation scope preflight initially expects relative report paths and finds
  zero spans. Its plan is retained; no mutation command executes from it. The
  corrected selector requires all requested IDs and exact source equality.
- format-01 reports LF endings. Normalizing only the two new files to CRLF yields
  format-02 exit 0 in 13.386 s, with the known workspace-load warning retained.

Follow-up assertion diagnostic 02 selects 39 original undetected mutants in 33
character spans and only the initial 25 new cases. It ends at 15:41:28.087 JST in
67.074 s, exit 2: 63 killed, one timeout, 13 survived; 83.12% for those 77 mutants.
Of the 39 original targets, 28 now fail an assertion, one times out and ten survive.
Three additional survivors (4365/4446/4740) were already killed by unchanged
source-preparation/bound-refusal cases in the original unit. Exact source, location,
replacement and witness correspondence are retained in mutation-ranking-review-03;
do not replay those successful witnesses merely to improve the narrowed display.

Review identifies a real remaining resource distinction: three shortcut mutations
can retain the unconstrained rank while exceeding the actual whole-query work cap.
Two final adversarial cases require contiguous success and impossible-subsequence
refusal to finish within an 800-tick bound for one 136-unit label/eight-unit query.
This is a coarse linear-work witness, not an exact private phase/tick sequence or
wall-clock SLA. The normal cases plus the five reorganized oracle cases pass 7/7
in 5.621 s. Diagnostic 03 selects only four relevant cursor spans and these two
cases. It ends at 15:45:20.426 JST in 40.431 s, exit 2: four killed, one survived,
80.00% for five selected mutants. Original targets 4155/4160/4191 are now killed.

Seven of the original 39 targets remain explained but still counted:

- 4157 performs the first greedy comparison in the transition tick, reaching the
  same next state with one fewer constant transition tick and at most one scalar
  comparison; it preserves rank and resource upper bounds.
- 4237/4239 alter only the tie clause: forward retained starts cannot move backward,
  and assigning an identical span/start again cannot change the rank. The primary
  smaller-span condition is unchanged. 4248 chooses Subsequence where the unchanged
  contiguous pass has already ruled out a gap-free match.
- 4319 replaces ordinal tie comparison with equality. The sole consumer is the
  stable left-on-equality merge over source ordinal order, preserving the same rows.
- 4590/4708 remove the explicit one-unit fallback where the nonempty malformed
  decoder input already consumes one unit. The [framework contract](https://learn.microsoft.com/en-us/dotnet/api/system.text.rune.decodefromutf16?view=net-10.0)
  and its [linked source](https://github.com/dotnet/dotnet/blob/b0f34d51fccc69fd334253924abd8d6853fad7aa/src/runtime/src/libraries/System.Private.CoreLib/src/System/Text/Rune.cs)
  support this consumption invariant; actual malformed-code-unit tests remain.

No defensive code, mutator, exclusion, threshold or score denominator is changed.
The other original undetected locations remain in the failed complete unit; this
bounded diagnostic does not silently accept them. In particular, the explanations
above do not turn 75.31%, 83.12% or 80.00% into an accepted score. Do not combine
these different scopes into a synthetic new percentage. Stop this assertion unit
with its new behavior proof and retained mutation-acceptance blocker.

After mutation, the final ordinary Rebuild passes in 7.617 s, zero warnings/errors.
The six added ADV-025 cases pass three consecutive runs, 6/6 with no skips each,
15:46:22.993–15:46:35.438 JST (5.687 / 3.151 / 3.552 s), three of three selected
units complete. All 27 added cases have successful selected normal evidence; the
format-only ending change does not invalidate it. Existing product, native and
other selected successful proof is reused because source, dependencies, shared
helpers and tool configuration are unchanged from 20ccf03 for this correction.

Exact commands, arguments and timestamps are in the named receipts under the same
task output. Normal commands use the existing recorder with dotnet test selecting
the two named classes or exact changed methods, dotnet build -t:Rebuild, and dotnet
format whitespace --verify-no-changes --include for the two files. Mutation plans
01/02/03 retain Complete/VSTest, --break-at 95 and their exact distinct scopes.
The review script initially rejects omitted-source placeholders in narrowed reports;
its corrected comparison validates only selected source bodies and actual mutant
locations. It does not treat a placeholder as source evidence.

Draft #613 remains blocked. Required mutation acceptance, current CodeQL and its
unapproved policy proposal, isolated physical input/IME, Canvas/design and the
original text03 timing cause remain distinct unfinished boundaries. No full/deep
CI, integration, release or completed-task cleanup is performed by this unit.

## Ranking contract refusal and ownership proof — December 8, 16:44 JST

The continuation from f797afd adds only SelectionRankingContractTests and this
record. Nine cases prove invalid slice refusal before work, index refusal outside
matched rows (including unused allocated capacity), unfinished/reset cursor access,
completion before immutable preparation construction, and exact retained preparation
ownership. Foreign or replacement preparation is rejected without poisoning valid
retention; retaining the same object remains idempotent. These cases use valid
constructed objects and ordinary lifecycle transitions, without reflection, private-
state fabrication, diagnostic-message assertions or new null suppressions.

The selected original gaps are guards 4124/4274/4281/4295/4324/4325/4349. The original
source bodies, positions and replacements match the current unchanged Search code.
The two slot cases also carry ADV-025. This unit tests an existing boundary; it adds
no production behavior, public contract, dependency, shared fixture or tool setting.

| Selected unit | Original result |
| --- | --- |
| New contract class 01 | 9/9, zero skips; 16:40:37.834–16:40:58.337 JST, 20.504 s, exit 0. |
| Selected-span mutation diagnostic 04 | 16:41:27.283–16:42:19.659 JST, 52.376 s, dotnet exit 2. Nine killed and four survived; 69.23% against 95. All seven originally undetected target guards are now killed. |
| Ordinary test-project Rebuild | 8.609 s; zero warnings/errors. |
| New ownership adversarial cases | 2/2, zero skips, in each of three consecutive runs; 16:43:23.999–16:43:36.176 JST, 5.654/3.160/3.332 s. Three of three selected units complete. |
| One-file whitespace check | Exit 0, 18.609 s. The existing design-time workspace-load warning remains explicit. |

The four diagnostic survivors only empty internal defensive exception messages
(4126/4275/4282/4297). Assertions cover refusal type, ownership/state preservation
and recovery; those messages are not a published UI/protocol contract. They remain
survivors in the raw report and are not excluded, reclassified or used to waive a
threshold. Diagnostic 04 is a failed scoped result, not a successful whole-ranking
score. The earlier 75.31% responsibility failure remains unchanged; do not aggregate
partial diagnostics or repeat successful unrelated witnesses to manufacture a pass.

ranking-contract-plan-01, ranking-contract-tests-01, mutation-ranking-contract-plan/
scope/review-04 and mutation-ranking-contract-04 retain exact source correspondence,
arguments, original logs/TRX/report, timestamps and exits in the existing D output.
The mutation invocation's outer PowerShell session reports exit 1 while its recorded
dotnet child reports exit 2; both are failure, and the child score is preserved.
The remaining commands/receipts are ranking-contract-normal-rebuild-01,
ranking-contract-adversarial-01/02/03 and ranking-contract-format-01. The test command is:

```powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionRankingContractTests' --report-trx --report-trx-filename ranking-contract-tests-01.trx --results-directory D:/NeNeCommander/outputs/search-pane-preview-20261208/test-results
```

Direct review finds no changed production or shared-test responsibility. Successful
prior rank/oracle/continuation/native proof is reused by the unchanged inputs. No
full/deep CI, new coverage percentage, whole-project mutation, integration or release
runs for this test-only correction. Draft #613 remains blocked by its existing final
CodeQL/policy, selected mutation, physical input/IME, Canvas/design and text03 timing
acceptance. Preserve the unfinished worktree/output; no cleanup is due. This does
not resolve #561's separate controlled-Windows/Explorer requirement.

## Consolidated current-source CodeQL — December 8, 17:16 JST

Run 03 refreshes the analysis after the ranking continuation correction and its
consolidated boundary tests. The saved plan names the seven changed C# files since
23ff655 and freezes clean head 6c4511690cb64552341b502cb99fbc41217c52c6. It uses the
same CLI, canonical whole-tree build-mode none/security-and-quality suite, obj-only
source exclusion and existing pinned SDK reference discovery as run 02. No query,
dependency, source allowlist, suppression or security-policy rule changes.

Extraction runs 16:55:47.548–17:05:08.113 JST (560.566 s), then analysis/export runs
17:05:08.137–17:09:10.128 (241.992 s); both exit 0. All 1,886 tracked C# paths match
the expected/extracted artifacts, with no path difference or inline artifact content.
The clean head and C# path set are unchanged at completion. The original six internal
package-restore errors remain in the extraction log; the buildless fallback completes
with eight unresolved types, 121 compilation notices, 20 affected-file diagnostics
and 317 extraction messages. No cs/extraction-error notification is present. This
is completed tooling execution, not a fully resolved semantic model or security pass.

The raw report contains 164 reporting rules and eight findings. Seven correspond to
retained alerts 162/163/166/168/169/170/171. The new cs/empty-block finding identifies
SelectionRankingBoundaryTests line 167: NextUnit intentionally drains the first label
before the next StartLabel must refuse cumulative source-text overflow. Add one
purpose comment inside that loop; executable statements and assertions are unchanged.
The bundled EmptyBlock.ql explicitly distinguishes a block with a child CommentBlock.
This is a source explanation, with no suppression or query change. It is reviewed
against the exact query and test, but no post-comment extraction/readback has run;
keep alert 172 open and its correction pending scanner confirmation. Do not relabel
the original eight-result report as seven results or a post-correction success.

Before upload, read-only checks reconfirm the existing public repository and exact
published head. All artifact paths match that public revision and contain no inline
source. The unmodified compressed SARIF is accepted without an approval rejection.
GitHub reports processing complete and analysis 2342316532, bound to that full head,
refs/heads/docs/536-search-design, category /language:csharp and analysis_key (default),
with 164 rules/eight results and empty API error/warning fields. All pages of open
alerts show exactly 162/163/166/168/169/170/171/172 at that commit. No dismissal or
finding deletion occurs; API success does not erase the local model diagnostics.

Exact commands and original timestamps are retained in codeql-consolidated-plan-03,
codeql-create/analyze/complete/review-03 and codeql-upload/api-readback-03 receipts:

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/outputs/search-pane-preview-20261208/Invoke-CodeqlConsolidated.ps1
gh api --method POST repos/hideyukiMORI/NeNeCommander/code-scanning/sarifs --input D:/NeNeCommander/outputs/search-pane-preview-20261208/codeql-upload-payload-03.json
~~~

The API readback uses the returned SARIF status/analyses URL and the paginated open
alerts endpoint. One read-only inspection attempt cannot find python in the sandbox;
PowerShell reads the same JSON successfully. One guessed upload-helper path does not
exist; no command is executed from it. These are inspection failures, not product or
analysis failures. The direct source/query review and git diff --check cover this
comment/document-only correction; the normal commit hook is retained. No build,
product test, coverage, mutation or full/deep workflow is selected for that correction.
Successful unchanged behavioral proof is reused. Existing mutation, native input/IME,
Canvas/design, text03 timing and pending inactive policy #632 blockers remain. This
unit neither integrates the feature nor accepts the seven existing findings. Retain
the unfinished worktree and raw output; no completed-task cleanup is due.

## Adopted CodeQL policy and individual dispositions — December 8, 18:58 JST

hide explicitly approved the concrete #632 adoption. That reviewed documentation
unit is integrated as main a249677; #631 is closed, local main is synchronized and
its completed worktree/output were cleaned after evidence retention. Permanent
receipts are D:/NeNeCommander/evidence/issue-631/2026-12-08. The prior automatic
approval rejection is resolved by this specific authorization, not bypassed.

This Draft incorporates that main through a normal merge. The three documentation
conflicts are resolved using the adopted ADR-0102 as canonical, retaining the
connected-trial state and ADR-0097 scope. SEC-008/013 and the release/workflow/index
migration remain identical in meaning to accepted main. No product, test, dependency,
query or scanner configuration changes in this continuation.

Review uses analysis 2342316532 at 6c4511690cb64552341b502cb99fbc41217c52c6, its
unmodified run-03 SARIF and the complete API readback above. The seven retained
finding sources are unchanged in current HEAD dce63f1. The only C# difference since
that analyzed revision is the already-recorded purpose comment for alert 172.
The following are individual nondefect dispositions under ADR-0102, not an analysis
rerun, alert dismissal, permanent exception or whole-feature acceptance.

| Alert / query / source location | Exact behavior and reviewer conclusion |
| --- | --- |
| 162 and 163, cs/constant-condition, AsyncWorkOwner.cs lines 96 and 137 | CompleteRun invokes disposal/defect callbacks while the owner's lock permits same-thread reentry. The ordinary and Escape rows of StartWhenPriorDisposalStopsOwnerRejectsReplacement reach those second checks and call Stop during retirement. They assert refusal, zero replacement calls, one/two exact disposals and drained ownership. Both rows are Passed in codeql-presentation-tests-01.trx. A prior false stopped value is therefore not invariant across the callback. Retain both guards; reviewed nondefects. |
| 166, cs/missed-using-statement, PreviewNativePixels.cs line 46 | The provisional lease remains locally owned through ContentPreviewContent.Image and PreviewDecodeOutcome.Completed. Only after both constructions succeed is the local set to null, transferring the live lease to the returned result. Failure leaves it non-null for finally disposal. Image only aliases the lease and checks liveness; lease disposal clears the private byte storage. Native pixel/retirement proof establishes a live, exact returned image. An unconditional using would prematurely retire it; the prior catch/rethrow experiment failed CA2000 and was reverted. Construction-failure cleanup is established by this direct control/ownership argument, not by claiming a native wrapper test reached it. Reviewed nondefect. |
| 168, cs/linq/missed-select, PreviewPngCompressionTests.cs line 27 | This test iterates 17 positive suffix sizes plus 11 fixed boundary sizes, at most 16,385 bytes each, allocates/fills one suffix and immediately asserts malformed compressed-input refusal. It has no external size input or retained sequence of suffix arrays. A Select projection is an optional expression of the same bounded fixture construction; the explicit allocation/fill/assert sequence keeps the corruption case visible and ordered. No safety, resource-bound or readability defect requires that projection. Reviewed nondefect. |
| 169, cs/linq/missed-where, CommandEntryView.cs line 73 | RenderSourceMenu constructs the four fixed source entries once, then uses one Tag type-pattern read to both validate and capture SelectionPickerOpening before setting its localized text/automation identifier. A foreign Tag is skipped. The loop retains bounded native updates and the captured typed value; a separate Where predicate adds no admission or localization guarantee. The explicit pattern expresses the consumer contract directly. Reviewed nondefect. |
| 170, cs/linq/missed-where, SelectionWorkFaults.cs line 20 | Add flattens aggregate exceptions and compares each original by reference against the accumulating list before appending it. This preserves distinct exception instances and suppresses repeated references progressively in original iteration order. Consumers use the accumulated originals after retirement; existing lane/ordinary-failure cases assert all original failures survive. A deferred Where could express the same check, but adds no correctness/resource guarantee and hides the relationship between the evolving predicate state and append. The present loop is the intended clear form. Reviewed nondefect. |
| 171, cs/string-concatenation-in-loop, WindowsTransferPathObservationLongTests.cs line 70 | The private fixture is called only with fixed target lengths 256, 469 and 1,996. Each iteration increases its relative path by 151 characters, so the remaining length strictly decreases; even the largest case needs fewer than 14 appends and retains less than 1,996 characters. It then creates the owned directory and asserts exact canonical length. No untrusted or production-length loop exists here. StringBuilder is an optional optimization at this small bounded setup boundary and would still require materialization for Resolve. No measurement campaign or destructive-suite rerun is justified by this style finding. Reviewed nondefect. |

The original ordinary/Escape and native result-ownership evidence is reused after
git diff 7f62743 HEAD confirms no changes in the named owners, lease/content/outcome
types, cleanup/image tests, their owner helper, Directory.Build.props,
Directory.Packages.props or global.json. The raw TRX explicitly retains both passed
reentry rows. The failed CA2000 alternative remains a failure. The earlier independent
ownership review resolved the concrete guard-location and lease-transfer questions;
these unchanged facts do not need another routine review round. The four style
findings also match their exact bundled query descriptions; note severity alone
does not establish any of the conclusions above.

Current recorded counts are raw open 8, reviewed nondefects 7, pending fix/reanalysis
1 (172), and unresolved reported findings 1. These categories are not eight closed
alerts. The separate buildless model has 121 compilation notices, 20 affected-file
diagnostics and 317 extraction messages, with no cs/extraction-error notification;
none of the eight reported finding files has a compilation diagnostic. This supports
review of those concrete locations but does not prove all other model boundaries
fully resolved. Keep that analysis-scope limitation separate from finding disposition.

Select one current-tree CodeQL refresh after the comment correction because the
EmptyBlock query explicitly observes a comment child. Use the same existing CLI,
whole checked-out source, canonical build-mode none/obj-only exclusion and complete
security-and-quality suite, with the existing pinned-SDK references. Freeze the
committed tree until extraction and analysis finish. Stop after original output,
source/ref binding and API readback are recorded; preserve any diagnostics/failure
without manufacturing a successful security result. No product tests, coverage,
mutation or full/deep workflow are repeated for this comment/document correction.
Existing mutation, isolated physical input/IME, Canvas/design and text03 timing
boundaries remain unfinished; Draft #613 stays blocked and no release is attempted.

## December 12 result review and requested stop

hide requested a bounded stop with a daily report and handoff. The current source and
published Draft head remain b0da38c. The saved run04 completed December 8 at 19:08:18 JST;
create/analyze exited 0 in 253.454/156.775 seconds. Review-CodeqlApprovedPolicy.ps1 now
passes: 1,886 source paths match, no inline artifact contents, 164 rules and seven findings.
Only cs/empty-block 172 disappeared; no new finding. All seven retained findings match
the already-reviewed sources. The 121 compilation/20 affected-file/317 extraction-message
model limitations remain, including the extractor's 317-error summary. No fully resolved
semantic/security acceptance is claimed. Raw SARIF upload/API readback remains unperformed.

The original review attempt was not executed because automatic approval review hit its
usage limit. The same command succeeded on December 12 through the normal approval path.
No analysis, product test, build, coverage, mutation or CI was repeated. The repository's
required SDK 10.0.404 is currently absent (only 10.0.405 installed), so the normal Commit
hook cannot start. Stop documents remain local/uncommitted without bypass or SDK changes.

See the [daily report](../reports/2026-12-12-milestone-daily-report.md) and
[handoff](../handoffs/2026-12-12-milestone-handoff.md) for the explicit paused checkpoint.
No task process remains running; unfinished work/output is retained and #631 cleanup
is complete. Wait for hide's explicit resumption before starting another unit.

### December 12 checkpoint synchronization

Main 28bd793 brings the SDK fix (#635) and agent guidance (#637) into the Draft.
The SDK blocker above describes the earlier stop. The saved run04 belongs to
b0da38c under the previous SDK. It has not been uploaded or reclassified as a
scan of the new toolchain. Draft acceptance remains blocked.
hide explicitly resumed #536 on December 12 after the stop recorded above.

### Run04 readback after resumption, December 12

Before advancing Draft #613, verified the public repository, branch head b0da38c,
reviewed SARIF SHA-256 and zero inline artifact contents. The initial preflight
used the wrong start field and stopped before sending. With the recorded Start,
gh api POST code-scanning/sarifs submitted the original gzip/base64 SARIF once.
Upload abfab95c-f5e6-11f1-95ad-abc68e34e655 completed. Paginated gh api GET of
code-scanning/analyses and code-scanning/alerts for refs/heads/docs/536-search-design
returned analysis 2381136242, 164 rules, seven results, no API error or warning.
All seven open alerts match run04 by revision, ref, category, rule, file and line.
162/163/166/168/169/170/171 retain the dispositions above. Five alerts were fixed,
including 172. No dismissal or exclusion. Raw responses are in analyses-04.json,
alerts-04.json and codeql-upload-status-04.json in the existing output directory.
This supersedes the pending upload and pending 172 entries for b0da38c only.
The extraction limitations and ranking mutation failure remain. This synchronization
changes no C# or query inputs but updates the SDK. It does not prove analysis of
the new SDK or authorize integration. No product tests or new scan were run.

## December 12 ranking work and ordering review

Draft only. Starting at 3011c50, exercise cold/warm accounting across slice sizes
1, 13 and 2048, total-cap refusal without publication, exact versus prefix order
with two matches, ordinal ties and missing capture/scheduling inputs. The pipeline
uses its prepared plan's text and one end check (index starts at one, so empty
and one-scalar queries finish in the same tick as before). Missing phase inputs
still throw, with phase context. Removed redundant terminal returns.

Evidence in D:/NeNeCommander/outputs/issue-536-ranking-20261212. Initial IDE0004
(test01.log) corrected by removing a redundant cast. Work tests passed 9/9
(test02.log). After the pipeline changes all 92 selected cases passed with
zero skips (ranking01.log, ranking.trx). From the repository root with $d set to
the evidence directory:

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionRanking|FullyQualifiedName~SelectionSourcePreparationTests' --report-trx --report-trx-filename ranking.trx --results-directory "$d"
dotnet build tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -t:Rebuild -nr:false
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Search/SelectionRankingPipeline.cs tests/NeNeCommander.Application.Tests/SelectionRankingWorkTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
~~~

Between test and ordinary rebuild, from tests/NeNeCommander.Application.Tests:

~~~powershell
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Search/*.cs' --test-case-filter 'FullyQualifiedName~SelectionRanking|FullyQualifiedName~SelectionSourcePreparationTests' --break-at 95 --output "$d/ranking05" --skip-version-check
~~~

Run05, 14:00–14:10 JST (613.007 s tool elapsed, exact times and args in
ranking05.json, raw ranking05.log and ranking05/reports/mutation-report.json):
Complete/VSTest, 373 killed, 47 timeout, 37 survived and 9 uncovered, 90.13%,
exit 2 against 95. This is the whole selected Search responsibility, not the
Application layer. The earlier 75.31% used fewer tests and different inputs.
No aggregation or exclusion. The warm charge subtraction and reversed ordinal
tie behavior no longer survive. Refusal fallthrough (4426/4431/4441/4447),
extra sorting work (4524/4532) and session retention (4578/4585) need further
review. Internal diagnostic text and unreachable fallback mutations remain
counted. No claim that tests alone explain the score change.

Ordinary rebuild succeeded. Formatting passed with the workspace-load warning.
CS-013 Inspect exited 1 with 13 findings outside Search and the changed tests,
16,990 unresolved invocations. No waiver. See rebuild.log, format.log, inspect.log
and findings.json. CodeQL run04 predates this source change. Reassess after
consolidating corrections. Native, design and timeout limits remain open.

## December 12 ranking admission, matching and retention (run06)

Draft #613, starting at 187764c. Refusals must stop before the next phase and
charge only admitted text. Prove the final sort budget for zero, one and two
matches, preserve the first shortest subsequence, distinguish preparation
failures, and observe reuse and retirement through the session's real slot.
The internal constructor accepts that slot for controlled tests. Public owners
still allocate a private slot. One scalar step now serves both query and label
offsets, keeping unmatched surrogates literal. Dynamic matching is reachable
only after contiguous failure and subsequence success. Equal spans discovered
later necessarily start later. Publication reads the result set only by Publish.
No provider, traversal, UI or policy change.

Use the preceding run05 commands with the same $d, replacing ranking.trx with
ranking06.trx and ranking05 with ranking06. For format use --include followed
by the ten paths from git diff --name-only -- '*.cs'. Test 97/97 passed, zero
skips (ranking06-test.log). Complete Search mutation 15:17:38–15:28:10 JST,
631.305 s tool time, exit 0, **97.07%** against 95, 384 killed, 46 timeout,
nine survived, four uncovered (ranking06.json, ranking06.log and
ranking06/reports/mutation-report.json). This is not an Application-wide score.
Run05 remains failed. No merged scores or filter changes.

- 4122/4123, 4319–4321 and 4614/4666 change placeholders overwritten before use
  by cursor reset, result/scratch allocation and label/query initialization.
- 4314/4403/4446/4583 change diagnostic text on defensive paths. Published
  indices are filled, phase inputs follow admission, and cancellation returns
  before outcome mapping. No invalid private state was manufactured.
- 4534 changes equality in merging. Separate captured rows have unique ordinals,
  the last tie breaker, and the merged runs are disjoint.
- 4553 removed the new internal slot null guard. After measurement added a
  constructor refusal assertion to the existing work-input test. No source
  changed after measurement. No new mutation score is inferred for that test.

Normal rebuild as above passed with zero warnings/errors (rebuild06.log).
The additional assertion passed 1/1 (guard06.log) using:

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-build -- --filter 'FullyQualifiedName~SelectionRankingWorkTests.CreateWhenRequiredWorkInputsAreAbsentRejectsConstruction'
~~~

Whitespace checks passed including the final work test separately, with the
workspace-load warning (format06.log, format06-guard.log). Same CS-013 Inspect
command exited 1, 13 findings outside changed files, 17,023 unresolved invocations
(inspect06.log, findings06.json). No waiver. Current CodeQL, physical keys/IME,
Canvas/design and the untraced text03 image transition remain open.

## December 12 CodeQL refresh and descendant scope

Run05 on 1da8f1f, current SDK, clean before/after, under the existing
D:/NeNeCommander/outputs/search-pane-preview-20261208 directory. Exact executable,
arguments and times in codeql-create-05.json and codeql-analyze-05.json. Same
CLI 2.27.6, build-mode none, repository configuration, C# security-and-quality
suite and /language:csharp category. Create 15:31:26–15:36:06 JST and analyze
15:36:06–15:38:34 both exited 0. All 1,887 C# paths matched the SARIF artifacts,
zero inline contents. SHA-256 of codeql-results-05.sarif:
05845F020D956CD6868F16BA42E9AD32295ADF4880FB8DD1BAD58F3F37E4FC43.

gh api POST code-scanning/sarifs upload bcc363be-f5f6-11f1-9713-150803cf1a0f
completed. Paginated gh api GET of analyses and alerts for the Draft ref
(analyses-05.json, alerts-05.json) confirms analysis 2381475762, 164 rules,
seven open findings, zero API errors/warnings. Exact rule/path/line/message
comparison to run04 has zero differences. The seven previously reviewed
nondefects 162/163/166/168/169/170/171 have unchanged underlying code and
retain the behavior and ownership reasons recorded above. No dismissal.
121 compilation notices, 20 affected-file diagnostics and 317 extraction messages
remain. None of the 438 location-bearing notices in those groups names a changed
C# path at its first location. The other 20 lack locations. This does not prove
complete semantic extraction or release acceptance.

[ADR-0103](../adr/0103-descendant-name-source.md) proposes a separate explicit
source within the same picker. It adds no traversal. Physical input/IME, Canvas
and design acceptance, and the original text03 timeout remain unresolved.
The trace stops after the picker scroll returns to origin, before the image
transition assertion. It cannot distinguish selection, read and attachment.

## December 12: retire late preview reads before native preparation

Draft #613 from c73ad1d. A read may return owned pixels after replacement
or stop. The serialized lane previously waited for the obsolete image to
be prepared before discarding it. SelectionPreviewDriver now retires that
publication before starting renderer work when cancellation is already
requested. A preparation already in flight still drains through the original
owner. Read faults are observed first. No new timer, worker or display path.

Evidence under D:/NeNeCommander/outputs/issue-536-ranking-20261212, December 12
15:55–15:59 JST. Run from this worktree with the following commands:

~~~powershell
$t = 'tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj'
dotnet restore $t --locked-mode -p:Configuration=Release
dotnet test --project $t -c Release --no-restore -- --filter 'FullyQualifiedName~WhenSupersededImage|FullyQualifiedName~WhenCancelledReadReturnsImage'
dotnet test --project $t -c Release --no-restore -- --filter 'FullyQualifiedName~CommanderSelectionHostTests|FullyQualifiedName~SelectionCancellationPublicationTests|FullyQualifiedName~SelectionPublicationBoundaryTests|FullyQualifiedName~SelectionWorkLaneTests|FullyQualifiedName~SelectionDrainStateTests|FullyQualifiedName~SelectionHostSourceReentryTests'
dotnet test --project $t -c Release --no-restore -- --filter 'FullyQualifiedName~WhenLateImageRetirementFails'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Presentation.WinUI.Tests/CommanderSelectionHostTests.cs src/NeNeCommander.Presentation.WinUI/Selection/SelectionPreviewDriver.cs
git diff --check
$project = 'src/NeNeCommander.App/NeNeCommander.App.csproj'
dotnet restore $project --locked-mode -p:Configuration=Release
dotnet build $project -c Release --no-restore -nr:false
~~~

Initial stale restore (NETSDK1064) and CA2000 in the new fixtures corrected
with locked restore and scoped fallback disposal. Assertions check retirement
before leaving the scope. Before correction, preview-red03.log shows two
renderer inputs instead of one after replacement and one instead of zero
after stop. After correction preview-green.log passes 28/28, including both
regressions, current image liveness and retirement, and already-started work.
The additional fault test initially injected after stop when InvalidateView
intentionally does nothing (preview-fault.log). Injecting on pane-to-picker
replacement instead proves release and original defect identity, 1/1 passed
(preview-fault02.log). Formatting passed with workspace-load warning and
diff check passed. WinUI Release win-x64 build succeeded, zero errors or
warnings (preview-app-build.log). No native launch or input injection.

This closes a reproducible excess-work case. It does not establish that
text03 had a cancelled read. Physical keys/IME, Canvas/design and original
timeout attribution remain open. Run05 CodeQL predates this driver and test
change. Reuse the unchanged Search ranking proof only for that responsibility.

## December 12: current preview transition and ADR-0103

At 9ec0cc7 the D:/NeNeCommander/outputs/issue-536-transition-20261212 probe
used the current app XAML, resources and four hash-matched inward DLLs with
the existing offscreen test composition. The inherited scope string in
native01.json incorrectly describes the historical baseline. The actual run
used those current inputs and an additional held completion after the original
four reads. 16:08:43–16:08:48 JST, exit 0, 16/16 facts true. Long text, PNG,
restored text, then a real PNG result held until row change: cancellation,
zero stale native attachments, released pixels and current text confirmed.
text03's historical cause is unknown. Run06 CodeQL create and analyze exited
0 on that same commit (same commands as run05 with -06 output names), 1,887
artifact paths matched and seven unchanged results under 164 rules, same
121/20/317 model limits. No upload claim for run06. It predates traversal.

hide approved the bounded fixed NTFS scope and confirmed there is no isolated
input environment. Draft #613 now implements [ADR-0103](../adr/0103-descendant-name-source.md).
The menu explicitly chooses one capture. Inputs during capture update the
latest query. Only a complete listing may rank. Reveal revalidates the root
and target before dispatch and uses the existing navigation reducer. It does
not keep the target locked through the subsequent direct listing. No preview
or launch is granted. F3 remains visible-only. Directory records use the
[FILE_ID_EXTD_DIR_INFO layout](https://learn.microsoft.com/en-us/windows/win32/api/winbase/ns-winbase-file_id_extd_dir_info).
The directory information class is 19 and no-more-files is the only normal
native termination. The path and handle owners continue to check ancestry.

From the worktree, restore each of App and the three selected test projects
with dotnet restore <project> --locked-mode -p:Configuration=Release. Logs
tree-* under D:/NeNeCommander/outputs/issue-536-ranking-20261212.

~~~powershell
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionSessionTests|FullyQualifiedName~SelectionCommandTests|FullyQualifiedName~SelectionAdmissionAuthorityTests|FullyQualifiedName~SelectionCancellationContractTests|FullyQualifiedName~SelectionRankingSessionTests|FullyQualifiedName~HistorySelectionNavigationTests|FullyQualifiedName~BookmarkSelectionNavigationTests|FullyQualifiedName~PaneSessionNavigationStateTests|FullyQualifiedName~PaneNameFilterSessionTests|FullyQualifiedName~DualPaneNavigationTests|FullyQualifiedName~DescendantListingTests'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~SelectionSourceConnectionTests|FullyQualifiedName~SelectionPickerViewStateTests|FullyQualifiedName~SelectionQueryPresenterTests|FullyQualifiedName~SelectionSourcePresenterTests'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~CommanderSelectionHostTests|FullyQualifiedName~SelectionDrainStateTests|FullyQualifiedName~SelectionCancellationPublicationTests'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantSearchTests'
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include @files
git diff --check
~~~

Initial stale package assets and analyzer findings (IDE0032/0040/0046/0025,
CA1861, IDE0005) corrected. Release build zero warnings/errors. Application
68/68, picker 40/40 including resource/source projection, then changed host
and drain 22/22 with overlap, native 5/5 including replaced parent with same
file, junction, hidden visibility, denial, network/root refusal, cancellation
and exact/over depth. No combined synthetic total. CS-013 Inspect initially
found three additional issues. After splitting validation and record parsing,
exit 1 with 13 pre-existing findings outside changed paths and 17,110 unresolved
invocations. No waiver. Whitespace verified on changed C# paths with existing
workspace-load warning before the final replacement test.

D:/NeNeCommander/outputs/issue-536-tree-20261212 contains the source, build
and native01.json of the additional direct WinUI probe. Both probes used:

~~~powershell
$proj = "$out/source/App/NeNeCommander.App.csproj"
dotnet restore $proj --locked-mode -p:Configuration=Release "-p:EvidenceOutput=$out/build" -nr:false
dotnet build $proj -c Release --no-restore "-p:EvidenceOutput=$out/build" -nr:false
Start-Process -FilePath "$out/build/bin/NeNeCommander.App/Release/net10.0-windows10.0.26100.0/win-x64/NeNeCommander.App.exe" -ArgumentList @("$out/native01.json") -WindowStyle Hidden -PassThru
~~~

Run 16:25:30–16:25:33 JST, 9/9 facts true. Five menu items, real NTFS
capture, duplicate names, nested path, mapped Enter, containing folder and
focus, no preview/launch or errors. Scripted listing, settings and launcher,
no physical input. Only the nonactivating diagnostic used the test entry.
Physical keyboard/IME, Canvas/design, deeper provider proof and current analysis
remain distinct from this Draft trial. No CI or release initiated.

Commit check CS-002 rejected a boolean test parameter. Replaced it with
observed identity data. Same Presentation test command with filter
FullyQualifiedName~DescendantPickerTests.SubmitWhen passed 2/2 (tree-picker04.log).

Run07 on 530ed90 (same CodeQL commands, -07 outputs) matched 1,896 paths
and added two findings to the seven retained results. Use the real Japanese
resource catalog in DescendantPickerTests instead of a key echo that cannot
format bookmark labels. The three actual SelectionBookmarkNameFormat resources
all have both placeholders. Express normal directory termination versus thrown
provider errors as an explicit switch. Same focused commands above, filters
FullyQualifiedName~WindowsDescendantSearchTests (5/5) and
FullyQualifiedName~DescendantPickerTests.SubmitWhen (2/2), tree-native04 and
tree-picker05. Rebuild the database for changed source and test inputs.

## December 12: descendant listing admission

Run08 on 2d5785c completed before this change. The local SARIF retained
seven results and neither additional run07 result. Its upload status was
complete. These facts apply to that revision only.

A controlled provider returning Windows case aliases or a 33rd component
previously received Complete. Apply the same path comparer as DirectoryListing,
keep relative ordinal sorting independently and enforce the depth limit at
publication as well as during the native walk. No provider or input change.

~~~powershell
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet restore $project --locked-mode -p:Configuration=Release -nr:false
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantListingTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Sessions/DescendantListing.cs tests/NeNeCommander.Application.Tests/DescendantListingTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
$project='tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj'
dotnet restore $project --locked-mode -p:Configuration=Release -nr:false
dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests.SubmitWhen'
git diff --check
git diff --cached --check
~~~

D:/NeNeCommander/outputs/issue-536-ranking-20261212. Initial NETSDK1064
resolved by locked restore. listing-red02.log reproduced both failures,
listing-green1.log 5/5 passed, listing-picker.log 2/2 passed for reverse
input order, duplicate labels, reveal and identity refusal. Format exit 0
with workspace load warning. Inspect reported 17123 unresolved invocations.
All 13 findings matched tree-findings02.json exactly by serialized comparison,
none in changed files. No suppression or full gate claim.

## December 12: bounded directory pages and cancellation

One internal read delegate supplies controlled pages to WindowsDescendantWalk.
The sole production constructor route still calls WindowsFileIdentifier.ReadDirectoryPage.
Held parent opens and lifetime stay real on the NTFS test root. No desktop input.

~~~powershell
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet restore $project --locked-mode -p:Configuration=Release -nr:false
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantSearchTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantWalk.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantWalkTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantWalkTests.CaptureWhenRecordIsInvalid'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantWalkTests.cs
git diff --check
git diff --cached --check
~~~

D:/NeNeCommander/outputs/issue-536-ranking-20261212 with TEMP and TMP set
to its temp directory. Fixed CA1068 and IDE0200. walk3.log 8/8 passed,
including exact and excess observations across pages with hidden, system
and reparse rows. The real nested read cancelled before row publication,
both handles were closed and the child directory could be renamed.
walk-inspect.log recorded 17131 unresolved invocations and the same 13
findings as tree-findings02.json. The later test-only malformed record matrix
(walk-record.log) passed 8/8 with no second page request or leaked candidates
after invalid lengths, offsets or missing identity. Both format exits zero,
workspace load warning retained. No full gate or isolated UI proof.

## December 12: target absent during reveal

After a successful identity check, a later containing-folder read can omit
the target. Ordinary navigation falls back to a visible sibling. Reveal now
refuses that fallback before committing any history, selection or focus change
and reports the unavailable target through the existing failed-read activity.
This protects the visible result. It does not make namespace observations
atomic or authorize opening the file.

~~~powershell
$project='tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj'
dotnet restore $project --locked-mode -p:Configuration=Release -nr:false
$project='tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj'
dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests.SubmitWhenTargetDisappears'
$project='tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj'
dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests.SubmitWhen'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneSession.cs tests/NeNeCommander.Presentation.WinUI.Tests/DescendantPickerTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet restore $project --locked-mode -p:Configuration=Release -nr:false
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~PaneSessionNavigationStateTests'
git diff --check
git diff --cached --check
~~~

In the existing ranking directory, initial NETSDK1064 resolved with locked
restore after CodeQL. reveal-red02.log reproduced the incorrect pane replacement.
reveal-green1.log passed 3/3. reveal-nav.log passed 8/8 for ordinary navigation,
history, visibility and sorting. Format exit 0 with workspace load warning.
Inspect found the same 13 unrelated findings, 17144 unresolved invocations.
Local CodeQL run09 on 294d27a matched 1897 paths and retained seven results,
identical rule, path, line and message to run08. No inline contents. The three
existing diagnostic groups (121, 20, 317) did not identify the changed walk or
listing files. Run09 predates the reveal fix and was not uploaded as its proof.

## December 12: descendant search CodeQL and review

Run10 on dcd7161f18f5cf34f288b0acec6f023410cf36f7, Draft #613.
D:/NeNeCommander/outputs/search-pane-preview-20261208 contains the executable,
revision, complete argument arrays and times in codeql-create-10.json and
codeql-analyze-10.json. Same CLI and configuration as run08. Both commands
exited 0, create 17:43:41–17:46:12 and analyze 17:46:12–17:48:42 JST.

~~~powershell
$source = 'D:/NeNeCommander/worktrees/issue-536-search-design'
$out = 'D:/NeNeCommander/outputs/search-pane-preview-20261208'
$tool = "$out/codeql-tool-2.27.6/codeql/codeql.exe"
& $tool database create "$out/codeql-database-10" --language=csharp --build-mode=none "--source-root=$source" --codescanning-config=.github/codeql/codeql-config.yml --threads=2 --ram=4096
& $tool database analyze "$out/codeql-database-10" codeql/csharp-queries:codeql-suites/csharp-security-and-quality.qls --format=sarif-latest "--output=$out/codeql-results-10.sarif" --sarif-category=/language:csharp --threads=2 --ram=4096
~~~

All 1897 tracked C# paths matched extracted artifacts, zero inline contents.
SHA-256 B0EADC00EF794445A04F6B31FF2DA62ABFCA545B3E925BD9AE962FAE2B75BC24.
121 compilation notices, 20 affected-file diagnostics and 317 extraction
messages persist. None in those groups located on the six C# files changed
since run08. Build-mode none retains type resolution limitations, including
CS0436 warnings. Reuse the affected compiled tests recorded above.

After verifying the clean Draft revision and digest, gh api POST to
code-scanning/sarifs returned e6f72ac8-f608-11f1-86e8-5ad0e691404f.
Processing completed. gh api --paginate --slurp for analyses and alerts on
refs/heads/docs/536-search-design confirms analysis 2381847074, category
/language:csharp, 164 rules, seven results, no API error or warning.
See codeql-upload-10.json, codeql-upload-status-10.json, analyses-10.json and
alerts-10.json. All open instances name the analyzed SHA. Compare-Object
against run08 matched alert numbers, rules, paths, lines and messages.

### ADR-0102 review at dcd7161

The December 8 individual dispositions above retain the original evidence.
The six finding files have no code differences from 1da8f1f. Review the
changed consumer contexts explicitly.

- 162/163, cs/constant-condition, AsyncWorkOwner.cs 96/137. Ordinary and
  interrupt retirement still permit synchronous Stop through CompleteRun.
  The two StartWhenPriorDisposalStopsOwnerRejectsReplacement cases and the
  guards are unchanged. Retain both checks.
- 166, cs/missed-using-statement, PreviewNativePixels.cs 46. The image still
  receives the live lease after construction. Failure alone disposes it here.
  Skipping later rendering for stale rows does not change that ownership.
- 168, cs/linq/missed-select, PreviewPngCompressionTests.cs 27, and 171,
  cs/string-concatenation-in-loop, WindowsTransferPathObservationLongTests.cs
  70. The original bounded suffix fixtures and fixed path lengths are unchanged.
  No new inputs or allocations require another projection or builder.
- 169, cs/linq/missed-where, CommandEntryView.cs 73. The menu now has five
  fixed entries including Descendants. RenderSourceMenu still tests and
  captures the same typed Tag once before writing its localized label and
  automation ID. Foreign tags remain skipped. The five-entry native probe
  above confirms the changed consumer. A separate predicate would duplicate
  the type test without strengthening admission.
- 170, cs/linq/missed-where, SelectionWorkFaults.cs 20. OfferQuery now updates
  a pending capture in place. It does not change fault retirement. The list
  still grows inside the reference-identity check, preserving separate
  exception instances while removing duplicate references in order. Explicit
  iteration keeps this dependence visible.

Raw open 7, reviewed nondefect 7, fixed awaiting reanalysis 0, unresolved 0.
No dismissal or suppression. This is candidate analysis only. No full gate,
release proof or isolated desktop acceptance. Documentation updates use diff
review and reuse the same C# evidence.

## December 12: descendant listing mutation

Complete focused mutation on DescendantListing at the existing 95% threshold.
Use the same ranking evidence directory and locked Application restore.

~~~powershell
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet restore $project --locked-mode -p:Configuration=Release -nr:false
Set-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/DescendantListing.cs' --test-case-filter 'FullyQualifiedName~DescendantListingTests' --break-at 95 --output "$d/listing-mutation01" --skip-version-check
Set-Location ../..
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantListingTests.CaptureWhenLeafLabelsTie|FullyQualifiedName~DescendantListingTests.RefusedWhen'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/DescendantListingTests.cs
Set-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/DescendantListing.cs' --test-case-filter 'FullyQualifiedName~DescendantListingTests' --break-at 95 --output "$d/listing-mutation02" --skip-version-check
Set-Location ../..
git diff --cached --check
~~~

listing-mutation01 failed at 77.78% (21 killed, five survivors, one uncovered).
Explicitly assert relative ordinal ordering of equal leaf labels and assigned
ordinals, missing inputs and refusal of Complete as a failure reason.
listing-added.log 2/2 passed, format exit 0. listing-mutation02 reached
96.30% (26 killed, one survivor, no timeouts, three compile errors and three
ignored outside the score). Mutant 5207 removes developer exception text.
The exception type and parameter name are tested without fixing the message
wording. Both reports retained under reports/mutation-report.json. No change
to implementation, query or threshold. Run10 predates these test additions.

## December 12: native descendant page boundaries

Exercise WindowsDescendantWalk directly through the existing page reader so
that the final application checks cannot conceal unnecessary native reads.
Keep production code, thresholds and exclusions unchanged. Synthetic records
test parser boundaries only. Real directories use test-owned temporary roots.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-536-ranking-20261212'
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet restore $project --locked-mode -p:Configuration=Release -nr:false
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/Directories/WindowsDescendantWalk.cs' --test-case-filter 'FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantSearchTests' --break-at 90 --output "$d/walk-mutation01" --skip-version-check
Set-Location ../..
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantPageTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantPageTests.cs
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/Directories/WindowsDescendantWalk.cs' --test-case-filter 'FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantSearchTests|FullyQualifiedName~WindowsDescendantPageTests' --break-at 90 --output "$d/walk-mutation02" --skip-version-check
Set-Location ../..
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantPageTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantPageTests.cs
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/Directories/WindowsDescendantWalk.cs' --test-case-filter 'FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantSearchTests|FullyQualifiedName~WindowsDescendantPageTests' --break-at 90 --output "$d/walk-mutation03" --skip-version-check
Set-Location ../..
git diff --cached --check
~~~

walk-mutation01 failed at 73.56% (63 killed, one timeout, 23 survivors).
After removing unused imports (page1.log IDE0005), page2.log passed 10/10.
walk-mutation02 failed at 86.21% (74 killed, one timeout, 12 survivors).
Added pre-cancellation and cancellation on a valid page with exact read
counts, plus empty and overlapping hidden names. page3.log passed 14/14.
Whitespace checks exited 0 with a workspace loading warning on the final run.
walk-mutation03 passed 91.95% with 30 selected tests, 79 killed, one timeout
and seven survivors. 21 compile errors and five ignored in this file are
outside the score. The three reports remain in each run's reports/mutation-report.json.
Mutant 106 removes the page exit, allowing repetition at the final zero
offset. Count it as a timeout only. Mutant 97 requires a 90-byte remainder
which aligned offsets into a 65536-byte page cannot produce. Mutant 127
advances to an empty span rejected on the next iteration. Mutant 68 seeds
the identity set with default. Mutants 71, 72, 84 and 91 remove root
revalidation, final cancellation or held directory checks. These remain
gaps in direct lifecycle proof, with no claim of equivalence or waiver.
Run10 predates the added tests.

The first commit attempt failed CS-002 on a Boolean test parameter. Split
the cases and exercise cancellation at end of input. Then invalidate the
original lease during the last read and add a file inside an enumerated
child at EOF after fixing its baseline timestamp. Both changes are confined
to test-owned resources. Commands from the worktree root, with the same $d:

~~~powershell
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantPageTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantPageTests.cs
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/Directories/WindowsDescendantWalk.cs' --test-case-filter 'FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantSearchTests|FullyQualifiedName~WindowsDescendantPageTests' --break-at 90 --output "$d/walk-mutation04" --skip-version-check
Set-Location ../..
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantPageTests.CaptureWhenRootLease|FullyQualifiedName~WindowsDescendantPageTests.CaptureWhenChildChanges'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantPageTests.cs
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/Directories/WindowsDescendantWalk.cs' --test-case-filter 'FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantSearchTests|FullyQualifiedName~WindowsDescendantPageTests' --break-at 90 --output "$d/walk-mutation05" --skip-version-check
Set-Location ../..
git diff --cached --check
~~~

page4.log 15/15 passed. walk-mutation04 reached 93.10% (80 killed,
one timeout, six survivors), detecting 72. page5.log 2/2 passed.
Both format checks returned 0 with a workspace loading warning.
walk-mutation05 reached 95.40% (33 selected tests, 82 killed, one timeout,
four survivors, 21 compile errors and five ignored in this file). Both 71
and 91 were detected. Remaining survivors are 68, 84, 97 and 127. The check
before the first read (84) remains unisolated. No timing race or production
hook was added to force it. Reports use the same output convention.

## December 12: page fixture complexity

~~~powershell
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantPageTests.CaptureWhenRelativeUnitsReachBudgetStopsAtFirstExcess'
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet restore $project --locked-mode -p:Configuration=Release -nr:false
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantPageTests.CaptureWhenRelativeUnitsReachBudgetStopsAtFirstExcess'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantPageTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

Inspect on f575dc4 reported 14 findings including cognitive complexity 13
(limit 10) for the budget test. Extract the unchanged page generator.
First attempt NETSDK1064 for MSTest.Analyzers during CodeQL work. Locked
restore succeeded. page6.log 2/2 passed, format exit 0 with a workspace
loading warning. Inspect still exited 1, 17182 unresolved invocations.
The 13 findings match tree-findings02.json in full (Compare-Object on
serialized findings, zero differences). No suppression. See latest-test-inspect
and budget-page-inspect logs and JSON in the ranking output directory.
walk-mutation05 measured the earlier inline generator. No new mutation score
is claimed. CodeQL run11 started on f575dc4 before this test-only edit.

## December 12: CodeQL with descendant boundary tests

Run11 on f575dc449cb72d8df9c308bd8713f71e36a4cb53 finished locally. The CS-013 fixture
change superseded it before upload. Run12 analyzed
23cc4513043e7b8acb830bf570b43872f5ca631b. Reuse the exact run10 create and analyze
commands above with output suffix -11 and -12 respectively. Each stage
exited 0. Both matched all 1898 tracked C# paths, zero embedded source
contents, seven results and unchanged rule, location and message tuples.
121 compilation notices, 20 affected-file diagnostics and 317 extraction
messages remain. None of those three groups was located in the two changed
test files. Build-mode none retains its type resolution limitations.

Run12 SARIF SHA-256 4DAAF19955EBEC434519182190465D413D73BA772DB6C2129D379E103347D7F4.
After matching clean local and Draft head and digest, gh api POST to
code-scanning/sarifs returned 3516fa44-f60e-11f1-9a27-7f5685bc17bb.
Processing completed. Read all pages using gh api --paginate --slurp for
analyses and alerts on refs/heads/docs/536-search-design. Analysis
2381949409 (/language:csharp) has 164 rules and seven results with no API
error or warning. Every open instance references the analyzed commit.
Compare-Object against run10 matched alert numbers, rules, paths, lines
and messages. Retain codeql-create-12.json, codeql-analyze-12.json,
codeql-upload-12.json, codeql-upload-status-12.json, analyses-12.json
and alerts-12.json in the existing search-pane-preview output directory.

ADR-0102 review: git diff --name-only dcd7161 HEAD -- '*.cs' lists only
DescendantListingTests and WindowsDescendantPageTests. Neither changes
the stop/reentry paths (162/163), image lease ownership (166), fixture
generators (168/171), menu iteration (169) or fault filtering (170).
The individual run10 and December 8 counterexamples and conclusions above
therefore still apply. Seven open nondefects, zero unresolved dispositions,
no suppressions. No native desktop or design acceptance inferred.

## December 12: fixed drive checks throughout capture and reveal (ADV-025)

On test-owned NTFS, rename the parent and insert a junction to it. The old
name must fail both while absent and through the junction. Confirm that the
same root and target identities are visible through the new direct path only.
A cancelled reveal performs no drive lookup. A removable drive at the first
probe refuses reveal. port-check.log 2/2 passed. Inspect recorded 13 unchanged
findings and 17195 unresolved invocations.

The initial fixed-drive check was followed by transfer lease checks that
also admit removable storage. With a controlled drive probe, switching to
Removable at opening returned Complete and switching at either last lease
check returned true. port-late01.log failed 3/4, with access denial passing.
This reproduces a policy mismatch, without physically remapping a drive.
Limit the adapter's drive view to Fixed on every query. The shared transfer
policy, local I/O scheduler, lease, picker and navigation paths are unchanged.

~~~powershell
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet restore $project --locked-mode -p:Configuration=Release -nr:false
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantSearchTests.IsCurrentAsyncWhenParent|FullyQualifiedName~WindowsDescendantSearchTests.IsCurrentAsyncWhenDrive'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantSearchTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/Directories/WindowsDescendantSearchPort.cs' --test-case-filter 'FullyQualifiedName~WindowsDescendantSearchTests' --break-at 90 --output "$d/port-mutation01" --skip-version-check
Set-Location ../..
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantSearchTests.CaptureAsyncWhenDriveChanges|FullyQualifiedName~WindowsDescendantSearchTests.IsCurrentAsyncWhenDriveChangesDuring|FullyQualifiedName~WindowsDescendantSearchTests.CaptureAsyncWhenDriveProbe'
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantSearchTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantSearchTests.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantSearchPort.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/Directories/WindowsDescendantSearchPort.cs' --test-case-filter 'FullyQualifiedName~WindowsDescendantSearchTests' --break-at 90 --output "$d/port-mutation02" --skip-version-check
Set-Location ../..
git diff --cached --check
~~~

port-late02.log passed 12/12 including required inputs, rejection before
enumeration and both final probes. Format exited 0 with a workspace loading
warning. Inspect exited 1, 17215 unresolved invocations, all 13 findings
match tree-findings02.json (port-fixed-inspect.json). port-mutation01
failed 71.43% (20 killed, six survivors, two uncovered).
port-mutation02 passed 100% at the original 90% threshold. 32 killed,
no survivors or timeouts, nine compile errors and six ignored outside the
score. Reports remain under each run's reports/mutation-report.json.
This score is for WindowsDescendantSearchPort only. CodeQL run12 predates
the change. Isolated desktop, native IME and design acceptance remain open.

## December 12: CodeQL on the fixed-drive change

Run13 on 99c25e84c15788a56ed8b7ae5c745f8c2641af20 reused the run10 create and
analyze commands with suffix -13. Both exited 0. The same search-pane-preview
output directory holds codeql-create-13.json, codeql-analyze-13.json and
codeql-results-13.sarif (SHA-256
0D980142414443D09CC5F2FE9C812912AF45B2C2D05341DFBF9F50EA7B645918).
All 1898 tracked C# paths match, no inline source contents. The existing
121 compilation notices, 20 affected-file diagnostics and 317 extraction
messages persist. None of these groups locates a finding on either changed
file. Keep the build-mode none limitations and the compiled 12/12 evidence.

After checking the Draft revision and digest, the same gh api upload and
paginated readback as run12 returned 27e7c5b8-f610-11f1-9e51-6ec7a1cf2458,
complete, analysis 2381986056, /language:csharp, 164 rules, 7 results,
no API error or warning. See the -13 upload, upload-status, analyses and
alerts JSON files. All open instances match the analyzed commit.
Compare-Object against run12 found no differences in numbers, rules,
paths, lines or messages. The only C# changes are WindowsDescendantSearchPort
and its tests. Narrowing admissible drive types leaves the cancellation
and fault publication contracts intact (162/163/170) and changes neither
image ownership (166), menu traversal (169) nor fixture construction
(168/171). Retain the individual ADR-0102 reviews above. Seven raw open,
seven reviewed nondefects, zero pending reanalysis, zero unresolved, no
suppression. Repeated only the locked infrastructure test project restore
above after analysis to restore normal package paths (exit 0).

## December 25 — Recheck a descendant after the parent read

Resumed from clean Draft #613 at 39b6966, main 28bd793, SDK 10.0.405.
The GitHub milestones list was empty. Open #564 and the current checkpoint
identify #536 and #561. The #564 text predates ADR-0103. Use the actual
Draft for the search state. Local Git rejected the sandbox identity and
gh could not read its configuration. Read-only git -c safe.directory for
the exact worktree and the normal owner session confirmed both heads,
including git fetch origin main docs/536-search-design, gh pr view 613,
gh issue view 536 and gh issue view 564. No global Git settings changed.
Two literal wildcard searches failed under PowerShell and were replaced
by rg directory searches with -g. An orchestration lookup for the updated
format list failed before execution and was corrected with the exact path.

The original reveal checked identity on Enter, then accepted the same name
in a later parent listing. Hold that read, change the identity and return
the same name. On 39b6966 the prior pane content was replaced. The assertion
in SubmitWhenTargetReplacedDuringParentReadRetainsOriginalPaneAsync failed.
The December 12 disappearance guard alone could not reject this case.

CommanderSelectionCommands now binds the validated entry and its provider
into PaneNavigationAction.Reveal. Only the consumed pending action can use
that pair. PaneRead owns the direct read and the second IsCurrentAsync
under the linked token. The existing PaneSession abandonment, supersession,
visible focus and commit decisions remain authoritative. Failure retains
the original pane, filter, selection and history. There is no additional
walk, launch or preview. Both checks observe points in time. They cannot
detect a transient swap restored before the second check or a change after
it. No transactional guarantee, new provider or filesystem write is added.

### Selected commands and results

Run from D:/NeNeCommander/worktrees/issue-536-search-design, except where
shown. Each unit below has a same-name .log and .json with JST start, end,
elapsed seconds and exit code under $d. Keep overlapping counts separate.
The initial format command omitted CommanderSelectionCommands.cs, which
was unchanged at that point. Both inspections used the same command.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-536-20261225'
dotnet restore tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj --locked-mode -p:Configuration=Release -nr:false
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SubmitWhenTargetReplacedDuringParentRead'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests'
dotnet restore tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj --locked-mode -p:Configuration=Release -nr:false
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneSessionAbandonmentTests|FullyQualifiedName~PaneSessionNavigationStateTests|FullyQualifiedName~PaneSessionTests|FullyQualifiedName~DualPaneNavigationTests|FullyQualifiedName~PaneNavigationHistoryTests|FullyQualifiedName~HistorySelectionNavigationTests|FullyQualifiedName~SelectionCommandTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/reveal.cobertura.xml"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~SelectionCommandTests|FullyQualifiedName~HistorySelectionNavigationTests|FullyQualifiedName~SelectionCancellationContractTests|FullyQualifiedName~BookmarkSelectionNavigationTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/reveal03.cobertura.xml"
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~CommanderSelectionHostTests|FullyQualifiedName~SelectionHostSourceReentryTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/picker03.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/DualPaneSession.cs src/NeNeCommander.Application/Panes/PaneNavigationAction.cs src/NeNeCommander.Application/Panes/PaneRead.cs src/NeNeCommander.Application/Panes/PaneSession.cs src/NeNeCommander.Application/Sessions/CommanderSession.cs tests/NeNeCommander.Application.Tests/PaneDescendantRevealTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/DescendantPickerTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/SelectionHostTestContext.cs src/NeNeCommander.Application/Sessions/CommanderSelectionCommands.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Set-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneNavigationAction.cs' --test-case-filter 'FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneSessionNavigationStateTests' --break-at 95 --output "$d/reveal-mutation" --skip-version-check
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneNavigationAction.cs' --test-case-filter 'FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneSessionNavigationStateTests' --break-at 95 --output "$d/reveal-mutation02" --skip-version-check
Set-Location ../..
git diff --check
git diff --cached --check
~~~

- restore-picker and restore-application passed in locked mode.
  replacement-red hit IDE0032. Use the scripted left reader as an automatic
  property. replacement-red02 reproduced the failure (0/1). replacement-green
  caught IDE0046. Simplify the return expression. replacement-green02 passed
  6/6. reveal-app hit IDE0058 on four unused assertion results. Explicitly
  discard them and complete the parent before starting the verification-only
  cancellation case to avoid relying on callback scheduling.
- reveal-app02 passed 84/84 including ordinary read, history, abandonment,
  supersession and synchronous faults. format and format02 exited 0 with
  workspace load warnings. inspect reported 14 findings including a new
  301-line CommanderSession. Move the creation of the reveal to its initial
  validator so it retains the exact checked port. inspect02 exited 1 with
  17,261 unresolved invocations. Compare-Object on the serialized findings
  matched all 13 original locations, metrics and values in
  D:/NeNeCommander/outputs/issue-536-ranking-20261212/port-fixed-inspect.json.
  None concern these changed files. Keep both inspect-result JSON files.
- mutation failed at 81.82% (9 killed, 2 survived, 4 compile errors in the
  selected file). Both survivors changed ConfigureAwait(false) to true.
  Resume on the pane owner as PaneSession and the initial validation do.
  The infrastructure scheduler already owns native work. This removes the
  unnecessary context switch before the second provider call. mutation02
  passed 100% (9 killed, 4 compile errors outside scoring, no survivors or
  timeouts). See both reports/mutation-report.json under the two output
  directories. This is PaneNavigationAction only, with the original 95% bar.
- After the owner and validator changes, reveal-app03 passed 24/24 and
  picker03 passed 18/18. Reuse reveal-app02 for unchanged ordinary reads
  and the shared PaneRead lifetime. Only the descendant branch awaits the
  new check. The existing Windows adapter and its lease checks are unchanged
  since 99c25e8. Reuse its 12/12 and adapter mutation for those checks only.

### QLT-008 and remaining acceptance

Read reveal.cobertura.xml, reveal03.cobertura.xml and picker03.cobertura.xml
separately. PaneRead executed every line in the initial application selection.
The final application run hit every executable line and all reported branches
in Reveal.ReadAsync. The picker run exercises both actual submission paths,
the changed command lines and the missing-row refusal. The application cases
also cover cancellation before validation, ordinary history and bookmark
dispatch. Other command actions retain their existing dispatch and cannot use
a reveal. The frozen-operation check is defensive here because Consume validates
current ownership immediately before dispatch. DescendantEntry.Create requires
a strict descendant, so no admitted reveal can lack a parent or preferred focus.
The provider cannot disappear after admission because SelectionSession retains
a read-only reference. These measurements are focused evidence only.

No shared desktop input or clipboard use. Native keyboard/IME/focus, final
Canvas design, text03 diagnosis and wider trust-boundary acceptance are open.
Run13 predates this change. Retain the unfinished worktree and evidence.

### Commit checks and final test inputs

The first normal commit attempt (commit.log) stopped on CS-002 and CS-016.
Split the boolean rows into named success, rejection and two cancellation
tests. The controlled TaskCompletionSource was named Result, which matches
the blocking-access scanner even though it only completed a task. Rename
it Completion. The first rebuild (reveal-app04) exposed a missed reference
at line 217 (CS0103). Fix it and keep the production inputs unchanged.

~~~powershell
git commit -m "fix(search): 親一覧の読込後も検索対象の同一性を確認する (#536)"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PaneDescendantRevealTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/reveal05.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/PaneDescendantRevealTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Set-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneNavigationAction.cs' --test-case-filter 'FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneSessionNavigationStateTests' --break-at 95 --output "$d/reveal-mutation03" --skip-version-check
Set-Location ../..
~~~

reveal-app04 used reveal04.cobertura.xml and did not reach collection.
reveal-app05 passed 9/9. All ten reported branch outcomes and every line
of Reveal.ReadAsync executed. format03 passed with the workspace warning.
inspect03 again exited 1 with the same 13 unrelated findings compared
with port-fixed-inspect.json and 17,263 unresolved invocations. mutation03
passed 100% with 9 killed and 4 compile errors outside scoring on the target
file. No threshold or exclusion changed. Reuse picker03 and unrelated passing
application cases because only this test fixture changed after mutation02.

## December 25 — review of d29239f and retained evidence

The second normal commit (commit02) passed 112 conformance rules, the 28
registered adversarial cases in the commit security check and the message
check. Push to the existing draft succeeded. Immediate PR readback still
showed the earlier revision. Confirm the remote ref and read the PR again
before updating the existing body. No second push, readiness or merge.

~~~powershell
git push -u origin HEAD:refs/heads/docs/536-search-design
git ls-remote origin refs/heads/docs/536-search-design
$repo='hideyukiMORI/NeNeCommander'
gh pr view 613 --repo $repo --json state,isDraft,headRefOid,body
$body | gh pr edit 613 --repo $repo --body-file -
$d='D:/NeNeCommander/outputs/issue-536-20261225'
$tool='D:/NeNeCommander/outputs/search-pane-preview-20261208/codeql-tool-2.27.6/codeql/codeql.exe'
& $tool database create "$d/codeql-database-14" --language=csharp --build-mode=none "--source-root=D:/NeNeCommander/worktrees/issue-536-search-design" --codescanning-config=.github/codeql/codeql-config.yml --threads=2 --ram=4096
& $tool database analyze "$d/codeql-database-14" codeql/csharp-queries:codeql-suites/csharp-security-and-quality.qls --format=sarif-latest "--output=$d/codeql-results-14.sarif" --sarif-category=/language:csharp --threads=2 --ram=4096
dotnet restore NeNeCommander.slnx -p:Configuration=Release --locked-mode -nr:false
git ls-files -- '*.cs'
git diff --name-only 99c25e8 HEAD -- '*.cs'
Get-FileHash "$d/codeql-results-14.sarif"
$rev='d29239f208cf059a789f26b6f168e75e45aa65f8'
$ref='refs/heads/docs/536-search-design'
$pr=gh pr view 613 --repo $repo --json isDraft,headRefOid | ConvertFrom-Json
if (!$pr.isDraft -or $pr.headRefOid -ne $rev -or (Get-FileHash "$d/codeql-results-14.sarif").Hash -ne 'C70AF57CD0F90E2E5D4EEA38C01984419A634D79A35A18B4732C4BF6A2F5C063'){throw 'unexpected analysis inputs'}
$bytes=[IO.File]::ReadAllBytes("$d/codeql-results-14.sarif")
$mem=[IO.MemoryStream]::new()
$gzip=[IO.Compression.GZipStream]::new($mem,[IO.Compression.CompressionLevel]::Optimal,$true)
$gzip.Write($bytes,0,$bytes.Length)
$gzip.Dispose()
$payload=@{commit_sha=$rev;ref=$ref;sarif=[Convert]::ToBase64String($mem.ToArray())} | ConvertTo-Json -Compress
$mem.Dispose()
$payload | gh api --method POST "repos/$repo/code-scanning/sarifs" --input - | Tee-Object -FilePath "$d/codeql-upload-14.json"
if ($LASTEXITCODE -ne 0){exit $LASTEXITCODE}
$id=(Get-Content "$d/codeql-upload-14.json" -Raw | ConvertFrom-Json).id; $status=gh api "repos/$repo/code-scanning/sarifs/$id" | Tee-Object -FilePath "$d/codeql-upload-status-14.json" | ConvertFrom-Json; $status.processing_status; if ($status.processing_status -ne 'complete'){throw 'processing incomplete'}
foreach ($kind in 'analyses','alerts') {
    gh api --paginate --slurp "repos/$repo/code-scanning/${kind}?ref=refs%2Fheads%2Fdocs%2F536-search-design&per_page=100" | Set-Content -Encoding utf8NoBOM "$d/$kind-14.json"
}
~~~

Run14 covers d29239f208cf059a789f26b6f168e75e45aa65f8 only. Creation
took 434.617 s and analysis 279.254 s, both exit 0. Six internal
--no-dependencies restores returned 1 (solution and five test projects).
The locked restore returned 0 and all ten assets files again reference the
normal package locations. Extraction is useful but retains the same limitations
as run13. The 1,899 C# artifact paths match the tracked set, without embedded
source. SHA-256 C70AF57CD0F90E2E5D4EEA38C01984419A634D79A35A18B4732C4BF6A2F5C063.
Compared descriptor, location and message for the 121 compilation errors,
20 affected-file notifications and 317 extraction messages with run13.
The initial name search included 43 text matches involving an ambiguous
PaneNavigationAction name. The first location comparison assumed a location
for the 20 summary notices. Redo the comparison with absent locations allowed.
No diagnostic location in the nine changed C# files and no diagnostic delta.

Verify clean branch, matching origin, remote head, draft and hash before
posting the gzip/base64 payload to the same repository. SARIF receipt
c2f8bf60-fff4-11f1-9989-b73587eea48f completed. Analysis 2483504668,
category /language:csharp, 164 rules, no service error or warning. Compare
the seven results by rule/path/line/message and all open alerts by number
and those same fields against run13. All seven remain on this commit with
no change. Reuse the run10 dispositions above. The extra verification
await leaves the AsyncWorkOwner stop and reentry guards (#162, #163)
intact. Pixel ownership (#166), fixtures (#168, #171), menu tags (#169)
and reference fault iteration (#170) are unchanged. No suppression or
dismissal. Retain codeql-{create,analyze,upload,upload-status}-14,
analyses-14.json, alerts-14.json and restore-after-analysis under $d.
The following manual review concerns are independent of those results.

## December 25 — establish pane ownership before provider reentry

An independent read-only review of d29239f found two gaps. A provider can
start another navigation or deliver Escape synchronously before returning
its task. Separately, the initial containment check releases its handles
before the direct listing. A substituted junction could cause enumeration
outside the intended parent even when the second check rejects publication.
Keep that second question open for the Windows adapter unit. No integration.

PaneSession now records the exact PaneRead and loading target before starting
any provider work. Escape can reach the linked source before the provider
returns. A synchronous exception restores the original snapshot and read
only while the failing read still owns the pane. An intervening navigation
or abandonment survives. This uses the existing owner and Task.WhenAny
mechanism from ADR-0058. No scheduling or public port changes.

While reviewing release order, two additional cases failed. A fault seen
by the caller before a delayed release could reach the next intent again.
Conversely, release before Escape could lose a fault if the caller had
not resumed. The waiting caller now claims the outcome unless already
abandoned. Escape and release can both check for an unclaimed fault.
Only the first observer can retain the report callback. Existing clearing
and rethrow at the next session entry point remain in force. These cases
exercise one read at a time on the serialized owner, without delays.

### Reproduction and results

From the same worktree and output directory as run14. Use the same locked
restore. For the two mutation runs before the short follow-up, run each
command at the corresponding implementation checkpoint.

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WhenVerificationReenters'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WhenVerificationReenters|FullyQualifiedName~NavigateAsyncWhenProviderThrowsSynchronously'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PaneReadReentryTests|FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneSessionAbandonmentTests|FullyQualifiedName~PaneSessionNavigationStateTests|FullyQualifiedName~PaneSessionTests|FullyQualifiedName~DualPaneNavigationTests|FullyQualifiedName~OtherPaneNavigationLifetimeTests|FullyQualifiedName~PaneNameFilterSessionTests|FullyQualifiedName~PanePointerParentTests|FullyQualifiedName~PaneSortPersistenceTests|FullyQualifiedName~CommanderSessionBookmarkSlotTests|FullyQualifiedName~CommanderSessionPaletteOwnershipTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/reentry.cobertura.xml"
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~CommanderSelectionHostTests|FullyQualifiedName~PaneCountsLineTests'
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneRead.cs' --test-case-filter 'FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneSessionNavigationStateTests|FullyQualifiedName~PaneSessionAbandonmentTests|FullyQualifiedName~PaneReadReentryTests' --break-at 95 --output "$d/reentry-mutation" --skip-version-check
Pop-Location
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PaneReadReentryTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PaneReadReentryTests|FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneSessionAbandonmentTests|FullyQualifiedName~PaneSessionNavigationStateTests|FullyQualifiedName~PaneSessionTests|FullyQualifiedName~DualPaneNavigationTests|FullyQualifiedName~OtherPaneNavigationLifetimeTests|FullyQualifiedName~PaneNameFilterSessionTests|FullyQualifiedName~PanePointerParentTests|FullyQualifiedName~PaneSortPersistenceTests|FullyQualifiedName~CommanderSessionBookmarkSlotTests|FullyQualifiedName~CommanderSessionPaletteOwnershipTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/fault-green.cobertura.xml"
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~CommanderSelectionHostTests|FullyQualifiedName~PaneCountsLineTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneRead.cs src/NeNeCommander.Application/Panes/PaneSession.cs tests/NeNeCommander.Application.Tests/PaneDescendantRevealTests.cs tests/NeNeCommander.Application.Tests/PaneReadReentryTests.cs
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneRead.cs' --test-case-filter 'FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneSessionNavigationStateTests|FullyQualifiedName~PaneSessionAbandonmentTests|FullyQualifiedName~PaneReadReentryTests' --break-at 95 --output "$d/reentry-mutation02" --skip-version-check
Pop-Location
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PaneReadReentryTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/PaneReadReentryTests.cs
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate "['**/Panes/PaneRead.cs{1603..1734}','**/Panes/PaneRead.cs{2735..2771}']" --test-case-filter 'FullyQualifiedName~AbandonWhenProviderIsPendingReleasesCallerBeforeCancellation|FullyQualifiedName~TryClaimOutcomeWhenReadCompletedGivesTaskToCaller|FullyQualifiedName~AbandonWhenFaultIsUnclaimedReportsItOnce|FullyQualifiedName~HandleAsyncWhenFaultReachedCallerBeforeReleaseDoesNotReportItTwice' --break-at 95 --output "$d/reentry-mutation03" --skip-version-check
Pop-Location
git diff --check
git diff --cached --check
~~~

- reentry-red failed both cases. reentry-green passed 3/3. With both
  rollback cases added, reentry-app passed 139/139 and reentry-picker
  passed 28/28. reentry-mutation1 on PaneRead scored 100% with 10 killed,
  1 timeout (removal of abandonment completion), 3 compile errors and
  6 ignored. No assertion yet proved completion before token callbacks.
- fault-red failed the two new cases out of four. Split the unclaimed
  case into both release orders. fault-green passed 142/142, fault-picker
  28/28. reentry-format exited 0 with the prior workspace load warning.
  reentry-mutation2 scored 100% with 14 killed, four timeouts (lines
  35, 37, 40 and 69), 5 compile errors and 9 ignored. Inspect exited 1,
  17,294 unresolved invocations. Compare-Object on serialized findings
  in reentry-inspect-result.json and inspect-result03.json found the same
  13 previous findings. No changed file in that list.
- The first PowerShell rg glob for Pane*Tests.cs failed as a literal path.
  Use rg -g 'Pane*Tests.cs' to inspect existing completion assertions.
  Add direct claim and cancellation-order assertions, checking the
  abandonment task inside the provider token callback. Only the test
  fixture changed. No exclusion or threshold changed.
- reentry-direct passed 7/7 and reentry-format2 exited 0 with the same
  warning. reentry-mutation3 used the previous record's array syntax
  with two character spans. No mutants selected, exit 0, no usable
  score. The first web lookup read the wrong response field. Recheck
  the [Stryker CLI configuration](https://stryker-mutator.io/docs/stryker-net/configuration/)
  and supply each span separately. reentry-mutation4 exercised all four,
  killing two with two timeouts (35 and 40). The included session-level
  fault case can wait indefinitely when the claim is denied. Keep its
  passing normal proof and isolate the two synchronous checks for those
  four mutants. Inspect after the test additions again returned 1 with
  the same 13 serialized findings and 17,301 unresolved invocations.

- reentry-mutation5 used only the direct claim and cancellation-order
  tests. All four selected mutants were killed, none timed out. Together
  with the unchanged 14 kills in reentry-mutation2 all 18 scored mutations
  have direct failure evidence. Preserve both reports independently.
  The probe for the report just before process exit found no file yet.
  Read the completed reports/mutation-report.json after exit.

~~~powershell
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneRead.cs{1603..1734}' --mutate '**/Panes/PaneRead.cs{2735..2771}' --test-case-filter 'FullyQualifiedName~AbandonWhenProviderIsPendingReleasesCallerBeforeCancellation|FullyQualifiedName~TryClaimOutcomeWhenReadCompletedGivesTaskToCaller|FullyQualifiedName~AbandonWhenFaultIsUnclaimedReportsItOnce|FullyQualifiedName~HandleAsyncWhenFaultReachedCallerBeforeReleaseDoesNotReportItTwice' --break-at 95 --output "$d/reentry-mutation04" --skip-version-check
Pop-Location
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneRead.cs{1603..1734}' --mutate '**/Panes/PaneRead.cs{2735..2771}' --test-case-filter 'FullyQualifiedName~AbandonWhenProviderIsPendingReleasesCallerBeforeCancellation|FullyQualifiedName~TryClaimOutcomeWhenReadCompletedGivesTaskToCaller' --break-at 95 --output "$d/reentry-mutation05" --skip-version-check
Pop-Location
git add -- src/NeNeCommander.Application/Panes/PaneRead.cs src/NeNeCommander.Application/Panes/PaneSession.cs tests/NeNeCommander.Application.Tests/PaneDescendantRevealTests.cs tests/NeNeCommander.Application.Tests/PaneReadReentryTests.cs docs/COMMAND_MODEL.md docs/PROJECT_STATE.md docs/SECURITY_MODEL.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git commit -m "fix(search): 読み取り開始時の再入と中断後のエラー通知を正す (#536)"
~~~

### QLT-008 review for the owned read

fault-green.cobertura.xml shows 100% line and 13/14 branch outcomes on
PaneRead. The defensive nullable provider access in ReportUnclaimedFault
can only be reached after task registration or a completed task match.
PaneSession covers 96.91% of lines and 88.68% of branches in this selection.
The missing owner throw is defensive because loading and reader are
published together. The new rollback paths execute with and without
a superseding read. The unhit focus refusal retains the unchanged picker
test for missing targets. Pointer, refresh and activation branches outside the
change do not establish additional read ownership. This is focused
evidence. The shared desktop, native input, design and broader gates
remain outside this result. Retain the unfinished worktree and evidence.

## December 25 — bind the parent listing to the selected descendant

The normal reentry-commit hook passed 112 rules, commit security with
28 registered cases and the subject convention. Fetch the issue branch,
compare its prior revision and the draft, then push 80b98a540511b2775ddeb25b4bed545d1e187574.
The remote ref and draft head matched. Update the existing body with the
reentry, run14 and pending containment results. Read back and compare the
entire trimmed body. No change to main, readiness or release status.

### Boundary and evidence

The initial and final selection checks alone cannot protect the intervening
directory I/O. In an owned NTFS directory the original file remained in
the renamed parent. A junction at the former parent name pointed to it.
After successful initial verification the old direct reader returned a
DirectoryReadSucceeded through the junction (parent-red02). This demonstrates
a read before final validation, even though a persistent substitution would
prevent pane publication.

Keep IDirectoryReadPort, the local scheduler and WindowsDirectoryReadOperation
as the sole direct listing mechanism. DirectoryReadRequest is a closed choice.
Ordinary location requests retain the existing path behavior. The descendant
case derives its location from the exact entry, rejects an inconsistent
navigation target before I/O, and carries the same evidence as the final check.
Use WindowsDescendantAccess with fixed-only probes for both checks and listing.
Hold the no-follow root, parent and target and verify the root and target IDs
before reading. Open directory-list access relative to the held chain, match
the expected parent object, and revalidate before reporting results. No
path-only fallback or file-content read. The final application check is still
required because handles are released before the pane consumes the result.

The walk and direct listing decode the same WindowsDirectoryPage. Keep the
existing 64 KiB native buffer and bounds. The held direct listing preserves
ordinary metadata, hidden entries, and junction entries without descending.
Check the field order and byte units against Microsoft's
[FILE_ID_EXTD_DIR_INFO](https://learn.microsoft.com/en-us/windows/win32/api/winbase/ns-winbase-file_id_extd_dir_info)
and [GetFileInformationByHandleEx](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-getfileinformationbyhandleex).
Read last-write and end-of-file at offsets 24 and 40. Missing or invalid
times and invalid sizes become unknown. No new native import or dependency.
No atomic snapshot or protection after the last verification is claimed.

### Commands and observations

Use the existing worktree and $d above. TEMP and TMP below are process-local
to Windows fixture runs. Use the unmodified repository thresholds. Commands
below omit timing and Tee-Object wrappers. The named logs and JSON times
remain under $d, together with Cobertura XML and individual mutation reports.

~~~powershell
git fetch origin docs/536-search-design
git rev-parse FETCH_HEAD
gh pr view 613 --repo $repo --json isDraft,state,headRefOid,body
git push -u origin HEAD:refs/heads/docs/536-search-design
git ls-remote origin refs/heads/docs/536-search-design
$body | gh pr edit 613 --repo $repo --body-file -
gh pr view 613 --repo $repo --json isDraft,state,headRefOid,body
$tempRoot=Join-Path $d 'fixtures'
[void](New-Item -ItemType Directory -Force -Path $tempRoot)
$env:TEMP=$tempRoot
$env:TMP=$tempRoot;
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantParentReadTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DirectoryReadRequestTests|FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneReadReentryTests|FullyQualifiedName~PaneSessionNavigationStateTests|FullyQualifiedName~PaneSessionAbandonmentTests|FullyQualifiedName~PaneSessionTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/parent-app.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantParentReadTests|FullyQualifiedName~WindowsDescendantSearchTests|FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantPageTests|FullyQualifiedName~WindowsLocalDirectoryReaderTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/parent-green02.cobertura.xml"
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Directories/DirectoryReadRequest.cs' --mutate '**/Directories/DescendantParentReadRequest.cs' --mutate '**/Panes/PaneNavigationAction.cs' --test-case-filter 'FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneSessionNavigationStateTests|FullyQualifiedName~DirectoryReadRequestTests' --break-at 95 --output "$d/parent-app-mutation" --skip-version-check
Pop-Location
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantParentReadTests|FullyQualifiedName~WindowsDescendantSearchTests|FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantPageTests|FullyQualifiedName~WindowsLocalDirectoryReaderTests|FullyQualifiedName~WindowsDirectoryPageTests|FullyQualifiedName~WindowsDirectoryReadOperationTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/parent-more02.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantParentReadTests|FullyQualifiedName~WindowsDescendantSearchTests|FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantPageTests|FullyQualifiedName~WindowsLocalDirectoryReaderTests|FullyQualifiedName~WindowsDirectoryPageTests|FullyQualifiedName~WindowsDirectoryReadOperationTests|FullyQualifiedName~ProviderDirectoryReadPortTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/parent-more03.cobertura.xml"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DirectoryReadRequestTests'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~CommanderSelectionHostTests|FullyQualifiedName~PaneCountsLineTests'
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Directories/DirectoryReadRequest.cs' --mutate '**/Directories/DescendantParentReadRequest.cs' --mutate '**/Panes/PaneNavigationAction.cs' --test-case-filter 'FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneSessionNavigationStateTests|FullyQualifiedName~DirectoryReadRequestTests' --break-at 95 --output "$d/parent-app-mutation02" --skip-version-check
Pop-Location
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Directories/DirectoryReadRequest.cs src/NeNeCommander.Application/Directories/DescendantParentReadRequest.cs src/NeNeCommander.Application/Panes/PaneNavigationAction.cs src/NeNeCommander.Application/Panes/PaneSession.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDirectoryPage.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantAccess.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantParentListing.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantWalk.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantSearchPort.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsLocalDirectoryReader.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantParentReadTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDirectoryPageTests.cs tests/NeNeCommander.Application.Tests/DirectoryReadRequestTests.cs tests/NeNeCommander.Application.Tests/PaneDescendantRevealTests.cs
pwsh -NoProfile -File ./eng/verify-record-closure.ps1 -Mode Product
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/Directories/WindowsDirectoryPage.cs' --mutate '**/Directories/WindowsDescendantAccess.cs' --mutate '**/Directories/WindowsDescendantParentListing.cs' --mutate '**/Directories/WindowsDescendantWalk.cs' --mutate '**/Directories/WindowsDescendantSearchPort.cs' --test-case-filter 'FullyQualifiedName~WindowsDirectoryPageTests|FullyQualifiedName~WindowsDescendantParentReadTests|FullyQualifiedName~WindowsDescendantSearchTests|FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantPageTests' --break-at 90 --output "$d/parent-infra-mutation" --skip-version-check
Pop-Location
~~~

- parent-red stopped on IDE0032. Use an automatic property on the
  reveal action. parent-red02 failed 0/1 as expected. During diff review
  two single-read tests had received assertions intended for the two-read
  case. Correct their placement before execution. parent-app passed 77/77.
- parent-green stopped on IDE0046 in WindowsLocalDirectoryReader. Use an
  exhaustive switch with the qualified request before the ordinary location.
  parent-green02 passed 64/64. The actual listing matched all three direct
  entries and metadata, including the hidden directory and link. A file move
  and directory move after reading prove release on normal and bounded paths.
- parent-app-mutation scored 90.48% (19 killed, two surviving guard deletions
  in DirectoryReadRequest). No threshold change. Add the two null-input
  assertions before boundary rejection. parent-request passed 6/6 and
  parent-picker 28/28. parent-app-mutation02 passed 100% with 21 killed,
  seven compile errors and two ignored. The unchanged reveal still kills
  nine mutants. No timeout, uncovered or surviving mutant in this selection.
- Move direct record projection onto the shared page for targeted malformed
  record, cancellation and timestamp tests. parent-more and parent-more02
  stopped at IDE0046 on consecutive conditions in the injected drive probe.
  Use a switch in the fixture. parent-green and parent-more used their own
  corresponding XML names and stopped before collection. parent-more03
  passed 89/89, including the provider router and the additional probe and
  record cases. Refuse an unqualified path lookup in the held listing tests.
- parent-format returned 2 on 151 line endings in three new files. The
  existing workspace-load warning also appeared. parent-closure passed
  for 208 abstract records and 176 visible closed roots, zero failures.

### Follow-up on coverage and mutation

The first Windows adapter measurement (parent-infra-mutation) was 91.72%
against the existing 90% bar. In the five selected files 155 were killed,
12 survived, 2 had no coverage, 31 failed compilation and 33 were ignored.
No timeouts. The initial table alone did not prove the ordering of two
cancellation observations or the exact next-record bound.

Normalize only the three reported source files to CRLF. Add checks for
cancellation after the root and parent probes, with a missing target so an
unwanted open changes the outcome. Add a cursor test that rejects an offset
exactly equal to the page length before admitting that row. Exercise 641
real direct entries, enough for more than one page. At the exact request
limit the listing must be complete with all expected names, without duplicates.
An independent read-only review of the changed source and fixtures found
the two original concerns addressed and no new major finding in ADR-0103
or FS-011. That review performed no execution.

~~~powershell
foreach ($p in @('src/NeNeCommander.Application/Directories/DescendantParentReadRequest.cs','src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantAccess.cs','tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDirectoryPageTests.cs')) { $file=(Resolve-Path -LiteralPath $p).Path; $text=[IO.File]::ReadAllText($file); [IO.File]::WriteAllText($file,$text.ReplaceLineEndings("`r`n")) };
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantParentReadTests|FullyQualifiedName~WindowsDirectoryPageTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/parent-boundaries02.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Directories/DirectoryReadRequest.cs src/NeNeCommander.Application/Directories/DescendantParentReadRequest.cs src/NeNeCommander.Application/Panes/PaneNavigationAction.cs src/NeNeCommander.Application/Panes/PaneSession.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDirectoryPage.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantAccess.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantParentListing.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantWalk.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantSearchPort.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsLocalDirectoryReader.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantParentReadTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDirectoryPageTests.cs tests/NeNeCommander.Application.Tests/DirectoryReadRequestTests.cs tests/NeNeCommander.Application.Tests/PaneDescendantRevealTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/Directories/WindowsDescendantAccess.cs{1289..1326}' --mutate '**/Directories/WindowsDescendantAccess.cs{1472..1509}' --mutate '**/Directories/WindowsDirectoryPage.cs{2901..2919}' --test-case-filter 'FullyQualifiedName~ReadAsyncWhenCancelledDuringAdmissionStopsBeforeNextOpen|FullyQualifiedName~TryReadWhenNextRecordStartsAtEndOfPageRejectsFirstRecord' --break-at 90 --output "$d/parent-infra-mutation02" --skip-version-check
Pop-Location
~~~

parent-boundaries hit IDE0305 on the generated array, before coverage
collection. Change to a collection expression. parent-boundaries02 passed
21/21 (overlaps the previous selection). Entries matched across pages.

parent-app.cobertura.xml records all lines and branches in the request
factory and reveal. The empty structural override on the new case follows
ADR-0073. Use the closure proof, never a synthetic call. parent-more03
records all lines and branches in the access helper, page, search adapter
and local reader. WindowsDescendantParentListing misses only the explicit
object mismatch between two held opens of the same directory. Changing
an ordinary parent name during this interval is prevented by the lease.
Keep the defense. The walk's existing duplicate-directory, identity mismatch
and unrepresentable path defenses at lines 54, 61 and 113 were not reached.
Neither these measurements nor the owned NTFS fixtures replace native
input, IME, design, final CodeQL and wider integration evidence.

parent-format02 passed with the existing workspace warning. parent-inspect
returned 1 with 17,347 unresolved invocations. Compare-Object matched the
13 serialized findings in parent-inspect-result.json to inspect-result03.json
without any difference. parent-infra-mutation02 selected the three source
spans and killed all four measured mutations, including both removed checks
and the earlier surviving bound change. Keep the full first score and the
narrow rerun separate. Unchanged gaps include four diagnostic strings,
a cancellation check immediately after the target open, redundant before
and after directory checks, and the walk's prior visited-set seed and
pre-read assertion. Retain all defenses. The two uncovered mutations in
the held parent mismatch branch need a different opened object despite
the existing lease. No artificial bypass or exception-message coupling.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Directories/DirectoryReadRequest.cs src/NeNeCommander.Application/Directories/DescendantParentReadRequest.cs src/NeNeCommander.Application/Panes/PaneNavigationAction.cs src/NeNeCommander.Application/Panes/PaneSession.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDirectoryPage.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantAccess.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantParentListing.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantWalk.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantSearchPort.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsLocalDirectoryReader.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantParentReadTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDirectoryPageTests.cs tests/NeNeCommander.Application.Tests/DirectoryReadRequestTests.cs tests/NeNeCommander.Application.Tests/PaneDescendantRevealTests.cs docs/COMMAND_MODEL.md docs/FILESYSTEM_BOUNDARIES.md docs/PROJECT_STATE.md docs/SECURITY_MODEL.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(search): 検索結果の親一覧を確認済みのフォルダーから読み取る (#536)"
~~~

## December 25 — reconcile #564 and review the held-parent candidate

parent-commit passed conformance (112 rules), the 28-case commit security
registration check and message check in 22.782 s. Fetch and compare the
existing branch, push 253bcf13a6eb44024786234b054940460aa73eea and
check the remote and Draft #613. Update the verification paragraph and
compare the returned body. No change to readiness, main or release.

Review the open issues and #564 against the two drafts, the current
checkpoint and main history. The roadmap still described search and the
clipboard as unimplemented. Correct the two pending descriptions and link
the evidence at 09:30 JST. Check the prior timestamp and pending text before
writing and read back the title, body and open state. The checklist stays
at six integrated scopes and two pending. NAS remains conditional. See
roadmap-before.json and roadmap-after.json. The unattended continuation
trial on the inherited runner could not see the working tree or Git.
The first run paused the schedule. Verify the paused state and continue
locally. No remote runner evidence is used for this review.

~~~powershell
$repo='hideyukiMORI/NeNeCommander'
git fetch origin docs/536-search-design
git push -u origin HEAD:refs/heads/docs/536-search-design
git ls-remote origin refs/heads/docs/536-search-design
gh pr view 613 --repo $repo --json state,isDraft,headRefOid,body
$body | gh pr edit 613 --repo $repo --body-file -
gh issue view 564 --repo $repo --json body,state,updatedAt,title
$body | gh issue edit 564 --repo $repo --body-file -
gh issue view 564 --repo $repo --json body,state,updatedAt,title
~~~

Use the run14 tool, source, configuration and command lines above with
output suffixes 15 and 16 in D:/NeNeCommander/outputs/issue-536-20261225.
Both runs use the same clean 253bcf1. Check the tracked C# paths against
decoded SARIF artifact URIs, embedded contents, rule/path/line/message
sets and diagnostic descriptors, locations and text. Handle summary
messages without locations. Compare against run14, the last accepted run.

- Run15 creation 536.578 s, analysis 256.120 s, locked restore 4.099 s,
  all exit 0. Reject this result. 3,029 artifacts include 1,123 generated
  record-closure specimens alongside 1,906 tracked files. The diagnostic
  comparison returned 3,906 differences despite identical findings.
  SHA-256 4D5EFAC363ED3E15BA46C717FF4F1313777184D10679AA9A82E4A82C5C97055A.
  No upload. A clean Git status alone did not establish the input set.
- Confirm the absolute source and destination, no tracked entries, links,
  nested directories or conflicting destination. All 2,842 files were
  from this Product proof at 09:14:19–39 (1,123 cs, 1,123 txt, 595 dll,
  one json). Preserve the directory outside the source root and verify
  the count before creating run16. No query change or path exclusion.

~~~powershell
git ls-files -- artifacts/record-closure/Product
Get-ChildItem -LiteralPath artifacts/record-closure/Product -Force
Move-Item -LiteralPath 'D:\NeNeCommander\worktrees\issue-536-search-design\artifacts\record-closure\Product' -Destination 'D:/NeNeCommander/outputs/issue-536-20261225/record-closure-Product'
git ls-files -- '*.cs'
git diff --name-only d29239f HEAD -- '*.cs'
git diff --name-only d29239f HEAD -- .github/codeql
Get-FileHash "$d/codeql-results-16.sarif"
~~~

Run16 creation 241.980 s, analysis 268.069 s, locked restore 3.187 s,
all exit 0. The restore logger initially reused the run15 timing name.
Preserve the run15 timing before the run16 restore, keep the raw run16
timing, correct the unit field in a separate copy and restore run15's
original file. Both restore logs have separate names. Six internal
--no-dependencies restores failed in each CodeQL creation as in run14.
All ten project assets point back to the regular package folder after
locked restore. The 121 compilation errors, 20 affected-file summaries
and 317 extraction messages are unchanged from run14. No such diagnostic
is located in the 16 changed C# files. This remains limited buildless
analysis. All 1,906 paths match, with no inline source. Run16 SHA-256
9DE9C82FE7BCD06D4E2D8B80509AF1612CCDC9D5AF1E78EE2DED198395798C53.

Use the run14 upload and paginated readback commands above for run16,
substituting this digest and the full parent-commit revision after
checking clean status, branch, repository URL and draft head.
Receipt 4fd08024-fffc-11f1-89be-1809231e9da3 complete. Analysis
2483694308, /language:csharp, 164 rules, no service errors or warnings.
All seven findings and all seven open alert numbers, locations and
messages match run14. Every open instance names the intended candidate.

Review under ADR-0102 against the per-query dispositions from run10.
No change in the six finding files or query configuration. PaneRead
claims or forwards a provider fault once. It cannot prevent synchronous
Stop through AsyncWorkOwner.CompleteRun during retirement (#162, #163),
and it preserves the original exception for reference-based deduplication
(#170). Directory handles and the decoded page introduce no pixel lease
transfer (#166), fixture generation (#168, #171) or menu tag conversion
(#169). Raw open 7, reviewed nondefect 7, fixed awaiting reanalysis 0,
unresolved 0. No suppression, dismissal or new exception. Candidate only.
Physical input, IME, focus, design and broader acceptance remain open.

~~~powershell
git diff --check
git add -- docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "docs(search): 親一覧の再解析と生成物を除いた検証結果を記録する (#536)"
~~~

Review this documentation change by diff. Reuse the C# proof. No product
test, full CI, merge or worktree cleanup for this record.

## December 25 — distinguish the descendant picker instructions

The run16 documentation commit 5e287c7 passed commit checks (112 rules,
28 security registrations, message check). Push and compare the existing
branch and Draft #613, update its verification and outstanding analysis
paragraphs and read back the body. No readiness change.

The picker always rendered SelectionPickerScope. Its English text invited
the user to open a result and all three versions denied recursive search.
The descendant source walks below the captured folder and reveals an item
without launching it. Its only Enter and filter instructions followed an
unbounded path in a single ellipsized line. Preserve the canonical source,
commands, visibility, ranking, preview, reveal, cancellation and tokens.
Use the existing immutable SelectionPickerProjection to choose one scope
per surface. The wrapping text and the query's automation HelpText use the
same localized sentence. Keep the path and tooltip separate. No extra row
announcements or live region. The fixed local NTFS caption expresses a
requirement even when the provider refuses. Other sources keep the prior
scope. See [keyboard behavior](../KEYBOARD_MODEL.md#explicit-descendant-source-adr-0103).

### Design consultation

Check the December 8 handoff and published Canvas receipt. The saved index
is under canvas/project, not directly under canvas. Inspect the local
synthetic boards as text only. The initial case-insensitive Enter search
also matched CSS center. No rendered observation follows from this.
The installed plugin is synchronized. The normal cache lookup did not
find its directory. Verify its qualified skills and CLI options.

~~~powershell
claude plugin list
claude --help
$plugin = Get-ChildItem -Path "$HOME/.claude/plugins/synced/*/design~*" -Directory
claude --permission-mode auto --tools default --no-chrome --plugin-dir $plugin.FullName $brief
claude --permission-mode default --tools 'Skill,ToolSearch' --disallowedTools 'Bash,PowerShell,Read,Write,Edit,NotebookEdit,WebFetch,WebSearch,Agent,mcp__claude-artifacts__publish_files,mcp__claude-artifacts__create_from_type' --no-chrome --plugin-dir $plugin.FullName $brief
~~~

In $d/design-review the initial interactive invocation stopped at folder
trust. Automatic approval rejected granting execution without further
confirmation. Escape exited. No trust setting changed. In the previous
dedicated design directory use a terminal with shell and file access
disabled and the read-only brief. Both design:design-handoff and
design:design-critique loaded. Authorize a single read of the intended
[private Canvas](https://claude.ai/artifact/7NBsXh8uRr84eb7HJqPwcQ).
The consultation reported access denied. No version check, new Canvas,
render, edit, publication or consent change. Use only the synthetic
scenario and prior six-board summary for advice. The follow-up clarified
focus versus changing selection marks. Adopt the separate instruction
and matching query help. Defer new status events, path rendering and
layout ideas. The CLI exited normally. See design-review/request.txt,
readonly-brief.txt and advice-receipt.json. No repository material sent.

### Focused verification

~~~powershell
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~ScopeWhenSearchingDescendantsDescribesRevealOnlyAsync'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionSourcePresenterTests|FullyQualifiedName~SelectionSourceConnectionTests|FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~SelectionPickerProjectionTests|FullyQualifiedName~SelectionPickerViewStateTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/scope.cobertura.xml"
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Presentation.WinUI/Selection/SelectionPickerProjection.cs src/NeNeCommander.App/Views/SelectionPickerView.cs tests/NeNeCommander.Presentation.WinUI.Tests/SelectionSourcePresenterTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
dotnet restore "$d/scope-source/App/NeNeCommander.App.csproj" --locked-mode -p:Configuration=Release "-p:EvidenceOutput=$d/scope-build" -nr:false
dotnet build "$d/scope-source/App/NeNeCommander.App.csproj" -c Release --no-restore "-p:EvidenceOutput=$d/scope-build" -nr:false
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~ScopeWhenSearchingDescendantsDescribesRevealOnlyAsync|FullyQualifiedName~OpenWhenProviderUnavailablePublishesLocalizedRefusalAsync'
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
dotnet build "$d/scope-source/App/NeNeCommander.App.csproj" -c Release --no-restore "-p:EvidenceOutput=$d/scope-build" -nr:false
~~~

scope-red reproduced the missing Enter explanation in all three languages
with the old shared key behind the new property. scope-green passed 34/34,
including 180-character folder names, reversion to visible items, menus,
descendant handling and view state. The filter also named a nonexistent
standalone SelectionPickerProjectionTests class. The new tests exercise
the projection through SelectionSourcePresenterTests. All lines and
branches reported for Scope in scope.cobertura.xml ran. scope-format
passed with the prior workspace warning. scope-inspect returned 1. Its
13 serialized findings match inspect-result03.json without differences,
17,359 unresolved invocations. No suppression. scope-build passed cleanly.

Use the December 12 issue-536-tree-20261212/source offscreen probe as
a harness only. Retain the probe project and lock file. Copy current App
inputs, substitute the startup call and bind the current Release libraries.
Confirm 202 App files match and all four dependency DLLs match the product
output. Use a fresh D fixture with a long path, alpha.txt and folder/alpha.txt,
a real descendant reader and scripted operations, settings, panes and launcher.
The process moves its own window offscreen before Show(false), dispatches
the source directly, changes the query on that control and uses mapped
Escape. No input injection, clipboard, Explorer, user settings or file launch.

scope-probe-restore passed. scope-probe-build first failed CS8618 on the
probe's language field, then WMC1509 and cascading XAML errors. Initialize
the fixture language to System before applying the explicit argument.
scope-probe-build02 passed. The first three runs passed 19 checks per
locale. Review of the unsupported-provider route then showed the heading
must not imply that the displayed location was already qualified. Make
the requirement explicit. scope-limits passed 4/4. scope-build02 and
scope-probe-build03 succeeded with zero warnings and zero errors.

| Final receipt | Checks | Instruction height (DIP) | List height (DIP) |
| --- | ---: | ---: | ---: |
| scope-ja-JP-02.json | 19/19 | 37.24 | 104.00 |
| scope-en-US-02.json | 19/19 | 37.24 | 104.00 |
| scope-zh-Hans-02.json | 19/19 | 18.62 | 113.60 |

At 800 by 600 and 125% scaling the path trims with the complete tooltip.
Instructions fit above the query and list. The query peer's help matches
the full text in both the descendant and subsequent bookmark picker.
No preview calls or reported defects. The first combined receipt write
failed before creating files due to nested quoting. Save the design
receipt separately and quote the probe command text literally. See
scope-preparation.txt for preparation, repair, launches and waits,
scope-*.json.run for timing and scope-*.json.trace for observations.
Retain the original 01 receipts. The measurement is not actual screen
reader, physical input, IME, design or broader layout acceptance. Run16
predates these presentation inputs. No change to trust boundaries, full
CI, readiness or release.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Presentation.WinUI/Selection/SelectionPickerProjection.cs src/NeNeCommander.App/Views/SelectionPickerView.cs src/NeNeCommander.App/Views/CommanderWindow.xaml tests/NeNeCommander.Presentation.WinUI.Tests/SelectionSourcePresenterTests.cs src/NeNeCommander.App/Resources/en-US/Resources.resw src/NeNeCommander.App/Resources/ja-JP/Resources.resw src/NeNeCommander.App/Resources/zh-Hans/Resources.resw docs/KEYBOARD_MODEL.md docs/PROJECT_STATE.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(search): 配下検索の操作説明を検索元に合わせて表示と読み上げに使う (#536)"
~~~

## December 25 — pending reveal and Escape feedback

c3e31d7 passed the 112-rule, 28-registration and message checks. Fetch and
compare before pushing, then verify the remote ref, draft head and body as
above. Keep #613 blocked. The offscreen test for the previous unit cancelled
an open picker. It did not cover the later pending phase after Enter.

Reuse the offscreen source under a separate pending-source directory.
Keep the real descendant capture of the two alpha.txt paths. Hold only
IsCurrentAsync with a test completion source. Select the nested row and
use the existing Enter and Escape mapper directly. Do not force rendering
from the probe. Inspect text in the native status control while validation
is still held, then release it. See pending-preparation.txt for the
complete setup, timings wrapper, changes, builds and run commands.

- pending-restore and pending-build passed. pending-ja-JP-red failed
  exactly the not-preview check. SelectionPreviewAbsent, no preview read
  and a visible message claiming to wait for a preview to close.
- SelectionQueryPresenter.Status now presents the exact observation and
  uses a localized preparation message for PendingSelectionAction from
  Descendants. Retain preview drain text for other sources, the existing
  cancellation resource and the canonical ordinary query presenter.
  pending-tests passed 25/25. The first status measurement missed the
  ordinary query fallback. Exercise the unavailable-provider case through
  Status in the next selection.
- pending-app and pending-build02 passed. pending-ja-JP-02 then confirmed
  the new message but failed cancel-visible. A dispatcher yield after
  Escape still showed preparation despite SelectionCancelling. The late
  true answer caused no read or launch. The session transition was correct.
  pending-render-red failed the callback assertion before releasing that
  answer. No cancelling snapshot had reached the view.
- Return the existing render task from CancelPendingAsync after cancellation
  instead of immediately completing the interrupt. The same AsyncWorkOwner
  retains any pending paint. No extra input route, refresh loop, wait for
  the provider or change to file admission. Confirm that a second Escape
  cannot displace a held interrupt. Check a late paint failure after the
  main submission closes, including exactly one observation retaining the
  original exception and no launch.

~~~powershell
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~SelectionPickerViewStateTests|FullyQualifiedName~SelectionQueryPresenterTests|FullyQualifiedName~SelectionDrainStateTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/pending.cobertura.xml"
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SubmitWhenValidationIsHeldShowsRevealUntilCancelledAsync'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~SelectionPickerViewStateTests|FullyQualifiedName~SelectionQueryPresenterTests|FullyQualifiedName~SelectionDrainStateTests|FullyQualifiedName~CommanderSelectionHostTests|FullyQualifiedName~SelectionOrdinaryDispatchTests|FullyQualifiedName~SelectionCancellationPublicationTests|FullyQualifiedName~SelectionPublicationBoundaryTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/pending-render.cobertura.xml"
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~EscapeWhenPendingPaintOutlivesSubmissionRetainsItsDefectAsync'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.App/Views/SelectionPickerView.cs src/NeNeCommander.Presentation.WinUI/Selection/SelectionQueryPresenter.cs tests/NeNeCommander.Presentation.WinUI.Tests/DescendantPickerTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/SelectionPickerViewStateTests.cs src/NeNeCommander.Presentation.WinUI/Selection/SelectionActionCoordinator.cs tests/NeNeCommander.Presentation.WinUI.Tests/SelectionCancellationPublicationTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Presentation.WinUI.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Presentation.WinUI.csproj --mutate '**/Selection/SelectionQueryPresenter.cs{287..951}' --mutate '**/Selection/SelectionActionCoordinator.cs{3804..4092}' --test-case-filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~SelectionCancellationPublicationTests|FullyQualifiedName~SelectionPickerViewStateTests' --break-at 90 --output "$d/pending-mutation" --skip-version-check
Pop-Location
~~~

pending-render-green passed 58/58. The changed Status and
CancelPendingAsync methods reached all reported lines and branches in
pending-render.cobertura.xml. pending-held passed 1/1. Both final Release
builds passed (pending-app02, pending-build03). Compare the same 202 App
inputs and four inward DLLs as the earlier scope test. All match.
The three pending-*-03.json receipts pass 13/13 each (ja-JP, en-US,
zh-Hans). Each shows preparation first and cancellation before the held
positive result. No launcher call, preview, new pane read or defect.
The direct mapper and trial window are not physical keyboard or IME proof.

pending-format returned 0 with the existing workspace-load warning.
pending-inspect returned 1 with 17,382 unresolved invocations. Compare the
serialized findings in pending-inspect-result.json with inspect-result03.json.
All 13 match. The later test-only guard additions add two statements to a
short helper. No complexity exemption. pending-mutation scored 71.43%
against 90% (five killed, two survived). In the two files, 14 compile
errors and 139 ignored outside scoring. The surviving edits removed
Status's argument guards at lines 12 and 13. Test the actual pending
observation and the null observation separately for ArgumentNullException.
pending-guards initially failed CS0246 for a missing System import, before
Stryker could start. Correct the import. pending-guards02 passed 1/1.

~~~powershell
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SubmitWhenValidationIsHeldShowsRevealUntilCancelledAsync'
Push-Location tests/NeNeCommander.Presentation.WinUI.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Presentation.WinUI.csproj --mutate '**/Selection/SelectionQueryPresenter.cs{287..951}' --mutate '**/Selection/SelectionActionCoordinator.cs{3804..4092}' --test-case-filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~SelectionCancellationPublicationTests|FullyQualifiedName~SelectionPickerViewStateTests' --break-at 90 --output "$d/pending-mutation02" --skip-version-check
Pop-Location
~~~

pending-mutation02 scored 100% (7/7 killed) on those same spans with
the same tests selected, 90% bar and compile/ignore counts. No timeout
or uncovered mutation in that selection. No class-wide claim.

~~~powershell
git diff --check
git add -- src/NeNeCommander.App/Views/SelectionPickerView.cs src/NeNeCommander.Presentation.WinUI/Selection/SelectionQueryPresenter.cs tests/NeNeCommander.Presentation.WinUI.Tests/DescendantPickerTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/SelectionPickerViewStateTests.cs src/NeNeCommander.App/Resources/en-US/Resources.resw src/NeNeCommander.App/Resources/ja-JP/Resources.resw src/NeNeCommander.App/Resources/zh-Hans/Resources.resw src/NeNeCommander.Presentation.WinUI/Selection/SelectionActionCoordinator.cs tests/NeNeCommander.Presentation.WinUI.Tests/SelectionCancellationPublicationTests.cs docs/PROJECT_STATE.md docs/KEYBOARD_MODEL.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(search): 照合待ちとEscによる取消中の状態を正しく表示する (#536)"
~~~

Keep this candidate in draft. Run16 predates both instruction and
cancellation changes. No native input, design acceptance, merge, release
or completed-work cleanup.

## December 25 — search text and cancellation candidate analysis

The ea69009 commit passed the normal checks (112 conformance rules,
28 registered adversarial cases, message check, 28.238 s). Fast-forward
push, remote ref comparison and Draft #613 body readback succeeded.
A separate attempt to check browser availability for design review at
10:15 JST failed at both browser selection and inventory with “The browser
access host is unavailable”. No browser tab, shared desktop input or
Canvas change. The design limitation above remains.

~~~powershell
git fetch origin docs/536-search-design
git push -u origin HEAD:refs/heads/docs/536-search-design
git ls-remote origin refs/heads/docs/536-search-design
gh pr view 613 --repo $repo --json isDraft,state,headRefOid,body
$body | gh pr edit 613 --repo $repo --body-file -
$rev='ea69009ee82ebc2742cdb52f42afd88e06e7ad19'
& $tool database create "$d/codeql-database-17" --language=csharp --build-mode=none "--source-root=D:/NeNeCommander/worktrees/issue-536-search-design" --codescanning-config=.github/codeql/codeql-config.yml --threads=2 --ram=4096
& $tool database analyze "$d/codeql-database-17" codeql/csharp-queries:codeql-suites/csharp-security-and-quality.qls --format=sarif-latest "--output=$d/codeql-results-17.sarif" --sarif-category=/language:csharp --threads=2 --ram=4096
dotnet restore NeNeCommander.slnx -p:Configuration=Release --locked-mode -nr:false
git ls-files -- '*.cs'
git diff --name-only 253bcf1 HEAD -- '*.cs'
git diff --name-only 253bcf1 HEAD -- .github/codeql
Get-FileHash "$d/codeql-results-17.sarif"
~~~

Reuse the tool and evidence directory defined for run14. Run17 took
351.198 s for creation, 297.794 s for analysis and 3.948 s for locked
restore. All exited 0. All ten assets files returned to the regular package
folder. Six internal no-dependencies restore errors remain. The buildless
diagnostics match run16 by kind, location and message (121 compilation,
20 affected-file summaries, 317 extraction messages). None names one of
the eight changed C# files. All 1,906 tracked paths match the SARIF
artifacts, with no inline source. This remains limited buildless proof.

Use the run14 upload and paginated analyses/alerts readback commands for
run17 on this revision with SHA-256
245E0EC8563B555D855960F46FBFF5234B56380EDCF80974646BD067F7C23482.
Check the clean branch, origin, exact draft head and digest before upload.
Receipt 35c09984-0002-11f2-9093-b8d188e815e0 complete. Analysis
2483833881, /language:csharp, 164 rules, no service warning or error.
All seven open instances point at ea69009 on the expected branch. Alert
numbers, rule IDs, paths, lines and messages match run16.

Recheck the run10 locations and dispositions under ADR-0102. No source
change in the six finding files or query configuration.

- #162 and #163. Escape can now publish a render callback while validation
  drains. Ordinary or interrupt retirement can still synchronously stop
  admission during CompleteRun. The second checks remain necessary.
- #170. The new render callback can fault. The held-callback test above
  exercises the fault path. Reference comparisons still need the list as
  it grows to preserve independent defects in order.
- #166. Query text, automation help and status changes transfer no pixel
  ownership. The success lease still belongs to the constructed image.
- #169. Changing picker instructions leaves the five typed menu entries
  and the single capture of each accepted tag intact.
- #168 and #171. Neither bounded compression nor fixed-length path test
  data or construction changed.

Raw open 7, reviewed nondefect 7, fixed awaiting reanalysis 0, unresolved
0. No dismissal or suppression. No release, full gate, native acceptance
or integration claim. Select only text and diff review for this record.

~~~powershell
git diff --check
git add -- docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "docs(search): 取消表示までの解析結果と残る検証範囲を記録する (#536)"
~~~

## December 25 — report the actual cause of incomplete descendant capture

Documentation commit 2f644d4 passed normal checks (112 rules, 28
registered cases and message convention, 57.827 s). The guarded fetch,
fast-forward push, ls-remote and Draft #613 readback above confirmed
the revision and body. Run17 still applies to that documentation commit.
The code below needs a fresh candidate analysis before acceptance.

ADR-0103 requires one closed reason without partial names. Reuse
FileSystemPath.Child exactly once. It already distinguishes TooLong.
Preserve that reason as TraversalLimit before retention. Keep exclusion
and observation counting ahead of parsing. Leave malformed names as
TraversalFailed. The full-path parser handles at most 32,767 UTF-16
units independently of the accumulated relative path budget.

Use the Windows directory page test seam and an owned NTFS root. Supply
one valid row first and the boundary case on a separate synthetic page.
The long name is parser input only. It establishes no native component
length claim. At one unit over, no candidate including the earlier row
may escape and no next page may be read. Verify the pending query can
change before refusal, the latest query retains the actual reason,
the three catalogs resolve the respective keys and no validation starts.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-536-20261225'
$tempRoot=Join-Path $d 'fixtures'
[void](New-Item -ItemType Directory -Force -Path $tempRoot)
$env:TEMP=$tempRoot
$env:TMP=$tempRoot;
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~CaptureWhenFullPathReachesLimitDistinguishesMalformedName'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantPageTests|FullyQualifiedName~WindowsDescendantSearchTests|FullyQualifiedName~WindowsDescendantWalkTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/path-boundary.cobertura.xml"
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~OpenWhenCaptureRefusesDistinguishesLimitFromReadErrorsAsync|FullyQualifiedName~OpenWhenProviderUnavailablePublishesLocalizedRefusalAsync' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/path-notice.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantWalk.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantPageTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/DescendantPickerTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
~~~

path-boundary-red failed exactly the over-limit row (1/3). Exact length
and malformed name already passed. path-boundary-green passed 43/43.
path-notice passed 4/4, including unavailable provider. Coverage reaches
all 18 selected line records and branches of Observe in this intermediate
version. In the presenter lines 52–54 have both outcomes. Line 55 takes
the traversal limit arm. Its other edge continues into the unrelated
ranking limits. Keep those existing tests. path-format exited 0 with
the known workspace warning. path-inspect exited 1 (17,398 unresolved
invocations). Compare path-inspect-result.json to inspect-result03.json.
One new finding, Observe cognitive complexity 11 against 10. Separate
visibility and counting from child validation and budget charging.

A second loss occurs at the Windows port. WindowsFileIdentifier attaches
an HRESULT. WindowsTransferEntryOpen wraps the native error. Check
[Win32 error 206](https://learn.microsoft.com/en-us/windows/win32/debug/system-error-codes--0-499-)
and the [managed length exception](https://learn.microsoft.com/en-us/dotnet/api/system.io.pathtoolongexception).
Use the existing capture catch and status vocabulary for both forms.
Preserve access denied in both forms. WindowsTransferHeldEntry.ReadAdmitted
reports UnsupportedLocation when the observed file system is not NTFS.
Only that specific refusal maps to TraversalUnsupported. Preserve failure
for special attributes, a changed drive and unclassified I/O errors.
No new path admission, transfer rule, retry or native call.

~~~powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~CaptureAsyncWhenNativeFailureHasKnownCausePublishesOnlyThatRefusalAsync'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantPageTests|FullyQualifiedName~WindowsDescendantSearchTests|FullyQualifiedName~WindowsDescendantWalkTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/path-native.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantWalk.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantPageTests.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantSearchPort.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantSearchTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/Directories/WindowsDescendantWalk.cs{3705..5255}' --mutate '**/Directories/WindowsDescendantSearchPort.cs{2623..3583}' --test-case-filter 'FullyQualifiedName~WindowsDescendantPageTests|FullyQualifiedName~WindowsDescendantSearchTests|FullyQualifiedName~WindowsDescendantWalkTests' --break-at 90 --output "$d/path-mutation" --skip-version-check
Pop-Location
~~~

Inject exceptions through the drive probe to test translation independently
of hardware. path-native-red failed 4/8 (PathTooLongException, HRESULT,
wrapped native length and unsupported location). The first edit helper
lacked the port path while the prior command ran. No source edit from
that invocation. An initial lookup for the drive rejection class in
Drives found nothing. Locate it under FileOperations. Intermediate log
lookups that preceded file creation use the completed files below.

path-native-green and green02 both stopped before tests on IDE0046,
first at the exclusion check and then at the preceding count check.
Keep the named attribute read after the budget guard and use the
conditional expression for exclusion. path-native-green03 passed 51/51
in 16.317 s. All 30 line records and reported branches of the selected
Observe, ObserveChild and IOException handling spans in path-native.cobertura.xml
ran. path-format02 passed with the same workspace warning. path-inspect02
exited 1 (17,400 unresolved invocations). Compare serialized findings
in path-inspect02-result.json against inspect-result03.json. Exactly the
same 13 pre-existing findings remain. No new finding or waiver.
Observe now measures 5 and ObserveChild 7. path-mutation scored 100% on
the selected spans against the Windows 90% bar. All 27 were killed
directly (4 port, 23 walk). No timeout or survivor. In the two files
22 compile errors and 70 ignored remain outside scoring. This is a
scoped measurement, with no change to the protected thresholds.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantSearchPort.cs src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantWalk.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantPageTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantSearchTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/DescendantPickerTests.cs docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(search): パス長の上限と非対応の検索元を読取失敗から区別する (#536)"
~~~

Keep Draft #613 pending candidate review, dedicated input, IME, design
and the wider acceptance evidence. No desktop or clipboard interaction.

## December 25 — recheck abf2f47 and claim each walk before calling its provider

The path commit abf2f47 passed 112 rules, registration of 28 adversarial
cases and message checks in 30.006 s. The same guarded fast-forward push
and Draft #613 remote ref and body comparison matched. No generated C#
under artifacts. Reuse the run17 creation, evaluation, locked restore,
comparison, upload and paginated readback commands above for run18,
substituting the following inputs and comparing against run17.

~~~powershell
$rev='abf2f479c15cc9bfc941b2141a4b528331565774'
git diff --name-only ea69009 HEAD -- '*.cs'
Get-FileHash "$d/codeql-results-18.sarif"
~~~

Run18 creation 390.506 s, analysis 283.829 s, locked restore 3.278 s,
exit 0. Ten regular package roots restored. Six internal no-dependencies
restores failed as before. All 1,906 C# paths match, no inline contents.
The 121 compilation diagnostics, 20 affected-file summaries and 317
extraction messages match run17 by type, location and message. No such
diagnostic on the five changed files. SARIF SHA-256
BE354C9BC910CF639115CE827BD75273EAA13F4B59AEC6F14BA15D7CA283F855.
Receipt 77fae8b4-0006-11f2-8e21-3e8a078bb7c9 complete. Analysis
2483923635, /language:csharp, 164 rules, no service error or warning.
All seven open instances match this commit and ref. No changed rule,
location, message or alert number.

Recheck the ADR-0102 run10 locations and run17 reasoning. The new
refusal cases leave the reentrant run and interrupt guards (#162, #163)
and exception identity checks (#170) unchanged. They create neither
preview leases (#166) nor new source menu tags (#169). They do not
alter the bounded compression and path fixtures (#168, #171). Raw
open 7, reviewed nondefect 7, fixed awaiting reanalysis 0, unresolved
0. No dismissal, suppression or broader proof. This analysis precedes
the admission change below.

### One provider call per source

The presentation lane already coalesced edits during capture. A direct
second call to CommanderSelectionCommands could still pass its pre-await
checks while TraversalStatus was null. Use the public command twice on
the same source. Hold the original provider call, change the query and
allow the second invocation to return a refusal immediately. Complete
the first with a valid row. Use a standalone probe in the D output,
linking the private scripted collaborators from pending-source/App/Probe
and referencing the same application and domain Release binaries as
the presentation fixture. No physical input or filesystem walk.

~~~powershell
Push-Location "$d/capture-admission"
dotnet run --project ./Admission.csproj -c Release
Pop-Location
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantCaptureTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantCaptureTests|FullyQualifiedName~DescendantListingTests|FullyQualifiedName~SelectionSessionTests|FullyQualifiedName~SelectionCancellationContractTests|FullyQualifiedName~SelectionBoundaryContractTests|FullyQualifiedName~SelectionAdmissionAuthorityTests|FullyQualifiedName~SelectionResultContractTests|FullyQualifiedName~SelectionCommandTests|FullyQualifiedName~BookmarkSelectionNavigationTests|FullyQualifiedName~HistorySelectionNavigationTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/admission.cobertura.xml"
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~CommanderSelectionHostTests|FullyQualifiedName~SelectionDrainStateTests|FullyQualifiedName~SelectionCancellationPublicationTests|FullyQualifiedName~SelectionPublicationBoundaryTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Sessions/SelectionSession.cs src/NeNeCommander.Application/Sessions/CommanderSelectionCommands.cs tests/NeNeCommander.Application.Tests/CommanderContextTestContext.cs tests/NeNeCommander.Application.Tests/DescendantCaptureTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Get-FileHash tests/NeNeCommander.Presentation.WinUI.Tests/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.Application.dll
Get-FileHash src/NeNeCommander.Application/bin/Release/net10.0/NeNeCommander.Application.dll
Push-Location "$d/capture-admission"
dotnet run --project ./Admission.csproj -c Release
Pop-Location
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantCaptureTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/admission-extra.cobertura.xml"
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/SelectionSession.cs{1182..2354}' --mutate '**/Sessions/SelectionSession.cs{8839..8891}' --mutate '**/Sessions/CommanderSelectionCommands.cs{1933..2150}' --test-case-filter 'FullyQualifiedName~DescendantCaptureTests' --break-at 95 --output "$d/admission-mutation" --skip-version-check
Pop-Location
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/DescendantCaptureTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
~~~

- capture-admission-red exited 3. Two walks, later refusal accepted,
  original rejected, zero candidates. admission-red failed 3/7. Both
  synchronous reentry and a duplicate after a query edit called the port
  twice. A pre-cancelled call invoked it once.
- Keep admission and publication under the existing SelectionSession
  lock, with the port call outside the lock. Return the state of the
  same admitted pane. Pre-cancellation consumes no start. Opening a new
  picker resets the claim. Query edits do not. Retain the post-await
  ownership check. Do not create another queue or source.
- admission-green passed 62/62 in 17.319 s and admission-host passed
  33/33 in 13.790 s. The two application binaries matched by SHA-256.
  capture-admission-green exited 0 with one walk, the first result
  accepted, the duplicate rejected, one candidate and no defect.
- admission-format passed with the known workspace warning. The first
  Inspect exited 1 with 17,433 unresolved invocations. All 13 serialized
  findings matched inspect-result03.json. Inspecting the first coverage
  identified unexercised wrong-root and pending-cancellation paths.
- admission-extra passed 12/12 including the original seven cases.
  Exercise unsolicited and duplicate completion, a different root,
  cancellation in the provider, late success after cancellation and
  unexpected cancellation. The admission and acceptance guards and
  claim reset have all reported lines and branches covered. The unchanged
  provider choice at line 52 has 3/6 branches in this collection. Its
  other inputs concern unavailable providers or unsupported roots.
- admission-mutation passed the 95% Application threshold on the
  selected spans. All 18 scored SelectionSession variants were killed,
  including removing the claim and failing to reset it. No timeout.
  The four mutations at the CommanderSelectionCommands entry guard
  failed compilation. Its direct proof is the failing pre-cancellation
  test and the observed before/after call counts. Across both files
  60 compile errors and 213 ignored are outside scoring. No score for
  the unscored guard or the whole classes.
- The final test-only format check passed with the same warning.
  admission-inspect02 exited 1 with 17,449 unresolved invocations.
  Compare the 13 findings to inspect-result03.json again after the
  fixture expansion. All match. No new exception or threshold change.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Sessions/SelectionSession.cs src/NeNeCommander.Application/Sessions/CommanderSelectionCommands.cs tests/NeNeCommander.Application.Tests/CommanderContextTestContext.cs tests/NeNeCommander.Application.Tests/DescendantCaptureTests.cs docs/COMMAND_MODEL.md docs/PROJECT_STATE.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(search): 同じ検索元の二重探索と取消済みの開始を防ぐ (#536)"
~~~

Run18 covers abf2f47 before this change. Keep the draft and retain
its active worktree and D-only probe. No release, design approval,
physical input or IME result.

## December 25 — single-walk candidate, run19

Admission commit 66eaaaee585510e0f42710e483ed6427b2e36b59 passed
112 rules, 28 registered adversarial cases and the message check in
37.753 s. The guarded fast-forward push, remote ref and Draft #613
body comparison matched. Reuse the run17 commands for database
creation, analysis, locked restore, artifact, diagnostic and finding
comparison, hash-guarded upload and paginated readback, with the
following inputs. Compare with run18.

~~~powershell
$rev='66eaaaee585510e0f42710e483ed6427b2e36b59'
git diff --name-only abf2f47 HEAD -- '*.cs'
Get-FileHash "$d/codeql-results-19.sarif"
~~~

Run19 creation 361.177 s, analysis 264.165 s, locked restore 3.236 s,
exit 0. Same six internal restore errors. All ten regular package
roots restored. All 1,907 C# paths match with no inline contents.
The 121 compilation diagnostics, 20 affected-file summaries and
317 extraction messages match run18 by type, location and message.
None on the four changed files. Preserve the buildless limitations.
SARIF SHA-256
DCE2D2D870665522300501989340554F9BF329BE9C4E05EB073C2CA57ACBC428.
Receipt 2da04a90-0009-11f2-86de-e9dc8abe8c79 complete. GitHub analysis
2483985419, /language:csharp, 164 rules, no service warning or error.
All seven open instances match the exact commit and ref, with unchanged
rule, location, message and alert number.

Review the seven locations in the run10 ADR-0102 record again. Claiming
the source before calling the provider leaves the call outside the lock.
Ordinary and interrupt disposal can still stop the owner synchronously
(#162, #163). Rejecting a duplicate start gives it no new exception
or retirement owner. The first call can still report multiple failures.
Keep ordered reference-identity checks against the growing list (#170).
The change creates no preview lease (#166), adds no menu tag (#169) and
does not change the bounded compression and path fixtures (#168, #171).
Retain those ownership and style conclusions. Raw open 7, reviewed
nondefect 7, fixed awaiting reanalysis 0, unresolved 0. No dismissal.
No new host, physical input, IME, design or release claim.

~~~powershell
git diff --check
git add -- docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "docs(search): 二重探索修正後の解析と指摘の再確認を記録する (#536)"
~~~

## December 25 — retain independent descendant failures

The run19 record passed the 112 rules, 28 registered cases and message
checks in 39.810 s as 3f9294d575390b26e9726d0bf699c18dbf5ac636.
The same guarded push of the document and Draft #613 readback matched.
Reuse run19. Inspect the latest-edit handoff, expected refusal and
terminal failure paths under ADR-0097, ADR-0103 and ADR-0058. Review
SelectionRankingDriver, SelectionWorkLane, SelectionWorkFaults,
CommanderSelectionHost, SelectionActionCoordinator, CommanderRenderWork,
CommanderSelectionCommands, the two navigation owners, PaneRead, the
Windows adapter, scheduler and adjacent fixtures. Use rg with -g
for ADR globs after a literal wildcard path failed. A cross-branch
lookup of PaneOperationSession.cs found no such file on the search
branch. No reliance on the clipboard implementation here.

A normal typed refusal already publishes against the latest query.
An unexpected failure should terminate the worker. A plain await of
a faulted provider task can expose only its first cause to that worker.
Use a controlled provider with original exceptions and no file access.
These are contract trials. The default local scheduler runs a synchronous
operation, and no simultaneous real NTFS failures are inferred.

~~~powershell
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~QueryWhenCaptureHasIndependentFaultsReportsEachOnceAsync'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~SelectionWorkLaneTests|FullyQualifiedName~SelectionDrainStateTests|FullyQualifiedName~CommanderSelectionHostTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/capture-fault.cobertura.xml"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantCaptureTests|FullyQualifiedName~DescendantListingTests|FullyQualifiedName~SelectionRankingSessionTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/capture-fault-app.cobertura.xml"
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/CommanderSelectionCommands.cs{3432..3691}' --test-case-filter 'FullyQualifiedName~DescendantCaptureTests' --break-at 95 --output "$d/capture-fault-mutation" --skip-version-check
Pop-Location
~~~

- capture-fault-red failed 2/2. After an edit the second fault vanished.
  After Escape the first cancellation exception hid the separate release
  failure and stop reported no observed defect. Return a repeated first
  reference as well to check existing reference deduplication.
- In a local capture-only trial, observe the completed task before
  awaiting its result. Propagate its aggregate for more than one
  underlying fault. Keep the original exception for one. IDE0046
  blocked the first host build. Use a conditional expression.
  capture-fault-app passed 30/30 in 18.937 s. All six reported
  decision branches executed. capture-fault-host02 passed 32/32 in
  15.701 s including both counterexamples. capture-fault-mutation
  killed both scored variants directly in 57.519 s. File-level
  compile errors 39 and ignored 72 are outside scoring.

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~NavigateFocusingAsyncWhenRevealProviderFaultsRetainsBothCausesAsync'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SubmitWhenValidationFaultsPreservesBothCausesAsync'
~~~

reveal-fault-red failed both parent listing and second identity check.
Each exposed InvalidOperationException instead of the two original
faults. reveal-validation-red failed CS1061 because the presentation
fixture records tokens instead of requests. Count those tokens.
reveal-validation-red02 failed the original-cause count on the first
identity check. These three stages share the same defect.

Use DescendantReadCompletion for the four descendant awaits. Continue
on the owning context. Observe completion through the non-generic task,
inspect all causes and then either throw the original aggregate or
await the original single result. Preserve Escape for a lone expected
cancellation and ordinary single-error identity. Existing owners decide
which causes to report and when to retire work. No new dispatcher,
retry, partial result, pane mutation or ordinary listing route.

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantCaptureTests|FullyQualifiedName~DescendantListingTests|FullyQualifiedName~SelectionRankingSessionTests|FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneReadReentryTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/descendant-fault-app.cobertura.xml"
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~SelectionWorkLaneTests|FullyQualifiedName~SelectionDrainStateTests|FullyQualifiedName~CommanderSelectionHostTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/descendant-fault-host.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Sessions/CommanderSelectionCommands.cs src/NeNeCommander.Application/Panes/PaneNavigationAction.cs src/NeNeCommander.Application/Sessions/DescendantReadCompletion.cs tests/NeNeCommander.Application.Tests/DescendantCaptureTests.cs tests/NeNeCommander.Application.Tests/PaneDescendantRevealTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/DescendantPickerTests.cs
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/DescendantReadCompletion.cs' --test-case-filter 'FullyQualifiedName~DescendantCaptureTests|FullyQualifiedName~PaneDescendantRevealTests' --break-at 95 --output "$d/descendant-fault-mutation" --skip-version-check
Pop-Location
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
~~~

descendant-fault-app passed 51/51 in 16.696 s. Every executable line
and all six branches of DescendantReadCompletion executed.
descendant-fault-host passed 33/33 in 14.298 s. The latest query
exposes worker failure while open. Escape never hides the second
fault at shutdown. The experiment with a repeated first reference
reports exactly two ordered causes once. No parent read on initial
validation fault, no replacement content after later faults, no
launch. These totals overlap the capture-only trial. Formatting
passed with the known workspace warning in 28.220 s.

descendant-fault-mutation killed both scored variants of the final
completion helper in 55.977 s. Seven compile errors outside scoring.
No timeout, no changed threshold. The earlier run covers a different
location. Never add those counts. Inspect exited 1 after 45.081 s with
17,480 unresolved invocations. Compare the serialized findings in
descendant-fault-inspect-result.json with inspect-result03.json.
All 13 are identical. Retain the existing findings. Some initial
log probes preceded file creation. Read the completed receipts.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Sessions/CommanderSelectionCommands.cs src/NeNeCommander.Application/Panes/PaneNavigationAction.cs src/NeNeCommander.Application/Sessions/DescendantReadCompletion.cs tests/NeNeCommander.Application.Tests/DescendantCaptureTests.cs tests/NeNeCommander.Application.Tests/PaneDescendantRevealTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/DescendantPickerTests.cs docs/COMMAND_MODEL.md docs/PROJECT_STATE.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(search): 検索と移動で取消に重なった読み取りエラーを保持する (#536)"
~~~

Run19 predates this change. Keep Draft #613. No ordinary navigation
change, shared-desktop activity or native acceptance.

## December 25 — concurrent completions after abandoned reads

The preceding descendant-failure commit 387d6169e6bdf74ebbb74c64882788d492b3cbc8
passed 112 rules, 28 registered cases and message checks in 35.493 s.
The same guarded fast-forward push matched the remote ref. The first PR
update guard stopped before editing the body. A fresh read of state,
revision and the expected text matched. Repeat only the guarded body edit
and comparison. Draft #613 remained open.

Follow the earlier ADR-0058 proof through the next pane entry. Escaping
the parent read can leave a provider in flight. A subsequent read may
also be abandoned. Recheck ADR-0058, PaneRead, PaneSession,
PaneReadReentryTests, PaneSessionAbandonmentTests and existing held
provider controls. Verify only this shared ownership boundary, including
the opposite pane route and search reveal. No filesystem access or
physical input. Verify remaining D space through DriveInfo after
Get-Volume returned no useful data. Read Issues #536, #561 and #564
again with gh issue view and the number, title, state and body fields.

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~HandleAsyncWhenAbandonedReadsFaultBeforeNextEntryPreservesEveryCauseAsync'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PaneReadReentryTests|FullyQualifiedName~PaneSessionAbandonmentTests|FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~OtherPaneNavigationLifetimeTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/orphan.cobertura.xml"
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneRead.cs{3496..3653}' --mutate '**/Panes/PaneSession.cs{18612..19045}' --test-case-filter 'FullyQualifiedName~PaneReadReentryTests|FullyQualifiedName~PaneSessionAbandonmentTests' --break-at 95 --output "$d/orphan-mutation" --skip-version-check
Pop-Location
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneRead.cs src/NeNeCommander.Application/Panes/PaneSession.cs tests/NeNeCommander.Application.Tests/PaneReadReentryTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
~~~

orphan-red failed 3/3. One abandoned provider with two causes discarded
all but its first cause. Two separately abandoned providers arriving in
either order overwrote one another. Use the existing one-time report
and transfer the full task aggregate when it contains multiple causes.
Retain the reports in arrival order on the pane owner. Allocate only
on fault. Detach them before throwing on the next entry. A lone original
preserves its ExceptionDispatchInfo. No replay, extra observer or
additional work owner. The ongoing provider still cannot republish data.

orphan-green passed 57/57 in 14.173 s. Every changed decision is
covered. The unchanged PaneRead line 91 reports 5/6 branches. As in
the earlier QLT-008 review, the nullable provider fallback is defensive
because the callback requires a registered task or completed match.
Unrelated refresh branches are outside this proof. orphan-mutation
passed in 56.902 s. All three PaneRead and five PaneSession variants
were killed directly, no timeout. Respectively six and 48 compile
errors, 27 and 111 ignored outside scoring. No wider score.

Formatting passed with the workspace warning in 22.311 s. Inspect
exited 1 after 34.015 s with 17,485 unresolved invocations. All 13
serialized findings match inspect-result03.json. None in this change.
An early log probe preceded file creation. Keep the Draft and D evidence.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Panes/PaneRead.cs src/NeNeCommander.Application/Panes/PaneSession.cs tests/NeNeCommander.Application.Tests/PaneReadReentryTests.cs docs/COMMAND_MODEL.md docs/PROJECT_STATE.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(search): 中断したペイン読み取りの失敗を次の操作で一度だけ全件報告する (#536)"
~~~

## December 25 — simplify the selection and preview tests

The previous d05db3bb8db0e6ff657e2a63c2514d99652b1239 passed the 112
rules, 28 registered cases and message check in 25.656 s. The guarded
push, remote comparison and PR readback matched. Compare the 13 Inspect
locations to the branch diff. Ten are in the search and shared preview
tests. Three are in the app. Keep this step test-only. No policy change,
no product mutation campaign.

~~~powershell
git diff --name-only origin/main...HEAD -- '*.cs'
rg -l 'PreviewContractValues\.Observe\(|PreviewPngSamples\.' tests -g '*.cs'
$trial="$d/png-fixture-equivalence"
$env:TEMP="$trial/temp"
$env:TMP=$env:TEMP
dotnet run --project "$trial/src/Compare.csproj" -c Release
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionPreviewPresenterTests|FullyQualifiedName~SelectionPublicationBoundaryTests'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsContentPreviewImageTests|FullyQualifiedName~PreviewNativePixelConversionTests|FullyQualifiedName~PreviewPngProfileTests|FullyQualifiedName~PreviewPngCompressionTests|FullyQualifiedName~PreviewPngLimitBoundaryTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PreviewTextContractTests|FullyQualifiedName~PreviewObservationContractTests|FullyQualifiedName~BookmarkSelectionNavigationTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/BookmarkSelectionNavigationTests.cs tests/NeNeCommander.Application.Tests/PreviewObservationContractTests.cs tests/NeNeCommander.Application.Tests/PreviewContractValues.cs tests/NeNeCommander.Application.Tests/PreviewTextContractTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewPngSamples.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsContentPreviewImageTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/SelectionPreviewPresenterTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/SelectionPublicationBoundaryTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewPngSamples.cs
~~~

Keep the small comparison project at png-fixture-equivalence/src.
It links PreviewPngSamples and PreviewPngFixture from the worktree.
For channels 3 and 4, widths 1, 2, 3, 4, 17, 257 and 1367, heights
1, 2, 3 and 12 and filters 0 through 5, hash Header, Raw, Pixels,
Compressed and Encoded independently. Include the unsupported filter
to check fixture behavior. Run before edits, after the first split,
and after extracting Predict. Use Compare-Object -CaseSensitive for
all 336 rows against the original and Get-FileHash for the logs.
The 1,680 fields match on both comparisons. SHA-256 of each receipt
06B258DB9E5E60D8DB74DBCAA22FCB065A778DED5B8862D1650ECC6961AE363A.
Times 3.756, 3.057 and 3.863 s. Early tail checks preceded log creation.
Use the completed JSON measurements.

- Separate label factory failure from candidate label failure. Resolve
  the expected display key once per display end and keep all encoding,
  EOF, cap and language assertions. cs013-presenter passed 18/18
  in 10.898 s.
- Extract two-pane setup for bookmark navigation. Separate the accepted
  and rejected read observations. Compare the sorted sets of expected
  kind and four inputs, all 16 rows match. Group text read facts using
  the actual ContentPreviewObservation. Reverse the transformation of
  all 29 calls and 12 impossible-input rows in memory and compare the
  resulting text to the original file. Exact match. cs013-contracts
  passed 63/63 in 9.640 s.
- Separate expected pixel calculation, byte filtering and exact handle
  and wrapper retirement checks. cs013-png passed 47/47 in 15.056 s.
  The first format check exited 2 with ENDOFLINE in
  SelectionPreviewPresenterTests. Normalize CRLF and verify all eight
  files again. Pass with the known workspace warning in 18.523 s.
  Inspect exited 1 after 30.476 s. Four findings, 17,487 unresolved
  invocations. Filter still scored 12 against 10. Separate prediction
  from neighbor selection. Repeat the PNG comparison and affected
  tests. cs013-png02 passed 47/47 in 8.329 s. Recheck formatting on
  the changed fixture, pass in 17.963 s. No assertion or input removed.

The second Inspect exited 1 after 31.410 s with 17,487 unresolved
invocations. All ten test findings are gone. Three app findings remain
in CommanderFocusView and CommanderWindow. Retain the Draft.

~~~powershell
git diff --check
git add -- tests/NeNeCommander.Application.Tests/BookmarkSelectionNavigationTests.cs tests/NeNeCommander.Application.Tests/PreviewObservationContractTests.cs tests/NeNeCommander.Application.Tests/PreviewContractValues.cs tests/NeNeCommander.Application.Tests/PreviewTextContractTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/PreviewPngSamples.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsContentPreviewImageTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/SelectionPreviewPresenterTests.cs tests/NeNeCommander.Presentation.WinUI.Tests/SelectionPublicationBoundaryTests.cs docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "test(search): 検索・プレビュー試験の境界値を維持して複雑度を下げる (#536)"
~~~

## December 25 — keep the menu override and window construction order

The previous test-only commit 0183ec4 passed the normal hooks in 24.450 s.
The remaining three CS-013 findings in this change were the nested focus
decision (12 cognitive, depth 4) and the 42-line window constructor.
Read native focus once as before. Give an open menu priority before
classifying its control. The filters still win over ordinary text entry,
including a TextBox. Construct the adjustment view right after the placement
adapter with the same stored session, resources, callback and observer.
No new command path, keyboard binding, visual token or public API.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-536-20261225'
git diff --check
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
dotnet test --project tests/NeNeCommander.Architecture.Tests/NeNeCommander.Architecture.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~CommanderWindowCompositionTests|FullyQualifiedName~ViewCompositionOwnershipTests'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~ContextMenuKeyboardTests|FullyQualifiedName~PaneFilterKeyboardTests|FullyQualifiedName~CommandEntryKeyboardTests|FullyQualifiedName~SelectionKeyboardTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.App/Views/CommanderFocusView.cs src/NeNeCommander.App/Views/CommanderWindow.xaml.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
dotnet restore "$d/focus-source/App/NeNeCommander.App.csproj" --locked-mode -p:Configuration=Release "-p:EvidenceOutput=$d/focus-build" -nr:false
dotnet build "$d/focus-source/App/NeNeCommander.App.csproj" -c Release --no-restore "-p:EvidenceOutput=$d/focus-build" -nr:false
~~~

- focus-app and focus-app2 failed IDE0046 after 37.263 and 21.407 s.
  Early returns for text and then filter handling each allowed a simpler
  expression. Kept the original control expression in a separate method.
  focus-app3 passed in 26.787 s without warnings. No rule was disabled.
- Composition ownership 36/36 in 52.31 s, mapping 22/22 in 7.62 s.
  Whitespace exit 0 in 18.824 s with the existing workspace load warning.
- Inspect passed in 30.231 s, 2,641 types and 17,274 members, findings
  13 → 3 → 0. The diagnostic reports 17,487 unresolved invocations.
  This is the CS-013 check only.

The D-only preparation and launch commands are in focus-preparation.txt
and focus-launch.txt under $d. After checking for reparse points and
existing destinations, copy pending-source into focus-source, refresh both
views and all eight DLL/PDB inputs from the successful Release build.
Compared hashes for all eight (focus-deps.csv) and all 205 tracked app
files. The only two exceptions are the existing probe entry in
CommanderApplication.OnLaunched and the probe project file. Locked restore
and isolated build passed in 2.012 and 35.223 s.

Used Start-Process -WindowStyle Hidden with the resulting app, JSON path
and locale, 45 s timeout per process. Each window used Show(false) at
(-32000,-32000), 800 by 600. focus-{ja-JP,en-US,zh-Hans}-01.json and
.run each record 26/26, no observed errors, exit 0 in 5.637, 1.837 and
1.840 s. The D-only partial class calls the private classifier by reflection
for null, grid, list, both filter fields, four text controls, command bar,
transfer details, button and search. The other 13 observations drive the
real source handler, query and mapped Enter/Escape during held validation,
including the visible status and absence of side effects. The live popup
and OS focus transfer were not driven. Keep physical keys, IME, focus and
interactive design acceptance open. No shared desktop input was sent.

~~~powershell
git diff --check
git add -- src/NeNeCommander.App/Views/CommanderFocusView.cs src/NeNeCommander.App/Views/CommanderWindow.xaml.cs docs/PROJECT_STATE.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "refactor(search): メニューと入力先の判定を分けてウィンドウ構成を整理する (#536)"
~~~

## December 25 — distinguish completion from the typed result, run20

The 6bad3aa commit passed 112 rules, 28 registered adversarial cases
and the commit message check in 22.899 s. Guarded push of 0183ec4
and 6bad3aa, remote ref check and Draft #613 body readback matched.
Use the run17 commands through local comparison with run19. No upload
of this intermediate result. Inputs and follow-up below.

~~~powershell
$rev='6bad3aa75bdf3cffcae4ac8185c4786058213a4e'
git diff --name-only 66eaaae HEAD -- '*.cs'
Get-FileHash "$d/codeql-results-20.sarif"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DescendantCaptureTests|FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PaneReadReentryTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/completion.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Sessions/DescendantReadCompletion.cs
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/DescendantReadCompletion.cs' --test-case-filter 'FullyQualifiedName~DescendantCaptureTests|FullyQualifiedName~PaneDescendantRevealTests' --break-at 95 --output "$d/completion-mut" --skip-version-check
Pop-Location
~~~

Creation 377.340 s, analysis 221.713 s, locked restore 2.997 s, exit 0.
Six internal restore errors as before, 343 resolved references and zero
unresolved references in extraction, all ten standard roots restored.
SHA-256 4C59A47238D4ED45CC6C1540F2D318ECB753B5774288BF5CE3B23F50039DBAD5.
All 1,908 C# sources present with no inline contents. The single extra
artifact is a reference assembly under the database's working packages,
Microsoft.NETCore.App.Ref/10.0.16/ref/net10.0/System.Runtime.dll.
Among 19 changed files only CommanderWindow.xaml.cs has diagnostics
(166). Comparing descriptor, path and message gives zero difference,
including repeated entries. The 228 differences including line numbers
reflect shifted source locations. Keep all 121 compilation diagnostics,
20 affected-file summaries and 317 extraction messages as limitations.

Eight results include the existing seven and cs/useless-upcast at
DescendantReadCompletion.cs:11. A direct removal of the cast would
select the generic overload. [CA2261](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca2261)
requires a non-generic task to suppress throwing while waiting for
completion. Use an explicitly typed Task local for that wait and
retain the original typed task for the result, cancellation or fault.
No suppression, second operation or extra wait. The first documentation
lookup returned plain text instead of the expected object. Verified
the rule and the ConfigureAwaitOptions reference on the second read.

completion-tests passed 39/39 in 17.570 s, all executable lines and
branches for the helper covered. Whitespace exit 0 in 24.645 s.
The existing format workspace warning remains. completion-mut killed
both scored changes in 53.137 s, seven compile errors outside scoring.
Reanalyze the new source before drawing a conclusion on the alert.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Sessions/DescendantReadCompletion.cs docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "refactor(search): 検索の完了待ちと型付き結果の取得を区別する (#536)"
~~~

## December 25 — local completion analysis, run21

7a57c331a5752949abccbe6c1bb1ed083392bcd0 passed 112 rules, 28 registered
adversarial cases and message validation in 40.256 s. Guarded fast-forward
push and Draft #613 ref/body readback matched. Read Issues #536 and #561
directly after the heading-only query returned no criteria. The two open
items in #564 are unchanged.

Repeat run17's database, local analysis, locked restore and comparison
commands with run21 output names. Compare to run19 as the last service
result and check the single C# change since run20 separately.

~~~powershell
git diff --name-only 6bad3aa HEAD -- '*.cs'
Get-FileHash "$d/codeql-results-21.sarif"
Test-Path "$d/codeql-upload-21.json"
~~~

Database 230.342 s, analysis 209.043 s, restore 3.237 s. The first
comparison substituted the run number in the date portion of the
directory name. Discard that missing-file output. The corrected read
used the original $d and stopped on errors. SHA-256
4399D215675139580A4A12C02D6024FAE337EF01DCE7859330F3EF10D9E4B445.
All 1,908 C# source paths match case-sensitively without extra or
inline artifacts. The additional cast suggestion from run20 is gone.
121 compilation diagnostics, 20 extraction summaries and 317 messages,
including the same line shifts in the window as run20. Zero difference
by rule, path and message with multiplicity. No diagnostic in the
completion helper. Six internal restore errors. All ten normal package
roots restored.

The seven local results match run19 exactly. Retain its seven individual
ADR-0102 assessments. The revised result wait can still surface two
independent failures. QueryWhenCaptureHasIndependentFaultsReportsEachOnceAsync
exercises distinct instances and a repeated reference, supporting the
ordered reference checks in #170. The control split moves no menu
callbacks (#169) or disposal boundaries (#162/163 and #166), and the
two bounded fixture cases (#168 and #171) remain unchanged.

Automatic approval review rejected the attempt to submit the run21
SARIF to the same repository's code-scanning endpoint because accepted
authorization for external review-service submission was not established.
There is no upload receipt. No retry or alternate transport. Retain local
evidence only. The earlier service analysis is historical. SEC-013 and
ADR-0102 require applicable service readback before acceptance. Keep
the Draft open. No remote analysis claim for run20 or run21.

## December 25 — bound page allocation by concurrent depth

Each visit previously allocated a new 65,536-byte directory page even
after its sibling had closed. The ancestor cursor still needs its own
buffer across recursion. Retain one lazily allocated page per depth,
private to this walk, with the root at zero. At most 33 buffers or
2,162,688 bytes of page payload. WindowsFileIdentifier.ReadDirectoryPage
clears the buffer before each native call as before. No change to the
32-component limit, the observation budget, the order of identity checks
or cancellation, and no pool shared between operations.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-536-20261225'
$lab="$d/walk-cost"; $env:TEMP="$lab/temp"; $env:TMP=$env:TEMP;
dotnet build src/NeNeCommander.Infrastructure.Windows/NeNeCommander.Infrastructure.Windows.csproj -c Release --no-restore -nr:false
dotnet run --project "$lab/src/Walk.csproj" -c Release -- before
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~CaptureWhenSwitchingBranches'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantPageTests|FullyQualifiedName~WindowsDescendantSearchTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/walk.cobertura.xml"
dotnet run --project "$lab/src/Walk.csproj" -c Release -- after
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantWalk.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantWalkTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/Directories/WindowsDescendantWalk.cs{808..904}' --mutate '**/Directories/WindowsDescendantWalk.cs{2797..2887}' --test-case-filter 'FullyQualifiedName~WindowsDescendantWalkTests|FullyQualifiedName~WindowsDescendantPageTests|FullyQualifiedName~WindowsDescendantSearchTests' --break-at 90 --output "$d/walk-mut" --skip-version-check
Pop-Location
dotnet run --project "$lab/limit/Boundary.csproj" -c Release
~~~

New D-only programs and data are under walk-cost. The first trial used
the 7a57c33 Release infrastructure build, 6.712 s. The probe calls the
real WindowsDescendantSearchPort and the local I/O boundary. Refuse
linked ancestors and non-NTFS drives. Create fresh names exclusively,
then reuse the same unchanged inputs for the candidate. Validate every
ordinal and relative path on every successful capture. Each new process
ran two warm-ups and nine measured captures per shape, in the same order.
Use Stopwatch and process-wide GC.GetTotalAllocatedBytes(true) deltas
around CaptureAsync. Compare the median of sorted elapsed times and
separately the median of sorted allocation counts. Retain walk-before.log
and walk-after.log, 15.325 s and 12.429 s including build and setup.

| Rows and layout | Before bytes | After bytes | Before ms (range) | After ms (range) |
| --- | ---: | ---: | --- | --- |
| 1,024 files | 3,242,040 | 3,242,336 | 11.22 (8.90–20.51) | 10.43 (9.87–21.28) |
| 1,024 sibling directories | 84,180,312 | 17,078,616 | 535.90 (504.12–612.53) | 552.31 (511.69–637.78) |
| 16 parents, each with 16 children containing one file, 528 rows | 23,496,448 | 5,778,424 | 160.06 (135.58–178.19) | 147.37 (140.02–159.77) |

Cumulative managed allocation falls by 79.7% and 75.4% in the directory
cases. Flat files add 296 bytes. Timing varies, including a 16.41 ms
increase for siblings. Other background work, including local analysis,
was active. No throughput, peak memory or latency guarantee follows.

- walk-red failed the first sibling reference check in 10.640 s. The
  real tree has five directory handles and eight rows. Check distinct
  live ancestor pages, both sibling reuses and closure of all handles.
  walk-green passed 52/52 in 13.779 s, including maximum depth and
  cancellation. All changed lines and branches ran. Existing identity
  and invalid-parent guards at 54–56 and 61–63 are partial in this scope.
- Formatting passed in 22.556 s with the known workspace warning.
  Inspect passed in 33.254 s, 2,641 types, 17,277 members, no findings,
  17,496 unresolved invocations. walk-mut killed both scored variants
  in 61.889 s (depth minus one and unconditional page replacement),
  22 compiler rejections and 66 ignored in the file.
- The separate limit project uses the copied after-build assemblies.
  walk-boundary01 passed in 11.289 s with 1,000 sibling directories
  and nine files with the same leaf names in each. Compare all
  10,000 paths including repeated non-ASCII leaf names. The first
  capture and the post-cancellation capture both completed (779.97 and
  742.23 ms including validation). Pre-cancel and scheduled cancellation
  at 5, 35 and 75 ms each cancelled without a listing. Timers cannot
  establish the exact native call interrupted. Adding one hidden file
  caused TraversalLimit with zero candidates, including no partial rows.
  Handle count stayed at 260 across the three timed cancellations,
  repeat and over-limit captures. Earlier startup counts varied. This
  complements the deterministic handle checks above.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Infrastructure.Windows/Directories/WindowsDescendantWalk.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsDescendantWalkTests.cs docs/PROJECT_STATE.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "refactor(search): 配下検索の列挙領域を同じ深さで再利用する (#536)"
~~~

### Local analysis of 5b3e6ba

The walk commit passed normal hooks (112 rules, 28 registered security
cases and message check) in 23.913 s. Fetch the feature ref, compare the
open draft and parent, push the same ref and verify ls-remote and the
reread PR 613 body. Repeat the run 17 local create, analysis and locked
restore commands with suffix 22 and analysis22 for 5b3e6ba.

~~~powershell
git diff --name-only 7a57c33 HEAD -- '*.cs'
git ls-files -- '*.cs'
Get-FileHash "$d/codeql-results-22.sarif"
~~~

Create 273.967 s, analyze 199.468 s, restore 3.029 s, exits zero.
SHA256 D9431C483C3BDF58772868A1EABA147A896B196144DC9401F48F13B42816FC8E.
All 1,908 tracked C# paths matched decoded artifacts exactly, no inline
contents. Compare rule, path, line and message against run 21. Same seven
findings with the dispositions above. The same comparison on compilation,
extraction error and extraction message notifications gave no difference
(121, 20 and 317 respectively), none on the two changed C# paths. Six
extractor dependency restore errors remain. All ten project asset files
returned to the user cache. Buildless limitations remain. Local only,
no service submission or new service decision.

## December 25 — time the original long-text transition

Investigate the unresolved December 8 text03 timeout on the current
candidate after the view split. Keep the earlier result. Its saved stack
points to text-probe-03.cs line 136. This waits for the image to attach
and the picker text to collapse following the beta.png selection. The
trace goes from 08:31:00.1135301 to 08:31:56.2870124 JST without another
observation. The poll tests elapsed time only while the UI callback is
running. The 12-second condition and the earlier 49.82-second external
watchdog cannot localize the pause within the setter, native work,
dispatcher or probe I/O. The original idle flag observes the pane owner
only. No preview status, task timing or selected index was logged then.

Copy the previous D-only focus-source, verify no change to the App or
Presentation files since 6bad3aa, and refresh the six Application, Domain
and Windows DLL/PDB inputs from the candidate walk probe. Reuse the two
original text fixtures after checking the fixture tree for links. Keep hashes
in transition-inputs.csv. Use the saved text03 fixture and probe, trim
unused methods, preserve F4, native selection and two-axis scroll,
unchanged render, close, F3, repeated selection and scrolling, then
the PNG and text transitions. Timestamp each read completion, observe
selection, outstanding read, preview, attachment, text visibility and
time between samples while switching. No native input or system changes.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-536-20261225'
dotnet restore "$d/transition-source/App/NeNeCommander.App.csproj" --locked-mode -p:Configuration=Release "-p:EvidenceOutput=$d/transition-build" -nr:false
dotnet build "$d/transition-source/App/NeNeCommander.App.csproj" -c Release --no-restore "-p:EvidenceOutput=$d/transition-build" -nr:false
~~~

Exact copy, instrumentation and launch commands in transition-preparation.txt
and transition-launch.txt. Locked restore and isolated build succeeded in
1.646 and 29.161 s. Show(false) at (-32000,-32000), 1200 by 800, with
a 65 s outer watchdog and the original 12 s condition guard. Three new
processes, four reads each, each passed all 35 conditions, no worker
faults, no launch. Raw transitions in transition-{1,2,3}.json and
corresponding .trace and .run receipts. Milliseconds except process time.

| Run | Process s | PNG read | PNG attached and text hidden | Text restored | Largest gap across either switch |
| --- | ---: | ---: | ---: | ---: | ---: |
| 1 | 4.995 | 26.29 | 97.50 | 75.45 | 67.87 |
| 2 | 1.894 | 27.55 | 89.58 | 75.52 | 68.00 |
| 3 | 1.876 | 23.73 | 77.58 | 73.30 | 68.27 |

These are observations on the D fixture and current build. A sample gap
includes time spent in the instrumentation. The image condition observes
Source attachment, not a composited frame. The historical timeout remains
unexplained. Do not assign it to a formatting process or treat a repeat
as evidence that the original run passed.

### Hold the real PNG result across a new intent

~~~powershell
dotnet restore "$d/late-source/App/NeNeCommander.App.csproj" --locked-mode -p:Configuration=Release "-p:EvidenceOutput=$d/late-build" -nr:false
dotnet build "$d/late-source/App/NeNeCommander.App.csproj" -c Release --no-restore "-p:EvidenceOutput=$d/late-build" -nr:false
~~~

The D-only variant in late-preparation.txt and late-launch.txt adds a
barrier between the real PNG read and its return. Check that pixels
can be copied while held and observe Image.Source changes on the shared
image. Release the barrier in finally even on a failed condition.
Wait for cancellation on the exact third request before letting the
completed PNG return. Confirm the old lease throws ObjectDisposedException
when copied after detachment. No stale image was attached during any
of these trials. No worker defects or file launch. No product change.

| Fresh process | Conditions | Reads | Seconds | Result |
| --- | ---: | ---: | ---: | --- |
| late-escape | 37/37 | 3 | 8.559 | Cancel and detach without a fourth read |
| late-edit | 38/38 | 4 | 2.794 | Query change to alpha restores the full admitted text |
| late-back | 38/38 | 4 | 2.291 | Select the text row again and restore the same text |

Restore 1.994 s, build 32.805 s, all exits zero. Retain each JSON,
trace and launch receipt, separately from the unblocked timings. The
barrier exercises ownership, not a reproduction of the old delay.

~~~powershell
git diff --check
git add -- docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "docs(search): 長文切替と遅延画像の解放および解析結果を記録する (#536)"
~~~

## December 25 — bound repeated ranked publication work

Local record 3a92546 passed the standard commit and message checks in
31.816 s (112 rules and 28 registered cases). Automatic approval review
denied the combined same-ref push and PR 613 text update. Authorization
for this specific outgoing payload and destination was not established.
No alternate route or retry. The last confirmed remote remains 5b3e6ba.
The later local work below is separate from the remote evidence.

SelectionRankingPublication passes the sealed owned SelectionCandidates
from SelectionRankingSession into CommanderSelectionCommands.PublishSelection.
Measure that handoff through the real commander and listed panes. Preserve
the exact source, query, result and reference checks under the session
lock. Reuse only the sealed owned snapshot. Each successful publication
must still issue a new SelectionResults. Keep the two-stage capture for
external collections whose storage or CopyTo behavior is outside our control.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-536-20261225'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PublishSelectionWhenRankingIsOwned|FullyQualifiedName~PublishSelectionWhenOwnedRows|FullyQualifiedName~PublishSelectionWhenFullListing'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionResultContractTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionResultContractTests|FullyQualifiedName~SelectionAdmissionAuthorityTests|FullyQualifiedName~SelectionBoundaryContractTests|FullyQualifiedName~SelectionCancellationContractTests|FullyQualifiedName~HistorySelectionNavigationTests|FullyQualifiedName~BookmarkSelectionNavigationTests|FullyQualifiedName~DescendantCaptureTests|FullyQualifiedName~SelectionRankingSessionTests|FullyQualifiedName~SelectionRankingSchedulingTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/pub-map.cobertura.xml"
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionPublicationBoundaryTests|FullyQualifiedName~SelectionSourceConnectionTests|FullyQualifiedName~SelectionQueryPresenterTests|FullyQualifiedName~SelectionSourcePresenterTests|FullyQualifiedName~SelectionWorkLaneTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Sessions/SelectionCandidates.cs src/NeNeCommander.Application/Sessions/SelectionSession.cs tests/NeNeCommander.Application.Tests/SelectionResultContractTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/SelectionSource.cs{4270..5254}' --mutate '**/Sessions/SelectionSession.cs{10225..10282}' --mutate '**/Sessions/SelectionCandidates.cs{850..940}' --test-case-filter 'FullyQualifiedName~SelectionResultContractTests' --break-at 95 --output "$d/pub-mut" --skip-version-check
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/SelectionSession.cs{10427..11243}' --mutate '**/Sessions/SelectionSession.cs{10225..10283}' --mutate '**/Sessions/SelectionCandidates.cs{850..940}' --test-case-filter 'FullyQualifiedName~SelectionResultContractTests' --break-at 95 --output "$d/pub-map-mut" --skip-version-check
Pop-Location
~~~

- pub-red failed the shared owned snapshot assertion (1/3 failed,
  15.292 s). Reverse ranking of all 10,000 rows, a final duplicate,
  nulls and foreign references established the existing behavior.
  After changing only capture, pub-reuse-test passed all 18 in 6.882 s.
- The fixture on D uses 10,000 visible entries, the release Application
  and Domain binaries and scripted, in-memory ports. Build the harness
  once and compare the same probe DLL in separate directories. One
  intermediate build (reuse) copied the old Application binary again.
  Reject those numbers. The next check (reuse02) stopped on the Domain
  hash before launch. For reuse03 onwards copy both DLLs explicitly and
  compare both hashes with the release inputs before running.
- Owned 10,000-row median allocated bytes went from 1,016,467.50 to
  673,781.25 with reuse alone. A fresh BitArray per call dropped this to
  1,536 but raised empty publication from 432 to 1,504. pub-bit-test
  passed 18/18 in 9.244 s. A local bitset on the stack reduced all owned
  sizes to 224. The first version sized from the source. After reviewing
  inconsistent provider counts, cap stack storage at 1,256 bytes with a
  larger heap fallback. Both versions passed 64/64 in 12.079 and 9.616 s
  with pub-green and pub-cap coverage. The capped variant also passed
  45/45 in 10.834 s, format in 23.058 s and Inspect in 32.091 s.
- pub-mut scored 17/24 (70.83%, exit 2, 62.184 s). Multiplication in
  place of division overallocated, four allocation-choice mutants changed
  storage or its cutover, clearing the fresh storage was unobserved, and
  XOR has the same effect on a previously clear bit. The storage choice
  is a real resource concern. Retire that implementation. Leave the
  failed report intact. No exclusions or threshold changes.
- Keep a session-private BitArray, resize to the source and reset on
  every validated publication under the same lock, including after
  rejection. Check exact membership before indexing a bit. This stores
  no row references and uses no manually sized stack allocation. Add
  negative and past-end ordinals and a successful retry after rejection.
  pub-map-green passed 64/64 in 15.840 s and pub-map-pres passed 45/45
  in 8.830 s. Capture and OwnsDistinctRows cover every line and branch.
  Publish exercised every line including acceptance and rejection. The
  combined guard on line 243 has 9/14 branches in this slice, including
  pre-existing state, context, query and traversal preconditions.

- Final targeted format passed in 19.701 s with the known workspace
  warning. Inspect passed in 32.604 s, 2,641 types, 17,280 members,
  zero findings and 17,513 unresolved invocations.

- With the session bitmap pub-map-mut killed 14/14 scored changes in
  52.553 s, 28 compiler rejections and 168 ignored across those files.
  This is focused evidence only. Keep the failed earlier design visible.
  The earlier format command also included SelectionSource.cs while it
  held the trial implementations. The final diff leaves that file unchanged.

### Paired publication measurements

Exact PowerShell, probe and copy checks in publication-reproduction.txt
in the D output above. The initial attempt to write that file used a
nested here-string and failed during parsing. Use literal escaped text.
Recheck the same probe hash, run before/map/map/before/before/map in
separate processes, retain pub-pair-1-before.csv through pub-pair-6-map.csv.
For each input and count in each process, discard three warmup batches,
time nine batches and check reference order after every batch. Use 32
repetitions for 10,000 and 2,000 otherwise. Medians of 27 per-batch
averages per variant, allocated bytes on the publishing thread and elapsed
microseconds per publication. The source stays at 10,000. Descending
ordinals include the last slot even for a single match.

| Input | Rows | Bytes before | Bytes after | µs before | µs after |
| --- | ---: | ---: | ---: | ---: | ---: |
| Owned | 0 | 432 | 224 | 0.291 | 0.376 |
| Owned | 1 | 632 | 224 | 0.408 | 0.666 |
| Owned | 2 | 640 | 224 | 0.474 | 1.281 |
| Owned | 100 | 10,728 | 224 | 5.803 | 3.559 |
| Owned | 10,000 | 1,016,362.50 | 224 | 1,364.616 | 68.022 |
| Caller array | 0 | 432 | 280 | 0.335 | 0.438 |
| Caller array | 1 | 608 | 344 | 0.428 | 0.520 |
| Caller array | 2 | 624 | 360 | 0.467 | 1.339 |
| Caller array | 100 | 9,392 | 1,928 | 2.731 | 5.621 |
| Caller array | 10,000 | 833,787.50 | 160,328 | 799.706 | 86.616 |

Tiny results were slower in this run, up to 0.807 µs extra for owned
rows. Retain the single validation rule. No per-size dispatch. The full
owned time ranged from 1,033–2,093 to 62–102 µs. These warm figures
exclude first allocation of session storage, source building, ranking,
notification and rendering. No end-to-end or cold-start claim.

### Check the provider count assumption

The separate publication-consistency D fixture with the capped trial
built in 2.942 s and ran in 0.501 s (pub-bad). Its input advertises
one entry. A second enumeration added a duplicate and two were accepted.
An input yielding 10,049 unique entries on both reads passed the 10,000
limit and reached a visible source of 10,049. The capped trial accepted
all exact rows and refused a repeated last ordinal while preserving the
prior result. This demonstrates an in-process listing defect, without
claiming reproduction via an installed filesystem adapter. Track the
listing correction as the next unit.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Sessions/SelectionCandidates.cs src/NeNeCommander.Application/Sessions/SelectionSession.cs tests/NeNeCommander.Application.Tests/SelectionResultContractTests.cs docs/SECURITY_MODEL.md docs/PROJECT_STATE.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "refactor(search): 検索結果の候補を保持し重複検査の作業領域を再利用する (#536)"
~~~

## December 25 — retain exactly the validated listing rows

Local publication commit a936b5d passed standard conformance (112 rules),
security (28 registered cases) and message checks in 24.326 s. No push.
The adversarial listing fixture above reached the searchable source.
PaneState.FromListing relies on DirectoryListing's existing invariant.
Keep that owner and enforce the existing 10,000 bound on actual entries,
even when Count is wrong. Preserve early declared-excess rejection, null
and duplicate outcomes, filesystem identity comparison, stable ordering
and the private DirectoryEntrySnapshot. No provider, on-disk semantics,
API, deployment or action changes.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-536-20261225'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~CreateWhenEntryChangesOnSecondRead|FullyQualifiedName~CreateWhenReportedCountIsInconsistent'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DirectoryListingTests|FullyQualifiedName~DirectoryEntryOwnershipTests|FullyQualifiedName~EntryOrderingTests|FullyQualifiedName~PaneSessionNavigationStateTests|FullyQualifiedName~PaneDescendantRevealTests|FullyQualifiedName~PublishSelectionWhenFullListingIsReversedChecksEveryPositionAsync' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/listing-cap.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsDirectoryReadOperationTests|FullyQualifiedName~WindowsLocalDirectoryReaderTests|FullyQualifiedName~WindowsUncDirectoryReaderTests|FullyQualifiedName~WslDirectoryReaderTests|FullyQualifiedName~ProviderDirectoryReadPortTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Directories/DirectoryListing.cs tests/NeNeCommander.Application.Tests/DirectoryListingTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Directories/DirectoryListing.cs' --test-case-filter 'FullyQualifiedName~DirectoryListingTests|FullyQualifiedName~DirectoryEntryOwnershipTests' --break-at 95 --output "$d/listing-mut" --skip-version-check
Pop-Location
~~~

- listing-red stopped at IDE0022 in the explicit collection enumerator
  (5.460 s). Use a block body. listing-red02 failed 2/3 in 8.910 s.
  A later reference replaced the validated one. An advertised count
  of one admitted 10,002 actual entries. The over-reported case already
  stopped before enumeration.
- Keep one dictionary with the existing path identity comparer. Add only
  validated references, end on the first excess before examining its
  properties, and order captured values. listing-green passed 63/63
  in 9.790 s with listing.cobertura.xml, listing-win 67/67 in 11.263 s.
  The isolated consistency probe took 0.359 s. The changing and
  under-reported lists were each opened once. Only the first reference
  remained and the excessive sequence returned TooManyEntries.
  Format passed in 16.759 s. Inspect rejected the test helper primary
  constructor in 4.424 s. Use an explicit constructor.
- Reserve capacity from the bounded count. The actual stream remains
  authoritative for excess checks, even when the hint is zero or small.
  listing-cap-green passed 63/63 in 11.886 s, listing-cap-win 67/67
  in 4.818 s. Focused coverage reached every line and branch of
  DirectoryListing. The same independent fixture passed again in
  0.376 s. These tests exercise listing creation, ownership, pane
  consumption, search, local and scripted provider boundaries. They
  do not establish live network or WSL connectivity. Format passed
  with the known workspace warning in 17.875 s. Inspect passed in
  28.362 s with 2,642 types, 17,289 members, zero findings and 17,518
  unresolved invocations.

Exact D-only copies, hash checks, build and run commands in
listing-reproduction.txt. Probe source in listing-cost. Build 2.262 s,
before 0.901 s, single 0.879 s, capacity 0.953 s. Construct a listing
from descending synthetic names and check all reference positions after
each batch. Exclude three warmups, report medians of nine batch averages
(eight repeats at 10,000, 500 otherwise). Allocated bytes per call on the
measured thread and microseconds. The initial single pass used a growing
dictionary. The final pass sizes it after the advertised limit check.

| Entries | Before B | Growing B | Final B | Before µs | Growing µs | Final µs |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 456 | 496 | 496 | 0.436 | 0.190 | 0.332 |
| 1 | 664 | 728 | 728 | 0.429 | 0.285 | 0.694 |
| 100 | 12,176 | 15,016 | 7,952 | 27.122 | 27.717 | 33.470 |
| 10,000 | 1,073,848 | 1,342,832 | 683,840 | 5,931.888 | 5,597.238 | 5,447.050 |

At 10,000 the final change saves about 36% in allocated bytes. Empty
and singleton inputs cost an extra 40 and 64 bytes. A hundred rows
were slower in this sample. Timings are indicative only. The purpose
of this change is to preserve the preexisting validation boundary.

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~CreateWhenRequiredInputIsNullIdentifiesParameter|FullyQualifiedName~CreateWhenReportedCountIsInconsistent'
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Directories/DirectoryListing.cs' --test-case-filter 'FullyQualifiedName~DirectoryListingTests|FullyQualifiedName~DirectoryEntryOwnershipTests' --break-at 95 --output "$d/listing-mut02" --skip-version-check
Pop-Location
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/DirectoryListingTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
~~~

First mutation run 19/23 (82.61%, exit 2, 51.531 s). Mutants 674–676
removed required null checks, 683 changed the capacity clamp from Max
to Min. Assert the failing parameter name and no enumeration on bad
inputs. A negative count must not reach the dictionary as a capacity
or bypass the actual stream boundary. Four targeted cases passed in
8.409 s. The identical mutation scope then killed all 23 in 51.273 s,
three compile errors and three ignored in DirectoryListing. No thresholds
or exclusions changed. Targeted format passed in 17.629 s.
Inspect took 30.626 s, 2,642 types, 17,293 members, zero findings,
17,525 unresolved invocations.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Directories/DirectoryListing.cs tests/NeNeCommander.Application.Tests/DirectoryListingTests.cs docs/SECURITY_MODEL.md docs/PROJECT_STATE.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(search): 一覧の検査を通った行だけを保持し実件数の上限を守る (#536)"
~~~

## December 25 — review local analysis of 1112a1f

The listing change passed normal checks (112 rules, 28 registered cases,
message convention) in 22.094 s. Repeat the run 17 local commands with
suffix 23 and analysis23 for clean local 1112a1f. No external submission.

~~~powershell
git diff --name-only 5b3e6ba HEAD -- '*.cs'
git ls-files -- '*.cs'
Get-FileHash "$d/codeql-results-23.sarif"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PublishSelectionWhenOwnedRowsAreInvalidPreservesCurrentAuthority'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/SelectionResultContractTests.cs
~~~

Create 361.548 s, analyze 215.835 s and locked restore 3.019 s, all
exit zero. 1,908 tracked sources and artifacts match, no inline content.
SHA256 162DC09E601C342C96B3F13FD0D706970B40C4E0E44A5FF665F697D4531A5210.
No diagnostic changes from run 22 (121 compilation, 20 extraction
summaries, 317 extraction messages). None on the five changed C# paths.
Six extractor-internal restore errors. Ten project asset files back on
the user cache. Keep the recorded buildless limitations.

Eight local results. Seven unchanged in rule, location and message
retain their individual previous dispositions. One new cs/linq/missed-select
at SelectionResultContractTests.cs line 174. The test immediately maps
each invalid array to a sealed candidate snapshot for PublishSelection.
This is six fixed inputs with no external count. Use the Capture method
group directly in a lazy Select to separate preparation from assertions.
The existing PNG suffix fixture has independent reasons to keep its
explicit construction and remains unchanged. The exact affected test
passed in 9.350 s. Targeted format passed with the existing workspace
warning in 18.262 s. No production change. Keep one local change pending
reanalysis and the service decision outstanding.

~~~powershell
git diff --check
git add -- tests/NeNeCommander.Application.Tests/SelectionResultContractTests.cs docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "test(search): 不正な候補の検証で所有済み行への変換を明示する (#536)"
~~~

### Local follow-up at a975908

The test-only change passed conformance, security and message checks
(112 rules, 28 registered cases) in 22.548 s. Repeat the same local
analysis with suffix 24 and analysis24 on clean a975908.

~~~powershell
git diff --name-only 1112a1f HEAD -- '*.cs'
git ls-files -- '*.cs'
Get-FileHash "$d/codeql-results-24.sarif"
~~~

Create 273.287 s, analyze 270.522 s and locked restore 3.630 s, exit zero.
SHA256 EC9DCE32156B304E81F87E9C4DD1756DA04DA0034A4CA02133D629B11D96BA43.
Exactly 1,908 tracked C# files, no embedded source. Compare results
against 23 with rule, path, line and full message. Only the
SelectionResultContractTests missed-select finding disappeared.
The seven reviewed findings from 22 remain. Zero unresolved locally.
No change to the 121 compilation, 20 extraction summary or 317
extraction message records. No diagnostic on the one changed C# path.
Six extractor restore failures remain. Ten project assets returned to
the user cache. No service submission or new service approval.

A separate D-only source overlay with #561 a8cdf91 exercises the two
shared session files. The clipboard task record on that branch owns
the probe evidence including refused assumptions about direct pane
admission. The live clipboard is still disabled. No integration or
visual acceptance follows from the local checks.

~~~powershell
git diff --check
git add -- docs/PROJECT_STATE.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "docs(search): 結果反映と一覧取り込みの再解析結果を記録する (#536)"
~~~

## December 25 — stop a caller batch at the first impossible row

The public PublishSelection boundary previously materialized the entire
caller collection before checking source membership. Even a three-item
source read all six repeated rows. A refused query read all three.
An application client can supply its own IReadOnlyList. The normal ranker
already uses owned rows. This is a resource and correctness check at
the same publication boundary, not a new ranking limit or input route.

Use query source cardinality for a complete result and zero for refusals.
Check fixed array lengths and sealed snapshots directly. For other
collections, ignore reported lengths and copy methods. Observe no more
than the first excess row and dispose before sampling pane context.
An overfull complete batch leaves the previous authority intact.
An invalid refusal still raises ArgumentException. Owned rows retain
their shared snapshot, fresh results and the final session check.
This bounds observed rows, not time spent inside a caller callback.

### Checks and failures

Local b3cc4c1 plus these edits. D output root is
`D:/NeNeCommander/outputs/issue-536-20261225`. The two
`publication-boundary/reproduction-1.txt` and `reproduction-2.txt`
parts preserve the commands, intermediate edits, failed setups, exact
fixtures, coverage and mutation queries. Read in order as separate
trial blocks. No remote update, native input, service or release claim.

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionPublicationBoundaryTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionPublicationBoundaryTests|FullyQualifiedName~SelectionResultContractTests|FullyQualifiedName~SelectionBoundaryContractTests|FullyQualifiedName~SelectionRankingSessionTests|FullyQualifiedName~SelectionCancellationContractTests|FullyQualifiedName~DescendantSelection' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/pub-bound.cobertura.xml"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionAdmissionAuthorityTests|FullyQualifiedName~HistorySelectionNavigationTests|FullyQualifiedName~BookmarkSelectionNavigationTests|FullyQualifiedName~DescendantCaptureTests|FullyQualifiedName~SelectionRankingSchedulingTests'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionPublicationBoundaryTests|FullyQualifiedName~SelectionSourceConnectionTests|FullyQualifiedName~SelectionQueryPresenterTests|FullyQualifiedName~SelectionSourcePresenterTests|FullyQualifiedName~SelectionWorkLaneTests|FullyQualifiedName~SelectionCancellationPublicationTests|FullyQualifiedName~DescendantPickerTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Sessions/SelectionCandidates.cs src/NeNeCommander.Application/Sessions/SelectionResults.cs src/NeNeCommander.Application/Sessions/CommanderSelectionCommands.cs tests/NeNeCommander.Application.Tests/SelectionPublicationBoundaryTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/SelectionCandidates.cs{473..1601}' --mutate '**/Sessions/SelectionResults.cs{916..1961}' --mutate '**/Sessions/CommanderSelectionCommands.cs{7365..7532}' --test-case-filter 'FullyQualifiedName~SelectionResultContractTests|FullyQualifiedName~SelectionPublicationBoundaryTests|FullyQualifiedName~SelectionBoundaryContractTests' --break-at 95 --output "$d/pub-bound-mut" --skip-version-check
Pop-Location
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionPublicationBoundaryTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/SelectionPublicationBoundaryTests.cs
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/SelectionCandidates.cs{473..1601}' --mutate '**/Sessions/SelectionResults.cs{916..1961}' --mutate '**/Sessions/CommanderSelectionCommands.cs{7365..7532}' --test-case-filter 'FullyQualifiedName~SelectionResultContractTests|FullyQualifiedName~SelectionPublicationBoundaryTests|FullyQualifiedName~SelectionBoundaryContractTests' --break-at 95 --output "$d/pub-bound-mut02" --skip-version-check
Pop-Location
~~~

Of the first four tests, two failed on unbounded reads. Accurate
enumeration and reentrant disposal passed. Two candidate
edits failed IDE0046 at SelectionResults line 37 before execution.
The final expression passed 39 Application tests, including fixed and
owned overflow, plus 30 other affected source and scheduling cases
and 63 Presentation tests. The initial filter token DescendantSelection
had no matching class. DescendantCaptureTests ran in the 30.
Cobertura reports all lines and branches of PublishSelection, the
changed candidate constructor and capture methods, and both result
factories exercised. No aggregate coverage claim. Whitespace returned
zero with a workspace load warning. CS-013 Inspect found zero findings
over 2,644 types and 17,314 members with 17,554 unresolved invocations.
The last two test assertions were strengthened after inspection.

First mutation score 24/26 (92.31%), below the required 95%. Empty
diagnostic text survived on the two distinct programmer errors. Verify
each reason and parameter separately. All five focused cases and the
test file's formatting then passed.
The unchanged mutation scope then killed 26/26 (2 CommanderSelectionCommands,
12 SelectionCandidates and 12 SelectionResults). No survivor or timeout.
No threshold or suppression change.

### Bounded publication measurements

The new D-only harness reuses the 10,000-entry fixture. Enumerate a
custom list advertising one row. Feed 10,000 real rows or a million
cyclic references. Count reads and require disposal, correct exception
kind, same last valid result on refusal and exact valid row references.
Compare the preserved publication-consistency/capacity DLLs (a936b5d
plus the prior listing edits) with b3cc4c1 plus this fix. Measurement
starts after list construction. The first shared probe build selected
the current DLL for both sides. The hash guard stopped before sampling.
Compile each in an isolated source folder and match both application
and domain SHA256 values before running prior/current/current/prior.
Tiered compilation off. Two processes per side, three discarded rounds
then nine measured per process. Medians of 18 individual calls below.
Timing overlaps other checks and has no latency guarantee.

| Input | Rows before / after | Allocated bytes before / after | Microseconds before / after |
| --- | --- | --- | --- |
| Same owned snapshot | 0 / 0 caller reads | 224 / 224 | 63.8 / 72.1 |
| Valid caller batch | 10,000 / 10,000 | 342,768 / 342,768 | 411.3 / 389.8 |
| Overfull complete | 1,000,000 / 10,001 | 24,777,984 / 262,496 | 34,795.85 / 295.85 |
| Invalid refusal | 1,000,000 / 1 | 24,778,064 / 376 | 37,883.15 / 6.3 |

The owned timing initially rose, so follow up without CodeQL or mutation
work. See steady.txt for the prior harness with verified DLLs in four
processes per side, nine rounds of 32 after three warmups. Process
medians ranged 40.65–68.10 us before and 48.27–66.33 us after.
One current process moved from about 41 to 70 us between rounds.
worker.txt first failed CA1416 on process affinity. worker-windows.txt
guards Windows, pins only its own process to logical CPU 2, checks the
mask and runs only the 10,000 owned path. Same order (current, prior,
prior, current, prior, current, current, prior), 31 rounds of 128 per
process after five warmups. Prior medians 66.60, 41.15, 67.67, 61.59 us.
Current 55.49, 41.60, 56.96, 40.90 us. Both remain 224 B/call.
The direction did not reproduce. Do not infer a normal latency
improvement or regression. The measured benefit is bounded work on
invalid inputs. This excludes ranking, rendering and user interaction.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Sessions/SelectionCandidates.cs src/NeNeCommander.Application/Sessions/SelectionResults.cs src/NeNeCommander.Application/Sessions/CommanderSelectionCommands.cs tests/NeNeCommander.Application.Tests/SelectionPublicationBoundaryTests.cs docs/SECURITY_MODEL.md docs/PROJECT_STATE.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(search): 元の候補数を超えた結果の読み取りを打ち切る (#536)"
~~~

### Local analysis and shared inputs at 64e6d46

The change passed the normal commit hook (112 rules, 28 registered
cases and the message check) in 25.617 s. Repeat local run 24 with
suffix 25 and analysis25. See codeql-25-commands.txt under the D
output directory for the exact invocation and comparison.

~~~powershell
git diff --name-only a975908 64e6d46 -- '*.cs'
git diff --name-only origin/main...64e6d46 -- '*.cs'
git ls-files -- '*.cs'
Get-FileHash "$d/codeql-results-25.sarif"
~~~

Create 328.981 s, analyze 258.913 s, locked restore 3.110 s, all
exits zero. SHA256 AAF8BA5ED7058F7890B1B6F50F6E1C23D26AE0027AA1DA626994DE9BFF3907E4.
All 1,909 tracked C# paths and no embedded source. Same seven reviewed
findings as 24 by rule, path, line and full message. No new finding.
Same 121 compilation, 20 summary and 317 extraction messages by type,
path and text. Six extractor-side restore failures. Of 406 changed
C# paths on this branch, 177 located diagnostics in total and none
on the four changed since 24. The service was not updated.

A D-only joint probe with #561 at 840c482 confirmed the three overlapping
C# files against separate git merge-file outputs. All 29 targeted
Application cases and 113 Presentation cases passed. The #561 task
record on its branch owns the detailed commands, pending reconciliation
of PROJECT_STATE and SECURITY_MODEL and the shortcut limitation.

The last run here finished at 13:51:36 JST. The companion mutation
run on #561 finished at 13:52:18. Results were collected after the
session resumed around 23:21 JST. There is no evidence of continued
execution through this gap. The first chat timestamp after resumption
mislabelled UTC as JST. The log times above are from the Windows clock.
Local main remained clean at 28bd793 (per-command workspace path
specified for the sandbox account after the ordinary status check
reported the different owner). No global Git configuration change.

~~~powershell
git diff --check
git add -- docs/PROJECT_STATE.md docs/quality/2026-12-08-pane-preview-connection.md
git diff --cached --check
git diff --cached --stat
git commit -m "docs(search): 候補上限の解析結果と組み合わせ試験を記録する (#536)"
~~~

## December 26 — listing during clipboard refresh

The [clipboard trial record](https://github.com/hideyukiMORI/NeNeCommander/blob/feat/561-file-clipboard/docs/quality/2026-11-30-file-clipboard.md#december-26--compiled-release-paths-and-joint-copy)
owns commands and results for the local combination of afb003d and
6c0fc1b. Three private NTFS copies confirmed the second pane displayed
a newly enumerated entry despite an injected first-pane read failure.
The search changes after 64e6d46 are documentation only. Reuse the
unchanged selection and display results above. Keyboard, IME, final
design and service acceptance remain open. hide authorized ordinary
branch pushes and updates to both Draft descriptions on December 26.
The authorization excludes analysis file submission and integration.

## December 26 — keep the same selection past the old probe deadline

The December 8 timeout remains unexplained. Unlike the December 25
cancellation trials, this case keeps beta.png selected while withholding
the completed PNG from the caller for more than the old 12 s probe limit.
The earlier timeout still counts as a failure. No product timeout or
existing test changed.

Use the December 25 late-source offscreen harness and the same two
hash-checked fixtures. No App, Presentation or Windows source changes
since 5b3e6ba. Preparation stopped before building because the old Domain
DLL differed. Replace both Application and Domain DLL/PDB pairs from
the #536 Release output at 7247d74 and match both DLLs to the current
publication-boundary inputs. The local preparation record includes the
initial stop and correction. Locked restore and Release build succeeded
with zero warnings or errors. The dedicated runner uses a 65 s process
guard and the original 12 s waits before and after the explicit hold.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-536-deadline-20261226'
Get-Content "$d/preparation.txt", "$d/launch.txt"
Get-Content "$d/hold.json" -Raw | ConvertFrom-Json
~~~

One process completed in 15.990 s with 38/38 conditions and four reads.
The UI sampled the pending selection 196 times over 12,261 ms, at most
64.19 ms apart. At the deadline the pane was idle while the preview
was still waiting. No old text, premature image or cancellation. The
image attached once by the observation 31.27 ms after the last held
sample. Selecting alpha.txt restored the 65,536-unit text in 61.56 ms.
Escape detached the view and the held pixels could no longer be copied.
No launch or worker failure. See hold.json, hold.json.trace, hold.json.run
and inputs.csv in the same directory.

This demonstrates recovery from a delayed result with a responsive UI.
It does not measure a composited frame or reproduce a dispatcher stall.
The old idle flag alone cannot distinguish these cases.

## December 27 — PNG read completed while the UI thread was blocked

The December 26 trial delayed delivery with a responsive dispatcher.
The complementary question is whether a completed read loses the selected
image when the UI thread cannot process its continuation past the old
12 s observation deadline. Only the private probe changed. It releases
the completed PNG, blocks its own offscreen UI thread for 12,250 ms
and samples before returning to the dispatcher. The normal wait for
recovery starts after this deliberate pause. The original 03 failure
and watchdog remain unchanged.

At 54b177e the product and test inputs are unchanged from 7247d74.
The copied probe reused the December 26 dependencies and fixtures after
checking inputs.csv. Locked restore and Release build passed without
warnings or errors. The one nonactivating process ran at 22:17:15–36 JST,
exited 0 after 21.533 s and passed 39/39 conditions. Four reads, no
launch, no reported worker faults.

- Read 3 finished in 37.37 ms. At the next sample after a 12,265.69 ms
  UI gap the task had completed, beta.png remained selected, the pane
  was idle and the preview still showed Waiting with no image attached.
- The image attached exactly once by the observation 65.36 ms later.
  Selecting alpha.txt restored the 65,536-unit text in 65.09 ms.
  Escape detached the view and released the image lease.

An idle pane and waiting preview can coincide with either an outstanding
read or an already completed one. The old trace lacks the read state
and dispatcher intervals needed to distinguish these conditions. Neither
controlled delay lost the selection. This does not establish the original
cause, rendered frame timing, real keyboard, focus, IME or design acceptance.

~~~powershell
$stall='D:/NeNeCommander/outputs/issue-536-dispatch-20261227'
Get-Content "$stall/preparation.txt","$stall/launch.txt","$stall/dispatch.json.run"
Get-Content "$stall/dispatch.json" -Raw | ConvertFrom-Json
~~~

## December 27 — Preview536-01 input trial prepared

The separate D build uses the #536 preview composition from 044808b
(no product or test changes since 7247d74) and verified the earlier
fixture and assembly hashes. Listings, settings, launches and file
operations are scripted. The production preview reader reads only
the two generated samples during the prescribed steps. The window
observes the expected initial key on its existing PreviewKeyDown
route and separately waits for the control state. No input strings,
paths or file contents go into the receipt.

The locked restore and self-contained Release publish succeeded.
On HERO the nonactivating run mapped F4, scrolled long text via
ChangeView, dismissed the dock, mapped F3, switched to PNG and back
and dismissed the picker. It checked four reads, cleared controls,
a disposed image lease, no file launch and unchanged sample bytes.
It exited 0 with 27 offline rows. The validator rejected this offline
receipt, a nonzero exit, short and extended sequences and a wrong
stage at every position. All 523 archived files matched staging.

Preview536-01.zip is 98,254,236 bytes. SHA-256
`CF0A028A6924B3BC8105519E7C3A805CD78F67F6211236B2F18AD2B954C14158`.
The dedicated manual run requires initial key events, native scrolling,
query focus and focus return to the left list on both dismissals.
At preparation time the manual run was pending. This trial does
not cover IME, accessibility, other DPI settings or design acceptance.

~~~powershell
$pk='D:/NeNeCommander/outputs/issue-536-keys-20261227'
Get-Content "$pk/commands.txt","$pk/archive.json","$pk/Offline-*.run"
pwsh -NoProfile -File "$pk/verify.ps1" -SelfTest
~~~

## December 29 — Preview536-01 first manual receipt

hide supplied the first manual JSONL. All 27 rows matched the expected
kit, mode, order and exact stage text. The 1,647-byte evidence copy matched
the original byte for byte and by SHA-256. Keep the receipt local.
The source and tests at 682ebde are unchanged from the kit input 044808b.

F4 displayed the read-only 65,536-unit text. Its vertical offset increased.
Escape dismissed it and returned focus to the list. F3 focused the query
with the text selected for preview. Down selected the PNG and cleared the
text. Up restored the text and detached the image. Escape returned focus
to the list again. The final checks observed four preview requests, a
disposed image lease, zero launch requests and unchanged sample bytes.

The last two stages were checks-ok and exit-ok. CompositionAppEntry wrote
exit-ok after Application.Start returned with Environment.ExitCode set to
zero. The launcher observed the process separately. Its window was already
closed and hide could not confirm the displayed code. The JSONL does not
contain that external observation. No TrialExit was supplied to verify.ps1
and no overall validator PASS is claimed. Do not rerun the first trial.
For the next distinct trial, retain the launcher result automatically.
IME, DPI, screen reader, design and installed-build checks remain separate.

~~~powershell
$pk='D:/NeNeCommander/outputs/issue-536-keys-20261227'
$ev='D:/NeNeCommander/evidence/issue-536-keys-20261227'
$receipt=Get-ChildItem -LiteralPath $ev -File -Filter 'Preview536-01-*.jsonl'
if (@($receipt).Count -ne 1) { throw 'Expected the first receipt only' }
$script=Get-Content -LiteralPath "$pk/verify.ps1" -Raw
$sequence=($script.Split("`n") | Where-Object { $_.StartsWith('$steps=') }).Split("'")[1].Split(',')
$rows=[IO.File]::ReadAllLines($receipt.FullName)
if ($rows.Count -ne 27 -or $sequence.Count -ne 27) { throw 'Count' }
for ($i=0; $i -lt 27; $i++) {
    if ($rows[$i] -cne ('{"kit":"Preview536-01","mode":"manual","stage":"'+$sequence[$i]+'"}')) { throw "Stage $i" }
}
git diff --name-only 044808b 682ebde -- src tests
~~~

## December 29 — SearchIme536-02 first manual receipt

On FAMICOM hide observed PASS and exit code 0. The validator matched
all 18 manual stages and the launcher row recording process exit 0.
The 1,158-byte local evidence copy matched the original byte for byte
and by SHA-256. Do not repeat this run. This independent trial does
not recover the missing external exit code of Preview536-01.

F3 focused the search query. During Japanese composition the window
reported the start and end of composition with the same query focused.
Committing あ retained the picker with one matching text preview and
no launch request. Clearing the query restored two rows. Escape closed
the picker, cleared preview text and restored left-list focus. Sample
bytes were unchanged. The probe observes composition and its result,
not the physical key used to commit. Listings and launch recording
were scripted. This does not establish other IME paths, DPI scaling,
screen reader behavior, design acceptance or installed package behavior.

The D-only harness reused the previous input, picker and preview sources.
There was no product or test delta from 044808b to 3baf30a. Locked restore,
self-contained Release publish and the offscreen text-setting check passed.
All 523 archived files matched staging. Synthetic launcher checks recorded
0, 1 and -42 correctly. The verifier accepted only 0. Reuse that preparation
and the first physical result for this documentation-only update.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-536-ime-20261229'
$ev='D:/NeNeCommander/evidence/issue-536-ime-20261229'
$log=Get-ChildItem -LiteralPath $ev -File -Filter 'SearchIme536-02-*.jsonl'
if (@($log).Count -ne 1) { throw 'Expected one first receipt' }
pwsh -NoProfile -File "$kit/verify.ps1" -Log $log.FullName
Get-Content "$kit/commands.txt","$kit/archive.json","$kit/TRIAL.md"
git diff --name-only 044808b 3baf30a -- src tests
~~~

## December 30 — search and preview live status

F3 and the explicit picker sources use the existing SelectionQueryPresenter
status. The shared F3/F4 preview announces only its localized title,
including refusals. No live region was added to file contents, paths or
the input editor. Retiring the picker or preview cancels the pending notice.

The nonactivating HERO probe used a separate copy of the connected test
composition with generated files and a scripted port. It did not run the
first manual kits, touch the system clipboard or send desktop input. The
observer checked the test process ID and subscribed to LiveRegionChanged
only on that window's subtree. It cached the source ID and accessible name
at delivery. The combined XAML includes both changes. The four edited C#
files matched the Draft inputs, including identical LiveStatusText on both
branches. Keep one copy at integration.

The initial Japanese run delivered duplicate settled counts after a quick
waiting state. The fix updates visible text immediately and restarts a
one-shot 150 ms dispatcher timer for changed text. Repeated rendering
does not restart it. Only the latest nonempty caption is eligible.
Silent replacement retires pending work. The interval is a UI choice,
not a timing guarantee or a change to command execution.

The first locale override was overwritten by the session. Count only the
Japanese result from that batch. After selecting English and Simplified
Chinese in the fixture settings, all three traces matched the shipped
catalogs in order, 11/11 each. A second Japanese probe added F4, PNG and
an asynchronous Copy after refused Paste. The preliminary tally mapped
two new preview stages to the wrong control (11/13). The exact comparison
below verified all 15 received events against their proper sources. No
stale refusal after Copy, duplicate count on redraw, late cancellation
on close, path, query or file body in the traces. This is UI Automation
delivery, not actual speech, DPI, design, packaged or integration acceptance.

~~~powershell
$out='D:/NeNeCommander/outputs/issue-536-561-status-20261230'
pwsh -NoProfile -File "$out/verify-events.ps1"
Get-Content "$out/proof-ja/observer.received","$out/locale-en/observer.received","$out/locale-zh/observer.received","$out/extra-ja/observer.received"
~~~

The local observer, test inputs, earlier failures and commands stay under
that output directory. The assertions are specific to these fixture states.
The source and XAML changes are confined to the App views. Reuse the
unchanged input, ranking, transfer and lifecycle proof above.

Release build passed with no warnings or errors. The first dotnet test
run with a 60 s timeout exited 3 with zero tests. It established no
result. Direct execution of the same built runner with the same filter
and a five-minute limit passed 25/25 in 3.009 s. The cause of the first
runner failure is unknown. See 536-test.log and 536-direct.log.

~~~powershell
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
$tests='tests/NeNeCommander.Presentation.WinUI.Tests'
$filter='FullyQualifiedName~SelectionQueryPresenterTests|FullyQualifiedName~SelectionPreviewPresenterTests'
dotnet test --project "$tests/NeNeCommander.Presentation.WinUI.Tests.csproj" -c Release --no-restore -- --filter $filter --timeout 60s
& "$tests/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.Presentation.WinUI.Tests.exe" --filter $filter --timeout 5m --output Detailed
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
~~~

## December 30 — picker width transitions

The existing template stayed stacked at 945.6 and 1265.6 effective pixels
despite its 820 threshold. The directly loaded grid now uses the window
width at load and on resize, following the keyboard help view pattern.
This replaces the ineffective trigger and keeps the same token, two
regions, controls, input owner and preview. Retirement removes both
layout callbacks. No styling, ranking or file access changes.

HERO, nonactivating offscreen WinUI fixture. At observed scale 1.25
the initial three languages each reproduced both wide failures. The
corrected picker opened wide and retained its query control, list,
selected row and preview control through 1600x900, 800x600, 1040x675,
1045x675, 1200x675 and 800x600. All three processes exited 0. In all
18 observations the list and preview were side by side above the
threshold and stacked below it, including effective widths 817.6 and
821.6. The 65,536-unit text remained present. At 1200x675 the preview
body's visible height increased from 56.8 to 203.2 effective pixels.
At 800x600 the native minimum height still exceeds its allocation.
The first line ended at 18 within 26.4 visible units. Bounds are not
pixel captures. No other display scale, physical focus, installed build
or final design acceptance is claimed.

The private composition kept the earlier joint dependencies and scripted
port. Its picker source matches this change and the template also has
the clipboard live setting. The app Release build had zero warnings or
errors. CS-013 had no findings. The native regression checks the changed
layout and reuse of existing controls. The input and resource behavior
above is unchanged.

~~~powershell
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
$trial='D:/NeNeCommander/outputs/issue-561-open-failure-20261230/display'
Get-Content "$trial/commands.txt"
pwsh -NoProfile -File "$trial/verify-width.ps1"
~~~

For the same fixture, the regression fails if a wide result overlaps
the list horizontally, a narrow preview overlaps it vertically or the
first line no longer fits. Retain the initial and corrected observations
under the same directory. The kit used no desktop input or live clipboard.

## December 30 — Fit the text preview at 800x600

The prior narrow F3 and F4 observations above are superseded for the
measured configuration. Three stacked notices left 26.4 and 27.2 DIPs
respectively for a 32-DIP text box. The shared preview now wraps the
three unchanged text blocks with the existing semantic spacing panel.
The picker also drops an empty row and its second gap between the path
and content. With wrapping alone the picker still exceeded its parent
by one physical pixel. No new style, input path or file read was added.

### Native regression

On HERO at 125%, use the offscreen nonactivating window with the same
synthetic UTF-8 sample, 65,536 displayed units, visible read and display
notices, and a populated operation status. For each of ja, en and zh,
open F4 and F3 separately. Resize through 800x600, 1040x675, 1045x675,
1200x675, 1600x900 and 800x600. At the last size also substitute the
localized read-limit notice with 262,144 in the fixture for a seventh
layout observation. That substitution tests label length only.

Intersect the text box with each ancestor up to the root. Fail on a
loss of 0.01 DIP or more on either axis, less than 32 DIPs visible
height, a trimmed notice, overlapping controls, incorrect list placement
across 820 DIPs or inability to scroll to maximum and back. Allow one
physical pixel of rounding on other control bounds. All six original
800x600 cases failed the text box check. All 42 updated observations
passed, including the query, list, picker status, Cancel, Close and
three notices as applicable. Minimum visible heights at 800x600 were
44 DIPs in F3 and 41.6 in F4. The scroll offset reached maximum and
returned to zero. This checks control bounds and scrolling, not glyph
pixels. The last character rectangle extended 2–3 DIPs beyond the
reported scroll viewport in the first pass. Final glyph rendering,
other scales, physical focus and design acceptance remain unverified.

The private composition reused the joint dependencies, with no live
clipboard, file launch or desktop input. The F4 proof uses the shared
template before the picker-only row edit. F3 was measured again with
the final XAML matching the worktree. Each process exited 0. The final
Release build had zero warnings and errors. The change affects only
layout, so native geometry checks and the app build cover this delta.

~~~powershell
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
$trial='D:/NeNeCommander/outputs/issue-536-preview-fit-20261230'
Get-Content "$trial/commands.txt"
pwsh -NoProfile -File "$trial/verify-fit.ps1"
git diff --check
~~~

## December 30 — Preview scaling and last line

At 800x600 and 150% the previous Japanese layout left 7.3 DIPs of
text in F3 and 4 in F4. At 200% both boxes fell outside their parents
at 800x600 and 1200x675. Keep the same selection, preview owner, tab
order, commands and font sizes. The two surfaces now scroll vertically
when the available height falls below their content minimum. The
picker shares a line for title and source, wraps hints beside Cancel
and gives the preview two thirds of the stacked results area. The dock
places Close next to the heading. Only the image host is bounded by
the dock viewport. Capping its entire content also clipped the notices
and text in an intermediate trial. Detachment clears the image binding.

### Offscreen WinUI regression

HERO, synthetic UTF-8 and PNG, no desktop input or live clipboard.
Use the earlier private composition with the operation status populated.
The ordinary window ran at 125%. For 100%, 150% and 200%, attach the
same content to a private DesktopWindowXamlSource and set the bridge
override. Verify the observed XamlRoot scale and client size. These are
controlled scale tests. No physical monitor change or installed build
is covered.

For each language (ja, en, zh) and each surface, resize from 800x600
to 1200x675 to 1600x900 and back to 800x600 with the longer localized
read-limit notice substituted on the last pass. Bring the query or
Close, Cancel where applicable and the read-only text into view.
Check the ancestor intersection, notices, hints, list placement at
820 DIPs, control overlap and both scroll extents. No outer scrolling
was needed at 100% or 125%. At higher scales controls can be reached
in sequence. At 800x600 the smallest visible text box heights were:

| Observed scale | F3 (DIP) | F4 (DIP) |
| --- | ---: | ---: |
| 100% | 194 | 138 |
| 125% | 113.6 | 77.6 |
| 150% | 76 | 52.7 |
| 200% | 44.5 | 32.5 |

Scroll the 65,536-unit sample down and right. Render only its TextBox
with RenderTargetBitmap. Compare the last ink band near the final
repeated Latin suffix with an interior row at the same scale. Check the
rightmost ink position and a gap below it. The 2–3 DIP coordinate
difference above did not indicate lost descenders in this sample.
All 96 layout and raster observations passed. F3 uses the unchanged
picker evidence from the revised run. F4 uses the image-bounded run.
Two short viewports used another same-scale reference because only
one full text row was present.

F3 switched from text to the shared PNG and back at 125% and 200%
in English. In the 200% English F4 trial, 56.5 DIPs of a 75-DIP image
were initially visible. The bounded image now fits in 56.5 DIPs.
All 12 F4 image cases fit vertically and detached on dismissal. A
same-turn Down then F4 timed out in the initial fixture. The host
requires an idle pane. Opening after movement settled passed. This
change adds no deferred key replay. Physical focus, assistive speech,
other font settings and design acceptance remain open.

Release build passed with zero warnings and errors. CS-013 reported
no findings. Verification targets the layout and native binding lifetime.
The content readers, command mapping and providers are unchanged.

~~~powershell
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
$trial='D:/NeNeCommander/outputs/issue-536-preview-raster-20261230'
Get-Content "$trial/commands.txt"
pwsh -NoProfile -File "$trial/verify-raster.ps1"
git diff --check
~~~

## December 30 — F4 immediately after movement

The same-turn failure in the scaling run above reproduced without a
window. The move to beta.txt completed successfully, but the pane still
owned its posted cleanup when F4 arrived. The original regression pair
failed on immediate admission and passed on rejecting a held move.

Only explicit pane preview asks AsyncWorkOwner to finish an already
successful run before reconciliation. This uses the same locked,
idempotent completion and disposal as replacement work. It does not
change normal completion scheduling. The check applies to a completed
pane run regardless of the preceding command. It never waits, queues an
intent or bypasses a live interrupt, stop, fault or the fresh receipt
check. The posted callback cannot clear a later run.

The affected host, ordinary dispatch, dismissal and owner tests passed
103/103. Two further owner tests passed 2/2 for duplicate cleanup,
replacement, Escape and stop. The Release app built with zero warnings
and errors. CS-013 reported no findings. The new owner method has one
caller. The tested boundaries include reentry and pending or failed
dispatch. Key mapping, file policy and the preview reader did not change.

On HERO, the private offline fixture used the #536 Release dependencies
and the branch window sources. Open F3, switch text to PNG and back,
dismiss and wait for idle. Then invoke the mapped Down and F4 in the
same callback, with no dispatcher turn between them. Require an immediate
receipt for beta.png and a displayed image. Dismiss, then repeat with Up
and F4 for alphaあ.txt and the 65,536-unit text. Run both pairs twice
per scale. All eight receipts and previews matched, with eight dismissals,
intact fixtures and no launches. The ordinary window at 125% and private
scale override at 200% both exited 0. This tests the mapped input path
without physical keystrokes, desktop activation or a clipboard service.

~~~powershell
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PanePreviewAdmissionTests|FullyQualifiedName~PanePreviewDismissalTests|FullyQualifiedName~CommanderSelectionHostTests|FullyQualifiedName~SelectionOrdinaryDispatchTests|FullyQualifiedName~SelectionOrdinaryFailureTests|FullyQualifiedName~AsyncWorkOwner'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~AsyncWorkOwnerTests.CompleteSuccessfulRunWhen'
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
$trial='D:/NeNeCommander/outputs/issue-536-preview-admission-20261230'
Get-Content "$trial/commands.txt"
pwsh -NoProfile -File "$trial/verify-turn.ps1"
git diff --check
~~~

## December 30 — Return to the original file row

At 0355b87, the native F4 dock and F3 picker each returned focus to
the selected ListViewItem in all 20 observations. The selected item
object, both immutable pane snapshots and the active side stayed the
same. The keyboard context was FileList after dismissal. The checks
require the actual row container and its content, so merely returning
to the list or restoring the same index in another pane would fail.

Use the nonactivating Japanese WinUI fixture at 800x600, first at the
normal 125% and then at a private 200% XAML scale. Both panes contain
separate synthetic copies of alphaあ.txt and beta.png. Repeat each
sequence on the left and after switching to the right with mapped Tab.

- F4. Mark the text entry with Space. Open its preview and dismiss
  separately with mapped Escape on Close, mapped Escape in the read-only
  text and the Close automation peer. Move to the PNG and repeat the
  two Close cases. Require the receipt to match both side and entry,
  the correct content to appear and the dock and image to detach.
- F3. Mark the text entry and move to the PNG. Before every open,
  require the text entry to be the sole mark and the PNG to own focus.
  Verify initial query focus. Set the query to alpha and wait for one
  result and the 65,536-unit text. Dismiss separately with mapped
  Escape in the query, result row, body and Cancel button, then with
  the Cancel automation peer. Require the picker to detach.

All four processes exited 0 with intact files and zero launches. The
fixture used the branch Release assemblies and unchanged focus and
preview view sources. It observed native XAML focus and used in-process
key mapping, programmatic focus and button invocation. Physical keyboard
routing, pointer gestures, IME and screen reader output remain separate.
No product source changed. The private runs exercised existing behavior.
Only the evidence record and diff need repository verification.

~~~powershell
$trial='D:/NeNeCommander/outputs/issue-536-preview-return-20261230'
Get-Content "$trial/commands.txt"
pwsh -NoProfile -File "$trial/verify-return.ps1"
git diff --cached --check
~~~

## December 30 — Accessible preview names

On 2190d64 the F3 and F4 scroll viewers had empty UI Automation
names, as did the image inside each named preview host. Give each
viewer its existing localized title. Label the shared image through
the active preview notice and clear that relation when its owner
detaches. This reuses the displayed type and dimensions without
putting a path or file contents in the name.

The private WinUI fixture used synthetic files and a nonactivating
offscreen window. The observer checked the fixture HWND and process
and read only the relevant controls in that window. Compare the
following states with the shipped ja-JP, en-US and zh-Hans resources.

- F3 with UTF-8 text, then a 2 × 2 PNG, then no matches. Check the
  search title, query and scope help, results, count and Cancel. No
  preview content, read details or selected path may survive no matches.
- F4 with text, then PNG. Check the pane title and Close. In both
  views check the text limit and read notices, and the actual image
  control's name against the localized image notice.
- Close F4. No matching preview or picker controls may remain.

All 18 states passed after the fix. All 15 scroll and six image
observations changed from empty to the expected names. A separate
native run confirmed the shared image label was absent initially,
pointed at each active notice and cleared after each dismissal.
These checks cover the changed XAML and attachment behavior. File
reading, input routing and command contracts are unchanged. Actual
screen reader speech remains unverified.

Release build passed with zero warnings and errors. CS-013 Inspect
reported zero findings. The local command record covers the private
fixture publishes and observations. The verifier rechecks the saved
snapshots and attachment trace without opening a window.

~~~powershell
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
$trial='D:/NeNeCommander/outputs/issue-536-preview-access-20261230'
Get-Content "$trial/commands.txt"
pwsh -NoProfile -File "$trial/verify-access.ps1"
git diff --cached --check
~~~

## December 30 — Combined desktop acceptance

The maintainer reported all requested checks passed on the dedicated
FAMICOM PC using the unpackaged 0.1.0-beta.6 build from local integration
commit `727c37f`. It combined search `24c3a3e` and clipboard `b3b6e6a`.
The operator accepted the search design at the standard and a second
display scale, the match between selection and text or PNG preview,
spoken selection feedback, Japanese composition, return to the list
and visible and spoken focus. This closes the requested manual display,
speech and design check for this build.

The returned form matched the empty template byte for byte. The evidence
is the maintainer's separate explicit report for A2 through A4. The
maintainer confirmed 3840 × 2160 at both 100% and 150% scaling. No
Windows build, language configuration, reader settings, audio capture
or process exit code was supplied. This does not recover the earlier
launcher exit code or establish packaged behavior. Keep the first
receipts unchanged. No product code changed.

## December 30 — Typed read requests and search completion

The local combined tree `80c23c10cb1b70c4c95fa70210a7945268d93680`
used main `f132ca3` with the two feature Drafts and six input ownership
tests. The subsequent display measurements changed three documents only.
The combination changes command, pane, file operation and shutdown behavior.
Focused picker checks alone could not establish the shared impact.

The initial canonical run passed conformance and gate proofs, locked restore,
format verification, Release build (zero warnings and errors) and external
record closure. The format workspace reported missing Debug references
for the desktop project. A separate check of the affected test project
passed. Of 5,883 tests, 5,862 passed and 20 needed live roots (17 WSL and
three recycle). The single failure stopped the run before coverage.

The old null test selected DirectoryReadRequest.Create by name and required
one match. Adding the descendant overload made that ambiguous. The existing
typed tests now cover both location and descendant at boundaries zero and
one. They assert the exact exception and parameter name. The valid-count
case retains the previous check. No shared reflection rule, production
code, exception behavior or threshold changed. All nine tests in the two
affected classes passed. The original failed run remains recorded.

The previously unexecuted coverage stage passed report validation on
`13711ab395aed0549be153ff3e59c6d73605b1f1`. It ran 5,843 tests in
the four measured projects, with 5,823 passes and the same 20 environmental
skips. This is a separate collection, not a successful full gate.

| Layer | Lines | Branches |
| --- | --- | --- |
| Domain | 176/186 | 150/150 |
| Application | 8046/8668 | 3768/3826 |
| Infrastructure.Windows | 6934/7173 | 3847/4094 |
| Presentation.WinUI | 5006/5243 | 2742/2871 |

DirectoryReadRequest line 54 is the private nested location record's
empty derivation marker. No behavior is dispatched through that override.
The session completion switch, in contrast, had reachable gaps at lines
519 and 522–528. The existing tests took history and bookmark paths but
did not prove dispatch of a command, a visible item or a descendant.

The first four cases passed but the commit check rejected the boolean
mode parameter under CS-002. The final fixture uses separate cases and
replaces the target identity after capture to model a stale result.

Four focused cases on combined tree `90c9cb8b8e16b329d9fd25a431b7560e2712ce34`
passed. The normal session switched the active pane once, opened the
selected folder once, and focused a current descendant after checking
its identity both before and after reading its parent. A stale candidate
caused no read. Repeating completion preserved both panes and the active
side. The focused report executed lines 522–528 and both outcomes reported
at 526. It measured 8/10 at the switch in isolation. Do not add that to the
earlier 7/10 or infer a new project percentage. The test-only changes
passed affected format verification and CS-013 Inspect reported no findings
(19,026 unresolved invocations). Further release and integration review
remains open. The combined tests use scripted ports and no desktop input.

Local evidence is under D:/NeNeCommander/evidence/issue-564-preflight-20261230.
Keep quality-01.log, the four original summaries, coverage-01.log,
dispatch-final.xml, and the focused logs distinct. Run the commands below
only at the corresponding revisions described above.

~~~powershell
pwsh -NoProfile -File ./eng/check.ps1
$at='tests/NeNeCommander.Application.Tests'
dotnet test --project "$at/NeNeCommander.Application.Tests.csproj" -c Release --no-restore -- --filter 'FullyQualifiedName~.NullGuardTests.|FullyQualifiedName~.DirectoryReadRequestTests.' --timeout 3m --output Detailed
dotnet build "$at/NeNeCommander.Application.Tests.csproj" -c Release --no-restore -nr:false
pwsh -NoProfile -File ./eng/verify-coverage.ps1
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
$ev='D:/NeNeCommander/evidence/issue-564-preflight-20261230'
$w='D:/NeNeCommander/worktrees/issue-564-preflight-20261230'
dotnet test --project "$at/NeNeCommander.Application.Tests.csproj" -c Release --no-restore -- --filter 'FullyQualifiedName~.SelectionDispatchTests.' --coverage --coverage-settings "$w/eng/coverage.settings" --coverage-output-format cobertura --coverage-output "$ev/dispatch-final.xml" --timeout 3m --output Detailed
~~~
