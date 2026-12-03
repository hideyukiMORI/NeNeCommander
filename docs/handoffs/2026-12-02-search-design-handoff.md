# Search design handoff — December 2, 2026

Status: hide requests continuous work until Stop. The initial coalescing-pump increment is complete; common-host correction now continues. Issue536 and
ADR0097 remain open/proposed. No search feature activation or publication is claimed.

## Current location and accepted base

- Worktree: D:/NeNeCommander/worktrees/issue-536-search-design.
- Branch: docs/536-search-design. Original90b9f62 is retained; accepted main de4f6b8 is
  imported by an ordinary merge. save-10.json in today's evidence gives the local head.
- Main remains de4f6b849a27153504c5374294a47247eebbb21c, matching GitHub at resumption.
- Product/test/tooling inputs in this branch now match that accepted main, including
  Issue601's owner correction. Search differences from main are documents only.
- PR603 and async-starting-20261130/completion-main-cleanup-53 supersede November30's
  pending601 publication text. All601 product/document integration and cleanup are done.
- Clipboard561 remains a678ce4. Other unfinished worktrees are retained unchanged.

## New proof and invariants

[Quality record](../quality/2026-12-02-search-coalescing-pump.md) and
[daily report](../reports/2026-12-02-search-design-daily-report.md) describe this increment.
A single persistent AsyncWorkOwner pump per lane owns idle wait and every replacement.
One active and one latest pending request are retained; exact generation authority is
retired before external callbacks, and actual work/payload/token cleanup precedes next
start. Stop reserves its task, closes admission and awaits real owner disposal.

Source02/run02 passes18 cases/10,155 assertions with0warnings/errors. It includes a
10,000-offer burst, A/B/A, equal source text, cancellation/factory/cleanup reentry,
faulted cleanup/worker/cancellation, two-lane progress/all-error drain and the actual
ranking pipeline. Four source controls03–06 detect stale publication, per-input work,
wrong cancellation order and omitted owner drain at their exact intended assertions.
Compilation failure01 and every original result remain. readback08 matches all six
15-input sets and the accepted owner/DLLs. No repeated prior whole suite or CI runs.

The controlled SynchronizationContext serializes all host entry and continuations.
Arbitrary concurrent public calls, WinUI Dispatcher, actual CommanderSession/action
validation, common host stopping phase, native resources and bytes/latency are unproved.
The two-lane fixture cannot certify cross-lane reentry after host stopping. Its test
instrumentation retains observations outside the lane; do not claim a process memory
bound. This increment has source inspection/causal controls, no new independent review.

## Common-host continuation

Read the [host quality record](../quality/2026-12-02-search-host-shutdown.md) first.
Independent review exposes four gaps. Immutable19-24 retains all original failures.
Source25 fixes swallowed payload-cleanup cancellation, empty aggregates and missing
pane observer history;41cases/10,320assertions pass and follow-up review has no further
experimental correction. Actual canonical dual-cancellation failure21 is unresolved in
source25 and belongs to Issue604. Its publication is explicitly approved and completed,
so publication-hold26 is historical. Product worktree is
D:/NeNeCommander/worktrees/issue-604-stop-faults; its evidence/output is stop-faults-20261202.
Do not modify product code in this search branch or claim604 integrated prematurely.
The next prerequisite is accepted604 owner reconciliation into the host experiment.

## Next work

1. Compose both persistent pumps with the proposed common selection/quiescence owner.
   Close the common phase before either cancellation callback; test callback attempts
   to submit/reopen/offer on the other lane. Preserve all stop outcomes and finally
   settings finalization. No blanket AsyncWorkOwner overlap or per-input tasks.
2. Connect exact current source/action validation: current visible pane membership,
   shared command catalog/availability, current bookmarks and owned history. Final
   validation and existing action admission must have no await/callback gap.
3. Resolve numerical preparation/text/work/retained limits, including4096 helper
   labels versus32767 history paths. Preserve lossless UTF16 and complete ranking.
4. Resolve one shared preview content boundary, strict encoding/format policy,
   caller/native lifetime and allocation limits. The existing truncated/corrupt PNG
   recovery findings still apply; decoder success does not prove complete content.
5. Complete design handoff and keyboard/focus/IME integration. The old Claude429 is
   historical; it is not current usage evidence or authorization to send a new brief.
   Do not accept ADR0097, enable product code or close536 before its prerequisites.

Retain the [November30 handoff](2026-11-30-search-design-handoff.md) and its linked
ranking/highlight/lifetime/scheduling/preview records for earlier original evidence.
Their paused/old-main/601-publication sections are superseded by this dated checkpoint.
Successful evidence is reused only while its actual inputs remain unchanged.

## Files and retention

