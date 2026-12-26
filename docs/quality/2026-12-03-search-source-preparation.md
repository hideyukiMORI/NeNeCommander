# One source preparation through the ranking lifetime — December 3, 2026

Status: isolated Issue536 experiment; ADR0097 remains proposed. Product sources are unchanged.
The invariant is one exact captured-source preparation owned by the existing ranking lane.
Query edits may reuse it; source changes, invalidation and terminal close retire it before
callbacks. Cancellation still drains actual work, and no old request can publish or recapture.

## Connection and closed data ownership

Final render-host-source-191 is implementation-identical to189;191 adds one selected test.
The optional SourcePreparationSlot belongs to the existing PumpLane, with no new worker,
global cache, pool or command route. SelectionHost passes that same slot to its ranking lane.
RankWithPolicyAsync uses its ticket while retaining the existing complete/limit/cancel flow.

Reuse requires the exact CapturedSource object plus identical source count, label length and
total-text limits. Query length/work limits remain per request. Whole-source admission still
runs before preparation. The source remains one immutable candidate snapshot; equal labels
in another snapshot have different ownership. A ticket revoked by invalidation cannot retain
late data, even if the same source object is subsequently admitted again.

The retained value is created only by a nested Builder that reads actual captured labels,
computes every lossless UTF16 boundary and derives its own units/token counts. Finish rejects
partial sources, transfers its arrays, clears writable aliases and refuses later mutation.
PreparedSource has a private constructor and private arrays; it supplies text internally to
the existing sealed MatchCursor without returning arrays or PreparedText objects. Ranking,
ordinal comparison and query matching algorithms remain unchanged.

180 originally exposed arrays and allowed arbitrary construction. Independent review found
both holes;187/188 reproduce wrong ranking via foreign text and array replacement.189 closes
them.190 rejects the exact original attack code at compile time: constructor access CS0122,
missing Texts CS1061. Final read-only review194 finds no further required correction.179's
separate test await omission remains a recorded CS4014 failure, corrected only in180.

## Work and retained storage

A warm request charges the same logical preparation work as a cold request: token count plus
2 transitions per candidate plus the terminal transition. It consumes this credit in bounded
slices, preserving cancellation observation, exact work-limit status and terminal ticks.
It does not repeatedly decode or allocate candidate offsets. These are logical accounting
units, not actual operations or elapsed-time guarantees; TokenUnits records newly decoded
units and ReusedPreparationTicks records the charged retained work.

The slot retains one complete source at most; a cancelled active calculation remains owned
until drain. Clearing the slot removes its reference, not a promise of immediate GC or freed
process memory. Pending/incomplete source data is never retained by the slot. A completed
source preparation can remain valid when a later query comparison reaches its work limit.

At candidate policy C<=10000 and S<=4194304 original UTF16 units, retained offset payload is
at most4*(S+C)bytes, plus C8-byte references on measured x64:16897216bytes at both caps.
This excludes records/array headers, original source strings, query/cursor/ranking arrays,
stack, runtime, native and GPU storage. It is not a heap/peak/process-memory bound.
No numerical default is accepted by this experiment.

## Focused results and measurement

| Final evidence | Cases / conditions |
| --- | ---: |
|189 closed builder, empty source, Unicode equivalence, source policy, host replacement/invalidation, late capture, preparation cancel, held Stop, total-text measurement|9 /15582|
|191 warm-phase cancellation with same-source replacement and different-source replacement|1 /11|
|192 existing bounded outcomes, reusing191binary after Builder change|17 /155|
|Selected total, including three suite guards|27 /15748|

189 successes are reused for191 because implementation is byte-identical.180/181 intermediate
successes are retained but excluded from the final total.192 covers the directly affected
pipeline/limit/generation boundaries; unrelated host/content suites are not rerun. Its actual
offscreen image case has2native starts,6tracked wrapper releases and2renderer retirements
once after detachment. No new screenshot, GPU/peak/free-time or input/IME proof is claimed.

Six synchronous observations at exact4194304units/129candidates alternate cold/warm after a
seed preparation. Source construction is outside the measurement. Every result has identical
candidate identity/order and4196272logical ticks. Current-thread cumulative managed allocation
is16794088bytes cold and6896bytes warm. Warm elapsed observations are0.0778–0.0914ms; cold
32.8317–158.3474ms. Tiered compilation/PGO are unchanged and machine/GC effects remain; these
are local observations, not a latency acceptance test. Async yielding/UI delay is excluded.
Retained offset payload in this dataset is16777732bytes, plus1032reference bytes.

Four controls182–185 based on180 detect omitted invalidation retirement, undercharged reused
work, missing ticket qualification and missing source identity. They predate the closed-Builder
fix and are not presented as final-source mutation coverage or a combined score. The189/190
positive/negative producer proof and final review establish the later correction separately.

## Commands and evidence binding

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated outputs: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 189 -Source render-host-source-189 -Mode preparation
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 191 -Source render-host-source-191 -Mode preparation:warm-cancel
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-preparation-controls-186.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-preparation-193.ps1
~~~

179/180/187/190 use the same runner with exact arguments and statuses in their stage records.
181/188/192 directly reuse recorded executable hashes;192's mode is bounded.190 is expected
compile rejection, not a successful runtime case. All original sources/stdout/stderr remain.
Readback193 binds10input sets/616file observations,8clean builds/24accepted DLL consumers,
520unchanged168file comparisons, exact controls, original failures, reused binaries and
current measurements. Main9ba16ec product inputs are unchanged and no owned process remains.
Bindings are source/consumer evidence, not runtime module-load tracing.

## Next boundary

The immutable producer and serialized lifetime are a tested isolated proposal. The optional
slot/work dependency pairing is experimental composition, not a committed public API.
Next inspect command/bookmark/recent-location candidate projections and their actual action
admission through the same selection owner. Private bookmark ownership and atomic migration
from CommandPaletteSession remain necessary before production integration. Native path-depth
resource policy, actual input/IME and design also remain open.536stays open/0097proposed.
Repository changes are documents only; no product gate, CI, new Preview or cleanup runs.
All unfinished D work and original evidence are retained. No approval/cleanup hold exists.
