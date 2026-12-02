# Search picker and shared preview engineering proposal

Issue: [#536](https://github.com/hideyukiMORI/NeNeCommander/issues/536).
Status: proposed, November 30, 2026. No accepted ADR, product implementation,
visual handoff or new dependency. Base: main75d22c9.
Current architectural choices are consolidated in the proposed [ADR0097](../adr/0097-bounded-search-selection-and-preview.md). The earlier experiments below retain their original scope and chronological limits.

## Intended interaction

Open one keyboard-first picker, type to narrow candidates, inspect the selected
candidate beside the results and explicitly choose an action. A result is a
candidate for the existing command/navigation route; it is never permission to
mutate a file. Closing the picker preserves pane selection and location.

The reference is [Telescope's official README](https://github.com/nvim-telescope/telescope.nvim):
it presents fuzzy selection over lists, separate pickers/sorters/previewers,
keyboard selection and file/command/history sources. This is an interaction
reference, not a request to install its Neovim/Lua implementation or dependencies.
The concrete NeNe proposal below is engineering inference, not upstream behavior.

## Current owners and boundaries

| Current mechanism | Consequence for the proposal |
| --- | --- |
| PaneNameFilterQuery / PaneReducer (ADR-0094) | `/` applies literal whitespace-separated ordinal-ignore-case AND terms to loaded eligible names. Keep that contract; opening a picker does not rewrite the pane filter. |
| CommandPaletteSession / CommandCatalog / CommanderSession | Commands already capture both panes, validate exact current owner/context and close before dispatch. A search command tab must extend this validation route atomically, not directly invoke DispatchIdleIntentAsync or bypass palette ownership. |
| CommandPaletteViewState | Current command filtering is title/shortcut substring matching in stable catalog order. Fuzzy ordering would be an explicit presentation/contract change with its own deterministic proof. |
| PaneNavigationHistory / PaneSession | History is a bounded, immutable, per-pane sequence of at most100 successful locations. History search must expose a qualified read projection; it must not edit the history list or maintain a second history. |
| CommanderBookmarkCommands / bookmark editor | Use the current settings snapshot and bookmark navigation coordination. Search is not a second editor or persistence path. |
| IDirectoryReadPort (FS-011) | Reads one bounded directory, never recurses/follows links. Recursive discovery needs an explicit owner/ADR; do not quietly change this port into a tree scanner. |
| IFileLauncher / PaneSession | File opening remains the existing capability-checked Shell handoff. Preview is a read query, never an implicit OpenFocused/launch. |
| FileOperationGateway | Any later action that mutates selected files must enter the same exact-target operation route. Search score or preview bytes confer no overwrite/deletion authority. |

No shared file-content preview owner is present in the inspected Application and
Infrastructure sources. [Text preview #533](https://github.com/hideyukiMORI/NeNeCommander/issues/533),
[image preview #534](https://github.com/hideyukiMORI/NeNeCommander/issues/534) and
[details #538](https://github.com/hideyukiMORI/NeNeCommander/issues/538) require one
shared lifetime and read boundary before either pane or picker enables content.

## Proposed staging

1. Define the shared candidate, ownership and preview contracts, with a local
   deterministic prototype over synthetic candidates. No filesystem scan is needed
   to evaluate ranking, selection, stale-result rejection and bounded work.
2. Add an explicitly labelled loaded-items source plus command/bookmark/history
   sources. Loaded-items reflects the captured eligible pane listing and its
   completeness/omission status; it must never claim all matching files on disk.
   Candidate information can initially use already observed metadata, explicitly
   marked as observed. This stage alone does not complete the requested content preview.
3. Integrate bounded text and image reads through the shared #533/#534 owner after
   provider/encoding/decode/lifetime decisions and native proof. Unavailable preview
   leaves selection and ordinary activation available when their own rules permit it.
4. Add an explicit current-folder subtree source only after a traversal ADR and
   bounded provider proof. No background all-drive scan, persistent index or full-text
   content search is part of this proposal. Separate stages remain visible in #536;
   a smaller first slice must not close its remaining requirements silently.

## Exact ownership and asynchronous work

Capture the chosen source, active pane context and immutable candidate set at open.
Each query produces one owned result generation. Replacing the query, source,
selected candidate or open state retires that generation, cancels its owned work,
and rejects later callbacks unless every relevant owner still matches by identity.
Do not qualify a callback solely by equal query/path text; A-to-B-to-A must reject
A's earlier result. Rendered rows carry the exact admitted candidate, never a
reparsed display path. Mouse, keyboard and repeated native callbacks share one
submission; no close-then-reenter race may execute a candidate twice.

A command source must keep the existing catalog/availability validation. A path
source enters the existing navigation/activation owner only after a qualified
accepted selection. A path observed in search is not a durable object identity;
current admission and capability checks still apply. How loaded-file selection
repairs focus before activation must be specified in the ADR, not implemented as
an unqualified UI-level focus-then-launch sequence.

Preview has one owner shared by pane and picker. A request binds the exact candidate
and observed revision, declared provider capability and explicit read/decode bounds.
Results distinguish loading, available/truncated, unsupported, missing/changed,
denied, cancelled and failed states; empty data is not a generic error value.
Closing/replacing the request observes completion and disposes streams/images once.
A stale decoded image cannot attach to a new candidate. The UI never reads files,
loads remote HTML/external image references or follows embedded links as a side effect.
Identity/revalidation requirements for providers lacking stable identity remain an
explicit design decision; cached display text cannot substitute for that evidence.

Existing UNC enumeration may block inside an OS call before its next cancellation
point. Generation retirement prevents stale publication; it does not promise to
interrupt that call. A future traversal must bound active reads and retained retired
work, report partial/denied/unavailable subtrees, and stop scheduling on cancellation.
Do not create one abandoned worker per keystroke or inject a fabricated timeout success.

## Ranking and boundedness to settle with the prototype

Proposed ranking tiers are exact name, prefix, contiguous substring and subsequence,
with deterministic gap/length costs and a stable tie-break independent of provider
completion order. Keep original spelling, provider identity and path untouched.
A display match never normalizes filesystem identity. Define Unicode comparison and
highlight boundaries together; include surrogate pairs, combining marks, Japanese,
Simplified Chinese and locale changes. Command captions are localized display data.
No regex, wildcard syntax, culture-sensitive tie break or history-based learning is
implicitly introduced.

Measure before accepting limits. Candidate/query size, worst-case ranking work,
retained results, simultaneous reads, preview bytes, decoded pixels and recursion
entries/depth all need explicit bounded outcomes. Proposed limits are not defaults
until measured and accepted. Partial results show their scope and omissions instead
of a misleading global count. New dependencies or pooled ownership require their
normal architecture approval, not an optimization exception.

## Input, presentation and design handoff

Keep `/`, Ctrl+P and Ctrl+B behavior. Ctrl+F is an unassigned candidate entry key
in the inspected current key map, not an accepted binding. The picker needs a
canonical context and complete IME/text-editor ownership: ordinary text editing,
copy/paste, arrows and composition keep their native meaning. Escape closes the
picker only after any active IME composition owns its event; do not copy Telescope's
normal/insert modes into NeNe implicitly. Key hints come from the canonical mapper.

The handoff brief must show query/source selection, candidate rows, selected preview,
loading/empty/partial/denied/stale states, narrow width, long paths, three locales,
light/dark/high contrast and100–300%DPI. Preview collapse/stacking and focus return
must remain understandable without color. Existing semantic tokens apply; no final
spacing, color or animation values are invented here. Ordinary input must remain
responsive while a retired provider call completes.

## Required focused proof and unresolved decisions

- Pure ranking: deterministic ties, empty/no-match, Unicode boundaries, source
  switching, limit disclosure and adversarial long-query/candidate cases.
- Ownership: A/B/A queries, old pane/source/candidate, closing/reopening, duplicate
  submit, late read/decode, failure while another request is current, and final drain.
- Canonical behavior: command availability and one dispatch; bookmark/history/path
  navigation through existing owners; query/preview causes zero mutation/launch.
- Providers: bounded direct/recursive admission, links, cancellation, partial listing,
  denial/removal/replacement, UNC blocking and WSL identity limitations as applicable.
- Preview: byte/pixel limits, binary/invalid encoding, malformed images, changed source,
  single resource release, no external content, and actual isolated native rendering.
- Presentation: text ownership, IME, focus cycle/return, repeated input, narrow layout,
  complete localized status and high contrast, without shared-desktop input injection.

Before implementation, select the owner migration for command/search surfaces,
first enabled source and providers, ranking/limits, file activation semantics,
content-preview boundary and final entry key in an ADR. Obtain the design handoff
for visual integration. The existing Claude service is usage-limited until
December1,01:00JST; no new consultation or design approval is claimed here.
## Synthetic ranking experiment — November 30, 09:52 JST

The standalone BCL-only helper03/05 passes15,837 checks, including7,905 exhaustive
pairs of binary-alphabet candidates up to7 characters and queries up to4. The
independent oracle enumerates every increasing matching position sequence; the
candidate algorithm instead keeps the latest prefix start in a descending dynamic
programming row. This checks the minimum enclosing span and earliest-start tie,
including a later compact occurrence that a first-match greedy scan would miss.

Hand cases cover exact/prefix/substring/subsequence priority, repeated characters,
empty/no-match, Japanese/Chinese, supplementary scalars, combining text elements,
invalid UTF-16, explicit bounds, ordinal ID tie ordering and four current cultures.
The prototype compares Unicode text elements using OrdinalIgnoreCase without
normalization: decomposed/precomposed accents and an unaccented component inside
a combining sequence deliberately differ. These are documented candidate semantics,
not an accepted UX or filesystem-identity rule.

The provisional per-name4096 and query128 UTF-16-unit limits reject oversized text
before tokenization. The maximum admitted example performs524,288 DP cells, equal
to4096*128. This proves a per-candidate computation bound for the helper, not a safe
whole-list size, real UI latency or production memory budget. Its returned start/gap
describes an enclosing window, not individual highlight alignment. Candidate ID
uniqueness is assumed. Full Unicode exhaustive proof, filesystem/provider work,
query-generation cancellation and preview lifecycle are outside this experiment.

Preparation03 initially failed to hash its file list because a PowerShell pipeline
received a hashtable instead of a scriptblock. The original incomplete artifact is
retained; explicit foreach04 records all4 actual source/config inputs. Source did
not change for that correction. Offline restore05 and Release build05 then pass
with0warnings/errors; execution05 exits0. All four source hashes remain identical.

Exact entry: `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-ranking-05.ps1`.
Expanded restore/build/run arguments, timestamps and exits are in ranking-stages05;
original stdout/error and input hashes are retained. Sources remain in the evidence
ranking-source03 directory; binaries/intermediates/temp are in
D:/NeNeCommander/outputs/search-design-20261130/ranking-03. No product/package change,
filesystem or Clipboard read, host input or network dependency restore occurred.
The primary native28 was still running, so elapsed helper time is not a representative
performance measurement. No performance threshold/default is accepted.
## Measured candidate comparison — November 30, 10:19 JST

[The ranking investigation](../quality/2026-11-30-search-ranking.md) records the
four immutable helper candidates, controlled/uncontrolled measurements, exact
commands, all failures and limits. The latest scalar-offset/fast-path candidate14
passes117,140 checks, including the7,905-pair brute oracle and22,800 mixed-Unicode
BCL comparisons. Matching scalar spans preserves literal lookup inside combining
sequences; final highlights remain a separate unimplemented grapheme-safe projection.

For10,000 representative candidates, candidate/query preparation allocation falls
from about25.4MB to4.6MB. The latest measured prefix/substring query medians are
0.4614/1.3479ms with no query allocations. Genuine gapped matches retain cost:
16.7072ms/0.8MB for the representative10,000 case and269.9859ms for100 maximum-length
gapped candidates. These are local synthetic observations, not product responsiveness
or memory acceptance. Counts/bytes/DP/fast comparisons and each original tradeoff
remain visible. Provisional text bounds do not become product defaults here.

Next, prove exact query/candidate generation retirement and bounded retained work,
then choose the owner migration and shared preview boundary through the required ADR.
No recursive scan, content read, production code, visual decision or publication
occurred. Keep the original failed preparation and all output until eventual acceptance
and integration; the independent560 publication question remains pending.

## Bounded generation lifetime — November 30, 10:29 JST

The [synthetic lifetime investigation](../quality/2026-11-30-search-lifetime.md)
passes 248,832 serialized length-five traces, seven named scenarios and four deliberate
negative controls. One active worker drains before the single latest pending request
starts; exact request/scope/candidate identity rejects stale and repeated callbacks.
The 10,000-replacement case retains one active and one pending request. Bounds describe
owner references only, not external callback retention, bytes or provider latency.

The existing palette validator supplies the appropriate exact-owner/close-before-
dispatch precedent. The host AsyncWorkOwner currently admits only Escape beside
running work. A search integration must explicitly reconcile query editing and one
owned computation/preview lifetime with that host's admission, fault observation and
shutdown. Do not add a per-keystroke task or claim this serialized model is an actual
UI/concurrent/provider proof. The proposal remains unaccepted and no production path
has changed. Preserve all original source/result/output and the publication hold.

## Proposed architecture and highlight evidence — November 30, 10:43 JST

ADR0097 now specifies one selection owner, current-visible-items first, existing
row/command/bookmark/history actions and separately bounded ranking/preview lanes.
Independent review27 found a missing acceptance-to-dispatch ordering; the proposal
now owns PendingSelectionAction through existing ordinary work, drains preview/query,
revalidates the exact current context and enters the existing action owner once.
Pane preview resumes only after the action/cleanup terminates and prior work drains.
The proposal remains unaccepted; no real two-lane or pending-action proof is claimed.

[Highlight23/24](../quality/2026-11-30-search-highlights.md) adds exact scalar alignment
and grapheme-expanded ranges, passing7,905 binary oracle pairs plus15 cases/two controls.
It preserves ranking and original text; native shaping/ellipsis/accessibility remain
unproved. [Shared preview feasibility](../quality/2026-11-30-shared-preview-api.md)
records primary API sources and decoder28/29's835 synthetic checks. Explicit actual
EOF must come from the bounded reader, not Decoder.Convert's completed flag. Image
codec/native bounds and final text/provider choices remain acceptance prerequisites.
Readback26 confirms536/533/534/538 remain open with the originally documented scope.
December2 continuation: the design branch imports accepted main de4f6b8. [Coalescing-pump evidence](../quality/2026-12-02-search-coalescing-pump.md) advances the actual-owner lifetime investigation; this proposal and ADR0097 remain proposed, with host/native/numerical/design acceptance still required.