Today's permanent root is D:/NeNeCommander/evidence/search-design-20261202, containing
plan01, immutable pump-source01/02, four control sources, runners, stages/input files,
readback08, main-merge07, document-check09 and save10. Generated outputs are under
D:/NeNeCommander/outputs/search-design-20261202. November30 evidence/output stays intact.
No process remains after the recorded finite runs. No cleanup is due for unfinished
search; there is no automatic-deletion rejection or hide cleanup command pending.
Do not remove unique failures/output, prior worktrees or permanent601/560 dependencies.
At eventual acceptance/main integration, inspect exact paths, ignored/untracked files,
links, running references and unique artifacts before cleanup; retain branches/commits.

##21:42JST local owner reconciliation and publication hold

604 is technically complete and cleanly saved3ae2a0f through normal hooks. One test EOF
blank-line correction is the sole proof-input byte difference; source tokens are unchanged
and original source11 is retained. Automatic review rejected its GitHub branch push for
lack of explicit code/document payload-and-destination approval. hide was asked to approve
the exact10-file commit and prepared PR body at21:38. No push occurred; publication-hold18
in stop-faults evidence is pending, distinct from resolved Issue-body approval01. Do not
retry publication until approval. No cleanup is allowed before integration/retention.

Local search host now uses exact604 verified owner bytes from permanent source11.
Source30/run30 passes42cases/10,324assertions. Source31/run31 adds one nine-error common
shutdown case,34case assertions plus runner guard. Old-owner control32 loses exactly
the ordinary cancellation error (8/9) at the intended assertion; all originals remain.
Readback33 validates inputs/source deltas. Host/pump implementation is unchanged since25.
The fixture directly admits a held Escape owner; it does not prove real input routing.

Next independent work is exact current visible-pane membership and canonical action
admission. Other sources, numerical limits, native preview and design remain proposed.
After604 approval/integration, reconcile exact main tree/source, preserve raw outputs,
clean completed604 paths, import main into this search branch and retain this unfinished
search worktree. Do not rerun unchanged successful product/host tests merely for merge.

##21:54JST main integration supersedes the publication hold

hide approved the exact604 code/documents and then all similar normal publication cases.
PR605/606 are integrated at main9ba16ec, and completion-cleanup27 confirms604 original
worktree/output absent with raw6,176files retained. There is no pending publication or
cleanup approval. Normative workflow carries the standing authorization; do not re-request
it for normal work in the same repository/destination.

Search has imported main with both project-state histories preserved. Source30/31 owner
matches accepted main and permanent source11; readback35 binds historical main-owner paths
to preserved source25. Existing successful proof remains valid and is not rerun for merge.
Next: inspect the exact current visible-pane source and existing qualified row/Open action
route before connecting that first source. Do not activate search product or accept0097.

##22:11JST actual visible-source boundary

Read [visible-source quality](../quality/2026-12-02-search-visible-source.md). New standalone
source43 uses accepted Application/Domain binaries with nine unchanged scripted helpers.
17cases/71assertions pass with clean builds and exact source/DLL binding46. It captures
actual VisibleEntries and reaches the canonical CommanderSession row/Open route on both
sides. Original37 reproduces writable array escape; independent review then exposes
ReadOnlyCollection.SyncRoot escape, reproduced42 and closed by IReadOnlyList-only wrapper.
Final controls44/45 detect identity/passive-pane guard omissions. Follow-up read-only
review finds no further required correction in scope. Every original/source/output stays.

This does not connect the real selection owner or two pumps. InteractionOwnership remains
fixture-supplied. Same-pane newcapture does not itself retire oldcapture; only candidate
cross-source rejection and actual pane-change invalidation are proved. Current source/
surface replacement and close/reopen belong to the planned sole SelectionSession owner.
No arbitrary concurrency/native/latency/visual proof. Next compose that owner admission
and source replacement with the existing pending-action/drain host, preserving command
palette/context ownership. Other sources and preview/numerical/design remain open.

##22:47JST visible selection and displayed-view connection

Read [selection connection](../quality/2026-12-02-search-selection-connection.md).
Source59/60 passes34distinct cases/196case assertions plus2guards on actual accepted
Application/Domain DLLs and unchanged604 owner. Exact source/surface/displayed-result view
qualifies submission; query updates/A/B/A retire old views before callbacks. Both lanes
drain before actual row/Open. Public scopes and actual palette/context routes are exercised.
Original ordinary Refresh Escape loss and stale-query acceptance are reproduced55–58,
then corrected. Weak control54 and reader65/66 failures remain. Final61–63 detect exact
omissions;64 detects stale lane offer later than planned because the view guard independently
rejects stale submission. Readback68 binds16input sets; final review67 has no further correction.

Next connect selected candidate/view to shared preview requests/publication. Current preview
strings cannot authorize a real file read. Settings is still an injected callback. Actual
atomic SelectionSession migration/private bookmark latch, other sources/native/input/limits/
design remain. No production activation/ADR acceptance/CI/Preview/publication/cleanup here.
Current source60, runner49 and records49–68 remain at today's permanent evidence root.

##23:08JST typed picker-preview selection

