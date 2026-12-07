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
