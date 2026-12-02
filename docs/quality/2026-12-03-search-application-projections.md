# History and bookmark source projections — December 3, 2026

Status: isolated Issue #536 experiment. ADR-0097 remains proposed. Product code and public
APIs are unchanged. Each visit or bookmark retains its captured identity and resolves through
the existing navigation owners.

## Existing ownership

Final application-projection-source-210 is a standalone executable named
NeNeCommander.Application.Tests, using the Application assembly's existing declared friend
boundary. It references accepted Domain/Application DLLs and unchanged scripted test helpers.
No DLL modification, reflection, public history getter or package addition.

HistoryProjection reads active PaneContentListed.State.NavigationHistory and projects its
visits in reverse order. Each visit retains a distinct object, ordinal, original visit index
and exact typed path, including repeated visits to equal paths. Resolve checks exact source
membership, both original PaneSnapshots, active side, original history and current pane
interaction availability. Another projection or a forged equal row cannot resolve.

BookmarkProjection captures the immutable UserSettings value, exact normalized catalog
entries and existing BookmarkKeys in configured order. Name/category remain separate fields;
no concatenated ranking policy is chosen. SettingsSession.Current creates a new
SettingsSnapshot wrapper on every read. The stable owner is its UserSettings value until
a settings revision. Comparing outer wrapper references would immediately invalidate every
candidate. Resolve requires the exact value, current entry/key, captured row and pane
observations. Persistence completion preserves candidates when UserSettings is unchanged;
a display-only settings change invalidates under the proposed whole-settings contract.

The fixture explicitly invokes CommanderSession.NavigateAsync for a resolved history path
and the existing internal CommanderBookmarkCommands.NavigateDirectAsync for a resolved
bookmark. The latter is the same latch/route as actual shortcut dispatch and supports entries
with no slot. No fabricated manager state, manager begin/finish call, shortcut assignment,
provider access or new executor is introduced by the projections.

## Focused proof

210 builds with zero warnings/errors and passes ten cases /155conditions, including one suite
guard:

- Unloaded history; reverse order; distinct duplicate visits; exact path/index correspondence;
  another source and forged/out-of-range row refusal.
- The actual reducer's 100-visit bound after106successful visits, with all100paths mapped.
- Back retains the full forward branch for projection. Ordinary navigation to an old visit
  appends and cuts the previous forward branch; current-location navigation does not append.
  Failed navigation retains the exact history but replaces the pane observation.
- Passive-pane and active-side changes invalidate both source kinds; right-side capture
  reads the right history.
- Bookmark configured order, same names in distinct categories, normalized entry identity,
  absent slots and no effects during capture/resolve.
- Fresh settings wrappers, display-only revisions, persistence completion, replacement,
  deletion and equal-value replacement obey immutable settings ownership.
- Actual direct-navigation latch refusal during a pending no-slot read; successful exact
  target navigation updates ordinary history with no manager write or file mutation.
- Typed failed/cancelled reads release the latch and preserve history, allowing a fresh
  candidate to navigate. A throwing provider task releases the latch but does not establish
  pane recovery or a typed cancelled outcome.

Original209 compiled cleanly and completed eight cases before a null dereference in the
test's attempted retry after a throwing provider task. The fixture wrongly equated latch
release with restored pane interaction; inspection showed the pane remained Loading.
210 changes only Checks.cs: retry follows typed outcomes, while the throwing-task case
explicitly checks unavailable projection afterward. Original209 source/result/logs remain;
it is not a passing suite. This unit does not change existing throwing-port behavior or
claim product recovery/fatal-response proof.

Four final-source omission controls211–214 build cleanly and fail precise assertions:
row identity, settings-value identity, passive-pane identity and reverse visit ordering.
These are causal checks, not a mutation score. Prior ranking/reader/renderer/host suites are
unchanged and are not rerun. Direct review and focused controls cover this small projection;
no independent agent review was added. Integration needs its own review.

## Commands and evidence

Evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Outputs: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-application-projection.ps1 -Attempt 210 -Source application-projection-source-210
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-application-controls-215.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-application-216b.ps1
~~~

209 uses the same runner with default parameters. Stage records preserve all exact commands
and exits.216b binds6input sets/90file observations,6clean builds,12DLL consumers against
accepted604 App14 hashes and66unchanged200helper/configuration copies. It verifies only the
test changes between209/210, each exact control transformation, intact prior205evidence,
no product delta and no owned dotnet process. DLL binding is not runtime module tracing.
Original216's process predicate also selected the inspecting shell; its script/failure
record remains, and216b filters the actual dotnet host used by the runner.

## Remaining integration

This friend fixture is not a production source API, ranking-source connection or
SelectionSession admission owner. Modal/Stop state, query generation, single consumption,
both-lane drain and final action admission must join the proposed common owner atomically.
Direct fixture calls do not establish those guarantees. All provider reads are scripted;
no user files or native input are accessed.

Next integrate the four source distinctions with existing CommandPaletteSession ownership
in an isolated Application composition, retaining palette/context behavior and one final
dispatch route. Reuse the shared ranking/content lanes and real pane-work admission.
Native path-depth resources, input/IME/design and previous content limits remain open.
#536stays open; ADR-0097 stays proposed. Repository updates are documents only: no product CI,
new Preview, publication or cleanup in this unit. All unfinished sources, failures and outputs stay.
