# Captured search-source captions — December 7, 2026

Status: the selected 13-case preparation unit is accepted locally for Issue #536.
The actual window, input bindings, design and ADR-0097/shared security acceptance remain unfinished.

## Invariant and canonical mechanism

`SelectionSourcePresenter` describes the captured source independently of query results.
It requires the exact active `PaneSnapshot` retained by `SelectionSource`; equal paths,
equal contents, the opposite pane and a replacement snapshot are insufficient. This is a
projection consistency check, not current-session validation or authority to perform an action.
The existing selection owner remains responsible for admission and retirement.

Visible-item text names the captured location, explicitly restricts searching to displayed
entry names and excludes subtree traversal. It reuses `PaneCountsLine.Compose` unchanged for
shown/loaded/selected counts, loaded-only qualification and previous-listing qualification.
It does not copy the count algorithm, enumerate a second source or read the filesystem.
The selected count describes the existing pane marks; it does not describe search matches.
Commands, bookmarks and recent locations use their captured candidate count. History text
explicitly includes repeat visits; no distinct-path recount or cursor rewrite occurs.
Four complete templates are added to each of the three shipped catalogs. No final layout,
style, shortcut or production view connection is added.

## Selected behavior and resource proof

The final 13 cases comprise ten unchanged passes from attempt 74 and three corrected cases
from attempt 76, with zero skips. Three locale cases exercise real sessions with hidden
entries and an applied name filter, preserve source text across a query change, distinguish
an empty source from a completed no-match result and establish no additional directory reads.
Three cases cover bounded listings, omitted entries and both conditions together. Three
retained-listing cases use failed, cancelled and abandoned refreshes and check all three
locales. The abandoned provider is explicitly released; it is not an unfinished test task.
One case verifies right-pane capture and rejects both an opposite pane and a replacement
snapshot with equal paths before resolving resources. Three locale cases cover commands,
empty bookmarks and a three-visit history containing a repeated location.

The tests exercise the existing source/session and pane projection, without changing their
behavior. Query ranking, preview reads, launch, physical input, accessibility and native
painting retain their earlier separately bounded proof. No new coverage, mutation, full CI,
deep review or whole-product regression is selected for this internal string projection.

The owning build and App resource build pass with zero warnings/errors. Record 75 verifies
four new keys per locale, all 745 previous key/value pairs unchanged, no duplicate keys and
independently consumed 2/1/1/1 argument contracts. This is compiled-resource evidence, not a
claim that a localized window has displayed these captions.

## Exact commands and original attempts

Permanent evidence is `D:/NeNeCommander/evidence/search-preview-20261207`; normal build output
is `D:/NeNeCommander/outputs/search-preview-20261207/product-renderer-05`. Plan 72 selects this
scope before execution. Each commands/inputs/stages file preserves exact expanded arguments,
environment, source hashes, timestamps, durations, exit codes and original logs.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-source-caption-73.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-source-caption-74.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-source-caption-76.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-source-caption-static-77.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-source-caption-79.ps1
```

73 passes both targeted format checks, then IDE0046 rejects the guard/return form. The
original source and failed log remain. A flat guarded switch satisfies the existing rule.
74 passes product format and the owning build, then records ten passes and three failures.
Those three tests expected a synthetic fixture's `Loaded only:` phrase instead of the
shipped `Loaded entries only` phrase. The product already reused the correct catalog.
Only that assertion literal is corrected. The original test, four binaries and TRX are
retained in `source-caption-original-74` before any subsequent build.
76 passes changed-test format (4.80 s), the owning build (11.08 s), the three affected cases
(2.35 s process time; 381 ms runner duration) and App build (43.65 s). These durations measure
engineering commands, not product latency. The ten unchanged passing cases are not rerun.

The unmodified canonical CS-013 engine in 77 measures 204 Presentation/App Preview source
files, with zero findings and five unresolved invocation observations. The new presenter's
methods measure 13/7 logical lines, 3/1 parameters, cognitive complexity 2/1 and nesting 1/1;
the type has 21 logical lines. A separate diagnostic runner 78b identifies all five unresolved
observations as `nameof(...)`, including the newly added `nameof(pane)`, with no candidate
symbols or diagnostics. No runtime call is unresolved in that observed set. This does not
turn the subset measurement into a repository gate or change the canonical engine.

The diagnostic's initial build 78 failed because its artifacts directory equalled its source
root, excluding the source from compilation. 78b changes only the diagnostic output root to
its `artifacts` child and passes. Both original logs and the diagnostic Program source remain.
Its exact successful invocation is:

```powershell
dotnet build D:/NeNeCommander/outputs/search-preview-20261207/source-caption-binding-78/Proof.csproj -c Release -nr:false
dotnet D:/NeNeCommander/outputs/search-preview-20261207/source-caption-binding-78/artifacts/bin/Proof/release/PreviewContract.CompilerProof.dll D:/NeNeCommander/worktrees/issue-536-search-design D:/NeNeCommander/evidence/search-preview-20261207/source-caption-metadata-77 D:/NeNeCommander/evidence/search-preview-20261207/source-caption-binding-78b.json
```

For that diagnostic only, `UseArtifactsOutput=true`, `ArtifactsPath` names the `artifacts`
child and `UseSharedCompilation=false`. It copies the existing canonical engine unchanged
and adds observation output; it neither suppresses a metric nor certifies native behavior.

## Binding, retention and publication

Record 79 verifies all 2,024 current non-document inputs, exactly three changed resource
files and two new C# files relative to accepted record 69, and seven normal producer/consumer
DLL pairs. For reuse of 74's ten passes it checks all unchanged inputs, proves the test's
sole literal correction and verifies identical Domain/Application/Presentation DLL hashes.
The current five changed/new sources, normal test/App binaries, App resource index and final
TRX are retained in `source-caption-accepted-source-79`; the original ten passes remain
separately attributable to 74. No old native execution is attributed to new binary hashes.

Root review confirms one count formatter, exact projection identity, no filesystem or
ambient access, and no new command/preview route. Normal-hook local save follows. Publication
55 remains blocked after automatic review requested specific payload/destination approval
for the earlier query-caption commit/body. That rejection is not retried by another route.
The new render-cycle and source-caption work is also local and is not included implicitly in
that earlier pending question. Draft PR #613 stays at its last observed `00fd867` head.
All unfinished work and original outputs remain retained; cleanup is not due.
