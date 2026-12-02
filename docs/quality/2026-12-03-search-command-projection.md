# Existing command candidates through bounded ranking — December 3, 2026

Status: isolated Issue536 projection experiment; ADR0097 remains proposed. No production code
or existing palette behavior changes. The invariant is that every ranked command resolves to
its exact original CommandCandidate and CommandPaletteOpen; label text never grants action
identity. Actual CommandPaletteSession and CommanderSession remain the sole admission/dispatch.

## Projection and unchanged execution

Final render-host-source-200 adds CommandProjection over the actual accepted Presentation
CommandPalettePresenter and Application CommandPaletteOpen. It reads every original catalog
candidate, including unavailable commands, in canonical order. Its private immutable row array
preserves exact candidate/intent, localized title, shortcut, availability and feedback. The
existing CapturedSource creates stable opaque candidate objects. Resolve requires the exact
source owner, valid ordinal and exact captured object; equal text or forged indexes cannot
select an original command.

For this experiment only, ranking text joins title and nonempty shortcut with a TAB. Both
remain separate row fields. This allows matching either text, but also permits a subsequence
across their separator. That combined-field relevance/highlight policy is provisional, not an
accepted product contract. The original palette still performs its separate-title/shortcut
substring search in catalog order; it is not replaced by the ranking pipeline.

The existing bounded pipeline, lossless text preparation and PumpLane execute unchanged.
Command query edits reuse one preparation; a localized projection replacement has fresh
candidate/source identity even when its original Application owner is the same. The lane
retains one active/latest request and drains stale work. There is no new global cache,
command catalog, dispatcher, filesystem reader or SelectionHost source here.

Original198 fails compilation with five CS0436 type conflicts when the accepted Presentation
DLL and copied AsyncWorkOwner are both globally visible.199's attempted direct owner use
fails38errors because test construction/HasOwnedWork are internal.200 uses an explicit C#
reference alias only for the accepted display APIs; the byte-identical original owner source
still compiles locally as before. No visibility change, reflection bypass or suppression.
All original failures/sources/logs remain.

## Focused verification

200 builds with zero warnings/errors and passes8cases/400conditions (including one suite
guard). The selected cases prove:

- All33canonical commands across actual Japanese, English and Simplified Chinese resource
  copies retain original identities/order, available/unavailable state and localized titles.
  Title and existing shortcut queries find their original command; empty query preserves all
  candidates. Resource lookup fails on a missing key instead of silently accepting key names.
- Equal-label/ordinal/source-owner forgeries and candidates from another projection refuse
  resolution. Replacement creates new candidates even for the same Application open state.
- A ranked unavailable Open and a noncatalog intent cannot dispatch through the actual
  CommanderSession. Its original palette remains open with no file action.
- An actual SelectAll submission after the test explicitly drains its ranking lane closes
  the original palette and uses the sole reducer over the three visible entries. Repeating
  that exact old submission has no second effect.
- Close/reopen with identical panes, changed active side and changed passive snapshot reject
  old submissions. A reentrant localizer that cancels/reopens can produce a stale read
  projection, but the original Application owner still rejects its submission.
- Query bursts retain one active/latest request, retire stale payloads, reuse exact source
  preparation, replace it on locale change and fully drain/retire at Stop.

The stale-pane cases deliberately mutate actual pane state outside its coordinator to test
final qualification. File/navigation provider ports remain scripted; no native input/window
is started. Read projections themselves do not grant query-view or action authority. The
manual drain in the dispatch test is not a shared-host pending-action integration proof.

Three final-source omission controls201–203 each build cleanly and fail their named assertion:
missing exact candidate membership, incorrect original row mapping and missing shortcut text.
They are targeted causal controls, not a mutation score or broad product regression suite.
No unrelated reader/image/renderer/host tests are rerun because their inputs are unchanged.

## Commands and evidence binding

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated outputs: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 200 -Source render-host-source-200 -Mode commands
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-command-controls-204.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-command-205.ps1
~~~

198/199 use the same runner; exact commands and failures remain in their stage records.
Readback205 binds6input sets/408file observations,4clean builds,16DLL consumers against the
accepted604four-layer normal App14 hashes,366unchanged191file comparisons and18actual resource
copies. The original AsyncWorkOwner source matches current product byte-for-byte. Its prior
193evidence remains intact, product inputs are unchanged and no owned process remains.
DLL/source binding is not runtime module-load tracing. No independent reviewer was needed
for this small pure projection; direct source review and the focused causal controls cover
its identity/data correspondence. Full migration will need its own integration review.

## Remaining source and owner work

Application's PaneNavigationHistory and its Locations/CurrentIndex are internal and owned
only by PaneReducer. Bookmarks expose immutable settings entries publicly, but the direct
navigation latch belongs to CommanderBookmarkCommands.NavigateDirectAsync. The existing
manager begin/finish route is specific to its own editor state and cannot be fabricated for
search. Those boundaries must be extended inside their declared Application owner during
atomic SelectionSession migration; this projection uses neither a reflection adapter nor a
parallel history/bookmark executor.

Next prepare the bounded recent-location and settings bookmark projections within that
Application seam, then qualify their same-host pending actions. Preserve duplicate history
visits, reverse visit order, exact settings/entry ownership and normal navigation/history
semantics. Native path-depth resources, actual input/IME/design and prior content boundaries
remain open.536stays open/0097proposed. Repository updates are documents only; no product gate,
CI, new Preview, publication or cleanup. All unfinished D artifacts and original failures stay.
