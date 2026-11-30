# Search scheduling and work budgets — November 30, 2026

Issue: #536. Status: isolated synthetic experiments, not production or accepted limits.
[Proposed ADR0097](../adr/0097-bounded-search-selection-and-preview.md) remains proposed.
All original sources/results are under D:/NeNeCommander/evidence/search-design-20261130;
outputs remain in the corresponding D:/NeNeCommander/outputs/search-design-20261130 folders.

## Incremental rank cursor44 / run45

A new copy retains baseline13 unchanged apart from a partial declaration and renamed
unused Main. The new cursor pauses KMP fallback, greedy subsequence admission, scratch
initialization and descending minimum-window DP. Each tick performs at most one scalar
span comparison; phase changes, candidate admission, result storage and completion also
consume ticks. Query scratch is reused across candidates and reset before every DP.
This prevents a zero-comparison path from processing unbounded candidates in one slice.

Original45 passes 771,346 assertion evaluations. It compares 7,905 short binary-alphabet
pairs against the independent brute oracle and baseline at four slice sizes (1,2,7,128),
including exact DP/fast-comparison counts. Another132 selected Unicode pairs exercise
scratch reuse. All72 cancellation positions across six match phases are checked in one
two-candidate sequence. Pending work that observes cancellation becomes terminal and
cannot expose Values. This is serialized between-call cancellation, not concurrent
host delivery. Complete jobs do not invalidate their result on a later token change;
the generation owner must still reject stale publication and action admission.

Readback46 matches all six inputs and independently verifies the baseline's two-only
edits and constant work counts across27 measured rounds. Independent read-only review49
finds no required algorithm correction, with the limits above. Restore/build/run exit0,
build0warnings/errors. Exact command:
`pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-ranking-slices-45.ps1`.
Original stages45 retain expanded arguments, child tiering/PGO controls, times and exits.
Output remains at D:/NeNeCommander/outputs/search-design-20261130/ranking-slices-44.

## Local measurements and their limits

These are three synchronous rounds per dataset/budget on the local machine after
warmup, with tiered compilation/PGO disabled in the child only. Fixed dataset/order,
ordinary machine contention and GC remain. They do not include real scheduling delay.

| Dataset, at 2,048 ticks/slice | Total ticks / comparisons | Total median | Largest observed slice | Job allocation / slice allocation |
| --- | ---: | ---: | ---: | ---: |
|10,000 representative prefix matches |100,001 /70,000 |0.7579ms |0.0201ms |280,320B /0B |
|10,000 representative gapped matches |3,240,001 /3,120,000 |28.7806ms |0.0674ms |280,312B /0B |
|100 maximum-length gapped names |53,274,101 /53,260,700 |441.8070ms |0.1444ms |3,600B /0B |

Budgets256 and8192 are also retained; none is a selected product default. Earlier14
medians were16.7072ms and269.9859ms for the two gapped datasets. Those are different
invocations, not an interleaved paired benchmark. The incremental mechanism has overhead;
these observations do not claim an overall speed improvement or guaranteed time limit.

Job creation includes the result array and query scratch, reported separately from
Advance execution. Candidate/query preparation, UTF-16 admission, sorting/final result
order, top results, highlights, UI and actual concurrency are outside these slices.
Allocated bytes are cumulative on the calling thread, not peak/live/native memory.
At most one comparison per tick is a work bound, never a wall-clock guarantee.

## Total-work admission47 / run48

A separate copy adds an optional positive total-tick budget. Cancellation observed at
entry takes precedence; at exhaustion the job returns terminal WorkLimitReached and
exposes no incomplete result array. An exact sufficient budget finishes; one fewer tick
does not. If Advance returns exactly at the cap, it may still report Pending; the next
Advance observes WorkLimitReached without another tick. This explicitly preserves a
distinction between query incompleteness and no
matches. No candidate is silently skipped to make the query appear complete.

Original48 passes68,222 assertions across465 short binary pairs, with2,790 complete and
2,790 work-limited combinations, three slice sizes and exact/one-short boundaries. A
10,000-candidate batch with a10,000-tick cap stops after1,428 candidates and exposes no
result. Numeric values are experimental inputs, not accepted UX/defaults. Whole-snapshot
admission also checks count, per-name/query UTF-16 length and cumulative units before
preparation, including exact/over boundaries and subtraction-based overflow safety.

