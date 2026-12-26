# Unified selection host connection — December 3, 2026

Status: isolated Issue #536 design experiment. ADR-0097 remains proposed. The current source
is selection-host-source-249; no product source, public product API or main changes here.

## Single authority and actual asynchronous ownership

The experiment connects the isolated full Application copy from230 to the existing ranking
pipeline, source-preparation slot, PumpLane and actual AsyncWorkOwner source. SelectionSession
remains the single selection authority. The host owns worker lifetimes, immutable projection
mappings and shutdown; it has no independent open/pending/cancelling selection state.

Application now retains whole-query results: Complete (including zero matches) and each of
SourceCountLimit, LabelLengthLimit, TotalTextLimit, QueryLengthLimit and WorkLimitReached.
Noncomplete results carry no candidates. Worker exceptions remain faults, not result states.
The measured numerical policy and2048-tick slices are still provisional. Mapping builds exact
Application candidate references; preparation is reused only for that captured source.

Submission first asks the owner's shared admission predicate, then acquires the real pane
work owner and repeats that predicate in Begin. This avoids acquiring work for rejected input
without treating preflight as authorization for a later action. Begin consumes the exact
source/query/results/candidate into pending state. Both actual pump tasks are stopped and
awaited before Complete synchronously validates fresh Application observations and enters
the existing canonical action, with no await/callback between that validation and admission.
All four actions are connected: pane activation, catalog command, ordinary history navigation,
and direct bookmark navigation through its existing latch. No manager state is fabricated.

Open cancellation remains SelectionCancelling until both lanes drain. Pending Escape is the
existing pane-owner interrupt; its cancellation also returns focus only after drain and only
if the captured source remains valid. Stop reserves its cached terminal task before callbacks,
closes Application admission, drains pane/ranking/content, and finalizes actual settings once.
The original failure objects survive lane and pane shutdown. An action already admitted remains
owned until completion even when start rendering throws.

Actual settings-save notifications are queued to the captured context and read actual current
state before retirement. The snapshot test manually invokes the progress-observer entry; this
unit does not claim new actual gateway progress or arbitrary provider-thread evidence. Queued
render exceptions are diagnostic observations, not an accepted production fatal-error policy.

## Direct-review corrections and preserved failures

242 fails compilation on incorrect test fixture API names;243 corrects only those names and
one diagnostic assertion expression, then passes15groups/127conditions. Direct review then
adds three failing behavior cases to244/245:

- A query against stale panes closed the Application owner before held content drained. A new
  source could replace the host's old worker references.246 retains a cancelling owner and
  drains the original lanes before reopening.
- A label callback changing the query during source projection left an open Application picker
  without composed workers.246 retires only the same captured source and completes cancellation;
  a distinct newer source is not overwritten.
- Escape during pending action returned closed state without its valid focus request.246
  preserves the captured side after the real drain. Stale sources still return no focus.

The actual Stop-cancellation reentry case245 succeeds and is retained; an earlier redundant
OnCancel assignment after prior cancellation is not used as reentry evidence.246 passes19groups/
138conditions.247/248 then show that submitting a stale result correctly refuses the action but
briefly acquires pane work, preventing immediate reopening. Scalar diagnostics isolate this
from lane faults or settings admission.249 factors one CanBegin predicate into Application
preflight and Begin, preventing that unnecessary acquisition. Original failures remain intact.
No independent agent review was requested or completed for this unit; root directly reviewed
state authority, reentry, final qualification and failure ownership. Prior230's failed final
independent review remains a separate unresolved review limit, not an acceptance of249.

## Selected proof and exact bindings

249 passes24groups/151conditions, including one final guard. One group contains12 original
Application-owner cases/63conditions; the other23 groups cover the connected host boundaries.
Coverage includes all four sources/actions, exact result receipts, both-lane cancellation and
Stop, actual content-worker completion before action, post-drain stale endpoints, A/B/A queries,
five distinct work limits versus zero matches, preparation reuse, stale rank/content publication,
actual queued settings retirement, unavailable catalog refusal, faults and start-render drain.
Content workers and provider I/O in these tests are controlled fixtures, not native reads.

Five final-source omission controls250–254 each build cleanly and fail their intended behavioral
assertion: skip submit drain, omit final source validation, bypass content publication authority,
mislabel a work limit as Complete, and close cancellation before drain. They are causal checks,
not a mutation score. Earlier native reader/renderer suites and unrelated product tests are not
rerun. Every original failing source, output and result remains separate from final acceptance.

Evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Outputs: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-selection-host.ps1 -Attempt 249 -Source selection-host-source-249 -Mode all
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-selection-host-controls-255.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-selection-host-256.ps1
~~~

Stage files retain exact restore/build/run arguments, times and exits. Readback256 verifies
12frozen input sets/5562file observations,11clean builds,22accepted Domain consumers and11new
Application consumer pairs. All434Application files are accounted for:430 unchanged from230,
four changed. Six algorithm/lifetime files are byte-identical to191; the PumpLane core is exact
apart from the one new request overload, while Payload carries controlled presentation callbacks
instead of native-content fields. The baseline helper changes only its diagnostic Check name.
Original428product input hashes and current product equality to9ba16ec are verified. No owned
process remains. The current Application DLL is experimental, never the accepted604 binary.

## Remaining composition and limits

This connects actual asynchronous owners, bounded ranking and canonical Application action
routes. The content payload is controlled; no current native reader, PNG/pixel owner or WinUI
renderer is connected. The former191native host remains separately preserved and is not used
as a second selection authority. Its native evidence cannot certify this new host composition.

Command labels here are explicit ordinal fixture labels; actual localized title/shortcut
projection200 remains separate. Bookmarks use their name for this bounded bridge, not an
accepted category/path display policy. Ordinary pane preview/movement optimization, all actual
Presentation/App type consumers, renderer transfer/retirement, actual input/IME/design and
native path-depth/resource constraints still require work. The experimental public completion
methods themselves do not prove a drain; the selected host tests prove the stated composition.

Next connect these exact Application query/result identities to native content and renderer
ownership without restoring the earlier host's separate selection state. Preserve the native
reader/identity/PNG subset limits, copied-buffer lifetimes and final attachment qualification.
Keep #536 open and0097proposed. No product CI, release Preview, publication, main integration
or cleanup is claimed; all unfinished D artifacts remain.
