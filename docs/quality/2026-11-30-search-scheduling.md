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
