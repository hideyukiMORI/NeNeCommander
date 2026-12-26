# Localized commands through the unified selection owner — December 3, 2026

Status: isolated Issue536 composition experiment; ADR0097 remains proposed. Product main9ba16ec
is unchanged. Exact Application source/query/result/candidate identity is the invariant.
SelectionSession owns admission; the existing CommanderSession remains the sole dispatch path.
Display text, shortcuts and localized accessibility descriptions never grant action authority.

## Composition and affected boundary

Final localized-selection-source-277 extends native262 with a full isolated Presentation build
against the same experimental Application. All434Application files are unchanged.153of154original
Presentation files remain exact current product copies; PaneInputOwnership alone changes from
"not CommandPaletteOpen" to "SelectionClosed". Picker, pending action, cancelling and stopped
states must close ordinary command-entry/filter appearance and pointer focus return together.
This is the existing ownership predicate, not a new input dispatcher.

One proposed SelectionCommandProjection adds privately owned display rows over exact original
CommandSelectionCandidate/CommandCandidate references. It reuses the current caption, feedback,
context, label catalog and key binding code. Titles, shortcuts, availability reasons, detail and
accessible names equal the original palette fields in actual ja-JP/en-US/zh-Hans resource files.
No existing catalog or command decision is duplicated. Resolve rejects copied/foreign candidates.
Title TAB shortcut remains provisional ranking text; cross-field relevance/highlight policy is
not accepted here. Locale replacement is exercised by close/reopen with a fresh source, not an
in-place language update of an open picker.

UnifiedHost now accepts a source-specific display projection factory. Its captured text shares
one exact ranking preparation across query edits. Command selection publishes whole-query
results and dispatches the exact original command only after both existing lanes have stopped
and drained. The existing legacy palette remains on its original presenter and action route.
The new display object is not a second mutable selection owner.

Direct inspection found two preparation-reentry defects.274 first exposes a stranded picker.
275 isolates host.Query entering before that source has prepared lanes;276 uses the same built
binary to prove a resource failure after a direct coordinator query change cancels only the old
open object and leaves its replacement active.277 requires the exact prepared source/lanes before
host.Query and, on capture failure, cancels the current picker only when its source is the same.
The exact original exception is retained. Direct query changes without faults are also cancelled
after the projection detects replacement. No foreign source or terminal Stop is overwritten.

272's isolated Presentation project lacks its direct binary Domain reference and fails25compiler
errors;273 fixes that reference but retains one test-only Selection.Items type error;274 changes
only that assertion to the existing list Count. All failed sources/logs remain. The two later
reentry failures are distinct behavioral evidence, not compilation problems.

## Focused proof

277 passes10localized groups/412conditions, including one suite guard:
all33catalog commands in3languages, actual title/shortcut ranking, one preparation across edits,
canonical SelectAll after complete lane drain, unavailable-command rejection without false work
ownership, copied/foreign/reopened candidate refusal, host/direct/failing-localizer reentry,
exact resource failure cleanup, six lifecycle input-ownership states and existing palette fields.
The title/shortcut cases exercise the actual ranking result, not only the text formatter.

278 reuses277's built executable for24affected host groups/151conditions.279 reuses it for the
two actual offscreen native image boundaries changed by the Open/Query seam: query replacement
and renderer reentry,18conditions including one guard. Three actual image starts acquire/release
nine tracked wrappers. These are native/query/render observations, not global native allocation,
decoder interruption, real keyboard/mouse/IME or product window acceptance.

Total:36selected groups/581conditions, with three suite guards. The prior-owner host group
contains12individual owner cases; the group count does not present these as extra top-level cases.
Unchanged broader text/PNG/ranking evidence stays separately recorded; no whole original native
suite is claimed rerun on277.

Three final-source omission controls280–282 build cleanly and fail exactly:
candidate-reference qualification, shortcut inclusion in ranking text, and closed-only ordinary
input ownership. Original275/276 already prove the two preparation fixes causally, so redundant
rollback controls are unnecessary. No mutation score or full product gate is claimed.

## Commands and exact binding

Permanent sources and records: D:/NeNeCommander/evidence/search-preview-20261203.
Generated outputs: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-localized-selection.ps1 -Attempt 277 -Source localized-selection-source-277 -Mode localized
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-localized-built.ps1 -BuildAttempt 277 -Attempt 278 -Source localized-selection-source-277 -Mode host
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-localized-built.ps1 -BuildAttempt 277 -Attempt 279 -Source localized-selection-source-277 -Mode native-query,native-reentry
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-localized-controls-283.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-localized-selection-286.ps1
~~~

Every earlier command/start/end/exit remains in its stage record. Readback286 verifies11input
sets/6985file observations,6clean builds,24accepted Domain/Infrastructure consumers,12experimental
Application pairs and6experimental Presentation pairs. These are static file hash bindings,
not runtime module-load tracing. All434Application source files equal262; existing native
implementation is unchanged. The current product has no delta and no owned process remains.

Readback284's wrong resource-directory path and285's integer-key JSON serialization failure
remain;286 corrects only the reader.284's failure record explicitly identifies its tool-result
transcription instead of pretending it is an original captured log. Direct root source review
and targeted tests support this unit; no independent agent verdict is claimed.

## Actual consumers and remaining work

app-selection-consumers-286.json records seven old-type/property references in three actual
App files: CommanderApplication composition, CommandPaletteView and CommandMenuView. They are
not migrated by this unit. Presentation compiles against the unified owner; a real App window,
its input routing, view reconciliation, focus effects and close path still need atomic composition.

Next migrate those actual consumers in a separate isolated App build, preserving original
palette/context surfaces and using one selection owner. Any new picker input requires explicit
whole-query view/result qualification, IME composition handling and approved design handoff.
Ordinary pane preview on the shared content lane, numerical/native resource limits and existing
format/identity restrictions remain open. Do not activate product code or accept0097 from this
experiment. No CI, release Preview, publication or cleanup is started.536remains open; all
unfinished D artifacts and original failures remain. No approval or cleanup hold exists.

Later scope correction: [actual App composition](2026-12-03-search-app-consumers.md) finds one
additional keyboard property-pattern reference in CommanderWindow that the286text search did
not include. The complete migration is4C#files/8references, not the earlier scan's3files/7matches.
The original scan remains evidence of its limited pattern, not a complete consumer inventory.