This copy retains strict malformed-UTF16 rejection only as an experimental admission
case. It must not become product policy: the existing pure path parser can preserve
unpaired units. The subsequent lossless51/52 investigation in
[highlight evidence](2026-11-30-search-highlights.md) addresses that semantic gap.
No source entry may be silently removed; the final policy must preserve its exact text.

Readback50 matches all six inputs and the original result. Restore/build/run exit0,
build0warnings/errors. Exact command:
`pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-ranking-budget-48.ps1`.
Original source47/prepared47/stages48/result48 remain; output is ranking-budget-47.
No broad product tests, product build, dependency or remote write were performed.

## Remaining acceptance

Choose complete-query publication with a distinct work-limit outcome for further ADR
work; do not display a partial order as complete, and do not reuse an older query's
results as current. Source admission and preparation bounds remain separate from
per-query work. Numerical limits, preparation scheduling, result selection/sorting,
actual lane scheduling and current-generation integration still require proof. No
product responsiveness, memory or architectural acceptance is inferred from these
isolated models. Preserve all earlier successful and failed evidence without rerunning
unchanged units simply for a later workflow stage.

Independent read-only review54 finds no required correction for47/48 and51/52 within
their declared scope. Admit is a separate pure function and is not enforced by the
SliceJob constructor. Production integration must bind admission and preparation to
the same immutable source; this composition is still unproved. Cumulative text counts
candidate UTF-16 units only, with the query bound separate. Experiments48 and52 are
separate: no combined lossless-tokenizer/budget pipeline or real provider/WinUI proof
is implied. The same review confirms the exact-limit-next-call observation noted above.

## Composed immutable-source pipeline57/59 /60 — November 30, 11:31 JST

This subsequent standalone experiment closes the earlier gap between independent
admission, lossless tokenization and query budget experiments. One existing immutable
CapturedSource supplies stable candidate objects to its QueryRequest. The pipeline
checks count, each label length and cumulative UTF-16 units before preparing any
candidate. It reads that exact same source throughout preparation, ranking and result
construction; an external mutable source array cannot rewrite this capture afterward.

All17 phases share one total-tick counter and bounded Advance calls: admission, bounded
array allocations, lossless label/query token preparation, incremental KMP table,
unchanged cursor44 ranking, bottom-up merge ordering and final publication. Each tick
has at most one tokenization, scalar comparison or rank comparison; a rank comparison
uses a fixed five-key tuple (tier,gaps,start,length,captured ordinal). Candidate/phase
transitions and output assignments count too. Every matched candidate is sorted and
retained; there is no top-K omission or partial order labelled complete. Results retain
the exact captured candidate objects. Count-bounded access never exposes unused array
capacity, and no mutable result array is returned.

PreparedText now has an explicit logical token count: its allocated offset array may
have capacity for every UTF-16 unit, while valid surrogate pairs occupy one token.
An unpaired unit stays literal. Query construction can leave its KMP table unbuilt so
the same bounded pipeline fills it incrementally. The original cursor44 bytes match
exactly; baseline comparison/reference code remains separate from the new pipeline.

The actual result binds the exact QueryRequest. A serialized PublicationOwner accepts
it once only while that request is current. A/B/A text, a new source with equal labels,
retirement and duplicate installation refuse the old result. This proves these concrete
synthetic objects, not equivalence to CommanderSession or native callback delivery.
Source capture is a preexisting fixture operation outside the measured pipeline; it
models an immutable application snapshot rather than an atomic copy of mutable provider
state. Production source capture and action qualification still need their own proof.

Original60 passes409,821 assertion evaluations. Its correctness block has430 complete
pipeline runs, binary brute and independent raw-token oracles, every permutation of a
four-item set, duplicate labels, empty/malformed/Unicode cases and four typed source/query
admission failures. One110-tick sequence checks cancellation before every tick over all
17 phases. Positive total caps cover the16 phases after the first tick, exact completion
and one-short boundaries; observed cancellation takes precedence at an exact cap.
Finished/limited/cancelled states expose no further mutable work. Negative result indexes
and unused capacity are refused. The same snapshot's recorded operation counts agree
with the independent baseline's token/query-plan/scalar-comparison counts.

## Cold pipeline observations