Read [preview selection](../quality/2026-12-02-search-preview-selection.md). Source74/82
qualifies preview by exact surface/view/candidate and fresh immutable selected-request
owner, with the original typed entry preserved. Query changes revoke both view and preview
under one common phase; latest reentrant selection wins and actual Open waits for cleanup.
Original72/73 detects deferred lane Stop allowing one queued ranking to start after stopping.
74 reserves Stop then synchronously closes all lanes before awaiting; queued starts become0.
Four controls75–78 detect exact omissions.25cases/135assertions plus82's additional1case/
11assertions pass on identical implementation. Review79 finds no implementation correction;
the added case closes its multiple-failure/held-lane proof gap with three exact errors.

Readbacks81/83 bind all eight28–30input sets and accepted DLL/owner/helper bytes. Reader80
failure remains. No whole prior34case run is claimed current. No real content read/native,
shared pane-preview return, actual settings queue, private bookmark/atomic product migration,
other sources/IME/concurrency/limits/design acceptance. Next connect actual SettingsSession
Stop/queue behavior. Source82 is latest prototype; all unfinished sources/output stay.

##23:20JST actual settings drain

Read [settings connection](../quality/2026-12-02-search-settings-drain.md). Latest standalone
source88 adds only fixture/test connection to actual CommanderSession.StopAsync and its
SettingsSession; host/pumps/canonical owner/helpers remain identical82. Seven cases pass
58case assertions+1guard. Original87 failed to catch a synchronous expected terminal-queue
exception;88 fixes only that test capture. Controls89/90 detect skipped settings await and
settings started before preview drain. Readback91 binds all four31-input sets and DLLs.

Typed storage rejection permits the existing close path with SettingsPersistenceFailed;
do not equate CloseAllowed with successful persistence. Actual final store/observer faults
are observed and propagated, cancelled write retains Cancelled, and combined preview/store
failures preserve both exact errors after complete drain. Scripted ports only: no actual
settings disk write, production App defect callback, native content or window event proof.

Next investigate shared pane/picker preview authority/return after quiescence on the same
lane. Other source validators, atomic product SelectionSession/private bookmark migration,
numerical/native/input/design requirements remain proposed. No product/CI/Preview/publication
or cleanup is performed for this unit. All unfinished evidence/output/worktree stays.

##23:41JST shared preview and responsive pane movement

Read [shared-preview quality](../quality/2026-12-02-search-shared-preview.md). Latest source109
shares one ContentSelection/PumpLane between pane and picker. Return requests use fresh
current focus only after Cancel/Submit/content action and actual owner drain. Ordinary content
actions wait; exact seven scope-free pane movements retire preview and progress without
waiting for held content. Other intents remain conservative; the classifier is proposed.

Original95/96 retirement-fault lane replacement,104/105 blocked focus/Tab and107/108 normal
Stopped-lane misclassification all remain.97/98 passes49base cases;109 passes19affected cases.
Readbacks103/113 map41unaffected reused+19updated=60distinct cases/489case assertions+3guards,
not a single rerun. All15builds clean; controls99–101/110–111 detect intended omissions.
Reviews102/112 include the defect and final correction; no further required change.

Settings uses actual queue through scripted store, but actual content/native/filesystem/App
window/production selection/private bookmark/input/IME/numerical/design acceptance remain.
Next reconcile actual source text/history-path limits, preparation/retained bytes and bounded
complete ranking work. Do not accept0097 or activate product from host proof. No current
permission/cleanup hold; search worktree/evidence/output and original failures stay.

##23:59JST actual source-limit compatibility and costs

Read [source-limit quality](../quality/2026-12-02-search-source-limits.md). Separate numeric
source117 raises only the helper maximum4096to32767 and adds diagnostics/tests. Original116
reproduces actual Domain-accepted maximum path rejected by the old helper.8cases/22assertions
pass; all37/38inputs, normal consumers and eight contract-source hashes match120.

118reuses117binary for31observations;119summary preserves all raw rows. Candidate total
4194304UTF16units and50000000ticks are not accepted defaults. Max-path100 gapped query stops
after10candidates with no complete result; expanded single diagnostic needs429275305ticks/
5302.8747ms for100. Slice elapsed outliers and exact-total empty-query16.8MBallocation prevent
claiming a time/whole-process-memory guarantee. Internal history projection is still absent;
DirectoryEntry names have no intrinsic numeric cap, so larger entries need explicit rejection.

Shared-host source109 remains separate and retains its earlier fixture policy; do not claim
it uses117numeric limits. Next reconcile real content byte/format/identity and native lifetime.
Preparation reuse, source-specific admission, actual scheduling/UI/design/product migration
remain open.0097proposed/536open; no publication or cleanup hold. Preserve all unfinished work.

## December3 continuation

The [December3 handoff](2026-12-03-search-design-handoff.md) continues the text content boundary
from this checkpoint. Earlier source109/117 remain separate and unchanged. No task completion,
cleanup or product activation is implied by the new decoder evidence.
