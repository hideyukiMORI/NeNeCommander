# Search and shared preview connection — December 7, 2026

Issue: #536; shared content preview #533/#534. Status: connected Draft trial; final native/design acceptance remains.
Baseline: local `7f64242`, published Draft #613 `f8121ae`, main rules `75bb180`.

## Usable unit and invariant

hide asks to connect the unfinished work after the full rule audit. Complete one
normal input/view path over the active pane's currently visible items, with the
existing ranking and shared text/PNG preview, qualified open, cancellation and close.
This does not traverse subdirectories, search file contents or claim final design,
all preview formats/providers, all source tabs or release acceptance.

SelectionSession remains the only candidate/query/result/admission owner. Existing
CommanderSelectionHost, AsyncWorkOwner and CommanderRenderCycle own asynchronous
ranking, preview, retirement and normal shutdown. Existing pane/navigation/launch
owners execute an accepted result after resource drain and fresh validation. Views
forward input and render immutable facts; they never execute file operations.

Reuse accepted main lifecycle proof and the existing search ranking/reader/parser/
renderer tests when their inputs are unchanged. Candidate197's six actual App sources
and seven203 native cases are retained in the existing composition record. Moving
that composition into the normal build needs build proof; new UI/input wiring needs
focused mapping, selection, cancellation and native control checks. No unrelated
transfer/delete test, whole-repository hash census or performance experiment is selected.

## Connected result and selected evidence

The ordinary App now composes the previously proved window owner and one visible-item
picker. F3, query editing, results, text/PNG preview, no-results clearing, qualified
open, Escape, source-qualified row rejection and view retirement are connected.
The original palette/context routes and startup/settings owners remain their owners.
Main's rule audit is merged into the candidate; only state/index conflicts needed
manual resolution. This is a usable Draft trial, not completed #536/#533/#534 or a release.

Working artifacts and original failures are under
`D:/NeNeCommander/outputs/search-connection-20261207`. The normal executable is:
`D:/NeNeCommander/worktrees/issue-536-search-design/src/NeNeCommander.App/bin/Release/net10.0-windows10.0.26100.0/win-x64/NeNeCommander.App.exe`.
Use F3 from a loaded file list. Query/results use Up/Down, Enter and Escape; Tab reaches
the native preview. Only visible loaded names are searched. The trial can use the
ordinary file operations outside the picker; it is not a new read-only application.
It has not replaced or stopped hide's existing beta.6 process/settings.

| Selected unit | Result and reason |
| --- | --- |
| Normal Release App (`app-build-08`, 13.91 s) | Zero warnings/errors after the explicit corrections below; normal XAML and all actual composition sources compile together. |
| `picker-focused-01` | 80 passed, 0 skipped: eight new picker input/row-ownership cases and changed mapper/direct label consumers. |
| `picker-hints-01` | 21 passed, 0 skipped: direct canonical-key-map help/hint consumers, using the same already-built test assembly. |
| `picker-cancel-01` | 18 passed, 0 skipped: four new cancellation publication cases and directly affected host/drain/view-state cases. |
| `picker-cancel-02` | Four corrected test declarations passed; the 14 unchanged successes above are reused. Product inputs did not change for this correction. |
| `native-result-03` | 16 conditions passed: actual offscreen nonactivating WinUI controls, real D-owned UTF-8/PNG through WindowsContentPreviewPort, query transitions, cancel/reopen/qualified handoff and no worker defects. Final `native-result-04` also passed all 16 conditions, now requiring the view reference, overlay content and visibility to be released after both cancel and submit. |
| CS-013 App responsibility | Existing canonical engine over 61 normal App sources, with current inward references: zero findings. CommanderWindow is 291 logical lines; generated XAML/nameof leaves seven unresolved invocations in this source-only measurement. Normal build resolves XAML. |