Source capture and reference oracle construction occur before timing. Unlike45,60
includes cold per-query preparation, query plan, all ranking, full sort, job/result
allocations and publication. Three rounds per dataset/slice, child tiering/PGO controls,
ordinary contention and GC remain. These are not native UI or accepted performance
budgets. Original27 rows and62 aggregates retain all256/2048/8192-slice results.

| Dataset, at2,048 ticks/slice | Total median | Largest observed slice | Pipeline allocation | Total ticks |
| --- | ---: | ---: | ---: | ---: |
|10,000 representative prefix |5.5635ms |1.4793ms |2,960,736B |690,050 |
|10,000 representative gapped |49.3911ms |2.1837ms |2,960,720B |3,830,048 |
|100 maximum-length gapped |624.1213ms |0.5196ms |1,653,384B |53,685,205 |

Across all27 rounds the largest observed slice is2.5072ms. The slice's recorded starting
phase is not attribution of the time to that phase: a call can cross phases, allocate
or encounter a GC/scheduling pause. An array allocation consumes one tick but its zeroing
cost scales with its separately bounded length. The work-unit proof is not a real-time
or peak/live-memory guarantee. This candidate prepares from scratch for each query;
source-level reuse/caching and its lifetime are not implemented or measured here.
No prior warm-query timing is relabelled as this cold complete pipeline.

## Original failure, correction and review

Initial57/run58 restores successfully but fails compilation with CS9124: CompletedRanking
captures primary constructor count while also initializing Count. No correctness or
measurement run occurs in58. Immutable59 changes only At's count reference to Count.
Original57, stage/build58 and failure61 remain. Run60 restore/build/run exit0 with
0warnings/errors;62 matches all ten inputs, the one-only correction from57 and the
unchanged original44 cursor. Independent read-only review63 finds no required correction
within this declared scope. Exact commands:

- `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-ranking-pipeline-58.ps1` — original build failure.
- `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-ranking-pipeline-60.ps1` — corrected standalone proof.

Outputs ranking-pipeline-57/59 and all original source/evidence are retained. No product
build/test, dependency, native provider, desktop operation, external write or cleanup
occurred. Existing AsyncWorkOwner was located in Presentation/Lifecycle after an initial
App/Composition path lookup; its actual source/tests are the basis for the next owner
composition investigation, not evidence established by this synchronous pipeline.

Before product acceptance, reconcile helper4096 label units with all declared sources,
including canonical history paths up to32767 units, rather than adopting the helper cap
as a silent compatibility reduction. Numerical source/query/work/storage limits,
existing AsyncWorkOwner composition, actual scheduling, shutdown/fault/reentry, display
and content preview remain. ADR0097 remains proposed and the full536 scope is open.

## Actual owner composition66/70 and canonical starting gap74 — November 30, 12:16 JST

Original66 compiles the byte-identical current Presentation/Lifecycle/AsyncWorkOwner
with the already-built normal Application/Domain assemblies and unchanged pipeline59.
The synthetic coordinator owns pane ordinary/interrupt work plus ranking and preview
lanes. A common phase closes admission before lane cancellation; the pending action
waits for both lane completions, then revalidates exact fixture context and dispatches
once. Window Stop closes all admission and runs settings finalization after drain.

Original67 builds with zero warnings/errors and passes 10 cases / 104 assertions:
success/reentrant admission/action Escape, pending Escape, changed context, Window
Stop from a cancellation callback, two worker failures, two cancellation-callback
failures, ordinary-owner occupation, and actual pipeline complete/cancel/stale results.
These results remain valid for those cases only. Independent review68 requires two
corrections: preview eligibility ignores remaining pane work/faults, and direct Stop
loses individual failures through its one `await Task.WhenAll` exception path. Original
66/67 is retained and is not relabelled as accepted after the later correction.

Immutable70 fixes the experimental coordinator. Fresh preview eligibility now checks
terminal phase, all three owners' actual work completion and every owner fault. Direct
Window Stop starts all three Stop tasks, observes each outcome independently, retains
all failures and returns an AggregateException only after all three outcomes complete.
The settings-finally path remains after that observation. No product source changes.

