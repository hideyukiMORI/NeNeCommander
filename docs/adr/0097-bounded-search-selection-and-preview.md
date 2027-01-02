# ADR-0097: Bound picker generations and share selection and preview ownership

Status: accepted for the bounded connection trials below; later expansion remains proposed

Date: 2026-11-30

Issue: #536. Shared content-preview requirements: #533/#534; detail states: #538.
ADR-0096 is already allocated to the local directory-merge candidate for #560.
The bounded connection trial below is accepted; historical proposal text does not authorize later expansion or final visual design.

## Switching the active picker source — Issue #536, January 2, 2027

This supersedes the December 8 close-before-switch rule. An explicit choice
in the picker's native source menu replaces the exact open source and query
under SelectionSession's lock. Keep the query text and the native input.
Reject stale choices, composition, pending actions and shutdown. Selecting the
current source leaves the capture and result selection intact.

Discard the old rows and preview before exposing replacement results. Reuse
the single ranking and preview lanes, with at most one active and one pending
request per lane. A retiring descendant walk cannot publish into a later
visit to the same source. Only an explicit choice starts a walk under ADR-0103.
The existing candidate validation, Enter, Escape and shutdown paths remain
authoritative. No new provider, preview read, content search or persisted state.

## Opt-in following preview — Issue #657, January 1, 2027

The requested extension to the ordinary pane trial permits following only after
an explicit Shift+F4 in the file list. This replaces the no-following decision
only for that mode. Plain F4 still captures one item. Follow is window-local,
off at startup and never persisted. Shift+F4, the dock close action, opening
the picker or opening a fixed preview ends it.

The existing selection host owns the mode. After pane work settles, the ordinary
render cycle can request the current focus through the same receipt validation
and latest-only lane. During changes or ownership loss the dock has no target
and clears its contents. An empty list does not silently switch off following.
No read is admitted by the view, and no polling, speculative read, new renderer,
file launch, extra provider or increase in limits is authorized. The file list
keeps keyboard focus when the dock appears. Verify replacement, cancellation,
focus and shutdown with the existing pane and preview boundaries.

## Accepted connection trial — December 7, 2026

hide explicitly requested connecting the unfinished work after ADR-0099. The design
owner accepts the existing shared SelectionSession, ranking/preview lanes, exact
candidate admission and terminal drain for one usable current-visible-items trial.
This paragraph supersedes older not-connected/proposed statements only in this scope.

- `F3` from the file list opens the current visible-items picker. The native query
  editor narrows the captured list; `/` pane filtering and `Ctrl+P` retain their paths.
- Query/results use the existing palette navigation actions through the sole keyboard
  mapper: Up/Down select, Enter admits one selected candidate, Escape cancels. Tab and
  native text editing/copy remain native. Preview focus keeps arrows/scrolling native;
  composition retains Enter/Escape/arrows. Repeated submit/cancel cannot affect a later
  owner or underlying pane.
- Only the active pane's visible loaded items are searched, with the existing omission/
  retained-list qualifiers. No recursion, hidden-item bypass, content search or index.
- The single content lane shows strict supported UTF-8/BOM UTF-16 text and the existing
  narrow PNG policy. Other formats/providers, changed or denied targets and byte/display/
  pixel limits remain explicit. Querying names itself performs no filesystem read.
- Existing candidate defaults are adopted for this trial: 10,000 candidates, 32,767
  UTF-16 units per label, 128 query units, 4,194,304 total label units, 50,000,000 logical
  ranking ticks/2,048 per slice; 8 MiB preview input, 65,536 display units/4,096 lines,
  4,096 pixels per dimension/4,194,304 pixels and 512 PNG chunks. These are admission
  policies, not whole-process memory, native-call cancellation or latency guarantees.
- Submit retires preview and drains actual work before the existing qualified pane
  open route. Cancel preserves original pane location/selection. Close uses accepted
  ADR-0098 and the same settings finalization. No alternate executor/owner/decoder.

The trial uses existing semantic resources and native controls with neutral layout.
It accepts no final visual styling or Canvas handoff. The earlier requested Claude
Canvas destination was unresolved at this trial; the December 8 consultation below resolves the route. This did not block a reviewable neutral
trial under ADR-0099. The next section accepts source entry; normal pane preview, broader formats,
recursive traversal and final design remain separate acceptance, so #536/#533/#534
must not be silently closed by this slice. Preserve all original findings and proof
limits below. Current implementation and proof are in the [connection record](../quality/2026-12-07-search-connection.md).

## Accepted source-entry connection — December 8, 2026

Within hide's resumed connection request, the next bounded trial connects the already
implemented bookmark, recent-location and command sources. A native Search menu in
the existing command-entry region chooses a source before the picker opens. F3 keeps
its current-visible-items entry. Close the current picker before opening another
source; this unit adds no in-place source-switch state or second asynchronous owner.

All four source kinds retain SelectionSession admission, source/query/result identity,
shared ranking and drain-before-action. Bookmark names show their category; history
keeps duplicate visits; commands reuse localized catalog captions, shortcuts,
availability and exact existing dispatch. Non-file sources show no file preview and
perform no content read. Existing bookmark/history navigation and command safety
remain the only effects. Neutral native controls and semantic resources are used;
final Canvas, physical-input acceptance and normal-pane preview remain outstanding.

Selected proof covers source projection, entry forwarding, row authority and native
opening/selection/cancellation through the normal composition. Unchanged parser,
decoder, work lanes and destructive-operation proof are reused. The existing
[connection record](../quality/2026-12-07-search-connection.md) owns the result.

## Accepted ordinary-pane connection trial — December 8, 2026

Under hide's current milestone resumption, connect one explicit F4 request from FileList
to the existing PanePreviewReceipt and shared content lane. This extends the bounded
trial only; it does not accept final visual design or close #533/#534/#536.

F4 captures the current focused visible entry, rather than all marked files. A neutral
dock uses the same strict text/PNG content view and Image as the picker. Opening moves
focus into the preview; native text selection/copy/scroll and Tab remain native. Escape
while preview focus is owned, or its close button, dismisses only the exact captured
receipt and returns to the owning pane. File-list Escape retains its original precedence.
Pane snapshot, active side or transient input-owner changes retire the old receipt and
close the dock; another entry needs a fresh F4. Held F4 cannot reopen or replace a request.
Ctrl+F4 keeps extension sorting. F3 replaces the pane presentation through the same lane;
one exact-host App attachment owner prevents old view retirement detaching a replacement.

The pane dock and file lists share the available central height equally while open;
that star sizing is neutral framework layout geometry, not final theme styling. All
colors, spacing, typography and borders use existing semantic resources. Unsupported,
limited, denied and failed content remains explicit. No decoder/provider/limit changes,
automatic following, persistence, editing or new command/effect execution route is added.
The existing work owner still drains cancelled native work before shutdown or effectful
commands; hiding a view never claims its worker has finished. Selected proof and original
attempts belong to the [pane connection record](../quality/2026-12-08-pane-preview-connection.md).

## Current Canvas and bounded path layout — December 8, 2026

