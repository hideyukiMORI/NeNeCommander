# Unified Application selection ownership — December 3, 2026

Status: isolated Issue #536 design experiment. ADR-0097 remains proposed. Product sources,
production public APIs and main remain unchanged. The final candidate is selection-source-230.

## Single owner and canonical effects

The experiment copies all428 tracked Application C# files into a D-only build against the
accepted604 Domain DLL.421 original files remain byte-identical; seven existing scope/session
files are changed and six source/state/collection files are added. This is a newly built
Application DLL, not the accepted604 Application binary. The test executable uses the existing
Application friend declaration. No reflection, package addition, visibility expansion, manager
fabrication or alternate file-operation executor is used.

The existing CommandPaletteSession becomes SelectionSession in this copy. Its same lock/state
owns original palette/context captures, picker, pending action, cancelling and stopped states.
TransientScopeOwners/Snapshot and every Application coordinator reference are migrated together.
Original filenames remain in this experiment; production migration would also rename them and
update Presentation/App consumers. Original command admission is factored into one routine used
by both old surfaces and picker commands. Original palette substring rendering is not changed
or rebuilt here.

The four source kinds capture exact current candidates: visible pane entries, canonical catalog
commands, configured bookmarks and reversed history visits. Duplicate history visits retain
distinct candidates. Both pane snapshots and active side qualify all sources. Bookmarks also
capture the stable UserSettings value, exact entry/key; recent locations retain the exact
history. Query edits retain source/candidate identities and replace the query owner. Result
publication and Begin require exact source, query, result and candidate membership.

Begin consumes the picker into a fresh pending owner without effects. Pending blocks ordinary
commands, direct coordinator navigation, context acquisition, source reopening and late query
publication. Escape marks cancelling, which remains occupied until completion. Stop permanently
closes selection admission. Completion requires the same pending token, uncancelled state,
fresh source observations and available action, consumes it once and synchronously enters the
existing coordinator path before its first await:

- Pane candidate uses the existing qualified PaneRowInteraction/Open, reducer singleton
  selection/anchor and OpenFocused/launcher route.
- Command candidate uses the same catalog validator and existing idle dispatcher.
- History uses ordinary pane navigation, including append/cut-forward/current-location rules.
- Bookmark uses CommanderBookmarkCommands.NavigateDirectAsync and its original latch, including
  entries without a shortcut slot. No manager state or settings write is synthesized.

This unit calls Begin and completion from tests. It does **not** connect the actual host's
ordinary pane-work admission or prove that ranking/content pumps drained before completion.
The public prototype completion API does not itself certify a drain. That host connection
must replace the earlier experiment-only admission owner; do not run two selection authorities.

## Publication corrections and original failures

Independent review of222 identifies repeated enumeration of a caller-supplied result collection.
224 reproduces an old publication overwriting a reentrant newer query. Two more cases on the
same built224 binary (225) reproduce stale pane observations and an external ICollection.CopyTo
retaining the destination array.226 copies by enumeration without handing an array to callers,
then reads fresh actual pane/settings/ownership and validates/stores that same copied result.

A second independent review identifies .NET ReadOnlyCollection.SyncRoot returning the mutable
backing List/array.228 reproduces adding an unpublished result candidate and successfully
beginning it.229 uses the same228 binary to reproduce replacing a source candidate identity.
230 replaces both new public collection views with sealed SelectionCandidates: one private
array, count/indexer/enumerator only, no ICollection or returned backing collection. Copying
uses a private List and never calls an external CopyTo with its storage. Both original alias
cases and the prior three publication cases pass.

The final independent review request ended in an agent execution/content-filter error and
produced no final verdict. Root directly reviewed the fixed copying/publication/collection
boundary and the evidence bindings; do not describe230 as independently accepted. The earlier
two independent findings and corrections are recorded in selection-review-237.json. Existing
palette collection APIs are preserved; this is not a general alias-safety proof for every
pre-existing Application collection.

All original failures remain:

- The first long preparation command exceeded the Windows command-line limit before creating
  its file. After chunked saving,220 preparation stopped at its literal-newline comparison;
  its script, original copy manifest and partial source remain.221 fixes preparation.
- 221 builds cleanly and completes five cases, then its test compares FocusItem (a path)
  with DirectoryEntry.222 changes the test to compare the exact entry path.
- 222 completes four remaining action cases, then a diagnostic message stringifies PaneSide.
  Record printing recursively follows Other, causing InsufficientExecutionStackException and
  large stderr. The45-second runner times out; its owned process subsequently exits.223 fixes
  only that diagnostic message and adds per-case progress text. No product ToString fix or
  throwing-provider recovery is claimed.
- 224/225 and228/229 preserve the five actual prototype publication/collection defects above.

## Selected proof and evidence

Final230 passes19 affected cases/86conditions, including one suite guard. The unchanged original
palette/context owner and coordinator prefixes reuse two completed221 cases/12conditions;
221 as a whole remains failed. Total selected proof is21distinct cases/98conditions. Coverage
includes all four actions, duplicate consumption, stale active/passive panes, settings replacement
and display-only revision, fresh settings wrappers, query/result/source A/B/A ownership,
cancel/Stop/modal refusal, actual bookmark latch and typed failure versus original thrown failure.

Five final-source controls231–235 each build cleanly and fail their intended assertion:
copied candidate membership, passive endpoint identity, whole UserSettings identity,
pending cancellation admission and shared command availability. These are causal checks,
not a mutation score. Earlier native reader, renderer and ranking suites are not rerun.

Evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Outputs: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-selection-223.ps1 -Attempt 230 -Source selection-source-230 -Mode public-result-alias,public-source-alias,display-settings-pending,source-replacement,reentrant-publication,publication-fresh-panes,publication-alias,four-sources,query-authority,pending-freeze,pane-action,command-action,history-action,bookmark-action,final-stale,settings-stale,stop-cancel,modal-admission,typed-failure
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-selection-controls-236.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-selection-238.ps1
~~~

Stage files retain exact restore/build/run arguments, times and exits; reproduction225/229
reuse their recorded built DLLs.238 binds13input sets/5843file observations,13clean builds,
26accepted Domain consumers,13new Application consumer pairs and143unchanged helper/config
copies. It verifies all428original source hashes, exact correction/control diffs, the unchanged
221palette/context prefixes, prior216b evidence, current product equality and no owned process.
Only normal project outputs are used; this is a narrow standalone build, not the canonical gate.

## Remaining integration

Results here are supplied by tests. Rank calculation, complete/empty/limited/failed outcomes,
source/count/text/work/preparation limits and localized display must connect through the same
source/query authority. The API and source capture have no accepted numerical policy yet.
Original shared host191/200 supplies proven lanes, source preparation and content rendering,
but still has its experiment-only selection authority; replace that authority with this owner
while preserving final qualification, real pane-work admission and both-lane drain.

Then qualify actual Presentation/App consumers, Stop/settings notifications and every source
through that single composition. Pending cancellation focus return and actual input/IME/design,
native path-depth costs and previous content/resource limits remain open. No product CI,
release Preview, publication, main integration or cleanup is claimed. All unfinished sources,
outputs, original failures and permanent dependencies remain. #536 stays open.