Exact ordinary commands (each run's log/result retains its suffix and original outcome):

```powershell
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter "FullyQualifiedName~SelectionPickerInputTests|FullyQualifiedName~SelectionPickerViewStateTests|FullyQualifiedName~KeyboardIntentMapperTests|FullyQualifiedName~CommandLabelCatalogTests|FullyQualifiedName~SelectionTranslationTests" --report-trx --report-trx-filename picker-focused-01.trx --results-directory D:/NeNeCommander/outputs/search-connection-20261207/test-results
dotnet tests/NeNeCommander.Presentation.WinUI.Tests/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.Presentation.WinUI.Tests.dll --filter "FullyQualifiedName~KeyHintPresenterTests|FullyQualifiedName~KeyboardHelpTests|FullyQualifiedName~FooterKeyHintTests" --report-trx --report-trx-filename picker-hints-01.trx --results-directory D:/NeNeCommander/outputs/search-connection-20261207/test-results
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter "FullyQualifiedName~SelectionCancellationPublicationTests|FullyQualifiedName~SelectionPickerViewStateTests|FullyQualifiedName~CommanderSelectionHostTests|FullyQualifiedName~SelectionDrainStateTests" --report-trx --report-trx-filename picker-cancel-01.trx --results-directory D:/NeNeCommander/outputs/search-connection-20261207/test-results
```

`picker-cancel-02` selects only `FullyQualifiedName~SelectionCancellationPublicationTests`.
The native source uses the existing retained host project with current App sources;
only startup/private observation/test ports differ. Locked restore and Release build
use `-p:EvidenceOutput=D:/NeNeCommander/outputs/search-connection-20261207/native-build`.
Run receipts record the exact executable/result argument, PID, start/end and exit.
The launcher records the exact accepted path instead of starting an external app;
listing/settings are scripted. The content reader, native PNG decoder and image renderer
are the actual production implementations. No shared-desktop input was injected.

## Original failures and corrections

- Build 01 rejected inaccessible pending/cancelling `Open` and indexed-collection LINQ.
  Immutable source identity is now exposed without action internals; indexed access is direct.
- Build 02 rejected four style diagnostics; corrected at source, with no suppression.
- Native 01 found focus lookup before the template acquired XamlRoot. Null-root lookup
  is guarded and initial editor focus follows Loaded. Native 02 then proved real text/PNG
  but found closed cancellation was not painted. Both existing cancellation routes now
  await final publication before releasing their owner; the four cases prove held/faulted paint.
- Commit checks rejected Environment.NewLine in the view and a boolean test-mode parameter.
  Captions now use separate localized controls; the four tests use named routes.
- Initial App metric references still pointed at the old composition output, producing
  22 unresolved invocations. Corrected current references produce seven, retained explicitly;
  the earlier report is not final proof. Final targeted format (`format-final-02`) passed
  with no edits. Its five duplicate generated-XAML observations are the known workspace
  limitation, not skipped product sources. A one-space property formatting error in
  build 07 / the first final format was corrected before successful build 08.

## Reuse and remaining acceptance

The [window composition](2026-12-07-selection-window-composition.md),
[drain consumers](2026-12-07-async-drain-consumers.md),
[preview migration](2026-12-03-preview-product-migration.md),
[host migration](2026-12-04-selection-host-migration.md),
[renderer migration](2026-12-07-preview-renderer-migration.md) and localized projection
records retain their original scope. Ranking, file admission, parser/decoder, limits,
resource and stop primitives did not change in this unit. Their original successful
proof is reused; the changed cancellation publication has the focused correction above.
No new dependency, unsafe operation, all-layer mutation, full/deep workflow or whole-tree
hash census is selected merely for this connection or its publication.

Physical keyboard/focus/IME, clipboard/scroll interaction, visible DPI/accessibility
layout, final Canvas/design acceptance and the remaining feature/security acceptance
still require their own applicable evidence. Direct mapper/control calls do not prove
physical input. No new response-time or whole-process memory guarantee is claimed.
Keep Draft #613 open and retain unfinished search work and these outputs. There is no
completed-task cleanup request for this still-active feature.

## Saving and review

Direct final diff review retains one selection/async/render path and preserves the
existing safety boundaries. The normal Commit hook remains required at saving;
its actual outcome and the commit are recorded on Draft #613. No Ready transition,
main merge, release or CI dispatch is implied. The trial executable uses normal
startup/settings, whose prior accepted behavior is reused, not independently re-proved
by the scripted-settings native probe. Additional outputs remain in the same D task area.

## Source-entry extension — December 8, 2026

Baseline: `245519c`. The next connected unit exposes the existing bookmark,
recent-location and command sources from the native Search menu in the command-entry
region. F3 remains current visible items. Source selection precedes picker opening;
close before choosing another source. No source-switch state, extra task owner,
new command executor, content reader or dependency was introduced.

One typed SelectionPickerOpening replaces the prior private visible-only request.
The menu and F3 enter the same host. SelectionPickerProjection supplies the shared
view and ranking with source-specific captions: bookmark name plus localized/category
text, canonical history paths with duplicate visit identity, and the existing command
caption/shortcut/availability projection. Exact candidates remain the action authority.
Only PaneSelectionCandidate requests file content. Non-file sources leave it absent.
The Search menu uses the existing native ContextMenu keyboard mapping while open.
Final popup/physical-input/design acceptance remains separate.

Selected evidence under the same output root:

| Unit | Result |
| --- | --- |
| `source-menu-build-02` | Normal App Release, 15.27 s, zero warnings/errors; supersedes build-01 after native-menu focus classification was added. |
| `source-menu-focused-01` | 29 passed, zero failed/skipped. Eight new menu/bookmark/history/command cases plus changed row ownership, command-entry and picker-input consumers. |
| `source-menu-native-result-04` | 33 conditions passed, 2.01 s, no observed defects. Current normal App view files with existing test startup/bridges; actual UTF-8/PNG, source-menu callback, query/result projection, bookmark/history navigation, repeated history visits, unavailable-command refusal, SelectAll dispatch and detached close. |
| Final direct diff review | One source/action owner and no new trust/effect boundary. New/changed responsibilities reviewed against CS-013; no repository-wide measurement or extra independent-agent stage selected. |

The native fixture uses an offscreen, nonactivating window, scripted listing/settings
and recorded launching. The file reader and decoder remain real. The menu test invokes
the actual native item's click callback through a test-only bridge; it does not show the
popup, inject desktop input or prove physical keyboard/IME/focus. Navigation uses the
existing session with scripted directory responses. All task-owned probe processes exit.

Original failures and corrected verification are retained. Native-01 timed out after
bookmark display; native-02 timed out after initial file preview. Neither is a pass.
The early probe could assign Text before the new TextBox's Loaded event and some waits
accepted an old result generation. Diagnostic native-03 passed with event tracing, but
is not the final ordinary-view proof. Native-04 removes those tracing edits and waits
for the actual control to load and the exact query generation to publish before checking
results. Its trace observes the bookmark editor still unloaded at the old assignment
point. This supports the readiness correction without asserting that every earlier
native timing failure has been exhaustively diagnosed. Physical-input acceptance remains.

The initial broad `dotnet format` attempt reports IDE0051/IDE0060 on existing XAML
callbacks whose generated references are absent from that design-time workspace. No
callback is removed or diagnostic suppressed: normal Release build resolves them.
Targeted whitespace verification `source-menu-format-02` passed (exit 0), retaining the existing design-time workspace warning. The
failed broad attempt remains `source-menu-format-01.log`.

Exact commands for this extension:

```powershell
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter "FullyQualifiedName~SelectionSourceConnectionTests|FullyQualifiedName~SelectionPickerViewStateTests|FullyQualifiedName~CommandEntryPresentationTests|FullyQualifiedName~CommandEntryKeyboardTests|FullyQualifiedName~SelectionPickerInputTests" --report-trx --report-trx-filename source-menu-focused-01.trx --results-directory D:/NeNeCommander/outputs/search-connection-20261207/test-results
dotnet build D:/NeNeCommander/outputs/search-connection-20261207/native-source/App/NeNeCommander.App.csproj -c Release --no-restore -nr:false -p:EvidenceOutput=D:/NeNeCommander/outputs/search-connection-20261207/native-build
$changedFiles = Get-Content -Raw D:/NeNeCommander/outputs/search-connection-20261207/source-menu-changed-csharp.json | ConvertFrom-Json
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include $changedFiles --verbosity minimal
```

The native run receipt identifies executable, arguments, PID and start/end timestamps;
its final input-ready/current-query bridge is retained with the original startup files.
The previous decoder/ranking/lifecycle proof remains applicable: these implementations,
policies and task owners did not change. Changed view/input consumers use the proof above.
The normal Commit hook is retained. No full/deep CI, mutation or unrelated transfer suite
runs merely for this connection. Draft #613 remains open, with no main/release claim.