The real design skills now run in an interactive session and have produced the
[proposed six-board Canvas](https://claude.ai/artifact/7NBsXh8uRr84eb7HJqPwcQ) and
handoff. Follow the accepted [Canvas procedure](../DESIGN_HANDOFF.md#claude-canvas-consultation)
from Issue #625 / PR #626; earlier access failures remain evidence of their mode only.
The Canvas is not yet rendered/reviewed for final visual acceptance. Its proposed
colors, dimensions, behavior additions and wording are not accepted product changes.

A native failure in the neutral trial establishes that an unbounded wrapped path can
push the preview body outside a narrow dock/picker. Bound the two existing path labels
to a native single line with ellipsis; retain the exact full Text in the tooltip and
native accessibility name. No command/focus/read policy changes. The [current task
record](../quality/2026-12-08-pane-preview-connection.md) owns the failed/corrected
geometry facts and their limits. Other unchanged connection proof remains applicable.

## Bounded source heading — December 8, 2026

Native rendering of the narrow connected trial shows that a long source heading
can consume the text body. Keep this existing heading to one native ellipsized
line, with its entire Text retained in the tooltip and accessibility name. Put the
source kind and canonical count/loaded-only/retained qualifiers before the path so
that an arbitrarily long path cannot displace those qualifiers. The separate
visible scope description still states names-only, no-recursion and no-content
search. This changes display wording/geometry only, not capture, ranking, input,
provider limits, execution, semantic token values or final visual acceptance.
The current pane connection task record retains original and corrected evidence.

## Bounded ranking continuation correction — December 8, 2026

The connected trial's actual dispatcher observation finds that repeated Task.Yield
continuations can occupy the UI context despite bounded 2,048-tick slices. A separate
comparison of the same public ranking API without row rendering confirms that native
timer progress stops during UI-context calculation and continues during worker-context
calculation. These observations do not establish physical-input or latency guarantees.
The current pane connection record retains the workload, original data and limitations.

Keep SelectionRankingSession as the sole calculation owner and the same immutable
source, exact query, complete-result policy, work caps and preparation ticket. Capture
that ticket synchronously before the first slice. Between slices, force an asynchronous
continuation without capturing the caller context; the production wait is already
complete, while an internal controlled wait permits deterministic boundary proof.
The pipeline is private to its request and the existing preparation slot retains its
lock and exact-ticket checks. Source retirement may run while CPU work is pending;
a retired ticket cannot regain preparation ownership.

SelectionRankingDriver still awaits the actual work on its serialized caller context;
publication, current-query admission, cancellation and terminal drain remain on the
existing lane/host. There is no alternate ranker, unowned Task.Run, timer delay, new
provider, raised work limit or second UI dispatcher. The original successful matcher/
source proof remains applicable; selected proof must establish continuation isolation,
between-slice/final cancellation, direct lane consumers and the actual native result.

## Historical prerequisite ledger — December 7, 17:38 JST

Accepted ADR0098/Issue620 supplies the single terminal result. Draft e55e5da reconciles all
selection callers with it, backed by31normal-assembly consumer cases. The actual App
composition is now isolated candidate197: existing host/render owners, original callbacks,
explicit policy dependencies and one shared pane owner. Seven current203native cases pass
156conditions with source/consumer correspondence205. See [window evidence](../quality/2026-12-07-selection-window-composition.md).

This establishes the recorded composition boundaries only. The neutral detached Image has no
approved visible layout or normal input entry. Canvas/design, physical input, final normal
source/threat/conformance adoption and required feature/security gates remain. This ADR stays
proposed. Earlier candidate and prerequisite statements below retain their historical scope.

## December 3 prerequisite ledger — historical


The working Draft now contains the Application foundation and existing consumer migration.
CommanderSession.Selection composes observation/transition coordination; final action dispatch
stays on CommanderSession. App/test project builds and the changed route's existing cases pass.
The full experimental window below remains692; ranking/native/lane/view migration and final
acceptance remain unfinished. Proposed status does not change.


Current experimental composition is App692, with port690 derived from659by two native files and
selected experimental policy below. Main8f1c0f5 contains the separately completed ownership
and path-buffer corrections; its1,787product inputs remain unchanged. Earlier numbered
sections and linked quality records retain their original scope and failures. Their old
next-step statements do not override this ledger or request repeated successful tests.

| Boundary | Established in isolated evidence | Remaining acceptance work |
| --- | --- | --- |
| One selection/action owner | Four source kinds, original palette/context behavior, private settings/history authority, exact result identity and final post-drain action qualification use one SelectionSession in the full Application/App copies. See [selection](../quality/2026-12-03-search-selection-ownership.md), [host](../quality/2026-12-03-search-selection-host.md) and [App consumers](../quality/2026-12-03-search-app-consumers.md). | Atomically migrate named source files, all consumers and tests under actual repository rules; remove the old owner with no compatibility route. |
| Work and current painting | The accepted product601/604/607 owner is composed with one rank lane and one shared content lane. Current painting, terminal notification and producer-qualified cancellation have direct proof. | Final ordinary/fatal/close composition and conformance, including679's async initial-paint join; retain actual drain, callback-fault priority and all independent errors after removing proof seams. |
| Ranking and preparation | Whole-query limits, lossless matching, exact candidate ownership and one retained source preparation are proved; semantic observation408 distinguishes limits from empty/current results. | Preserve source-owned capture bounds and specify final localized states, input and presentation. Candidate ranking numbers below remain a proposal, not measured current product latency. |
| Public preview boundary | Neutral IContentPreviewPort, exact-policy factories, closed outcomes and one PreviewImageLease compile in isolation; [599](../quality/2026-12-03-preview-target-classification.md) separates Root/Directory/ExcludedPath, [613](../quality/2026-12-03-preview-port-window.md) adopts the port in the window. | Final source placement, XML contracts, external closure/alias and actual producer tests under repository settings. Completed-read facts do not certify listing identity or current-at-paint bytes. |
| Text and PNG | Strict UTF8/BOM UTF16, complete-prefix validation, bounded RGB8/RGBA8 PNG, six known metadata chunks, exact termination and call-qualified WIC failures compose in port659. [669](../quality/2026-12-03-preview-default-window.md) proves selected limits through the actual hidden window. | Adopt the explicit narrow format policy; expose refusal/count/encoding/size distinctions honestly. No general PNG, JPEG, profile conversion, native-memory or in-call cancellation claim. |
| Resources and measurements | Source retirement, sized input/text storage, accepted path buffers, guarded compressed input, bounded CRC cancellation and one private renderer copy have separate evidence. [679](../quality/2026-12-03-preview-render-storage.md) retains original RGBA and exact premultiplication. | Strip proof hashing/clocks/counters/bridges, preserve ownership, then measure actual production responsiveness. Explicit arrays and small-sample allocation/timing observations are not whole-process/native/GPU or latency bounds. |
| Native view/input | Existing owned window/painter, queued edits, composition-handler seams and held Escape have bounded programmatic evidence. | Actual isolated keyboard/focus/IME, clipboard/text scrolling, image sizing, accessibility, localization and DPI. Offscreen controls and direct events do not establish physical input behavior. |
| Design/integration | The [Canvas brief](../design/2026-12-03-search-picker-canvas-brief.md) and [access record](../quality/2026-12-03-search-design-access.md) identify the pending destination. | Claude /design Canvas consultation, final layout/focus/key handoff, ADR acceptance, source/test/threat/conformance migration and impact-required gates precede activation. No current experimental success accepts these remaining boundaries. |

Proposed ranking policy remains10,000candidates,32,767UTF16 label units,128query units,
4,194,304total label units,50,000,000logical work ticks and2,048ticks per scheduling slice.
Source owners remain the existing bounded listing,128bookmarks,100history visits and finite
command catalog. The [resource ledger](../quality/2026-12-03-search-resource-ledger.md) explains
capture before rank admission and caller-retained snapshots.

Selected experimental content limits are8MiB payload input plus one observation-only byte,
65,536UTF16 display units,4,096logical lines,4,096pixels per dimension,4,194,304image pixels
and512PNG chunks. Shared [text proof666](../quality/2026-12-03-preview-shared-defaults.md) and
[App669](../quality/2026-12-03-preview-default-window.md) support trying those values; they are
not public API maxima, accepted product defaults or combined memory budgets. At the pixel
ceiling a tightly packed RGBA array has16MiB element bytes. Other encoded/decoded copies,
previous/active owners, managed/runtime/native/GPU storage and caller snapshots remain.

The [current contract proposal](../design/2026-12-03-search-contract-proposal.md) specifies
format/target/observation semantics; the [API proposal](../design/2026-12-03-preview-api-proposal.md)
specifies the public factories and transfer boundary. The [migration plan](../design/2026-12-03-search-migration-plan.md)
records concrete placement and remaining proof. These are reviewable proposals. This ADR
still enables no production behavior and accepts no final design or input binding.

## Context

The requested Telescope-style experience combines several candidate sources with
query-time ranking and selected-content preview. Current CommandPaletteSession is
the sole exact-context command-selection validator for palette and context menus.
PaneNameFilterQuery separately filters loaded pane names and must retain its literal
AND-term contract. No shared content-preview owner or recursive search port exists.

The synthetic ranking, highlight and lifetime investigations show viable deterministic
algorithms and bounded generation ownership. They do not establish UI response time,
whole-process memory, actual concurrent callbacks or safe native decode. The current
host AsyncWorkOwner admits only one Escape interrupt beside ordinary work; submitting
each query as ordinary overlapping work would discard edits. A blocked preview must
not prevent name ranking or create one abandoned read per selection.

## Proposed decision

### One selection admission owner; existing action owners

Atomically extend and rename CommandPaletteSession's scope to SelectionSession,
with a closed surface/source distinction. Preserve palette and context-menu behavior,
catalog/availability checks, exact left/right/active capture and close-before-dispatch.
The new picker is another surface of this owner, not a second command executor or
an independently open overlapping transient scope. One captured command validation
routine serves all command candidates. Existing palette substring order is preserved;
the picker has its separately declared ranking projection.

Application owns candidate snapshots, query/result generations and admission.
Presentation projects labels/ranks/highlights; App adapts native input/rendering.
A result carries the exact captured candidate and source owner. Query text, indexes,
rendered paths, filesystem spelling or object hash values cannot replace ownership.
Consume the open surface into the pending-action state below before returning a
qualified pending action to CommanderSession. That coordinator invokes the existing
action owner only after the specified drain and final validation; no view directly launches,
navigates, edits settings or invokes FileOperationGateway.

### Sources and acceptance semantics

| Source | Captured candidates and search label | Accepted action |
| --- | --- | --- |
| Current visible pane items | Exact active PaneSnapshot and VisibleEntries, including its present hidden-item policy, applied name filter, ordering, retained/partial listing and omitted-count facts; search the entry name. Label the scope explicitly as current visible items. | Extend the semantic admission of the existing qualified PaneRowInteraction Open route to a picker selection. It checks the exact current pane and visible membership, then the sole reducer selects/focuses that entry and existing OpenFocused navigates or performs the capability-checked Shell handoff. Accepting an item has the existing singleton-selection/anchor consequence; cancelling changes none of them. No UI focus-then-launch sequence. |
| Commands | The sole CommandCatalog over the same captured endpoints, localized title/shortcut and availability. | The same command-selection validator and CommanderSession dispatch used by palette/menu; no copied command list or bypass. |
| Bookmarks | One immutable UserSettings value from SettingsSession.Current, entry key and exact entry; label and category remain visibly distinguished. The fresh SettingsSnapshot view wrapper is not the ownership identity. | Qualify the current entry and reuse CommanderBookmarkCommands' direct-navigation latch/path. Do not fabricate a manager-open state or call the manager-only begin/finish contract. A stale settings snapshot invalidates the candidate. |
| Recent locations | A read projection of the existing per-pane history snapshot, at most100 visits; preserve duplicate visits as separate snapshot-owned candidates and show location text. | Navigate to the chosen existing typed path through ordinary PaneSession navigation. A successful different location appends normally and cuts the old forward branch; the same current location does not append. This is not an arbitrary history-cursor rewrite. Failure leaves the old history intact. |

The first connected slice is current visible items; the other sources follow through
this same owner. A first slice does not close #536 or remove source/preview work.
Opening and querying it perform no new filesystem read. It does not search a subtree,
hidden/filter-excluded entries or other drives. A separate explicit traversal decision
is required before a recursive source, with links, depth/entry bounds, partial outcomes
and provider cancellation proof. Existing IDirectoryReadPort remains direct-only.

Within one immutable source snapshot, candidate IDs are unique opaque objects bound
to source kind and canonical captured ordinal. Query edits reuse those candidate
objects; snapshot replacement creates new identities even for equal labels/paths.
Empty query preserves captured order. Equal rank uses that captured canonical order,
not provider completion order or a newly generated/random value. Files use existing
pane ordering, commands catalog order, bookmarks configured order and history reverse
visit order. Display ordinals are not input authority; admission still requires the
exact candidate and source snapshot.

### Ranking and display

Use OrdinalIgnoreCase over original-text tokens: each valid Unicode scalar is one
token, and each unpaired UTF-16 unit is one opaque token preserving its exact slice.
Do not replace it with U+FFFD, drop it or reject an otherwise admitted source solely
because that label is not scalar-well-formed. Queries use the same rule; an isolated
query half never matches inside a valid surrogate pair. Content byte decoding remains
a separate strict boundary. Lossless51/52 and its limited pure-parser proof are in
[highlight evidence](../quality/2026-11-30-search-highlights.md).

Use no accent normalization, transliteration, regex, wildcards or implicit whitespace
tokenization. Preserve all query characters. Rank exact, prefix, contiguous and
subsequence matches; a gapped
match uses minimum enclosing span, earliest start and then candidate length before
the source tie order. The empty query is the explicit source-order case.

Recover the lexicographically earliest matched positions within the chosen minimum
window. Convert them to original UTF-16 offsets and expand display ranges to complete
BCL grapheme boundaries; merge touching/overlapping ranges. A base letter or one scalar
inside a joined emoji may match while the complete visual cluster is highlighted.
Expansion changes no candidate eligibility, score, path or launch target. Native shaping,
RTL, combining marks and accessibility require separate presentation proof.

Helper limits4096name/128query units are provisional. Before acceptance, fix total
text, preparation/retained bytes, comparison work per scheduling slice, result count
and clear over-limit/partial outcomes from complete-pipeline measurements. A list cap
alone is insufficient. Never silently discard expensive candidates or label an
unfinished ranking as a complete search. No product latency threshold is claimed.

Choose complete-query publication with a distinct WorkLimitReached outcome. Admit the
source count and cumulative original-text volume before preparation; keep preparation
and retained storage budgets distinct from query comparisons. Advance ranking in bounded
work slices and count phase/candidate transitions as well as comparisons. At the total
work limit, stop that query and expose no partial ranking as complete or old query as
current. Never silently discard an expensive candidate. Actual numerical limits and
messages still require complete-pipeline measurements and design handoff.

The earlier44/45 cursor and47/48 budget cases cover their isolated work boundaries.
A completed result still needs exact generation qualification after retirement;
the calculation's cancellation token is not that authority. Subsequent59/60 composes
same-source admission, lossless preparation, query planning, ranking and full sorting
with an exact-generation publication owner in a synchronous helper. It supports the
proposed ownership split but does not establish actual AsyncWorkOwner/host integration,
memory/real-time guarantees or product numerical defaults. Reconcile the helper label
limit with canonical history paths up to32767 units before accepting all source kinds. See
[scheduling evidence](../quality/2026-11-30-search-scheduling.md).

### Owned work and shutdown

Reuse the existing AsyncWorkOwner mechanism for owned asynchronous pumps; do not
replace its ordinary-command/Escape contract with a general overlap permission.
Issue601/PR602 has separately corrected starting ownership in main: registration now
precedes external factories, and Stop includes starting work through cleanup. Original
reproduction74/75 remains. Direct experiment87/88 uses that accepted owner and removes
external TryStart/Submit/Escape gates; the coordinator's distinct single-Stop-task
reservation remains. This closes the owner prerequisite only, not this ADR's host,
coalescing, native, numerical or visual acceptance.
Declare one ranking lane and one shared content-preview lane, each with at most one
active request and one replaceable latest pending request. Query/selection edits are
qualified synchronous scope transitions, analogous to existing declared synchronous
scope routes; they cannot execute actions or access providers. Each lane's pump is
owned through AsyncWorkOwner and exposes completion to the window's existing drain.
No per-keystroke fire-and-forget task or unbounded completion queue is allowed.

Retire publication first, request cancellation once, observe completion, dispose owned
resources and only then start the latest pending request in that lane. Exact generation,
source, pane and selected candidate qualify result installation. A/B/A or close/reopen
must not revive the previous owner. Unexpected faults are observed even when stale;
expected stale failures are not displayed on the new candidate. Observer/cleanup
completion belongs to drain. A second lane is an explicit composition to prove, not a
consequence established by the single-lane synthetic model.

Ranking may progress while a cancelled preview read is blocked. At normal window
close, first set one common stopping phase that closes all host/scope/lane admission
and invalidates every pending action. Then start Stop for pane work and both lane
pumps before awaiting any one of them; observe all outcomes even if cancellation
callbacks or a stop fail. Preserve each independent failure in recorded/returned
outcomes; a single exception propagated from await WhenAll is not all-outcome evidence.
Only after all are observed run existing settings finalization
in the required finally path. Final close remains behind successful complete drain. No
physical thread abortion, forced timeout success or dropped old task is permitted.
Actual callback delivery, cancellation/observer/disposal failures and arbitrary
reentry need focused tests before this architecture can be accepted.

### Accepted action and preview quiescence

Choose **drain before dispatch**, not concurrent preview access and file action.
The original open-selection validation is not durable authorization across that wait.
The submission enters the existing ordinary _paneWork admission before changing any
selection state, and that same admitted work owns the entire following sequence:

1. SelectionSession validates the exact open surface/source/candidate, consumes it
   once into a closed-visible PendingSelectionAction, and freezes a fresh opaque
   pending owner with the action kind, original candidate, both pane snapshots,
   active side and any required settings/catalog/history observations. No launch,
   navigation, reducer selection or mutation has happened yet.
2. One synchronous quiescing transition closes query, preview and ordinary selection
   admission for this pending owner. It clears queued requests/results and suppresses
   return-to-pane preview. Start cancellation/stop on **both** owned lane pumps before
   awaiting either. The common phase guard already rejects callback reentry.
3. Await every started pump's completion, defect observation and resource/token
   disposal. A lane/cleanup fault prevents dispatch; do not treat it as successful
   cancellation. An uninterruptible read may keep this pending state until it really
   finishes. Show that waiting state honestly without a fabricated timeout success.
4. Immediately before dispatch, require the same unconsumed pending owner, no stop
   or cancellation, unchanged exact pane/active/source ownership, and current action
   availability. Commands recheck membership and availability through the one catalog
   validator; bookmarks recheck the current settings entry; history rechecks its owner;
   pane items recheck exact visible entry membership. Any change invalidates the action.
5. Consume the pending owner and synchronously enter the existing action owner in the
   same coordinator turn, with **no intervening await or reentrant external callback**
   between final qualification and action admission. The existing action then owns
   its normal asynchronous work and effect-boundary checks. A stale/duplicate callback
   cannot execute the consumed action.

During the drain, ordinary work is still owned by _paneWork; other submissions, source
switches and reopen requests are refused. Escape uses its existing single interrupt
route to mark the exact pending action cancelled before requesting lane cancellation.
Window Stop similarly invalidates it before cancellation can reenter. Cancellation
never dispatches the saved action and still observes all retired work. An Escape after
handoff belongs to the existing file/navigation operation, not the retired selection.

These scope-bounded lane-pump AsyncWorkOwner instances are stopped permanently at
quiescence, using the existing Stop contract. Keep them until their actual drain ends;
only then can a later admitted preview/query lifetime create fresh instances of that
same mechanism. Do not restart a stopped/faulted owner or keep a per-query owner list.
The shared preview admission stays suspended through dispatch/action completion, or
through cancelled/invalidated-action cleanup. Only after that terminal result and all
old pumps and pane ordinary/interrupt work have actually drained, with no observed
owner fault, may the current pane request a fresh preview. Merely hiding the
picker is never a preview-resume trigger.

This is the proposed atomic integration contract, not something lifetime19 proved.
Its PendingSelectionAction, common phase guard, lane start/stop and final-qualified
handoff require direct race/reentry/fault tests before acceptance or production use.
Experimental70/71 now exercises actual owner tasks in a synthetic coordinator and
passes13 cases/135 assertions; controls72/73 detect the two corrected68 defects.
Later87/88 composes the separately accepted601 owner without external work gates and
passes27 cases/216 assertions. Original-owner controls85/90 distinguish the direct
starting orders;85's weak Escape assertion and unexpected pass remain recorded.
Read-only review92 requires no correction in scope. Real host/coalescing/native
integration remains unproved. See the scheduling record for all limits.
### Shared preview boundary

One Application preview owner serves both pane and picker. The active picker owns
its selected request while open. Returning to pane preview follows the pending-action
quiescence rule above and creates a fresh request for the then-current pane candidate.
Never reattach a prior surface's payload.
Visible states distinguish loading/waiting for retired work, available/truncated,
unsupported, changed/missing, denied, cancelled and failed. Observed listing metadata
is labelled as observed and cannot stand in for a fresh content observation.

Introduce one declared read-only provider boundary for bounded content/metadata.
The initial content provider is explicitly Windows local with fresh drive/no-follow
admission; UNC, mapped-network and WSL content preview remain visibly unsupported
until their own provider proof. Existing explicit navigation/activation capability is
unchanged by preview availability. No preview Shell handoff or URI-based image load.

The same owned read handle must supply byte content and before/after facts, followed by
the existing full path/identity revalidation. Reject observed changes or ambiguity during
that read; never label its result as proof of the listing-time object. Proposed displayed
content is the immutable completed-read observation, which can already be historical at
first publication after handle release. Exact current Application authority is separately
required for publication and is not current filesystem identity. Readonly facts/painting
do not reread; a new admitted preview request does. No filesystem freeze, continuous
watching or atomic-content guarantee follows. See the actual replacement evidence429.
The selected experimental content limits and closed API are stated in the current ledger
and linked contract proposal. Use strict UTF8 or BOM-qualified UTF16LE/BE; distinguish
invalid, binary and unsupported encoding, independently from reader/display truncation.
The supplied prefix is validated after display truncation. No current-code-page fallback.

The proposed first image profile is noninterlaced8-bitRGB/RGBA PNG only, with IHDR/IDAT/IEND
and the six bounded known metadata chunks described in the contract. Whole admitted bytes,
CRCs, exact raw/compressed termination and resource limits are checked before the fixed
Windows WIC PNG decoder. Its dimensions and representation are checked again. One explicit
unique COM wrapper lifetime owns frame, decoder and stream and attempts every retirement.
Expected native refusals are restricted to the reviewed call/code table; construction,
unknown, allocation, callback and cleanup faults remain observable original failures.
WinUI SoftwareBitmap/SoftwareBitmapSource prepares the already decoded neutral pixels only
at the executable boundary; it is not a second file decoder or URI/path loader.

Keep the original native33/34 recovery evidence: ordinary decoder success accepted truncated
or CRC-damaged data, so it cannot replace strict validation. The guarded-zlib completion
argument remains runtime-sensitive and needs revalidation when its runtime assumptions change.
No external-content fetch, new codec dependency, generic format recovery or text retry after
recognized malformed PNG is proposed. Caller wrapper closure and pixel caps do not prove
native/GPU peak, leak freedom, actual FinalRelease-failure recovery or in-call cancellation.
The [API feasibility record](../quality/2026-11-30-shared-preview-api.md) preserves the original
alternatives; the current choice is the explicitly owned WIC path proven through659/679.
Final product adoption still requires the acceptance work in the ledger.
The earlier659/679native experiment contains handwritten unsafe/pointer calls.690/692now
replace those two calls with generated buffer marshalling and affected ABI/content/lifetime
proof. Final SEC-014product placement/conformance remains; no unsafe-rule exception is proposed.

### Input and design handoff

Propose Ctrl+F as the picker entry in the canonical mapper. Keep '/', Ctrl+P and
Ctrl+B behavior and native text/IME editing. Enter accepts the qualified selected
result; Escape belongs to active IME composition first and otherwise cancels the
picker. The held-Enter guard must cover the new surface and prevent subsequent file-list
activation. Source switching/preview focus must use a complete canonical focus plan;
no final binding beyond this proposal or visual token values are introduced.

Obtain a handoff for source/query/list/preview/loading/partial/failure states, narrow
layouts, long text, three locales, high contrast and100–300%DPI. Preserve semantic
tokens and keyboard-derived hints. #538's optional loading animation may not resemble
real metadata and requires its own reduced-motion/off behavior. The requested Claude /design Canvas destination remains pending as recorded in the access
record; no completed consultation or approved final design is claimed.

## Rejected alternatives

- Rebuild command execution in the picker: duplicates target/availability/safety law.
- Put every edit through ordinary TryStartIntent: drops edits while work is active.
- Start a worker for each edit/selection: retains unbounded blocked provider work.
- Use one lane for ranking and preview: a blocked content read delays name results.
- Compare only query or path text: admits old A/B/A generations and replaced sources.
- Search all loaded/hidden entries through the current visible-row admission: violates
  actual membership; use a separately accepted source/activation change if later wanted.
- Treat grapheme expansion as matching normalization: changes eligibility/identity.
- Infer safe decode memory or timeout from cancellation/thumbnail request: unsupported.

## Migration and removal

Migrate CommandPaletteSession and its state references atomically to the one selection
owner, including CommanderSession, transient snapshots, palette/menu presenters,
input qualifications, composition and existing tests. Remove the old independent
owner/types in that change; retain resource/automation names for unchanged surfaces.
The internal/public typed-contract migration needs the repository's breaking-change
notation where applicable. No compatibility wrapper or feature-flagged duplicate path.

Use the existing row action/navigation/bookmark/command execution owners. Extend their
qualified inputs only where required; do not add a path-string lookup or direct native
action. Shared preview activates for pane and picker through one ownership boundary.
No project graph or third-party dependency is proposed.

## Executable proof and acceptance prerequisites

Retained synthetic evidence: ranking14 (117,140 checks), lifetime19 (248,832 depth-five
traces, seven named scenarios, four controls), highlight24 (7,905 binary oracle pairs,
15 explicit cases, two controls). These are local experiments, not product acceptance.
Review21 limits the lifetime result to serialized post-event owner references.

Before accepting/implementing this ADR: resolve numerical work/byte/decode limits and
encoding/format APIs with measured proof; review the actual two-lane host and shutdown
migration; complete the design handoff and input/focus plan. Then test the owning
Application/Presentation/Infrastructure/App units and affected boundaries under ADR-0061:
exact current-pane/source membership; one dispatch; stale/duplicate/IME/repeat cases;
query/preview cancellation, blocked reads, failure cleanup and final drain; bounded
malformed text/images; no external-content access; actual isolated native rendering.
Update threat/conformance mappings for changed trust boundaries. No threshold, waiver,
new gate or CI trigger is changed by this proposed documentation.

## December 2 coalescing-pump evidence

The [new investigation](../quality/2026-12-02-search-coalescing-pump.md) connects one
persistent AsyncWorkOwner pump per lane to latest-pending replacement, actual cleanup
and idle/held Stop. Eighteen controlled-context cases pass10,155 assertions; four
causal controls detect lost generation, per-input work, cancellation-order and missing
drain defects. The unchanged ranking pipeline is included. Retain initial compiler
failure01 and all sources/results. Source02 uses accepted601 owner bytes without change.

A persistent idle pump deliberately remains owned until quiescence, rather than racing
new TryStart calls against the previous task's completion observer. Yield between
successive requests so synchronous factory reentry cannot monopolize the host turn.
This is a candidate implementation shape, not an accepted product contract. Exact
WinUI/common-phase integration, cross-lane callback refusal, actual action validators,
native preview, numerical limits and visual/input handoff remain prerequisites.

## December 2 common-host correction

The [host experiment](../quality/2026-12-02-search-host-shutdown.md) composes both
persistent pumps with a common pending-action/Stop phase. Read-only review exposes
four failure-preservation gaps. Three experimental corrections pass41focused cases;
the canonical ordinary/Escape cancellation exception loss remains separate Issue604.
Retain every original failure and the distinction between a last-fault latch and full
observer history. Worker expected cancellation must not cover payload cleanup; empty
AggregateException still denotes failure. These results do not accept actual host,
source/action, native, numerical or visual integration, and ADR0097 stays proposed.

## December2 corrected-owner local composition

The host record now includes source30's42passing cases and source31's focused nine-error
common-shutdown case. Exact verified Issue604 owner bytes preserve both pane cancellation
failures; reverting only that owner loses one of nine exact errors. All actual owner drains
still precede settings finalization and failure prevents close. Product604 publication/main
integration is pending a separate explicit approval. This local proof leaves this ADR
proposed; actual source/action, input, native preview and numerical limits remain open.

## December2 canonical owner prerequisite accepted

PR605/606 now integrate the exact604 owner used by source30/31; its product/document
cleanup is complete at main9ba16ec. The earlier publication hold is resolved and the
controlled host proof is reused on identical inputs. The canonical-owner prerequisite
is complete. This ADR remains proposed until actual source/action, native, numerical
and visual/input requirements are resolved; no search feature is enabled by that fix.

## December2 actual visible-source/action boundary

The [visible-source investigation](../quality/2026-12-02-search-visible-source.md) uses
accepted Application/Domain DLLs and the existing CommanderSession row/Open route with
scripted ports. Final43 passes17cases/71assertions including both active sides, stale
snapshot/identity refusals, literal-filter/partial/retained facts and duplicate refusal.
Two original candidate-container escapes remain reproduced: writable IList<T> backing
array and non-generic SyncRoot. A closed IReadOnlyList-only snapshot fixes both; final
guard controls and independent follow-up review support the limited boundary.
Actual SelectionSession ownership derivation/current source retirement and two-pump
composition remain. Same-pane capture replacement alone does not revoke an old capture.
This ADR stays proposed and no search product behavior is activated.

## December2 displayed-result selection connection

The [connection experiment](../quality/2026-12-02-search-selection-connection.md) composes
actual visible-source/row-Open with both owned pumps. Source59/60 passes34cases; original
ordinary-Escape and stale-query defects remain reproduced. Picker submission must carry
the exact displayed result view plus source-owned candidate, which must belong to that
current complete result. Query edits retire the old view before callbacks; equal text/A/B/A
cannot restore it. Initial empty-query source-order view has its own identity and retires
when ranking starts. This qualification is for the proposed picker; existing palette/menu
command validation remains the sole unchanged catalog route.

Final controls demonstrate view generation/membership and actual preview drain. Follow-up
review requires no further correction in scope. Preview selected-candidate/view authority,
real settings queue, actual atomic selection migration/private bookmark ownership and other
source/native/numerical/input/design requirements remain. This ADR stays proposed.

## December2 typed preview selection and synchronous stop

The [picker-preview experiment](../quality/2026-12-02-search-preview-selection.md) replaces
string-only preview offers with the same exact surface/view/candidate qualification used
by submission. Fresh immutable selection objects carry the original typed entry; result
installation matches current selection/view/source. Query updates revoke view and preview
under the common phase before callbacks; A/B/A or reentry cannot restore an old selection.

Original72/73 exposes queued work starting after common stopping because lane Stop was
deferred. Reserve the full Stop task first, then synchronously initiate every owner/lane
Stop before awaiting outcomes. Source74/82 passes26cases, including independent failures
and held remaining drain; four controls detect the changed boundaries. Actual content
read/native safety, shared pane-preview return, real settings queue and atomic product
selection migration remain unproved alongside the other prerequisites.0097 stays proposed.

## December2 actual settings queue connection

The [settings connection](../quality/2026-12-02-search-settings-drain.md) now invokes actual
CommanderSession.StopAsync after all prototype lanes drain. Seven cases pass58case
assertions plus1guard on unchanged host/pump/owner implementation. Existing writes precede
the final placement, absent placement still drains, typed rejection retains its warning,
and actual store/observer/cancellation failures leave a terminal queue. A combined preview
cleanup/settings failure preserves both original errors. Controls89/90 detect missing wait
and early settings start; original87 test-capture failure remains. This establishes an
application queue boundary with scripted storage, not native window/disk or production App
defect handling. Shared pane-preview return/native content, real selection migration and
the other design prerequisites remain. This ADR stays proposed.

## December2 shared pane/picker preview and input

[Shared-preview evidence](../quality/2026-12-02-search-shared-preview.md) composes one typed
content lane across current pane focus and picker selection. Opening the picker invalidates
pane authority under Replacing and retains the same live lane. Return after Cancel/Submit/
content action requires actual lane and Pane owner drain, then a fresh current focused-entry
request. Never attach a prior surface's payload or require preview restart for ordinary input.

Original95/96 lost a retirement-faulted old lane during opening;97 retains it. A conservative
all-ordinary drain then blocked cursor movement/Tab (104/105). The proposal's narrow exception
is six exact pane focus movements and ActivateOtherPane with actual scopes clear: retire old
preview authority/request before callbacks, call existing Commander action, and keep one
active/latest pending preview while old work drains. Other intents still quiesce. This needs
canonical Application classification in the atomic migration; no product/key map changes.

Review exposes normal old-Stopped lane misclassification in106;107/108 reproduce it and109
distinguishes a previously completed lane from failure during current live retirement.
Final19affected cases and41reused unaffected cases are mapped explicitly, with five causal
controls and preserved originals. Further read-only review has no required correction.
Native/file-content/input/numerical and full product-selection prerequisites remain;0097
is proposed. Shared synthetic payload proof cannot authorize a real file read.

## December2 source-limit compatibility and measurement

[Source-limit evidence](../quality/2026-12-02-search-source-limits.md) reproduces the old
4096label cap rejecting an actual Domain-admitted32767unit path. The numeric-only117
candidate supports32767label units,128query units,4194304total units and50000000pipeline
ticks; these remain proposed values. Eight boundary cases pass22assertions, including
explicit whole-query rejection for larger otherwise-valid DirectoryEntry names, exact/
over total/count/query/work bounds, cancellation and lossless long UTF16.

Thirty-one observations use the same verified binary. At2048ticks/slice, representative
10000prefix/gapped queries have7.2054/51.5ms medians; the pathological100maximum paths
hit50000000ticks after10candidates and publish no result. One expanded diagnostic completes
all100at429275305ticks/5302.8747ms. Array/string/source/GC/native/UI bounds remain distinct;
tick counts do not guarantee elapsed time. Exact-total empty-query preparation allocates
about16.8million managed bytes, so preparation reuse and actual scheduling still need
decisions. No numerical defaults, product policy or native-content behavior are accepted.

## December3 strict bounded text candidate

[Text evidence](../quality/2026-12-03-search-text-boundary.md) now implements a separate
synthetic boundary for explicit UTF8/UTF16 BOM policy, strict actual-EOF/cap distinction,
binary-candidate controls and atomic scalar/CRLF output with byte/character/logical-line caps.
UTF32 is explicitly unsupported. Display truncation does not stop validation of supplied
bytes. None of these proposed ceilings or encoding choices is an accepted product default.

Independent review exposes impossible UTF16BE odd-prefix acceptance at a cap; original12
reproduces it and13 adds only a BE continuation guard. All16groups/18,439conditions pass,
including an independent completion oracle over every last-byte value. Five exact causal
controls and all original failures remain. Actual reader EOF/handle identity/no-follow,
immutable payload ownership, shared-host/native composition and input/design still require
proof; this ADR stays proposed and the decoder does not authorize a content read.

## December3 bounded held-handle content

[Reader evidence](../quality/2026-12-03-search-content-reader.md) composes accepted local I/O
scheduling, NTFS parent-relative no-follow lease, same-handle facts and bounded content I/O
with the proposed strict text decoder.16groups/97conditions and five controls cover actual
short/64KiB/EOF/probe/links/metadata/sharing and held cancellation/failure drain, plus injected
drive changes. Original build/diagnostic/hypothesis failures remain. No new native open or
product filesystem path is introduced.

At most capbytes are decoded; a separate1byte read proves only EOF/cap and remains outside
strict validation. Matching observations are fresh held-file facts, not historical listing
identity, universal writer exclusion or an atomic content snapshot. The concrete existing
lease is NTFS-only and can refuse busy/exact-path-ambiguous entries. Product provider outcomes,
source-to-content binding, shared-host payload integration, native image and input/design
remain prerequisites. This experiment does not accept the ADR or broaden provider support.

## December3 actual text payload ownership

[Connection evidence](../quality/2026-12-03-search-content-connection.md) now carries exact
typed pane/picker selection into the actual bounded local reader and immutable result through
the original shared lane.14cases/81assertions and six causal controls prove current-target/
generation qualification, stale actual-byte disposal, pending action/Stop/settings ownership,
pure movement, missing-state recovery and exact unexpected/cleanup errors. Existing owner,
host behavior, reader and strict decoder remain unchanged.

Only payload content ownership and the expected-I/O adapter are new prototype behavior.
HoldRead gates before native invocation while a real lease is owned; this is not proof of
cancelling an in-flight kernel read. Test retained observations do not establish a process
memory bound. Scripted source/action/storage, product failure-state design, image integrity/
native resource bounds, input/design and atomic product migration remain. This ADR stays proposed.

## December3 bounded PNG integrity candidate

Source50/run51 bounds an isolated RGBA8/noninterlaced IHDR-IDAT-IEND subset before explicit
PNG2 native decode. It checks complete outer structure/CRCs plus compressed completion,
raw size and scanline filters.9groups/632conditions pass;6controls detect omitted checks;
66native starts and193/193 completed unique-wrapper acquisitions/releases are recorded.
The private one-byte IDAT stream throws on exhausted-input demand; positive-size ZLibStream
reads and inspected runtime10.0.15ReadCore support the narrow completion inference. Ordinary
ZLibStream returned full raw data despite1–4missing Adler bytes. No global switch is changed.

Readback59/source bindings and independent review60 are in the
[PNG quality record](../quality/2026-12-03-search-png-boundary.md). Provisional byte/dimension/
pixel limits, copied-input admission, call-between cancellation and wrapper release are not
generic PNG validity, native internal peak/leak, caller-copy concurrency, product payload,
reader/host integration or UI proof. The prior native recovery and original49fixture build
failure remain. Product API/format/bounds and native image/host/design acceptance stay open.
This proposed ADR is not accepted by the experiment or the requested report/compact checkpoint.

## December3 actual image/pixel ownership connection

[Image connection evidence](../quality/2026-12-03-search-image-connection.md) now generalizes
the sole actual bounded local reader for text/image and carries unchanged strict PNG50 pixels
through the same pane/picker lane. PixelLease keeps a private copy, serializes CopyTo/retirement
and refuses future copies after disposal. Reader, adapter and published payload own successive
stages and dispose on their own failure paths; prior consumer copies are outside this owner.

Current64 passes14affected text cases/81assertions and15image cases/153assertions plus1final
guard, with80native starts/240acquisitions/240releases. Five causal controls and readback71
bind the changed reader, unchanged native/host mechanisms and all accepted consumer DLLs.
A/B/A, held-stage action/Stop/settings drain, changed facts and exact unexpected/release
faults are covered.64selections retain only the current pixel field; exact1MiB output passes.

This proves candidate lifetime at managed fields/wrapper boundaries, not native internal
peak/leak, GC or renderer memory. Holds are between native calls and format dispatch is
fixture-only. Temporary encoded/decoded copies remain explicit costs for next measurement.
Provider/default/API/renderer/input/design/product acceptance still require their own proof;
this ADR remains proposed and no product implementation is activated.

## December3 measured resource costs

[Finite measurements](../quality/2026-12-03-search-image-measurements.md) reuse unchanged64
reader/PNG/pixel code. Three actual-reader processes and six component/depth processes retain
all observations and exact source/consumer/runtime bindings. Reader medians are3.3975/6.5842/
181.14235ms; strict incompressible PNG validation alone166.42295ms. One361.0882ms lease sample
is retained without a cause claim. Existing no-follow path checks allocate about4.4MB at the
fixture depth and21.5MB with32more ancestors, independent of the tiny24-byte pixel output.

These observations explicitly prevent treating the1MiB pixel cap as a complete allocation
bound or finite median as a latency guarantee. No integrity/identity check is removed and
no product depth limit, codec/default, caching or pooling policy is accepted. Native-only
memory/peak/leak, renderer/color/alpha/copy ownership and actual UI/input/design remain open.
This ADR stays proposed; measurement instrumentation is outside product code.

## December3 synthetic renderer boundary

[Renderer85](../quality/2026-12-03-search-image-renderer.md) tests authored RGBA through the
unchanged private pixel owner and actual offscreen WinUI pixel APIs. Eight captures pass
8,180conditions, including8,000black replacement pixels. Premultiplied BGRA matches explicit
center values; straight bytes do not compose correctly over black. WriteableBitmap survives upstream RGBA retirement; the completed SoftwareBitmapSource survives its input SoftwareBitmap mutation/closure. Independence after changing the exact BGRA array supplied to WriteableBitmap is not directly observed. Explicit Image.Source clearing
precedes source Dispose, and the final visual readback contains only the replacement background.

Three omission controls and readback91 bind84source inputs, six clean builds,18DLL consumers
and29raw captures. Original compilation/DPI/empty-capture/reader-script failures remain.
No actual file reader or shared lane is invoked by this synthetic renderer. Async preparation/
current-request qualification/drain, native or GPU memory/free timing, color-profile/gamma/HDR,
actual input/IME/design and product activation remain prerequisites. This ADR stays proposed.

## December3 shared-lane renderer connection

[Connection106](../quality/2026-12-03-search-renderer-connection.md) adds one optional owned
presentation to the existing Payload and awaits actual SoftwareBitmapSource preparation
within the current content worker. It registers ownership before the synchronous Publish
callback and reuses Host.PublishedPreview qualification before setting Image.Source.
Retirement attempts source detachment/closure, pixel retirement and callback cleanup while
preserving every error.14cases/138conditions and five mapped omission controls support the
specific selected/ordinary/Stop/settings/reentry/fault boundaries. Original96UI timeout and
105diagnostic-writer retirement failure remain;106removes the unsafe diagnostics and passes.

Source/DLL/raw-frame bindings and independent final review are recorded. The29affected
content cases are reused on unchanged implementation inputs. Pre-call/post-completion holds
do not establish native in-call cancellation. A snapshot change after publication still
needs canonical observer-driven detachment; a null getter alone is insufficient. Native/GPU
memory/color/profile limits, other source/numeric/preparation/selection migration and actual
input/IME/design remain prerequisites. No product renderer/API choice is accepted here.
This ADR stays proposed.
## December3 snapshot render-boundary retirement

[Snapshot evidence118/126](../quality/2026-12-03-search-snapshot-retirement.md) connects a
model of the existing render entry shapes to current-owner reconciliation. Stale visible
sources detach through the shared lane, and a retired picker stops its existing ranking
owner before reopening. Retirement closes admission before callbacks, preserves reentrant
Stop and rechecks current authority before returning a replacement.

The final implementation passes59selected cases/526conditions across renderer/snapshot and
directly affected content-host suites. Four omission controls, original failures, complete
input/consumer/frame bindings and independent review remain recorded. This experiment does
not integrate CommanderWindow _paneWork admission; progress/settings notifications are
manually delivered. Actual owned-command/callback composition is the next boundary, not
evidence already obtained. Native/GPU, source/numeric/preparation, atomic selection/private
bookmark and actual input/IME/design prerequisites remain. This ADR stays proposed.
## December3 owned command and actual callback composition

[Owned rendering145](../quality/2026-12-03-search-owned-rendering.md) connects the existing
prototype Pane owner to actual command start/completion, gateway progress and queued
settings completion. Current-owner reconciliation and post-Stop guards preserve shared
preview retirement. A review-found start-render exception path is reproduced and corrected:
the actual already-started command remains owned through completion and both exact failures
are returned.71selected cases/621conditions, six omission controls, current input/consumer/
frame bindings and final read-only review support this isolated boundary.

CommanderWindow is unchanged; scripted provider ports, explicit outside-host stale-state
injection and diagnostic error collections remain limits. No production fatal-error,
resource, numeric/default or design policy is accepted. Next compose the separate numerical
source/work-limit outcomes with this same lane, preserving the distinction between a
bounded whole query, a complete empty result and an unexpected defect. Other source,
preparation, atomic selection/private bookmark and actual input/IME/design work remains.
This ADR stays proposed and Issue536 stays open.
## December3 bounded outcomes through the existing ranking lane

[Bounded outcome168](../quality/2026-12-03-search-bounded-outcomes.md) connects the measured
candidate policy to the same Payload/PumpLane and qualified selection view. Five whole-query
limits remain distinct from complete empty results, expected cancellation and worker defects.
Exact pipeline-request identity guards every terminal outcome after a reproduced review
finding.35selected cases/261conditions, three omission controls and final review support
this isolated boundary; original failures and explicit partial-result reuse remain recorded.

Numerical values and2048tick slices are provisional. Actual user-facing limit state design,
source-preparation reuse/retirement and other source projections remain open. No production
CommanderWindow, new selection owner, private-bookmark migration, input/IME or resource
acceptance is implied. This ADR remains proposed; next examine preparation ownership and
reuse within one exact source generation while retaining complete-source and drain rules.

## December3 exact-source preparation ownership

[Preparation191](../quality/2026-12-03-search-source-preparation.md) retains one complete
source in the existing ranking lane; source identity/limits and revoked tickets qualify
reuse and late capture. A closed Builder derives data from actual source labels and removes
write aliases before retention. Independent review's constructor/array holes are reproduced
and corrected; original negative code is compiler-rejected. Logical cold/warm work outcomes
remain equal.27selected cases and final review support this isolated connection.

Measured total-text allocation falls from16794088bytes cold to6896warm; this is cumulative
managed allocation excluding source capture, not a native/peak/GC or response-time promise.
Slot invalidation removes ownership references while actual tasks still drain. No public
composition API, numerical default or visual acceptance is implied. Next command/bookmark/
recent source admission and atomic SelectionSession/private bookmark ownership. Actual
input/IME and native path-depth resource decisions remain. This ADR stays proposed.

## December3 original command projection

[Command projection200](../quality/2026-12-03-search-command-projection.md) maps the exact
original palette/catalog candidates into the unchanged bounded ranking pipeline. Actual
three-language title/shortcut data, availability, stable identity and existing Application
submission/refusal are checked in8cases/400conditions, with3causal controls. It adds no
selection owner or dispatcher; the test manually drains its isolated lane before submission.
Original palette substring behavior is unchanged. Title TAB shortcut ranking text remains
provisional, including its potential cross-field subsequence matches.

This supports projection reuse, not command-source host integration or atomic SelectionSession
acceptance. Internal history ownership and private direct-bookmark navigation still require
Application-level integration; do not manufacture bookmark-manager state or bypass the latch.
Native resources/input/IME/design remain open. This ADR remains proposed and536remains open.

## December3 history and bookmark read projections

[Application projections210](../quality/2026-12-03-search-application-projections.md) use the
existing Application friend-test boundary to inspect actual history and reuse direct
bookmark navigation. Ten cases/155conditions and four controls cover exact visit/entry/
settings ownership and ordinary navigation semantics. UserSettings is the stable immutable
value; SettingsSnapshot wrappers are fresh. The source table now states that distinction.

This does not establish ranking-source connection, modal admission, post-drain authority
or atomic SelectionSession migration. Typed failed/cancelled reads and throwing provider
tasks are separated; latch release is not pane recovery. Public APIs and existing owners
are unchanged. Next integrate these projections in the single original selection owner,
preserving palette/context behavior. Native/resource/input/design prerequisites remain.
This ADR stays proposed.

## December3 isolated unified Application owner

[Selection ownership230](../quality/2026-12-03-search-selection-ownership.md) migrates the original
owner and all Application consumers together in a D-only full Application copy. Four source
kinds use exact candidate/query/result identity, one pending/cancelling/Stop state and the
existing canonical action routes. Original palette/context behavior retains its validator.
21selected cases/98conditions and five controls support this isolated Application contract.

Two review-found publication defects require five reproductions and corrections: copy the
external result enumeration once before fresh pane/settings observations, and never expose
the backing candidate collection through public SyncRoot. Final private candidate storage
passes both new public-alias cases. The final independent review execution fails without a
verdict; root's direct review and exact input/build bindings are explicit.

This does not prove real host lane drain, whole-query outcomes/numerical admission or atomic
Presentation/App migration. Test-supplied results and caller-driven completion remain limits.
The next composition replaces the earlier host's experiment-only selection authority with
this owner; no second dispatcher or independently open selection scope is permitted.
Original native/resource/input/IME/design prerequisites remain. This ADR stays proposed.

## December3 unified asynchronous selection host

[Selection host249](../quality/2026-12-03-search-selection-host.md) replaces the experimental
admission authority with the actual isolated Application SelectionSession. Existing pump/
ranking/preparation/AsyncWorkOwner lifetimes compose around it. Four sources dispatch through
the canonical coordinator only after real both-lane drain and final fresh qualification.
Whole-query result status and cancellation occupancy belong to the same Application owner.

24groups/151conditions and five causal controls support this bridge. Direct review reproduces
and corrects three lifetime/focus defects and one rejected-input work-acquisition defect; all
original failures remain. Exact inputs/binaries/current product equality are read back256.
No independent review verdict is claimed for this unit. Numeric policy remains provisional.

Content workers are controlled fixtures; native reader/pixels/renderer and localized command
projection remain separate. This does not accept actual Presentation/App migration, ordinary
pane preview, provider-thread progress, input/IME/design, native resource bounds or public APIs.
The next composition must preserve this one Application owner and its query/result identities
through native content preparation and final renderer attachment. This ADR stays proposed.

## December3 native content through the unified owner

[Native selection262](../quality/2026-12-03-search-native-selection.md) attaches actual held-handle
text/PNG/pixels and awaited offscreen WinUI rendering through the unified Application owner.
One payload carries the host authority guard and renderer; the existing pump still qualifies
request generation and owns actual retirement/drain. No separate selection state is restored.

38selected groups/273conditions and four exact omission controls cover real content plus the
affected host paths. Eight individual261successes are reused on unchanged inputs; its later
fixture failure and260compile/preparation failures remain. Exact readback269binds source/DLLs,
three raw frames and product equality. No independent agent verdict is claimed.

This does not accept actual product Presentation/App migration, ordinary pane preview, localized
labels, input/IME/design or numeric/native resource defaults. Fresh-open identity and narrow PNG
subset limits remain. The copied Application adds only experimental native-test friend access;
no product API or access policy changes. Next compose original localized command projection and
inspect atomic actual consumers while preserving the one selection owner. This ADR stays proposed.

## December3 localized selection and Presentation composition

[Localized selection277](../quality/2026-12-03-search-localized-selection.md) connects the actual
three-language captions, shortcuts, availability/accessibility fields and bounded ranking to the
unified Application owner. One immutable proposed display projection retains exact original
candidates; canonical dispatch follows actual lane drain.434Application files remain unchanged.
The complete isolated Presentation copy changes only its ordinary-input predicate to require
SelectionClosed; pending/cancelling/stopped selection cannot restore ordinary focus or entries.

36selected groups/581conditions and three causal controls pass. Direct review reproduces two
preparation-reentry defects and277 corrects them; original failures remain.286binds exact sources,
built consumers and current product equality. No independent agent verdict is claimed.

This compiles the Presentation boundary but does not migrate actual App consumers or accept
real input/IME/focus/window-close behavior. Locale changes are close/reopen cases; combined
title/shortcut relevance remains provisional. Ordinary pane preview, numeric/native resources
and design remain prerequisites. Next migrate actual App composition/palette/context references
atomically in isolation. No second owner or dispatcher; this ADR stays proposed.

## December3 actual App consumers

[App consumers290/294](../quality/2026-12-03-search-app-consumers.md) migrate the existing
composition, palette/menu views and context-menu keyboard pattern to one SelectionSession.
The normal actual App/XAML builds with zero warnings/errors.434Application/155Presentation
files stay exact277; four App C# files change only owner/state/property references.

Actual CommanderWindow/PRI/views and Window.StopAsync pass6groups/18conditions through a
test-only startup seam, typed partial bridge and scripted ports. This proves limited existing
surface compatibility and displayed new-state occupancy, not production startup, physical
input/IME or actual new picker/pump integration. Original compilation/native-start/reader
failures remain; the native pre-case exit has no managed diagnosis.296binds exact inputs and
consumers with no product delta. No independent agent verdict is claimed.

Next restore shared ordinary pane/picker preview through the same unified owner and lane,
then connect actual picker input/view/IME/close ownership. Numeric/native resources and design
remain prerequisites. No new API/default/product activation is accepted; this ADR stays proposed.

## December3 shared ordinary pane and picker preview

[Shared preview299](../quality/2026-12-03-search-pane-preview.md) restores the ordinary pane route
through the unified Application owner and the same live content lane. An exact immutable pane
observation and independent pump generation qualify publication. Pure focus/Tab remains
responsive while stale content drains; ordinary actions drain and revalidate before existing
canonical dispatch. No former experiment-only selection owner is restored.

60selected groups/808conditions and five final-source causal controls support the connection.
Readback309 binds exact inputs/binaries/five native frames and unchanged product inputs.
433of434Application files stay exact277; the coordinator gains preview observation APIs and one
immutable receipt.155Presentation files remain unchanged. Direct root review is explicit;
no independent agent verdict or mutation score is claimed.

Explicit preview/observer calls and scripted ordinary provider actions remain limits. Actual
CommanderWindow must share its existing pane owner and render/close routes with this host;
new input/view/IME, native resource costs, numerical policy and design still require proof.
Receipt validity is current-state comparison, not historical revocation; lane generation handles
retired requests. No public API/default/product activation is accepted. This ADR stays proposed.

## December3 actual window ownership

[Window318](../quality/2026-12-03-search-window-host.md) composes the unified host with the
copied Commander's exact existing pane AsyncWorkOwner, ordinary dispatch callback, render
entries and cached shared Stop. The coordinator exposes its sole immutable result owner;
no second selection state is introduced. Both content/ranking and pane work drain before
the actual settings callback. Standalone314 and actualApp318 pass28/173 and11/41 respectively.

Four omission controls detect missing shared ownership, ordinary drain, observer retirement
and synchronous terminal phase;319/322 differ from their planned assertion locations.
326 binds exact sources/consumers and unchanged product inputs. No independent verdict,
mutation score, physical input/IME/new visual layout or production startup is claimed.
The native Image is an unattached test object; numeric/native/API/design limits remain.

Next investigate start-render failure ownership in actual RenderAfterAsync/RenderIntentAsync
and fresh view painting after reconciliation. Earlier isolated145 proof is not those methods.
Any original product correction remains separate from search activation. This ADR is proposed.

## December3 typed content reader connection

The [isolated content composition505](../quality/2026-12-03-search-content-composition.md)
joins same-buffer routing461, typed PNG detectors470 and call-qualified native policy495
under one actual held-reader entry.114cases/957conditions and three omission controls prove
the finite composition;179 acquired wrappers are released. Reader core and pixel owner are
unchanged.511's independent review has no mandatory correction within the sequential scope.
This is not App452 integration, final public API/provider/format/numeric or design acceptance.
Prior measurements do not bind the new copy/composition costs. This ADR remains proposed.

## December3 typed actual-window content

[App516](../quality/2026-12-03-search-typed-window-content.md) connects the single typed
reader to the existing shared lane/renderer and immutable observation, removing extension
dispatch. Six processes/37cases/112conditions prove typed content, scoped filesystem failure
normalization, stale retirement and Stop. Native/callback faults retain their original
objects/categories. Direct observed facts mismatch uses canonical IdentityChanged; generic
lease ambiguity remains conservative. No final port/API/provider/format/default is accepted.

The original515 failure reveals missing automatic terminal-fault notification.516 proves
only explicit next Paint; observation WorkerFailed can leave the diagnostic view waiting.
That ownership/notification work remains next, alongside design/input/final migration.
This ADR remains proposed.

## Later owned terminal notification

[App523](../quality/2026-12-03-search-terminal-notification.md) now addresses the historical
missing automatic notification above. Terminal failure is established before awaiting the
same current painter inside the existing lane task.13actual-window processes/19cases/
133conditions cover automatic rank/content/native failure display, original plus paint
fault preservation, reentrant Stop and held content notification. No detached task or
second execution route is introduced; final public API/provider/default/design acceptance
remains separate. Independent526 finds no mandatory correction in this bounded scope.
Original515/516 and522 failures remain under their original evidence limits. This narrows
the notification prerequisite; it does not accept the proposed ADR or production feature.

## Concrete preview API proposal

The [API/ownership proposal](../design/2026-12-03-preview-api-proposal.md) makes the one read
port, immutable fact projection, explicit image lease and layer placement reviewable.528
binds26references; independent529's two corrections establish cancellation provenance/fault
priority and same-policy observed count/content/extent invariants. No further mandatory
proposal correction remains; no public code, compilation or product acceptance is claimed.
App523's broad OCE catch remains a concrete migration gap. Targeted reproduction and typed
completion must precede final composition; merely comparing cancellation tokens is insufficient
for same-token callback faults. This ADR remains proposed with all design/input/format gates.

## Later cancellation-origin proof

[App537](../quality/2026-12-03-search-cancellation-origin.md) now addresses the historical
App523 broad-OCE gap. The existing lane consumes closed producer completions; arbitrary
callback/cleanup exceptions remain faults even with its requested token. Filesystem read
normalization also moves inside the exact fixed native call. Selected84logical cases/
302conditions include original-failure controls, actual-token replacement proof and a real
native-read/access-refusal leaf. All failures and selector/sequencing corrections remain.
This is isolated composition proof, not acceptance of the proposed public API or ADR.
Factory/record closure/image ownership, formats/defaults/Canvas/input and migration remain open.

## Partial neutral image contract proof

[Contract543](../quality/2026-12-03-preview-image-contract.md) compiles nine public neutral
limit/extent/lease types inside the existing537 experimental Application. Its lease surface
uses Extent and ByteLength; dimensions are immutable facts on Extent, avoiding duplicate
stored dimensions. Positive numeric validation and Int32 RGBA representability are structural
constraints only, not final product defaults. Extent does not retain policy identity, so
Observed construction must still recheck it against the same request policy above.

The partial owner/factory proof passes163runtime conditions and19combined external compiler
checks, with three omission controls and the original diagnostic-expectation failure retained.
All435existing experimental Application files match537; production equivalence or complete
IContentPreviewPort/outcome/adapter adoption is not claimed. These remaining types and their
cross-field/provenance proof are next. Canvas/input/format/default/migration prerequisites
remain, and this proposal/ADR is not accepted by the partial proof.

## Neutral port/outcome contract proof

[Contract574](../quality/2026-12-03-preview-outcome-contract.md) now compiles the complete
neutral factory shapes in isolation: one IContentPreviewPort and53public types/3internal
validators, with observation retaining the exact immutable policy. Numeric factories keep
typed rejection; impossible trusted-producer combinations in Observed throw ArgumentException
and leave a provisional image with its caller. Internal RequireLive rejects an already retired
lease at that instant, without promising safety against arbitrary concurrent external disposal.

The text contract now checks EOF exactness/BOM, required omitted content, character-before-line
precedence and actual capped CR/incomplete-prefix count bounds. Two independent-review findings
are reproduced and corrected, with original12false accepts and6UTF16false refusals retained.
Final575accepts2,565actual decoder outputs and16explicit tail witnesses while refusing all12
negative combinations. Public closure/immutability adds94new external checks. Scoped CS-013
has0findings/14unresolved invocations; it is not whole-repository acceptance.

This completes the isolated public shape/count/ownership experiment, not the native adapter
mapping or actual host migration. Concrete producer provenance, exact requested policy versus
prototype numeric/format constants, provisional-resource cleanup and owned cancellation must
still be composed. App537has not adopted the types. All practical format/default/provider,
Canvas/input/IME and atomic migration requirements remain; ADR0097is not accepted here.

## Native producer mapping proof

[Port593](../quality/2026-12-03-preview-native-port.md) now connects the unchanged491-file
API574Application to the existing native reader and strict text/PNG producers. One request
policy reaches every stage, without the old private text or pixel-owner limits. The same
neutral image lease remains provisional through native facts/path revalidation and public
result construction; owned cancellation and independent faults retain their distinct paths.

A root-request defect and shared diagnostic-counter false faults under two overlapping
native reads are reproduced and corrected. Sixty selected logical cases, three omission
controls and independent source/native-result review support this isolated mapping scope.
Final image/ownership units run against the corrected native owner; unchanged text and
read-boundary units are reused explicitly. All original failures remain.

All884composed App537inputs and1787productinputs remain unchanged. That App has not adopted
this port. Roots still use the candidate's ProviderUnavailable grouping; final target/provider
distinctions, practical formats/defaults, Canvas/input and atomic owner/host migration remain
unaccepted. Large structural policies do not guarantee allocation, native memory or latency.
This proof does not accept ADR0097or authorize production activation.

## Target classification refinement

[Target599](../quality/2026-12-03-preview-target-classification.md) now makes the proposed
target distinction concrete in the isolated API/native port. ContentPreviewReadNotApplicable
contains one closed Root/Directory/ExcludedPath reason. Root is validated syntax across
providers, not an OS observation. The other two come only from actual existing held-chain
admission; same-type callback exceptions remain original faults. ExcludedPath makes no
symbolic-link/tag/ancestor-identity claim. Non-root remote paths and other native refusals
retain canonical failures. No path-based fallback or additional native open is added.

25native/factory cases,16external compiler probes and three omission controls support this
scope. The original grouping and diagnostic-expectation failure remain; refusal rows with
empty read-handle lists are not measured retirement evidence. Independent source/result
review requires no correction. App537/product remain unchanged. This supersedes the earlier
root ProviderUnavailable grouping only in the proposed isolated contract; practical formats/
defaults, Canvas/input and atomic migration/ADR acceptance remain open.

## Neutral port adoption in the experimental window

[App613](../quality/2026-12-03-preview-port-window.md) now atomically uses target599's
public port/lease through the existing shared content owner and renderer. View facts contain
only immutable text/counts/extent/refusal categories; native diagnostics and image ownership
stay behind their boundaries. Fourteen actual-window processes prove48cases/211conditions,
with two compiling ownership omissions and original reference failures retained.

This supersedes the earlier statement that App537has not adopted the public API only for
the current613experimental composition; product sources remain unchanged. Directory candidates
currently receive fresh port admission, not a source-only no-I/O shortcut. Neutral receipts do
not expose the old private native identity, and prior timing/live-memory claims are not
transferred. Practical formats/defaults, Canvas/input and final production/ADR acceptance
remain open. No successful evidence is repeated solely because the proof hooks/build changed.

## Source-generated native buffer preparation

[Native marshalling692](../quality/2026-12-03-preview-native-marshalling.md) replaces the two
authored unsafe/fixed buffer calls with source-generated array marshalling, preserving the
same native ABI and explicit owner.690/691/692pass52selected case completions/243conditions;
693binds1,985source observations/20DLLpairs/0workers and unchanged product inputs. Generated
stubs forward existing sizes without adding arbitrary-length validation. Independent694finds
no mandatory correction. CurrentApp692/port690 supersedes679/659only at those two native files;
final product placement/conformance, Canvas/input and ADR acceptance remain pending.