New cases isolate action completion while Escape remains held, a faulting Escape
following successful action completion, and three independent cancellation-callback
failures during direct Window Stop. The latter confirms Stop/finalization cannot finish
while the last lane is held, and checks exact exception identities in both returned
task and records. Existing test assertions now wait for actual pane observation/disposal
rather than equating the submission-body finally signal with owner completion.
The fixture polls an actual predicate with a failure-only diagnostic limit; no elapsed
wait is treated as successful product completion.

Run71 passes 13 cases / 135 assertions, restore/build/run exit0, zero build warnings
or errors. Separate immutable control72 restores the exact original66 coordinator and
retains the new tests. Both focused runs73 fail at the intended assertions: held Escape
incorrectly permits resume, and direct Stop omits other exact errors. Expected exit1
and exact error messages are retained; the diagnostic wrapper catches and records
those exceptions without an uncontrolled process crash. Controls are sensitivity
proof, not passing product tests. Independent read-only review78 confirms both review68
findings are closed in the limited experiment, with no additional required correction.

### Canonical owner finding, still uncorrected

The actual owner invokes a work factory before assigning `_run` or `_interrupt`.
The experimental coordinator's asynchronous admission signals defer external work
until TryStart returns, so this helper does not prove that canonical starting gap safe.
Do not distribute caller-specific gates as a permanent product workaround or replace
UI execution with Task.Run. Common ownership must be established before external
factory execution, preserving ordinary/Escape admission, synchronous throw/null
semantics, synchronization context, observation and disposal.

Standalone74 uses the byte-identical owner from both search's source and current
main d6ab04a, directly through its public factories without coordinator gates. Original
run75 reproduces three concrete contract gaps with 14 assertions:

- Stop inside an ordinary factory completes successfully before the subsequently
  registered work finishes; its token was not cancelled.
- Nested TryStart accepts both ordinary factories. The outer assignment overwrites
  the inner ownership; Stop finishes with the inner admitted task still held.
- Stop inside an Escape factory captures ordinary work only. After ordinary completion,
  Stop finishes while the accepted Escape task remains held and uncancelled.

All held diagnostic tasks are then released and exact token disposal counts verified.
The successful diagnostic exit means the defects reproduced, not that owner behavior
passed. Current CommanderWindow/Session reachability and real-world frequency remain
unproved. [Issue #601](https://github.com/hideyukiMORI/NeNeCommander/issues/601) records
these findings and requires focused product regressions/caller review before a separate
canonical correction. No product fix is included in this search-design checkpoint.

### Inputs, relocation and scope

Readback77 matches original66's 15 inputs (two through an explicit relocation),
corrected70's 16, control72's 17 and canonical74's nine inputs. The actual owner bytes
and pipeline input copies remain unchanged. Original66 source/result/manifests remain
immutable. During560 completion, its normal DLLs moved with their original directory
objects to `D:/NeNeCommander/evidence/directory-merge-20261130/completed-directory-merge-64/worktree-ignored/src/`.
Record `search-dependency-relocation-66.json` in that evidence root provides both full
old/new paths and original hashes. New70/72/74 use those permanent paths; no product
rebuild was needed. Original old paths require that map for later reconstruction.

Exact execution entries, under D:/NeNeCommander/evidence/search-design-20261130:

- `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-search-async-67.ps1`: original limited 10-case result.
- `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-search-async-71.ps1`: corrected 13-case result.
- `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-search-async-control-73.ps1`: two expected failures.
- `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-owner-starting-75.ps1`: three canonical defect reproductions.

Each stages file preserves expanded dotnet arguments, start/end timestamps and exit
codes; original stdout/stderr/build logs are retained. A shell wildcard path lookup
for ADR0097 initially failed; `rg --files` located the exact paths before reading them.
No product build/test, native provider, desktop/UI operation, dependency or visual
change was made. Issue601 creation is the only external write in this search segment;
search536 source/docs remain local. Folder merge598/600 publication and cleanup were
separate explicitly approved work, completed at main d6ab04a.

This remains a synthetic qualified-context coordinator over actual Task/CTS owners,
with controlled interleavings. It does not establish CommanderSession availability,
WinUI dispatch, all source/action routes, per-query coalescing pump, arbitrary concurrency,
native payload lifetime or a live-memory bound. The ten-second diagnostic guard fails
an unfinished run; it never converts incomplete drain into success. ADR0097 remains
proposed, with limits, native preview, actual source/action migration and design handoff
still required. Issue536's complete picker/source/preview scope remains open.
